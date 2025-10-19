using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

class ChatServer
{
    static Dictionary<string, Socket> clients = new Dictionary<string, Socket>();
    static Socket serverSocket;

    static void Main()
    {
        serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        serverSocket.Bind(new IPEndPoint(IPAddress.Any, 5000));
        serverSocket.Listen(10);

        Console.WriteLine(" Server is running...");

        List<Socket> sockets = new List<Socket> { serverSocket };

        while (true)
        {
            List<Socket> readList = new List<Socket>(sockets);
            Socket.Select(readList, null, null, 1000);

            foreach (Socket sock in readList)
            {
                if (sock == serverSocket)
                {
                    Socket newClient = serverSocket.Accept();
                    byte[] buffer = new byte[1024];
                    int nameLen = newClient.Receive(buffer);
                    string clientName = Encoding.UTF8.GetString(buffer, 0, nameLen).Trim();

                    clients[clientName] = newClient;
                    sockets.Add(newClient);
                    Console.WriteLine($" {clientName} joined the server.");
                }
                else
                {
                    byte[] buffer = new byte[1024];
                    int received = 0;

                    try { received = sock.Receive(buffer); }
                    catch { RemoveClient(sock, sockets); continue; }

                    if (received == 0)
                    {
                        RemoveClient(sock, sockets);
                        continue;
                    }

                    string msg = Encoding.UTF8.GetString(buffer, 0, received);
                    if (msg.StartsWith("TO:"))
                    {
                        string[] parts = msg.Substring(3).Split('|');
                        if (parts.Length == 2)
                        {
                            string to = parts[0].Trim();
                            string content = parts[1].Trim();
                            string from = GetName(sock);

                            string fullMessage = $" From {from}: {content}";

                            if (clients.ContainsKey(to))
                            {
                                Socket targetSock = clients[to];
                                targetSock.Send(Encoding.UTF8.GetBytes(fullMessage));
                                Console.WriteLine($" [{from} Send TO {to}] {content}");
                            }
                            else
                            {
                                Console.WriteLine($" Client {to} not found.");
                            }
                        }
                    }
                }
            }
        }
    }

    static string GetName(Socket sock)
    {
        foreach (var pair in clients)
            if (pair.Value == sock) return pair.Key;
        return "Unknown";
    }

    static void RemoveClient(Socket sock, List<Socket> list)
    {
        string name = GetName(sock);
        if (name != "Unknown")
        {
            clients.Remove(name);
            Console.WriteLine($" {name} left.");
        }
        list.Remove(sock);
        sock.Close();
    }
}