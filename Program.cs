using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Vogen;

Console.WriteLine("Hello, World!");

[ValueObject<Ratio<int>>]
public readonly partial struct ImageAspectRatio
{
    /// <inheritdoc cref="Ratio{int}.TryParse(ReadOnlySpan{char}, IFormatProvider?, out Ratio{int})"/>
    public static void Foo()
    {
        Console.WriteLine("wut");
    }
}

public readonly record struct Ratio<T>(
    T Numerator,
    T Denominator
) : ISpanParsable<Ratio<T>>
    where T : IBinaryInteger<T>
{
    public static Ratio<T> Calculate(T numerator, T denominator)
    {
        var gcd = FindGreatestCommonDivisor(numerator, denominator);
        return new(
            Numerator: numerator / gcd,
            Denominator: denominator / gcd
        );
    }

    static T FindGreatestCommonDivisor(T a, T b)
    {
        while (b != T.Zero)
            (a, b) = (b, a % b);
        return a;
    }

    public double ToDouble() => double.CreateChecked(Numerator) / double.CreateChecked(Denominator);

    public static Ratio<T> Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
    {
        throw new NotImplementedException();
    }

    public static Ratio<T> Parse(string s, IFormatProvider? provider)
    {
        throw new NotImplementedException();
    }

    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out Ratio<T> result)
    {
        throw new NotImplementedException();
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out Ratio<T> result)
    {
        throw new NotImplementedException();
    }
}
