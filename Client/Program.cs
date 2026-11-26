using System.Net.Sockets;
using System.Diagnostics;

string id = "UsersAbysers";

try
{
    var client = new TcpClient("127.0.0.1", 5000);
    var reader = new StreamReader(client.GetStream());
    var writer = new StreamWriter(client.GetStream()) { AutoFlush = true };

    writer.WriteLine("USR:" + id);
    Console.WriteLine($"Подключен как {id}");

    while (true)
    {
        var data = reader.ReadLine();
        if (data == null) break; 
        if (data.StartsWith("MSG:"))
        {
            Console.WriteLine("[MSG] " + data.Substring(4));
        }
        else if (data.StartsWith("URL:"))
        {
            var url = data.Substring(4);
            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                url = "https://" + url;
            Console.WriteLine("[URL] Открываю: " + url);
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        else if (data.StartsWith("CMD:"))
        {
            var cmd = data.Substring(4);
            Console.WriteLine("[CMD] Выполняю: " + cmd);

            var psi = new ProcessStartInfo("cmd.exe", "/c " + cmd)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var p = Process.Start(psi)!;
            var output = p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd();
            p.WaitForExit();

            writer.WriteLine("OUT:" + output.Replace("\r", "").Replace("\n", "\\n"));
        }
    }
}
catch (Exception)
{
    Console.WriteLine("Сервер отключился или не был запущен.");
}