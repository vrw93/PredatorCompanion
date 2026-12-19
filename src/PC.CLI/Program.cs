//using PC.CLI;
using PC.Modules.RGB;

//var openRgb = new OpenRGBTest();
//openRgb.StartTest();

var rgbEngine = new RgbEngine();
Console.WriteLine("RGB Engine Test");
await rgbEngine.wave(4,2);