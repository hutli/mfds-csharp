// See https://aka.ms/new-console-template for more information
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

Console.WriteLine("Hello, World!");
IPHostEntry ipHostInfo = await Dns.GetHostEntryAsync("messagefromdeepspace.pyjam.as");
IPAddress ipAddress = ipHostInfo.AddressList[0];
Console.WriteLine(ipAddress);
IPEndPoint ipEndPoint = new(ipAddress, 1420);
using TcpClient client = new();
await client.ConnectAsync(ipEndPoint);
await using NetworkStream stream = client.GetStream();

UInt32[] buffer = new UInt32[1000];

int i = 0;
while (true)
{
    byte[] b = new byte[4];
    stream.Read(b, 0, 4);
    buffer[i] = (uint)((b[0]<<24) + (b[1]<<16) + (b[2]<<8) + (b[3]));
    if(buffer[i] == 0){
        break;
    }
    i++;
}
Console.WriteLine($"amount of frequencies: {i}");
Console.WriteLine($"Message received: \"{buffer[0]}\"");