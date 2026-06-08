using System;
using System.Collections;

namespace Microsoft.PerformancePoint.Scorecards;

public static class CollectionUtils
{
	public static bool DeepCopyList(IEnumerable source, IList destination)
	{
		bool result = true;
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		foreach (object item in source)
		{
			if (item is ICloneable cloneable)
			{
				destination.Add(cloneable.Clone());
				continue;
			}
			destination.Add(item);
			result = false;
		}
		return result;
	}

	public static void ShallowCopyList(IEnumerable source, IList destination)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		destination.Clear();
		foreach (object item in source)
		{
			destination.Add(item);
		}
	}
}
