using PC.CLI;
using PC.API.RGB;
using PC.Modules.RGB;

//var openRgb = new OpenRGBTest();
//openRgb.StartTest();

var client = new ORGBClient();
client.Connect();

var rgbEngine = new RgbEngine(client);
Console.WriteLine("RGB Engine Test");
await rgbEngine.wave(4, 0.2f);