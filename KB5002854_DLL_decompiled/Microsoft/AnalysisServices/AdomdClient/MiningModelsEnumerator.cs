using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class MiningModelsEnumerator : IEnumerator
{
	private int currentIndex;

	private MiningModelCollectionInternal miningModels;

	public MiningModel Current
	{
		get
		{
			try
			{
				return miningModels[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => Current;

	internal MiningModelsEnumerator(MiningModelCollectionInternal miningModels)
	{
		this.miningModels = miningModels;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= miningModels.Count)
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
