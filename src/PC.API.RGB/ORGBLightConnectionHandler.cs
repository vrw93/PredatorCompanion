using System;
using System.Buffers.Binary;
using System.Net.Sockets;
using System.Text;

namespace PC.API.RGB;

public class ORGBLightConnectionHandler
{
    private TcpClient? tcpClient;
    private NetworkStream? stream;

    /// <summary>
    /// Still Ask? Aight. Start TCP Connection To Open RGB Server
    /// </summary>
    internal void TCPConnectionStart()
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
        catch (Exception e)
        {
            Console.WriteLine($"Failed Connecting To {host}:{port} -> {e.Message}");
            //Just In Case
            stream?.Close();
            tcpClient?.Close();
        }
    }


    /// <summary>
    /// Send Byte Packet To Open RGB Server
    /// </summary>
    /// <param name="deviceId">Id For RGB Device</param>
    /// <param name="packetId">Packet Id From Docs</param>
    /// <param name="payload">Optional Byte</param>
    internal void SendPacket(int deviceId, int packetId, ReadOnlySpan<byte> payload = default)
    {
        if (stream is null)
            throw new ArgumentNullException("Stream Is Null FIX IT");

        Span<byte> Header = stackalloc byte[16];

        Encoding.ASCII.GetBytes("ORGB", Header.Slice(0, 4));
        BinaryPrimitives.WriteInt32LittleEndian(Header.Slice(4, 4), deviceId);
        BinaryPrimitives.WriteInt32LittleEndian(Header.Slice(8, 4), packetId);
        BinaryPrimitives.WriteInt32LittleEndian(Header.Slice(12, 4), payload.Length);

        stream.Write(Header);
        //Console.WriteLine($"Send Packet Of Packet Id {packetId}");

        if (!payload.IsEmpty)
        {
            stream.Write(payload);
            //Console.WriteLine($"Send Payload Of Packet Id {packetId}");
        }
    }
}