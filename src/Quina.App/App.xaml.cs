using System;
using System.Diagnostics;
using System.Security.Principal;
using System.Windows;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

namespace Quina;

public partial class App : Application
{
    EdgeWindow? edge;
    Forms.NotifyIcon? tray;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        bool elevated = new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
        Log.Write($"Quina Marco 0 iniciado. Windows {Environment.OSVersion.Version}. Rodando como admin: {(elevated ? "sim" : "não")}.");

        edge = new EdgeWindow();
        edge.Show();

        tray = new Forms.NotifyIcon
        {
            // shortcut: ícone genérico do Windows; ícone próprio entra no Marco 4.
            Icon = System.Drawing.SystemIcons.Application,
            Text = "Quina (Marco 0)",
            Visible = true,
            ContextMenuStrip = BuildMenu(),
        };
        tray.ShowBalloonTip(4000, "Quina está rodando", "Arraste um arquivo até a borda direita da tela.", Forms.ToolTipIcon.Info);

        // Teste de aceitação 6: medir a RAM depois de 5 minutos em repouso.
        var later = new DispatcherTimer { Interval = TimeSpan.FromMinutes(5) };
        later.Tick += (_, _) => { later.Stop(); Log.Write("Após 5 minutos: " + Memory()); };
        later.Start();
    }

    Forms.ContextMenuStrip BuildMenu()
    {
        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add(new Forms.ToolStripMenuItem("Quina, Marco 0") { Enabled = false });
        menu.Items.Add(new Forms.ToolStripSeparator());

        var pause = new Forms.ToolStripMenuItem("Pausar a borda") { CheckOnClick = true };
        pause.CheckedChanged += (_, _) => edge!.Paused = pause.Checked;
        menu.Items.Add(pause);

        menu.Items.Add("Medir memória", null, (_, _) =>
        {
            string m = Memory();
            Log.Write(m);
            MessageBox.Show(m, "Quina");
        });
        menu.Items.Add("Testar recebimento de conexões", null, (_, _) =>
            NetTest.Start(msg => tray!.ShowBalloonTip(4000, "Quina", msg, Forms.ToolTipIcon.Info)));
        menu.Items.Add("Abrir o log", null, (_, _) =>
            Process.Start(new ProcessStartInfo(Log.FilePath) { UseShellExecute = true }));
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add("Sair", null, (_, _) =>
        {
            tray!.Visible = false;
            tray.Dispose();
            Shutdown();
        });
        return menu;
    }

    static string Memory()
    {
        using var p = Process.GetCurrentProcess();
        return $"Memória: {p.WorkingSet64 / 1048576.0:F1} MB em uso (conjunto de trabalho), {p.PrivateMemorySize64 / 1048576.0:F1} MB privados.";
    }
}
