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

            Console.WriteLine("1. Device Data Read");
            Console.WriteLine("2. Test Device");
            Console.WriteLine("Select Operation: ");
            int op = int.Parse(Console.ReadLine()!);

            if (op == 1)
            {
                Console.WriteLine("======= Device Detail Info =======");
                GetDeviceDetail();
            }
            else if(op == 2)
            {
                Console.WriteLine("0. Keyboard");
                Console.WriteLine("1. Mode Key");
                Console.WriteLine("2. Cover Logo");
                Console.WriteLine("Select Operation: ");
                int selectedDeviceId = int.Parse(Console.ReadLine()!);

                if (selectedDeviceId < 0 || selectedDeviceId > 2)
                    return;

                TestDevice(selectedDeviceId);
            }
            else
            {
                Console.WriteLine("Op Not Found");
            }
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

    private void SendPacket(int deviceId, int packetId, byte[] payload = default)
    {
        byte[] Header = new byte[16];

        if (stream is null)
            throw new ArgumentNullException("Stream Is Null FIXIT");

        Encoding.ASCII.GetBytes("ORGB", Header.AsSpan(0, 4));
        BinaryPrimitives.WriteInt32LittleEndian(Header.AsSpan(4, 4), deviceId);
        BinaryPrimitives.WriteInt32LittleEndian(Header.AsSpan(8, 4), packetId);
        BinaryPrimitives.WriteInt32LittleEndian(Header.AsSpan(12, 4), payload?.Length ?? 0); //Its Was Payload Size All Along

        stream.Write(Header, 0, Header.Length);

        if(payload?.Length > 0)
        {
            stream.Write(payload);
        }
    }

    private void TestDevice(int _deviceId)
    {
        //Change Mode To Direct/Custom
        SendPacket(
            _deviceId,
            1100
        );
        Console.WriteLine("==== Testing Single Led Update ====");

        byte[] payload = new byte[8];
        BinaryPrimitives.WriteInt32LittleEndian(payload.AsSpan(0, 4), 0);

        payload[4] = 255; //red
        payload[5] = 0; //green
        payload[6] = 0; //blue
        payload[7] = 0; //?

        SendPacket(_deviceId, 1052, payload);

        Thread.Sleep(2000);

        Console.WriteLine("==== Testing Multi Led Update ====");

        byte[] payload2 = new byte[22];
        BinaryPrimitives.WriteInt32LittleEndian(payload2.AsSpan(0, 4), payload2.Length);
        BinaryPrimitives.WriteInt16LittleEndian(payload2.AsSpan(4, 2), 4);

        //led 1
        payload2[6] = 0; //red
        payload2[7] = 255; //green
        payload2[8] = 0; //blue

        //led 2
        payload2[10] = 0; //red
        payload2[11] = 0; //green
        payload2[12] = 255; //blue

        //led 3
        payload2[14] = 255; //red
        payload2[15] = 0; //green
        payload2[16] = 0; //blue

        //led 3
        payload2[18] = 255; //red
        payload2[19] = 0; //green
        payload2[20] = 255; //blue

        SendPacket(_deviceId, 1050, payload2);

        Thread.Sleep(2000);

        Console.WriteLine("==== Testing Multi(1) Led Update ====");

        byte[] payload9 = new byte[9];
        BinaryPrimitives.WriteInt32LittleEndian(payload9.AsSpan(0, 4), payload9.Length);
        BinaryPrimitives.WriteInt16LittleEndian(payload9.AsSpan(4, 2), 1);

        //led 1
        payload9[6] = 255; //red
        payload9[7] = 0; //green
        payload9[8] = 255; //blue

        SendPacket(_deviceId, 1050, payload9);

        Thread.Sleep(2000);

        //Animation
        Console.WriteLine("==== Testing Simple Led Animation ====");

        for (int i = 0; i < 5; i++)
        {
            byte[] payload5 = new byte[8];
            BinaryPrimitives.WriteInt32LittleEndian(payload5.AsSpan(0, 4), 0);

            payload5[4] = 255;
            payload5[5] = 0;
            payload5[6] = 0;

            SendPacket(_deviceId, 1052, payload5);

            Thread.Sleep(1000);

            byte[] payload6 = new byte[8];
            BinaryPrimitives.WriteInt32LittleEndian(payload6.AsSpan(0, 4), 0);

            payload6[4] = 0;
            payload6[5] = 255;
            payload6[6] = 0;

            SendPacket(_deviceId, 1052, payload6);

            Thread.Sleep(1000);

            byte[] payload7 = new byte[8];
            BinaryPrimitives.WriteInt32LittleEndian(payload7.AsSpan(0, 4), 0);

            payload7[4] = 0;
            payload7[5] = 0;
            payload7[6] = 255;

            SendPacket(_deviceId, 1052, payload7);

            Thread.Sleep(1000);
        }

        int multipler = 0;
        for(int i = 0; i < 50; i++)
        {
            byte[] payload3 = new byte[22];
            BinaryPrimitives.WriteInt32LittleEndian(payload3.AsSpan(0, 4), payload3.Length);
            BinaryPrimitives.WriteInt16LittleEndian(payload3.AsSpan(4, 2), 4);

            int _offset = 6;
            for(int a = 0; a < 4; a++)
            {
                payload3[_offset] = 0;
                payload3[_offset + 1] = 0;
                payload3[_offset + 2] = 0;
                _offset += 4;
            }

            if (multipler > 3)
                multipler = 0;

            int colorOffset = 6 + (4 * multipler);

            if (colorOffset > 18)
                colorOffset = 6;

            payload3[colorOffset] = 255;
            payload3[colorOffset + 2] = 255;

            SendPacket(_deviceId, 1050, payload3);
            Console.WriteLine($"Color Offset: {colorOffset}");
            Console.WriteLine($"Multipler: {multipler}");
            multipler++;

            Thread.Sleep(200);
        }

        byte[] payload4 = new byte[22];
        BinaryPrimitives.WriteInt32LittleEndian(payload4.AsSpan(0, 4), payload4.Length);
        BinaryPrimitives.WriteInt16LittleEndian(payload4.AsSpan(4, 2), 4);

        int offset = 6;

        for(int i = 0; i < 4; i++)
        {
            payload4[offset] = 255;
            payload4[offset + 2] = 255;
            offset += 4;
        }

        SendPacket(_deviceId, 1050, payload4);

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

            byte[] payload = new byte[4];
            BinaryPrimitives.WriteInt32LittleEndian(payload.AsSpan(0, 4), 3);

            SendPacket(i, 1, payload);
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