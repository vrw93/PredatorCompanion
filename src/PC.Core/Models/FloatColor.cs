using System;

namespace PC.Core.Models;

public struct FloatColor
{
    public float R { get; set; }
    public float G { get; set; }
    public float B { get; set; }


    /// <summary>
    /// A Float Changeable Struct Store RGB
    /// </summary>
    /// <param name="r">Red</param>
    /// <param name="g">Green</param>
    /// <param name="b">Blue</param>
    public FloatColor(byte r, byte g, byte b)
    {
        R = r;
        G = g;
        B = b;
    }

    /// <summary>
    /// Return A Combine Value Of RGB
    /// </summary>
    /// <returns>Int</returns>
    public float combineValue()
    {
        return R + G + B;
    }
}