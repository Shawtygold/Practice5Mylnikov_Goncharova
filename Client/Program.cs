using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Program
{
    static string serverIp;
    static int serverPort;
    static string clientName;
    static string token = "";
    static DateTime connectedAt;
    static string localAddress = "неизвестен";
    static int localPort;
    static string status = "Не подключён";

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("IP-адрес сервера: ");
        serverIp = Console.ReadLine();

        Console.Write("Порт сервера: ");
        if (!int.TryParse(Console.ReadLine(), out serverPort))
        {
            Console.WriteLine("Некорректный порт.");
            return;
        }

        Console.Write("Имя клиента: ");
        clientName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(clientName))
            clientName = Environment.MachineName;

        if (!IPAddress.TryParse(serverIp, out _))
        {
            Console.WriteLine("Некорректный IP-адрес.");
            return;
        }

        if (!RequestToken())
        {
            Console.WriteLine("Не удалось подключиться. Нажмите Enter для выхода.");
            Console.ReadLine();
            return;
        }

        Console.WriteLine("Клиент запущен. Для выхода нажмите Ctrl+C.");

        while (true)
        {
            Thread.Sleep(3000);

            string response = SendRequest(token);

            if (response == "/connect")
            {
                status = "Подключён";
            }
            else if (response == "/disconnect")
            {
                status = "Код отключён. Запрашиваю новый код...";
                ShowStatus();

                if (!RequestToken())
                    status = "Нет связи с сервером";
            }
            else
            {
                status = "Нет ответа от сервера";
            }

            ShowStatus();
        }
    }

    static bool RequestToken()
    {
        string response = SendRequest("/token " + clientName);

        if (string.IsNullOrWhiteSpace(response))
            return false;

        if (response == "/limit")
        {
            status = "На сервере закончились лицензии";
            ShowStatus();
            return false;
        }

        if (response.StartsWith("/"))
        {
            status = "Сервер вернул ошибку: " + response;
            ShowStatus();
            return false;
        }

        token = response;
        connectedAt = DateTime.Now;
        status = "Подключён";

        return true;
    }

    static string SendRequest(string message)
    {
        try
        {
            using (TcpClient client = new TcpClient())
            {
                client.Connect(serverIp, serverPort);

                IPEndPoint localEndPoint =
                    client.Client.LocalEndPoint as IPEndPoint;

                if (localEndPoint != null)
                {
                    localAddress = localEndPoint.Address.ToString();
                    localPort = localEndPoint.Port;
                }

                NetworkStream stream = client.GetStream();
                byte[] data = Encoding.UTF8.GetBytes(message);

                stream.Write(data, 0, data.Length);

                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);

                return Encoding.UTF8
                    .GetString(buffer, 0, bytesRead)
                    .Trim();
            }
        }
        catch (SocketException)
        {
            return "";
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
            return "";
        }
    }
    static void ShowStatus()
    {
        Console.Clear();

        TimeSpan duration = DateTime.Now - connectedAt;

        Console.WriteLine("=== Клиент менеджера лицензий ===");
        Console.WriteLine("Состояние: " + status);
        Console.WriteLine("Сервер: " + serverIp + ":" + serverPort);
        Console.WriteLine("Дата и время подключения: " +
                          connectedAt.ToString("dd.MM.yyyy HH:mm:ss"));
        Console.WriteLine("Продолжительность: " +
                          duration.ToString(@"hh\:mm\:ss"));
        Console.WriteLine("IP клиента: " + localAddress);
        Console.WriteLine("Порт клиента: " + localPort);
        Console.WriteLine("Уникальный код: " +
                          (string.IsNullOrEmpty(token) ? "—" : token));
        Console.WriteLine();
        Console.WriteLine("Проверка соединения выполняется каждые 3 секунды.");
        Console.WriteLine("Для остановки нажмите Ctrl+C.");
    }

}