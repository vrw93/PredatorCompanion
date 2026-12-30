using System;

namespace PC.Core.Models;

public readonly struct RgbColor
{
    public byte R { get; }
    public byte G { get; }
    public byte B { get; }


    /// <summary>
    /// A Readonly Struct Store RGB Value
    /// </summary>
    /// <param name="r">Red</param>
    /// <param name="g">Green</param>
    /// <param name="b">Blue</param>
    public RgbColor(byte r, byte g, byte b)
    {
        R = r;
        G = g;
        B = b;
    }
    
    /// <summary>
    /// Return A Combine Value Of RGB
    /// </summary>
    /// <returns>Int</returns>
    public int combineValue()
    {
        return R + G + B;
    }
}