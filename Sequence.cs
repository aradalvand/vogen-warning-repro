using System.Collections;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.ComTypes;
#if NET10_0_OR_GREATER
using System.Text.Json;
using System.Text.Json.Serialization;
#endif

namespace Avesta.Common;

/// <summary>
/// An immutable list of values with structural value semantics, and a sane `.ToString()` implementation.
/// </summary>
/// <remarks>
/// .NET has no built-in collection type with value semantics (i.e. item-wise equality). So we have to use a custom type. See https://stackoverflow.com/q/63813872/7734384 and https://github.com/dotnet/runtime/issues/77183
/// In case .NET does add such a standard collection type in the future, that should presumably be a drop-in replacement for our custom one here, since it implements standard interface like `IImmutableList`.
/// </remarks>
/// <typeparam name="T">The type of the array elements.</typeparam>
// NOTE: Adapted from https://github.com/eiriktsarpalis/PolyType/blob/e7d800ed5db426f715a3a967f5cc2e6160fd7173/src/PolyType.Roslyn/IncrementalTypes/ImmutableEquatableArray.cs
[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(Sequence<>.DebugView))]
[CollectionBuilder(typeof(Sequence), nameof(Sequence.Create))] // NOTE: Enables collection expressions — see https://andrewlock.net/behind-the-scenes-of-collection-expressions-part-5-adding-support-for-collection-expressions-to-your-own-types/#handling-generic-collections-with-collectionbuilder-
#if NET10_0_OR_GREATER
[JsonConverter(typeof(SequenceJsonConverterFactory))]
#endif
public sealed class Sequence<T>(ImmutableArray<T> values) :
	IImmutableList<T>,
	IStructuralEquatable,
	IEquatable<Sequence<T>>,
#if NET10_0_OR_GREATER
	IEqualityOperators<Sequence<T>, Sequence<T>, bool>,
