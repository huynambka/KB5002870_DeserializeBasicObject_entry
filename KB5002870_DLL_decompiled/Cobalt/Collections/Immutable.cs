using System.Collections.Generic;
using System.Collections.Immutable;

namespace Cobalt.Collections;

public class Immutable
{
	public static IImmutableList<T> From<T>(IEnumerable<T> enumeration)
	{
		if (enumeration is IImmutableList<T> result)
		{
			return result;
		}
		return (IImmutableList<T>)(object)ImmutableList.CreateRange<T>(enumeration);
	}

	public static IImmutableSet<T> SetFrom<T>(IEnumerable<T> enumeration)
	{
		if (enumeration is IImmutableSet<T> result)
		{
			return result;
		}
		return (IImmutableSet<T>)(object)ImmutableHashSet.CreateRange<T>(enumeration);
	}
}
