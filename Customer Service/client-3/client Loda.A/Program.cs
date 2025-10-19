using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

class ClientTranslator
{
    static Dictionary<string, Dictionary<string, string>> translations = new Dictionary<string, Dictionary<string, string>>()
    {
        { "en", new Dictionary<string, string> { {"مرحبا", "Hello"}, {"شكرا", "Thank you"}, {"كيف الحال؟", "How are you?"} } },
        { "fr", new Dictionary<string, string> { {"مرحبا", "Bonjour"}, {"شكرا", "Merci"}, {"كيف الحال؟", "Comment ça va?"} } }
    };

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

        Console.Write("Enter message in Arabic: ");
        string message = Console.ReadLine();

        Console.Write("Enter target language (en/fr): ");
        string lang = Console.ReadLine();

        string translated = Translate(message, lang);

        string fullMessage = $"TO:{target}|{translated}";
        byte[] msgBytes = Encoding.UTF8.GetBytes(fullMessage);
        stream.Write(msgBytes, 0, msgBytes.Length);

        Console.WriteLine($"Sent translated message: {translated}");

        stream.Close();
        client.Close();
    }

    static string Translate(string text, string lang)
    {
        if (translations.ContainsKey(lang) && translations[lang].ContainsKey(text))
        {
            return translations[lang][text];
        }
        else
        {
            return text; 
        }
    }
}