using System;

namespace PC.Core.Math;

public static class EasingFunction
{
    /// <summary>
    /// Return A Eased Progress Value For Easing Process
    /// </summary>
    /// <param name="type">Easing Type</param>
    /// <param name="d">Progress</param>
    /// <returns>Float</returns>
    public static float GetProgressValue(EasingType type, float d)
    {
        if (!float.IsFinite(d) || d < 0 || d > 1)
            throw new ArgumentOutOfRangeException(nameof(d), d, $"d Value Is Bigger Than 1 Or Lower Than 0");

        switch (type)
        {
            case EasingType.Linear:
                return d;

            case EasingType.EaseInQuad:
                return d * d;

            case EasingType.EaseInOutQuad:
                return d < 0.5f ? 2 * d * d : 1 - MathF.Pow(-2 * d + 2, 2) / 2;

            case EasingType.EaseInCubic:
                return d * d * d;

            case EasingType.EaseInOutCubic:
                return d < 0.5f ? 4 * d * d * d : 1 - MathF.Pow(-2 * d + 2, 3) / 2;

            case EasingType.EaseInQuart:
                return d * d * d * d;

            case EasingType.EaseInOutQuart:
                return d < 0.5f ? 8 * d * d * d * d : 1 - MathF.Pow(-2 * d + 2, 4) / 2;

            case EasingType.EaseInQuint:
                return d * d * d * d * d;

            case EasingType.EaseInOutQuint:
                return d < 0.5f ? 16 * d * d * d * d * d : 1 - MathF.Pow(-2 * d + 2, 5) / 2;

            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, $"Easing Type: {type} Is Not Valid");
        }
    }
}