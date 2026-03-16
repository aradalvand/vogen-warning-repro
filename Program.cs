using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Vogen;

Console.WriteLine("Hello, World!");

/// <summary></summary>
[ValueObject<Ratio<int>>]
public readonly partial struct ImageAspectRatio;

/// <summary></summary>
public readonly record struct Ratio<T>(
	T Numerator,
	T Denominator
) : ISpanParsable<Ratio<T>>
	where T : IBinaryInteger<T>
{
	/// <summary></summary>
	public static Ratio<T> Parse(ReadOnlySpan<char> s, IFormatProvider? provider) =>
		throw new NotImplementedException();

	/// <summary></summary>
	public static Ratio<T> Parse(string s, IFormatProvider? provider) =>
		throw new NotImplementedException();

	/// <summary></summary>
	public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out Ratio<T> result) =>
		throw new NotImplementedException();

	/// <summary></summary>
	public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out Ratio<T> result) =>
		throw new NotImplementedException();
}
