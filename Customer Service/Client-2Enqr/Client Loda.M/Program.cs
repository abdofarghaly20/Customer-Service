using System;
using System.Net.Sockets;
using System.Text;

class ClientEncryptor
{
    static void Main()
    {
        Console.Write("Enter Your Name: ");
        string clientName = Console.ReadLine();

        TcpClient client = new TcpClient("127.0.0.1", 5000);
        NetworkStream stream = client.GetStream();

        byte[] name = Encoding.UTF8.GetBytes(clientName);
        stream.Write(name, 0, name.Length);

        Console.Write("Enter target name: ");
        string target = Console.ReadLine();

        Console.Write("Enter message to encrypt and send: ");
        string message = Console.ReadLine();

        string encrypted = Convert.ToBase64String(Encoding.UTF8.GetBytes(message));

        string fullMessage = $"TO:{target}|{encrypted}";
        byte[] msgBytes = Encoding.UTF8.GetBytes(fullMessage);
        stream.Write(msgBytes, 0, msgBytes.Length);

        Console.WriteLine($"Sent encrypted message: {encrypted}");
    

    }
}
