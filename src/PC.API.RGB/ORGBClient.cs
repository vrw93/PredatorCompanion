using System;

namespace PC.API.RGB;

public class ORGBClient
{
    private readonly ORGBLightConnectionHandler _connection;//Make Sure Not Overwriten
    public ORGBDeviceHandler DeviceHandler { get; }

    /// <summary>
    /// Client Abstraction For TCP Connection To ORGBServer
    /// </summary>
    public ORGBClient()
    {
        _connection = new ORGBLightConnectionHandler();
        DeviceHandler = new ORGBDeviceHandler(_connection);
    }

    /// <summary>
    /// Start TCP Connection To ORGB Server
    /// </summary>
    public void Connect() => _connection.TCPConnectionStart();
}