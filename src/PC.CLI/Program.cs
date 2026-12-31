using PC.CLI;
using PC.API.RGB;
using PC.Modules.RGB;
using PC.Core.Models;

//var openRgb = new OpenRGBTest();
//openRgb.StartTest();

Console.WriteLine("Predator Companion V0.1.1f");
Console.WriteLine("          By VrwDev       ");
var client = new ORGBClient();
client.Connect();
Console.WriteLine("Connecting To Server...");

while (true)
{
    var rgbEngine = new AnimationEngine(client);
    var composeEngine = new ComposeEngine(rgbEngine, client);

    Console.WriteLine("RGB Engine V0.0.1f");
    Console.WriteLine("1. Wave");
    Console.WriteLine("2. Breathing");
    Console.WriteLine("3. WaveFade");
    Console.WriteLine("10. Quit");
    Console.WriteLine("Select Animation: ");
    int.TryParse(Console.ReadLine(), out int op);
    Console.WriteLine("Press 'Q' To Quit");
    if (op == 1)
    {
        try
        {
            RgbColor[] colorBuffer =
            {
                new(255,0,0),
                new(0,255,0),
                new(0,0,255)
            };
            await rgbEngine.OWave(4, 0.2f, colorBuffer);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
    else if (op == 2)
    {
        try
        {
            await rgbEngine.Breathing(4, 0.2f, 0.4f);
        }
        catch
        {

        }
    }
    else if (op == 3)
    {
        try
        {
            await composeEngine.WaveFade(0.01667f, 1f, 4);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
    else if (op == 10)
    {
        return;
    }
}

// =============================
//         Lerp Example
// =============================

//int start = 255;
//float currentVal = 0f;
//int end = 0;
//float progress = 0;
//float step = 0.05f;
//float threshold = 1f;

//while (progress <= 1.0f)
//{
//    float t = progress * progress;

//    currentVal = start + (end - start) * t;
//    int lerp = (int)MathF.Round(currentVal, MidpointRounding.AwayFromZero);
//    Console.WriteLine(lerp);

//    progress += step;
//    if (MathF.Abs(end - currentVal) < threshold)
//        break;
//    Thread.Sleep(500);
//}
//Console.WriteLine(end);