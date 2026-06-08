using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class MiningModelColumnsEnumerator : IEnumerator
{
	private int currentIndex;

	private MiningModelColumnCollectionInternal miningModelColumns;

	public MiningModelColumn Current
	{
		get
		{
			try
			{
				return miningModelColumns[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => miningModelColumns[currentIndex];

	internal MiningModelColumnsEnumerator(MiningModelColumnCollectionInternal miningModelColumns)
	{
		this.miningModelColumns = miningModelColumns;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= miningModelColumns.Count)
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
