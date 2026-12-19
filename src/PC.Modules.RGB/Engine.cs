using System;
using PC.Core.Models;

namespace PC.Modules.RGB;

public class RgbEngine
{
    public async Task wave(int ledLen, float speed)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(speed));

        RgbColor[] colorBuffer =
        {
            new(255,0,0),
            new(0,255,0),
            new(0,0,255)
        };

        var leds = new RgbColor[ledLen];
        int step = 0;
        while(true)
        {
            for(int i = 0; i < ledLen; i++)
            {
                int idx = (i + step) % colorBuffer.Length;

                leds[i] = colorBuffer[idx];
                Console.WriteLine($"[{i}] ({leds[i].R},{leds[i].G},{leds[i].B})");
            }

            Console.WriteLine($"Step = {step}");
            step = (step + 1) % colorBuffer.Length;
            await timer.WaitForNextTickAsync();
        }
    }
}