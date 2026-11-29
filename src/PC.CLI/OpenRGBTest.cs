using System.Buffers.Binary;
using System.Net.Sockets;
using System.Text;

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

            Console.WriteLine("===== Protocols HandShake ======");
            ProtocolsHandshake();

            Console.WriteLine("====== Device Detail Info ======");
            GetDeviceDetail();
        }
        catch(Exception e)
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

    private void SendPacket(int deviceId, int packetId)
    {
        byte[] Header = new byte[20];

        if (stream is null)
            throw new ArgumentNullException("Stream Is Null FIXIT");

        Encoding.ASCII.GetBytes("ORGB", Header.AsSpan(0, 4));
        BinaryPrimitives.WriteInt32LittleEndian(Header.AsSpan(4, 4), deviceId);
        BinaryPrimitives.WriteInt32LittleEndian(Header.AsSpan(8, 4), packetId);
        BinaryPrimitives.WriteInt32LittleEndian(Header.AsSpan(12, 4), 4); //Its Was Payload Size All Along
        BinaryPrimitives.WriteInt32LittleEndian(Header.AsSpan(16, 4), 4); //Payload

        stream.Write(Header, 0, Header.Length);
    }

    private void ProtocolsHandshake()
    {
        if (stream is null)
            throw new ArgumentNullException("Stream Is Null FIXIT");

        SendPacket(0, 40);

        //Turn Out Server Did Reply With 4 Byte Of Response But Also 16 Btye Header
        byte[] responseBuffer = new byte[20];
        stream.ReadExactly(responseBuffer);

        uint response = BinaryPrimitives.ReadUInt32LittleEndian(responseBuffer.AsSpan(16, 4));
        Console.WriteLine($"Protocols Version: {response}");
    }

    private void GetDeviceDetail()
    {
        if (stream is null)
            throw new ArgumentNullException("Stream Is Null FIXIT");

        SendPacket(0, 0);

        //Turn Out Server Did Reply With 4 Byte Of Response But Also 16 Btye Header
        byte[] responseBuffer = new byte[20];
        stream.ReadExactly(responseBuffer);

        uint response = BinaryPrimitives.ReadUInt32LittleEndian(responseBuffer.AsSpan(16, 4));
        Console.WriteLine($"Device Count: {response}");
    }
}