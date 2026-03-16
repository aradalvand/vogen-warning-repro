using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
using Avesta.Extensions;

namespace Avesta.Common;

/// <summary>
/// Represents a rational number — the ratio between two integers.
/// </summary>
/// <remarks>
/// Doesn't store the ratio as a decimal value by design, as not all rational numbers (i.e. ratios) are representable as finite decimal values, which means imperfect round-trip-ability.
/// </remarks>
/// <param name="Numerator">
/// The numerator component of the ratio.
/// </param>
/// <param name="Denominator">
/// The denominator component of the ratio.
/// </param>
[JsonConverter(typeof(RatioJsonConverterFactory))]
public readonly record struct Ratio<T>(
	T Numerator,
	T Denominator
) : ISpanParsable<Ratio<T>>, IFormattable
	where T : IBinaryInteger<T> // NOTE: The definition of a rational number is the ratio between two *integers*. `IBinaryInteger<T>` is the common supertype of all integer types in .NET (e.g. `int`, `long`, `short`, `byte`, etc.).
{
	/// <summary>
	/// Reduces the provided fraction to its simplest form and returns a <see cref="Ratio{T}"/> object containing the reduced numerator and denominator.
	/// </summary>
	public static Ratio<T> Calculate(T numerator, T denominator)
	{
		var gcd = Math.GreatestCommonDivisor(numerator, denominator);
		return new(
			Numerator: numerator / gcd,
			Denominator: denominator / gcd
		);
	}
	/// <summary>
	/// Converts the ratio to a double-precision floating point number.
	/// </summary>
	/// <remarks>
	/// Not all rational numbers (i.e. ratios) are representable as finite decimal values, which means loss of precision may occur when converting certain ratios to double.
	/// </remarks>
	public double ToDouble() => double.CreateChecked(Numerator) / double.CreateChecked(Denominator); // NOTE: The result of an integer division is an integer, so we need to cast at least one of the operands to double first

	public static Sequence<char> RecognizedDelimiters { get; } = [':', '/'];
	public static bool TryParse(ReadOnlySpan<char> s, [MaybeNullWhen(false)] out Ratio<T> result) =>
		TryParse(s, null, out result);
	public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out Ratio<T> result)
	{
		if (s.IsEmpty)
		{
			result = default;
			return false;
		}

		foreach (var recognizedDelimiter in RecognizedDelimiters)
		{
			var delimiterIndex = s.IndexOf(recognizedDelimiter);
			if (delimiterIndex == -1)
				continue;

			var numeratorSpan = s[..delimiterIndex];
			var denominatorSpan = s[(delimiterIndex + 1)..];

			if (!T.TryParse(numeratorSpan, provider, out var numerator))
				continue;

			if (!T.TryParse(denominatorSpan, provider, out var denominator))
				continue;

			if (denominator is 0)
				continue;

			result = new(numerator, denominator);
			return true;
		}

		result = default;
		return false;
	}
	public static Ratio<T> Parse(ReadOnlySpan<char> s, IFormatProvider? provider) =>
		TryParse(s, provider, out var result)
			? result
			: throw new FormatException($"The string '{s}' could not parsed as a ratio.");
	public static Ratio<T> Parse(ReadOnlySpan<char> s) =>
		Parse(s, null);

	public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out Ratio<T> result) =>
		TryParse(s.AsSpan(), provider, out result);
	public static Ratio<T> Parse(string s, IFormatProvider? provider) =>
		Parse(s.AsSpan(), provider);

	public override string ToString() =>
		ToString(null, null);
	public string ToString(string? format, IFormatProvider? formatProvider) =>
		$"{Numerator}:{Denominator} ({ToDouble():0.###})";
}

public sealed class RatioJsonConverterFactory : JsonConverterFactory
{
	public override bool CanConvert(Type typeToConvert) =>
		typeToConvert.Definition == typeof(Ratio<>);

	public override JsonConverter? CreateConverter(
		Type typeToConvert,
		JsonSerializerOptions options
	)
	{
		var valueType = typeToConvert.GetGenericArguments()[0];
		var converterType = typeof(RatioJsonConverter<>).MakeGenericType(valueType);
		return (JsonConverter?)Activator.CreateInstance(converterType);
	}

	private sealed class RatioJsonConverter<T> : JsonConverter<Ratio<T>>
		where T : IBinaryInteger<T>
	{
		public override Ratio<T> Read(
			ref Utf8JsonReader reader,
			Type typeToConvert,
			JsonSerializerOptions options
		) =>
			Ratio<T>.Parse(reader.GetString());

		public override void Write(
			Utf8JsonWriter writer,
			Ratio<T> value,
			JsonSerializerOptions options
		) =>
			writer.WriteStringValue($"{value.Numerator}:{value.Denominator}");
	}
}
