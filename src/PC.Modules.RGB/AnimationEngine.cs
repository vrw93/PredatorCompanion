using System;
using PC.Core.Models;
using PC.API.RGB;
using PC.Core.Math;

namespace PC.Modules.RGB;

public class AnimationEngine
{
    private ORGBClient client;

    public AnimationEngine(ORGBClient _client)
    {
        client = _client;
    }

    /// <summary>
    /// Checking If A FloatColor And RgbColor Is Close Enough With A Threshold
    /// </summary>
    /// <param name="a">Float Color</param>
    /// <param name="b">Rgb Color</param>
    /// <param name="threshold">Difference Threshold</param>
    /// <returns>Bool</returns>
    static bool IsCloseEnough(FloatColor a, RgbColor b, float threshold)
    {
        return MathF.Abs(a.R - b.R) <= threshold &&
            MathF.Abs(a.G - b.G) <= threshold &&
            MathF.Abs(a.B - b.B) <= threshold;
    }

    public async Task Fading(
        int ledLen, float speed, float d, FloatColor[] currentColor, RgbColor[] nextColor
        )
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(speed));
        using var cts = new CancellationTokenSource();

        if (currentColor.Length != ledLen || nextColor.Length != ledLen)
            throw new ArgumentOutOfRangeException("Current Color Or Next Color Length Is Not Same As LedLen");

        RgbColor[] result = new RgbColor[ledLen];

        for(int i = 0; i < (currentColor.Length - 1); i++)
        {
            
        }
    }

    // OLD EXPERIMENTAL
    public async Task Wave(int ledLen, float speed, RgbColor[] colorBuffer, int step = 0)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(speed));
        using var cts = new CancellationTokenSource();

        var leds = new RgbColor[ledLen];
        while(true)
        {
            for(int i = (ledLen - 1); i >= 0; i--)
            {
                int idx = (i - step) % colorBuffer.Length;

                leds[i] = colorBuffer[idx];
            }

            step = (step - 1) % colorBuffer.Length;
            client.DeviceHandler.UpdateLeds(0, leds);

            if (Console.KeyAvailable && Console.ReadKey(intercept: true).Key == ConsoleKey.Q)
            {
                Console.WriteLine("\n'Q' pressed. Cancelling...");
                cts.Cancel();
                break;
            }
            
            await timer.WaitForNextTickAsync(cts.Token);
        }
    }

    public async Task Breathing(int ledLen, float speed, float d)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(speed));
        using var cts = new CancellationTokenSource();

        var leds = new RgbColor[ledLen];
        RgbColor[] colorBuffer =
        {
            new(255,0,0),
            new(0,255,0),
            new(0,0,255),
            new(255,0,255),
            new(255,255,255)
        };

        int colorIndex = 0;

        while (true)
        {
            int nextIndex = (colorIndex + 1) % colorBuffer.Length;

            FloatColor start = new FloatColor(
                colorBuffer[colorIndex].R,
                colorBuffer[colorIndex].G,
                colorBuffer[colorIndex].B
            );

            RgbColor end = colorBuffer[nextIndex];
            float threshold = 1f;
            float t = EasingFunction.GetProgressValue(EasingType.EaseInOutQuint, d);
            while (!IsCloseEnough(start, end, threshold))
            {
                start.R += (end.R - start.R) * t;
                start.G += (end.G - start.G) * t;
                start.B += (end.B - start.B) * t;

                byte r = (byte)Math.Clamp(MathF.Round(start.R), 0, 255);
                byte g = (byte)Math.Clamp(MathF.Round(start.G), 0, 255);
                byte b = (byte)Math.Clamp(MathF.Round(start.B), 0, 255);

                for (int i = 0; i < ledLen; i++)
                {
                    leds[i] = new RgbColor(r, g, b);
                }

                client.DeviceHandler.UpdateLeds(0, leds);

                if (Console.KeyAvailable && Console.ReadKey(intercept: true).Key == ConsoleKey.Q)
                {
                    Console.WriteLine("\n'Q' pressed. Cancelling...");
                    cts.Cancel();
                    break;
                }

                await timer.WaitForNextTickAsync(cts.Token);
            }
            colorIndex = nextIndex;
        }
    }
}