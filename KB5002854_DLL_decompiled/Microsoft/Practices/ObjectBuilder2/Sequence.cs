using System.Collections.Generic;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2;

public static class Sequence
{
	public static T[] Collect<T>(params T[] arguments)
	{
		return arguments;
	}

	public static IEnumerable<Pair<TFirstSequenceElement, TSecondSequenceElement>> Zip<TFirstSequenceElement, TSecondSequenceElement>(IEnumerable<TFirstSequenceElement> sequence1, IEnumerable<TSecondSequenceElement> sequence2)
	{
		IEnumerator<TFirstSequenceElement> enum1 = sequence1.GetEnumerator();
		IEnumerator<TSecondSequenceElement> enum2 = sequence2.GetEnumerator();
		while (enum1.MoveNext() && enum2.MoveNext())
		{
			yield return new Pair<TFirstSequenceElement, TSecondSequenceElement>(enum1.Current, enum2.Current);
		}
	}
}
