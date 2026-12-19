using PC.Core.Models;
using System;
using System.Buffers.Binary;

namespace PC.API.RGB;

public class ORGBDeviceHandler
{
    private ORGBLightConnectionHandler connection;
    
    /// <summary>
    /// Device Abstraction For ORGB Server
    /// </summary>
    /// <param name="_connection">A Connection To ORGB Server</param>
    public ORGBDeviceHandler(ORGBLightConnectionHandler _connection)
    {
        connection = _connection;
    }

    /// <summary>
    /// Update Leds For Specific Payload And Device
    /// </summary>
    /// <param name="_deviceId">Still Ask? Its A Device Id</param>
    /// <param name="rgbColors">A Array Of RGBColor</param>
    public void UpdateLeds(int _deviceId, RgbColor[] _rgbColors)
    {
        Span<byte> rgbColor = DecodeRGBColors(_rgbColors);

        int payloadSize = 6 + (_rgbColors.Length * 4);
        Span<byte> payload = stackalloc byte[payloadSize];
        BinaryPrimitives.WriteInt32LittleEndian(payload.Slice(0, 4), payloadSize);
        BinaryPrimitives.WriteInt16LittleEndian(payload.Slice(4, 2), (short)_rgbColors.Length);

        rgbColor.CopyTo(payload.Slice(6));

        connection.SendPacket(_deviceId, 1050, payload);
        Console.WriteLine("Update Leds");
    }

    //Private AREA
    
    /// <summary>
    /// Convert RgbColor Into A Byte Array
    /// </summary>
    /// <param name="_rgbColors">RgbColors</param>
    /// <returns>Return An Array Of Byte[Size=3*rgbcolornum]</returns>
    private byte[] DecodeRGBColors(RgbColor[] _rgbColors)
    {
        Span<byte> buffer = stackalloc byte[(4 * _rgbColors.Length)];

        for(int i = 0; i < _rgbColors.Length; i++)
        {
            int offset = i * 4;
            buffer[offset] = _rgbColors[i].R;
            buffer[offset + 1] = _rgbColors[i].G;
            buffer[offset + 2] = _rgbColors[i].B;
            buffer[offset + 3] = 0;
        }

        return buffer.ToArray();
    }
}