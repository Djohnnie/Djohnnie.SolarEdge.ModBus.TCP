using Djohnnie.SolarEdge.ModBus.TCP.TestConsole;

const string DefaultIp = "192.168.10.201";
const int DefaultPort = 1502;

string ip = DefaultIp;
int port = DefaultPort;

for (int i = 0; i < args.Length - 1; i++)
{
    if (args[i] == "--ip")
        ip = args[i + 1];
    else if (args[i] == "--port" && int.TryParse(args[i + 1], out var p))
        port = p;
}

var shell = new AppShell(ip, port);
await shell.RunAsync();