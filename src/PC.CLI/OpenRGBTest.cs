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
        Console.WriteLine("========== Testing Begin =========");
        try
        {
            Console.WriteLine("===== Testing TCP Connection =====");
            TCPConnectionTest();

            Console.WriteLine("====== Protocols HandShake =======");
            ProtocolsHandshake();

            Console.WriteLine("======= Device Detail Info =======");
            GetDeviceDetail();
        }
        catch(Exception e)
        {
            Console.WriteLine("====== Test Failed ======");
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
            //Just In Case
            stream?.Close();
            tcpClient?.Close();
        }
    }

    private void SendPacket(int deviceId, int packetId, int payload = 4)
    {
        byte[] Header = new byte[20];

        if (stream is null)
            throw new ArgumentNullException("Stream Is Null FIXIT");

        Encoding.ASCII.GetBytes("ORGB", Header.AsSpan(0, 4));
        BinaryPrimitives.WriteInt32LittleEndian(Header.AsSpan(4, 4), deviceId);
        BinaryPrimitives.WriteInt32LittleEndian(Header.AsSpan(8, 4), packetId);
        BinaryPrimitives.WriteInt32LittleEndian(Header.AsSpan(12, 4), 4); //Its Was Payload Size All Along
        BinaryPrimitives.WriteInt32LittleEndian(Header.AsSpan(16, 4), payload); //Payload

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

        byte[] responseBuffer = new byte[20];
        stream.ReadExactly(responseBuffer);

        uint deviceCount = BinaryPrimitives.ReadUInt32LittleEndian(responseBuffer.AsSpan(16, 4));
        Console.WriteLine($"Device Count: {deviceCount}");

        //See Detail Data
        for(int i=0; i < deviceCount; i++)
        {
            Console.WriteLine($"\n==================================");
            Console.WriteLine($"======= Reading Device {i} =========");
            Console.WriteLine($"==================================");
            SendPacket(i, 1, 3);
            byte[] header = new byte[16];
            stream.ReadExactly(header);

            int dataSize = BinaryPrimitives.ReadInt32LittleEndian(header.AsSpan(12, 4));
            byte[] Data = new byte[dataSize];
            stream.ReadExactly(Data);

            readDeviceData(Data);
        }
    }

    private void readDeviceData(byte[] Data)
    {
        int currentIndex;

        int deviceType = BinaryPrimitives.ReadInt32LittleEndian(Data.AsSpan(4, 4));
        Console.WriteLine($"Device Type: {deviceType}");

        short nameLen = BinaryPrimitives.ReadInt16LittleEndian(Data.AsSpan(8, 2));

        string name = Encoding.ASCII.GetString(Data.AsSpan(10, nameLen));
        Console.WriteLine($"Name : {name}");

        currentIndex = 10 + nameLen;
        short vendorLen = BinaryPrimitives.ReadInt16LittleEndian(Data.AsSpan(currentIndex, 2));

        currentIndex = currentIndex += 2;
        string vendor = Encoding.ASCII.GetString(Data.AsSpan(currentIndex, vendorLen));
        Console.WriteLine($"Vendor : {vendor}");

        currentIndex = currentIndex + vendorLen;
        short desLen = BinaryPrimitives.ReadInt16LittleEndian(Data.AsSpan(currentIndex, 2));

        currentIndex = currentIndex += 2;
        string des = Encoding.ASCII.GetString(Data.AsSpan(currentIndex, desLen));
        Console.WriteLine($"Description : {des}");

        //Mess? I Known But Work
        currentIndex = currentIndex + desLen;
        short verLen = BinaryPrimitives.ReadInt16LittleEndian(Data.AsSpan(currentIndex, 2));

        currentIndex = currentIndex + 2 + verLen;
        short serLen = BinaryPrimitives.ReadInt16LittleEndian(Data.AsSpan(currentIndex, 2));

        currentIndex = currentIndex + 2 + serLen;
        short locLen = BinaryPrimitives.ReadInt16LittleEndian(Data.AsSpan(currentIndex, 2));

        currentIndex = currentIndex + 2 + locLen;
        short modNum = BinaryPrimitives.ReadInt16LittleEndian(Data.AsSpan(currentIndex, 2));
        Console.WriteLine($"Number Of Mode: {modNum}");

        currentIndex = currentIndex += 2;
        int activeMod = BinaryPrimitives.ReadInt32LittleEndian(Data.AsSpan(currentIndex, 4));
        Console.WriteLine($"Active Mode : {activeMod}");
        currentIndex += 4;

        //Modes
        Console.WriteLine("============ Modes =============");
        for (int i = 0; i < modNum; i++)
        {
            Console.WriteLine($"==== Mode {i} ====");
            short modLen = BinaryPrimitives.ReadInt16LittleEndian(Data.AsSpan(currentIndex, 2));
            currentIndex += 2;
            string modName = Encoding.ASCII.GetString(Data.AsSpan(currentIndex, modLen));
            Console.WriteLine($"Mode Name : {modName}");

            currentIndex += modLen;
            currentIndex += 48; //Skiping Unecesary Fields

            short numColor = BinaryPrimitives.ReadInt16LittleEndian(Data.AsSpan(currentIndex, 2));
            Console.WriteLine($"NumColor:{numColor}");
            currentIndex += 2;

            if (numColor == 0)//Skiping 0 Color Number
            {
                Console.WriteLine($"Skiping 0 Color Mode Current Pointer -> {currentIndex}");
                continue;
            }

            //Idk What RGBColor[mode_colors] Means So Lets Guess
            //Is It Mean A 4 Byte Long For Each RGB Value? Like [2,2,0]?
            //Or Maybe 3 Btye Of Color Data And 1 Empty Btye
            for(int a = 0; a < numColor; a++)
            {
                byte r = Data[currentIndex];
                byte g = Data[currentIndex + 1];
                byte b = Data[currentIndex + 2];
                currentIndex += 4;
                Console.WriteLine($"Color: {r}, {g}, {b}");
            }
        }

        //Zones
        Console.WriteLine("============= Zones =============");
        short numZone = BinaryPrimitives.ReadInt16LittleEndian(Data.AsSpan(currentIndex, 2));
        Console.WriteLine($"Total Zone: {numZone}");
        currentIndex += 2;

        //If You Want TO Use This Code Make Sure To Add Loop
        //Because My Model Had Only 1 Zone I Skip The Loop
        short zoneNameLen = BinaryPrimitives.ReadInt16LittleEndian(Data.AsSpan(currentIndex, 2));
        currentIndex += 2;

        string zoneName = Encoding.ASCII.GetString(Data.AsSpan(currentIndex, zoneNameLen));
        currentIndex += zoneNameLen;
        Console.WriteLine($"Name: {zoneName}");

        int zoneTypeVal = BinaryPrimitives.ReadInt32LittleEndian(Data.AsSpan(currentIndex, 4));
        currentIndex += 4;
        Console.WriteLine($"Type : {zoneTypeVal}");

        int zoneLedMin = BinaryPrimitives.ReadInt32LittleEndian(Data.AsSpan(currentIndex, 4));
        currentIndex += 4;
        Console.WriteLine($"Led Min : {zoneLedMin}");

        int zoneLedMax = BinaryPrimitives.ReadInt32LittleEndian(Data.AsSpan(currentIndex, 4));
        currentIndex += 4;
        Console.WriteLine($"Led Max : {zoneLedMax}");

        int zoneLedCount = BinaryPrimitives.ReadInt32LittleEndian(Data.AsSpan(currentIndex, 4));
        currentIndex += 4;
        Console.WriteLine($"Led Count : {zoneLedCount}");

        short zoneMatrix = BinaryPrimitives.ReadInt16LittleEndian(Data.AsSpan(currentIndex, 2));
        currentIndex += 2;
        Console.WriteLine($"Matrix : {zoneMatrix}"); //Skiping Matrix Because There Are None

        //Leds
        Console.WriteLine("=============== Leds =============");

        short ledCount = BinaryPrimitives.ReadInt16LittleEndian(Data.AsSpan(currentIndex, 2));
        currentIndex += 2;
        Console.WriteLine($"Total Leds: {ledCount}");

        for(int i = 0; i < ledCount; i++)
        {
            short ledNameLen = BinaryPrimitives.ReadInt16LittleEndian(Data.AsSpan(currentIndex, 2));
            currentIndex += 2;

            string LedName = Encoding.ASCII.GetString(Data.AsSpan(currentIndex, ledNameLen));
            currentIndex += ledNameLen;
            Console.WriteLine($"Name: {LedName}");
            currentIndex += 4; //Skiping Led Value
        }
    }
}