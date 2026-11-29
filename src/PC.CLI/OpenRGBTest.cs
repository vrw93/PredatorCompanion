using System.Net.Sockets;

namespace PC.CLI;

public class OpenRGBTest
{
    private TcpClient? tcpClient;
    private NetworkStream? stream;

    public void StartTest()
    {
        Console.WriteLine("========= Testing Begin ========");
        try
        {
            Console.WriteLine("==== Testing TCP Connection ====");
            TCPConnectionTest();
        }catch(Exception e)
        {
            Console.WriteLine("===== Test Failed =====");
            Console.WriteLine(e.Message);
        }
    }

    private void TCPConnectionTest()
    {
        string host = "127.0.0.1";
        Int32 port = 6742;

        try
        {
            tcpClient = new TcpClient();

            if (!tcpClient.ConnectAsync(host, port).Wait(TimeSpan.FromSeconds(2)))
                throw new TimeoutException("Connection Time Out");

            Console.WriteLine($"Success Connecting To {host}:{port}");
            stream = tcpClient.GetStream();
        }
        catch(Exception e)
        {
            Console.WriteLine($"Failed Connecting To {host}:{port} -> {e.Message}");
        }
    }
}