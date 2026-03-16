using System.Numerics;

namespace Avesta.Extensions;

public static class MathExtensions
{
	extension(Math)
	{
		/// <summary>
		/// Calculates the greatest common divisor (GCD) of two integers using the Euclidean algorithm.
		/// </summary>
		public static T GreatestCommonDivisor<T>(T a, T b)
			where T : IBinaryInteger<T>
		{
			while (b != T.Zero)
				(a, b) = (b, a % b); // NOTE: Eliminates the need for a temporary variable — this is a regular tuple deconstruction + construction syntax in C#, interestingly.
			return a;
		}
	}
}