#endif
	IReadOnlyList<T>,
	IList<T> // NOTE: Unfortunately, `IReadOnlyList` (and its ancestors) and `IList` (and its ancestors) are totally separate hierarchies.
{
	/// <summary>
	/// An empty <see cref="Sequence{T}"/> instance.
	/// </summary>
	public static readonly Sequence<T> Empty = new([]);

	public ImmutableArray<T> ToImmutableArray() => values;

	/// <summary>
	/// Gets the element at the specified index.
	/// </summary>
	public T this[int index] => values[index];

#if NET10_0_OR_GREATER
	/// <summary>
	/// Gets the element at the specified index.
	/// </summary>
	public Sequence<T> this[Range range] => [.. values[range]];
#endif

	/// <summary>
	/// Gets the number of elements in the array.
	/// </summary>
	public int Count => values.Length;

	bool ICollection<T>.IsReadOnly => true;

	T IList<T>.this[int index] { get => this[index]; set => throw new NotSupportedException(); }

	/// <inheritdoc/>
	public bool Equals(Sequence<T>? other)
	{
		if (ReferenceEquals(this, other))
			return true;
		if (other is null)
			return false;
		if (Count != other.Count)
			return false;
		for (int i = 0; i < Count; i++)
		{
			if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
				return false;
		}
		return true;
	}

	/// <inheritdoc/>
	public override bool Equals(object? obj)
		=> obj is Sequence<T> other && Equals(other);

	public static bool operator ==(Sequence<T>? left, Sequence<T>? right) =>
		left is not null
			? left.Equals(right)
			: ReferenceEquals(left, right);

	public static bool operator !=(Sequence<T>? left, Sequence<T>? right) =>
		!(left == right);

	/// <inheritdoc/>
	public override int GetHashCode()
	{
		int hash = 0;
		foreach (T value in values)
			hash = CombineHashCodes(hash, value is null ? 0 : value.GetHashCode());
		return hash;
	}

	static int CombineHashCodes(int h1, int h2)
	{
		// NOTE: Copied from https://github.com/eiriktsarpalis/PolyType/blob/e7d800ed5db426f715a3a967f5cc2e6160fd7173/src/PolyType.Roslyn/IncrementalTypes/ImmutableEquatableArray.cs#L54-L63
		uint rol5 = ((uint)h1 << 5) | ((uint)h1 >> 27);
		return ((int)rol5 + h1) ^ h2;
	}

	public Sequence<T> Add(T item) => new(values.Add(item));
	public Sequence<T> AddIfMissing(T item)
	{
		if (values.Contains(item))
			return this;

		return Add(item);
	}
	public Sequence<T> EnsureAdded(T item)
	{
		if (values.Contains(item))
			return this;

		return Add(item);
	}
	public Sequence<T> AddRange(IEnumerable<T> items) => new(values.AddRange(items));
	public Sequence<T> AddRange(params T[] items) => new(values.AddRange(items));
	public Sequence<T> Insert(int index, T item) => new(values.Insert(index, item));
	public Sequence<T> InsertRange(int index, params T[] items) => new(values.InsertRange(index, items));
	public Sequence<T> RemoveAt(int index) => new(values.RemoveAt(index));
	public Sequence<T> Remove(T itemToRemove) => new(values.Remove(itemToRemove));
	public Sequence<T> RemoveAll(Predicate<T> match) => new(values.RemoveAll(match));
	public Sequence<T> SetItem(int index, T value) =>
		new(values.SetItem(index, value));
	public Sequence<T> Clear() => [];

	public Sequence<T> Dequeue() => values is [] ? [] : RemoveAt(0);
	public Sequence<T> Pop() => RemoveAt(Count - 1);

	/// <inheritdoc/>
	public Enumerator GetEnumerator() => new(values);

	/// <summary>
	/// Defines an enumerator for the <see cref="Sequence{T}"/> type.
	/// </summary>
	public struct Enumerator(ImmutableArray<T> values) : IEnumerator<T>
	{
		private int _index = -1;

		/// <summary>
		/// Advances the enumerator to the next element of the array.
		/// </summary>
		public bool MoveNext() => ++_index < values.Length;

		/// <summary>
		/// Gets the element at the current position of the enumerator.
		/// </summary>
		public readonly T Current => values[_index];

		readonly T IEnumerator<T>.Current => values[_index];
		readonly object? IEnumerator.Current => values[_index];
		void IEnumerator.Reset() => throw new NotImplementedException();
		readonly void IDisposable.Dispose() { }
	}

	public override string ToString() =>
		$"({values.Length}) [{string.Join(", ", values)}]";

	private sealed class DebugView(Sequence<T> array)
	{
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items => array.ToArray();
	}

	#region Explicit Interface Impls
	IEnumerator<T> IEnumerable<T>.GetEnumerator() =>
		GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator() =>
		GetEnumerator();

	IImmutableList<T> IImmutableList<T>.Add(T value) =>
		Add(value);

	IImmutableList<T> IImmutableList<T>.AddRange(IEnumerable<T> items) =>
		AddRange([.. items]);

	IImmutableList<T> IImmutableList<T>.Clear() =>
		Clear();

	IImmutableList<T> IImmutableList<T>.Insert(int index, T element) =>
		Insert(index, element);

	IImmutableList<T> IImmutableList<T>.InsertRange(int index, IEnumerable<T> items) =>
		InsertRange(index, [.. items]);

	IImmutableList<T> IImmutableList<T>.RemoveAll(Predicate<T> match) =>
		RemoveAll(match);

	public int IndexOf(T item) =>
		values.IndexOf(item);
	public int IndexOf(T item, int index, int count, IEqualityComparer<T>? equalityComparer = null) =>
		values.IndexOf(item, index, count, equalityComparer);
	public int LastIndexOf(T item) =>
		values.LastIndexOf(item);
	public int LastIndexOf(T item, int index, int count, IEqualityComparer<T>? equalityComparer = null) =>
		values.LastIndexOf(item, index, count, equalityComparer);

	IImmutableList<T> IImmutableList<T>.Remove(T value, IEqualityComparer<T>? equalityComparer) =>
		Remove(value);

	IImmutableList<T> IImmutableList<T>.RemoveAt(int index) =>
		RemoveAt(index);

	public Sequence<T> RemoveRange(IEnumerable<T> items, IEqualityComparer<T>? equalityComparer = null) =>
		new(values.RemoveRange(items, equalityComparer));
	IImmutableList<T> IImmutableList<T>.RemoveRange(IEnumerable<T> items, IEqualityComparer<T>? equalityComparer) =>
		RemoveRange(items, equalityComparer);

	public Sequence<T> RemoveRange(int index, int count) =>
		new(values.RemoveRange(index, count));
	IImmutableList<T> IImmutableList<T>.RemoveRange(int index, int count) =>
		RemoveRange(index, count);

	public Sequence<T> Replace(T oldValue, T newValue, IEqualityComparer<T>? equalityComparer = null) =>
		new(values.Replace(oldValue, newValue, equalityComparer));

	IImmutableList<T> IImmutableList<T>.Replace(T oldValue, T newValue, IEqualityComparer<T>? equalityComparer) =>
		Replace(oldValue, newValue, equalityComparer);

	IImmutableList<T> IImmutableList<T>.SetItem(int index, T value) =>
		SetItem(index, value);

	bool ICollection<T>.Contains(T item) =>
		values.Contains(item);

	void ICollection<T>.CopyTo(T[] array, int arrayIndex) =>
		values.CopyTo(array, arrayIndex);

	void ICollection<T>.Clear() =>
		throw new NotSupportedException();
	bool ICollection<T>.Remove(T item) =>
		throw new NotSupportedException();
	void IList<T>.Insert(int index, T item) =>
		throw new NotSupportedException();
	void IList<T>.RemoveAt(int index) =>
		throw new NotSupportedException();
	void ICollection<T>.Add(T item) =>
		throw new NotSupportedException();

	public bool Equals(object? other, IEqualityComparer comparer) =>
		((IStructuralEquatable)values).Equals(other, comparer);
	public int GetHashCode(IEqualityComparer comparer) =>
		((IStructuralEquatable)values).GetHashCode(comparer);
	#endregion

	public ReadOnlySpan<T> AsSpan() => values.AsSpan();
}
/// <summary>
/// Provides extension methods for the <see cref="Sequence{T}"/> type.
/// </summary>
public static class Sequence
{
	extension<T>(IEnumerable<T> values)
	{
		/// <summary>
		/// Creates an <see cref="Sequence{T}"/> instance from the specified values.
		/// </summary>
		/// <returns>A new <see cref="Sequence{T}"/> instance.</returns>
		public Sequence<T> ToSequence()
			=> values is ICollection<T> { Count: 0 }
				? Sequence<T>.Empty
				: values is ImmutableArray<T> immutableArray
				? new(immutableArray)
				: new([.. values]);
	}

