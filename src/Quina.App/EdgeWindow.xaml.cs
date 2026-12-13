using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Quina;

// Faixa invisível na borda direita do monitor mais à direita.
// Fica "atravessável" (cliques passam) e só passa a receber o arrastar
// enquanto o botão do mouse está pressionado perto da borda.
public partial class EdgeWindow : Window
{
    const double WidthDip = 300, GlowRangeDip = 140;
    static readonly Brush Accent = new SolidColorBrush(Color.FromRgb(0x3D, 0x8B, 0xFF));

    readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(40) };
    IntPtr hwnd;
    System.Drawing.Rectangle screen;
    double scale = 1;
    bool armed, zoneOpen, fullscreen, dragInside;
    int ticks;

    public bool Paused { get; set; }

    // "Mostrar animações no Windows" desligado = movimento reduzido.
    static bool Motion => SystemParameters.ClientAreaAnimation;

    public EdgeWindow()
    {
        InitializeComponent();
        SourceInitialized += (_, _) =>
        {
            hwnd = new WindowInteropHelper(this).Handle;
            Native.AddExStyle(hwnd, Native.WS_EX_TOOLWINDOW | Native.WS_EX_NOACTIVATE | Native.WS_EX_TRANSPARENT);
        };
        Place();
        Microsoft.Win32.SystemEvents.DisplaySettingsChanged += (_, _) => Dispatcher.Invoke(Place);

        DragEnter += OnDragEnter;
        DragOver += (_, e) => { dragInside = true; e.Effects = HasFiles(e) ? DragDropEffects.Copy : DragDropEffects.None; e.Handled = true; };
        // DragLeave também dispara ao passar de um elemento para outro dentro da janela;
        // só fecha se nenhum DragEnter/DragOver chegar logo em seguida.
        DragLeave += (_, _) =>
        {
            dragInside = false;
            Dispatcher.InvokeAsync(() => { if (!dragInside) CloseZone(); }, DispatcherPriority.Background);
        };
        Drop += OnDrop;

        timer.Tick += Tick;
        timer.Start();
    }

    void Place()
    {
        // shortcut: só a borda direita do monitor mais à direita; borda/canto por aparelho entra no Marco 3.
        screen = System.Windows.Forms.Screen.AllScreens.OrderByDescending(s => s.Bounds.Right).First().Bounds;
        scale = Native.GetDpiForSystem() / 96.0;
        Width = WidthDip;
        Height = screen.Height / scale;
        Left = screen.Right / scale - WidthDip;
        Top = screen.Top / scale;
    }

    void Tick(object? sender, EventArgs e)
    {
        if (ticks++ % 25 == 0) // ~1 s
        {
            fullscreen = Native.IsFullscreenAppRunning();
            var hide = Paused || fullscreen;
            if (hide == IsVisible) Visibility = hide ? Visibility.Hidden : Visibility.Visible;
        }

        bool down = Native.PrimaryButtonDown();
        Native.GetCursorPos(out var p);
        double dist = (screen.Right - 1 - p.X) / scale;
        bool near = down && IsVisible && p.Y >= screen.Top && p.Y < screen.Bottom && dist >= 0 && dist < GlowRangeDip;

        if (near != armed)
        {
            armed = near;
            Native.SetClickThrough(hwnd, !armed);
        }

        Glow.Opacity = !near ? 0 : zoneOpen ? 1 : 0.25 + 0.5 * (1 - dist / GlowRangeDip);
        if (!down && zoneOpen) CloseZone(); // arrastar cancelado com Esc ou fora da borda
    }

    static bool HasFiles(DragEventArgs e) => e.Data.GetDataPresent(DataFormats.FileDrop);

    void OnDragEnter(object sender, DragEventArgs e)
    {
        e.Handled = true;
        dragInside = true;
        e.Effects = HasFiles(e) ? DragDropEffects.Copy : DragDropEffects.None;
        if (e.Effects == DragDropEffects.None || zoneOpen) return;

        double y = e.GetPosition(this).Y;
        Zone.Margin = new Thickness(0, Math.Clamp(y - 50, 16, Math.Max(16, ActualHeight - 140)), 20, 0);
        SetZone(true);
    }

    void OnDrop(object sender, DragEventArgs e)
    {
        e.Handled = true;
        if (e.Data.GetData(DataFormats.FileDrop) is not string[] files || files.Length == 0) return;

        long bytes = files.Sum(f => File.Exists(f) ? new FileInfo(f).Length : 0);
        Log.Write($"Soltou {files.Length} item(ns), {bytes / 1048576.0:F1} MB em arquivos soltos (pastas não somadas): {string.Join(" | ", files)}");

        string label = Path.GetFileName(files[0].TrimEnd('\\')) + (files.Length > 1 ? $" +{files.Length - 1}" : "");
        Fly(label, e.GetPosition(this));
        Glow.BeginAnimation(OpacityProperty, new DoubleAnimation(1, 0, Ms(600)) { FillBehavior = FillBehavior.Stop });
        CloseZone();
    }

    void CloseZone() => SetZone(false);

    void SetZone(bool open)
    {
        if (open == zoneOpen) return;
        zoneOpen = open;
        var ease = new CubicEase { EasingMode = open ? EasingMode.EaseOut : EasingMode.EaseIn };
        Animate(Zone, OpacityProperty, open ? 1 : 0, open ? 160 : 120, ease);
        Animate(ZoneScale, ScaleTransform.ScaleXProperty, open ? 1 : 0.92, 200, ease);
        Animate(ZoneScale, ScaleTransform.ScaleYProperty, open ? 1 : 0.92, 200, ease);
        Animate(ZoneShift, TranslateTransform.XProperty, open ? 0 : 24, 200, ease);
    }

    // O arquivo "voa" para fora da tela pela borda.
    void Fly(string label, Point from)
    {
        if (!Motion) return;
        var move = new TranslateTransform();
        var shrink = new ScaleTransform(1, 1);
        var ghost = new Border
        {
            CornerRadius = new CornerRadius(10),
            Background = new SolidColorBrush(Color.FromArgb(0xF2, 0x1B, 0x1F, 0x27)),
            BorderBrush = Accent,
            BorderThickness = new Thickness(1),
            Padding = new Thickness(12, 8, 12, 8),
            RenderTransform = new TransformGroup { Children = { shrink, move } },
            Child = new TextBlock { Text = label, Foreground = Brushes.White, FontSize = 13, MaxWidth = 200, TextTrimming = TextTrimming.CharacterEllipsis },
        };
        Canvas.SetLeft(ghost, Math.Max(0, from.X - 120));
        Canvas.SetTop(ghost, from.Y - 18);
        FlyLayer.Children.Add(ghost);

        var ease = new CubicEase { EasingMode = EasingMode.EaseIn };
        var fly = new DoubleAnimation(0, ActualWidth, Ms(380)) { EasingFunction = ease };
        fly.Completed += (_, _) => FlyLayer.Children.Remove(ghost);
        move.BeginAnimation(TranslateTransform.XProperty, fly);
        shrink.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(1, 0.6, Ms(380)) { EasingFunction = ease });
        shrink.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(1, 0.6, Ms(380)) { EasingFunction = ease });
        ghost.BeginAnimation(OpacityProperty, new DoubleAnimation(1, 0.2, Ms(380)));
    }

    static Duration Ms(int ms) => TimeSpan.FromMilliseconds(Motion ? ms : 0);

    static void Animate(IAnimatable target, DependencyProperty dp, double to, int ms, IEasingFunction ease) =>
        target.BeginAnimation(dp, new DoubleAnimation(to, Ms(ms)) { EasingFunction = ease });
}
