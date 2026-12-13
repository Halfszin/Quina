using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows;

namespace Quina;

// Marco 0: descobre se este PC consegue RECEBER conexões (firewall sem admin).
static class NetTest
{
    const int Port = 47800;
    static TcpListener? listener;

    public static async void Start(Action<string> notify)
    {
        if (listener != null) { MessageBox.Show("O teste já está rodando.", "Quina"); return; }

        try
        {
            listener = new TcpListener(IPAddress.Any, Port);
            listener.Start();
        }
        catch (Exception ex)
        {
            listener = null;
            Log.Write($"Teste de recebimento: não consegui abrir a porta {Port}: {ex.Message}");
            MessageBox.Show($"Não consegui abrir a porta {Port}: {ex.Message}", "Quina: teste de rede");
            return;
        }

        var ips = Dns.GetHostAddresses(Dns.GetHostName())
            .Where(a => a.AddressFamily == AddressFamily.InterNetwork)
            .Select(a => a.ToString()).ToArray();
        Log.Write($"Teste de recebimento: escutando na porta {Port}. IPs: {string.Join(", ", ips)}");

        using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        var loop = AcceptLoop(listener, notify, cts.Token);
        MessageBox.Show(
            $"Este PC está esperando conexões na porta {Port} por 2 minutos.\n\n" +
            $"No OUTRO PC, abra o PowerShell e rode:\n\nTest-NetConnection {ips.FirstOrDefault() ?? "IP-DESTE-PC"} -Port {Port}\n\n" +
            "Se aparecer \"TcpTestSucceeded : True\", este PC aceita conexões de entrada.\n\n" +
            $"IPs deste PC: {string.Join(", ", ips)}",
            "Quina: teste de rede");
        await loop;
    }

    static async System.Threading.Tasks.Task AcceptLoop(TcpListener l, Action<string> notify, CancellationToken ct)
    {
        try
        {
            while (true)
            {
                using var client = await l.AcceptTcpClientAsync(ct);
                var msg = $"Conexão de entrada recebida de {client.Client.RemoteEndPoint}. Este PC aceita conexões.";
                Log.Write("Teste de recebimento: " + msg);
                notify(msg);
            }
        }
        catch (OperationCanceledException) { }
        finally
        {
            l.Stop();
            listener = null;
            Log.Write("Teste de recebimento encerrado.");
        }
    }
}
