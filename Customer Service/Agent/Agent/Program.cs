using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Agent
{
    static void Main()
    {
        TcpClient client = new TcpClient("127.0.0.1", 5000);
        NetworkStream stream = client.GetStream();

        byte[] nameBytes = Encoding.UTF8.GetBytes("Agent");
        stream.Write(nameBytes, 0, nameBytes.Length);


        new Thread(() =>
        {
            while (true)
            {
                byte[] buffer = new byte[1024];
                int len = stream.Read(buffer, 0, buffer.Length);
                if (len > 0)
                {
                    string msg = Encoding.UTF8.GetString(buffer, 0, len);
                    Console.WriteLine(msg);
                }
            }
        }).Start();

        while (true)
        {
            Console.Write(" Reply in format TO:<Client Name>|<Reply>: ");
            string reply = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(reply))
            {
                byte[] msg = Encoding.UTF8.GetBytes(reply);
                stream.Write(msg, 0, msg.Length);
            }
        }
    }
}