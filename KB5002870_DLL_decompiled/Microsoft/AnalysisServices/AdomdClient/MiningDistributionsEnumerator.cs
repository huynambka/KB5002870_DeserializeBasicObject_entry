using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class MiningDistributionsEnumerator : IEnumerator
{
	private int currentIndex;

	private MiningDistributionCollectionInternal miningDistributions;

	public MiningDistribution Current
	{
		get
		{
			try
			{
				return miningDistributions[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => Current;

	internal MiningDistributionsEnumerator(MiningDistributionCollectionInternal miningDistributions)
	{
		this.miningDistributions = miningDistributions;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= miningDistributions.Count)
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
