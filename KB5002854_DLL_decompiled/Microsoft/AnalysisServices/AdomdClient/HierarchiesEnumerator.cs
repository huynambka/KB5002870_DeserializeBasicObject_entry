using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class HierarchiesEnumerator : IEnumerator
{
	private int currentIndex;

	private HierarchyCollectionInternal hierarchies;

	public Hierarchy Current
	{
		get
		{
			try
			{
				return hierarchies[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => Current;

	internal HierarchiesEnumerator(HierarchyCollectionInternal hierarchies)
	{
		this.hierarchies = hierarchies;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= hierarchies.Count)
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
