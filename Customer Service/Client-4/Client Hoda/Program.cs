using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class ClientScheduler
{
    static void Main()
    {
        // تاخير زمني بعد مده زمنيه معينه
        Console.Write("Enter Your Name: ");
        string clientName = Console.ReadLine();

        TcpClient client = new TcpClient("127.0.0.1", 5000);
        NetworkStream stream = client.GetStream();

        byte[] name = Encoding.UTF8.GetBytes(clientName);
        stream.Write(name, 0, name.Length);

        Console.Write("Enter target name: ");
        string target = Console.ReadLine();

        Console.Write("Enter message: ");
        string message = Console.ReadLine();

        Console.Write("Enter delay in seconds: ");
        int delaySec = int.Parse(Console.ReadLine());

        Console.WriteLine($"Message will be sent in {delaySec} seconds...");

        Thread.Sleep(delaySec * 1000);

        string fullMessage = $"TO:{target}|{message}";
        byte[] msgBytes = Encoding.UTF8.GetBytes(fullMessage);
        stream.Write(msgBytes, 0, msgBytes.Length);

        Console.WriteLine("Message sent.");
        stream.Close();
        client.Close();
    }
}