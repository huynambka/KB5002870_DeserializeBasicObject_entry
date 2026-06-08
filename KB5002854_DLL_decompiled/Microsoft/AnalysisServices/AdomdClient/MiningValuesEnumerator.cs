using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class MiningValuesEnumerator : IEnumerator
{
	private int currentIndex;

	private MiningValueCollectionInternal miningValues;

	public MiningValue Current
	{
		get
		{
			try
			{
				return miningValues[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => Current;

	internal MiningValuesEnumerator(MiningValueCollectionInternal miningValues)
	{
		this.miningValues = miningValues;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= miningValues.Count)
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