	/// <summary>
	/// Creates an <see cref="Sequence{T}"/> instance from the specified values.
	/// </summary>
	/// <typeparam name="T">The element type for the array.</typeparam>
	/// <param name="values">The source span from which to populate the array.</param>
	/// <returns>A new <see cref="Sequence{T}"/> instance.</returns>
	public static Sequence<T> Create<T>(ReadOnlySpan<T> values)
		=> values.IsEmpty
			? Sequence<T>.Empty
			: new Sequence<T>([.. values]);

#if NET8_0_OR_GREATER
	/// <summary>
	/// Creates a <see cref="Sequence{T}"/> instance with an uninitialized underlying array of the specified length, and outputs a <see cref="Span{T}"/> that allows the caller to subsequently populate that array.
	/// </summary>
	/// <remarks>
	/// Care should be taken to ensure that the returned <see cref="Span{T}"/> isn't mutated after the <see cref="Sequence{T}"/> instance starts being used. Otherwise the immutability semantics of <see cref="Sequence{T}"/> would be violated.
	/// </remarks>
	public static Sequence<T> CreateUninitialized<T>(int length, out Span<T> span)
	{
		var array = new T[length];
		var immutableArray = System.Runtime.InteropServices.ImmutableCollectionsMarshal.AsImmutableArray(array);
		span = array.AsSpan();
		return new(immutableArray);
	}
#endif
}

#if NET10_0_OR_GREATER
internal sealed class SequenceJsonConverterFactory : JsonConverterFactory
{
	public override bool CanConvert(Type typeToConvert) =>
		typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(Sequence<>);

	public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
	{
		var genericType = typeToConvert.GetGenericArguments().Single();

		var converter = (JsonConverter)Activator.CreateInstance(
			typeof(SequenceJsonConverter<>).MakeGenericType(genericType))!;

		return converter;
	}
}
internal sealed class SequenceJsonConverter<TUnderlyingType> : JsonConverter<Sequence<TUnderlyingType>>
{
	public override Sequence<TUnderlyingType> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
		JsonSerializer.Deserialize<ImmutableArray<TUnderlyingType>>(ref reader, options).ToSequence();

	public override void Write(Utf8JsonWriter writer, Sequence<TUnderlyingType> value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToImmutableArray(), options);
	}
}
#endif

public static class StringExtensions
{
	extension(ReadOnlySpan<char> input)
	{
		public ReadOnlySpan<char> TrimStartOf(ReadOnlySpan<char> stringToTrim) =>
			input.StartsWith(stringToTrim)
				? input[stringToTrim.Length..]
				: input;

		public ReadOnlySpan<char> TrimEndOf(ReadOnlySpan<char> stringToTrim) =>
			input.EndsWith(stringToTrim)
				? input[..input.LastIndexOf(stringToTrim)]
				: input;
	}
}
