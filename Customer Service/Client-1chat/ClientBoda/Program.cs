using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Client
{
    static void Main()
    {
        Console.Write("Enter Your Name: ");
        string clientName = Console.ReadLine();

        TcpClient client = new TcpClient("127.0.0.1", 5000);
        NetworkStream stream = client.GetStream();

        byte[] name = Encoding.UTF8.GetBytes(clientName);
        stream.Write(name, 0, name.Length);

        bool running = true;

        Thread receiveThread = new Thread(() =>
        {
            try
            {
                while (running)
                {
                    byte[] buffer = new byte[1024];
                    int len = stream.Read(buffer, 0, buffer.Length);
                    if (len > 0)
                    {
                        string msg = Encoding.UTF8.GetString(buffer, 0, len);
                        Console.WriteLine(msg);
                    }
                }
            }
            catch
            {
                Console.WriteLine("Connection closed.");
            }
        });

        receiveThread.Start();

        while (running)
        {
            Console.Write("Enter your inquiry (Type 'Exit' To Quit): ");
            string input = Console.ReadLine();

            if (input.Trim().ToLower() == "Exit")
            {
                running = false;
                stream.Close();
                client.Close();
                Console.WriteLine("Disconnected from server.");
                break;
            }

            string message = $"TO:Agent|{input}";
            byte[] msg = Encoding.UTF8.GetBytes(message);
            stream.Write(msg, 0, msg.Length);
        }
    }
}
