using PC.API.RGB;
using PC.Core.Models;
using System;
using System.Diagnostics;

namespace PC.Modules.RGB;

public class ComposeEngine
{
    private AnimationEngine animationEngine;
    private ORGBClient client;

    public ComposeEngine(AnimationEngine _engine, ORGBClient _client)
    {
        animationEngine = _engine;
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

    public async Task WaveFade(float interval, float time, int ledLen)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(interval));

        RgbColor[] leds = new RgbColor[ledLen];
        int step = 0;

        RgbColor[] colorBuffer = 
        {
            new(255,0,0),
            new(0,255,0),
            new(0,0,255),
            new(255,0,255)
        };

        var stopwatch = Stopwatch.StartNew();

        while (true)
        {
            stopwatch.Restart();
            int nextIndex = (step - 1) % colorBuffer.Length;
            RgbColor[] startLeds = animationEngine.Wave(ledLen, step, colorBuffer, Enum.AnimationDirection.left);
            RgbColor[] nextLeds = animationEngine.Wave(ledLen, nextIndex, colorBuffer, Enum.AnimationDirection.left);

            float progress = 0f;
            while(progress < 1.0f)
            {
                float elapsedTime = (float)stopwatch.Elapsed.TotalSeconds;
                progress = Math.Clamp(elapsedTime / time, 0f, 1f);

                FloatColor[] currentColor = animationEngine.Fading(ledLen, progress, startLeds, nextLeds, Core.Math.EasingType.EaseInQuart, 1f);

                for(int i = 0; i < currentColor.Length; i++)
                {
                    byte r = (byte)Math.Clamp(MathF.Round(currentColor[i].R), 0, 255);
                    byte g = (byte)Math.Clamp(MathF.Round(currentColor[i].G), 0, 255);
                    byte b = (byte)Math.Clamp(MathF.Round(currentColor[i].B), 0, 255);

                    leds[i] = new RgbColor(r, g, b);
                }

                client.DeviceHandler.UpdateLeds(0, leds);

                await timer.WaitForNextTickAsync();
            }
            step = nextIndex;
        }
    }
}