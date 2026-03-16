using Avesta.Common;
using Vogen;

namespace Sima.Kit.ValueObjects;

/// <summary>
/// Represents the aspect ratio of an image or video frame as a rational number (width-to-height).
/// </summary>
[ValueObject<Ratio<int>>]
public readonly partial struct ImageAspectRatio
{
	/// <summary>
	/// The width component of the aspect ratio. Represents the denominator of the rational number.
	/// Note that this doesn't necessarily represent the actual width in pixels of an image or video frame; rather, it's just the width part of the reduced width-to-height ratio.
	/// </summary>
	public int Width => Value.Numerator;

	/// <summary>
	/// The height component of the aspect ratio. Represents the denominator of the rational number.
	/// Note that this doesn't necessarily represent the actual height in pixels of an image or video frame; rather, it's just the height part of the reduced width-to-height ratio.
	/// </summary>
	public int Height => Value.Denominator;

	/// <inheritdoc cref="Avesta.Common.Ratio{int}.TryParse(ReadOnlySpan{char}, out Ratio{int})"/>
	public static void Foo()
	{

	}
}
