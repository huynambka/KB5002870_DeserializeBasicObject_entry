using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class NamedSetsEnumerator : IEnumerator
{
	private int currentIndex;

	private NamedSetCollectionInternal namedSets;

	public NamedSet Current
	{
		get
		{
			try
			{
				return namedSets[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => Current;

	internal NamedSetsEnumerator(NamedSetCollectionInternal namedSets)
	{
		this.namedSets = namedSets;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= namedSets.Count)
		{
			return false;
		}
		return true;
	}

	public void Reset()
	{
		currentIndex = -1;
	}
}
