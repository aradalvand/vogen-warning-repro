namespace Avesta.Extensions;

public static class TypeExtensions
{
	extension(Type type)
	{
		public Type Definition => type.IsGenericType
			? type.GetGenericTypeDefinition()
			: type;
	}

	extension(IEnumerable<Type> types)
	{
		public IEnumerable<Type> Of(Type type) =>
			types.Where(type.IsAssignableFrom);
	}
}
