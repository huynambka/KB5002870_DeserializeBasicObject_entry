using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Common;

public static class CollectionConverter
{
	public static IEnumerable<V> Convert<U, V>(IEnumerable<U> input)
	{
		if (input == null)
		{
			return null;
		}
		return ConvertInternal<U, V>(input);
	}

	private static IEnumerable<V> ConvertInternal<U, V>(IEnumerable<U> input)
	{
		foreach (U collectionItem in input)
		{
			yield return (V)(object)collectionItem;
		}
	}
}
