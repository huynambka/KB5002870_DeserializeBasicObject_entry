using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class MiningStructuresEnumerator : IEnumerator
{
	private int currentIndex;

	private MiningStructureCollectionInternal miningStructures;

	public MiningStructure Current
	{
		get
		{
			try
			{
				return miningStructures[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => Current;

	internal MiningStructuresEnumerator(MiningStructureCollectionInternal miningStructures)
	{
		this.miningStructures = miningStructures;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= miningStructures.Count)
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
