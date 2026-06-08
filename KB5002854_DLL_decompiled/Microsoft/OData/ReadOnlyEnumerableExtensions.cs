using System.Collections.Generic;

namespace Microsoft.OData;

internal static class ReadOnlyEnumerableExtensions
{
	internal static bool IsEmptyReadOnlyEnumerable<T>(this IEnumerable<T> source)
	{
		return object.ReferenceEquals(source, ReadOnlyEnumerable<T>.Empty());
	}

	internal static ReadOnlyEnumerable<T> ToReadOnlyEnumerable<T>(this IEnumerable<T> source, string collectionName)
	{
		if (!(source is ReadOnlyEnumerable<T> result))
		{
			throw new ODataException(Strings.ReaderUtils_EnumerableModified(collectionName));
		}
		return result;
	}

	internal static ReadOnlyEnumerable<T> GetOrCreateReadOnlyEnumerable<T>(this IEnumerable<T> source, string collectionName)
	{
		if (source.IsEmptyReadOnlyEnumerable())
		{
			return new ReadOnlyEnumerable<T>();
		}
		return source.ToReadOnlyEnumerable(collectionName);
	}

	internal static ReadOnlyEnumerable<T> ConcatToReadOnlyEnumerable<T>(this IEnumerable<T> source, string collectionName, T item)
	{
		ReadOnlyEnumerable<T> orCreateReadOnlyEnumerable = source.GetOrCreateReadOnlyEnumerable(collectionName);
		orCreateReadOnlyEnumerable.AddToSourceList(item);
		return orCreateReadOnlyEnumerable;
	}
}
