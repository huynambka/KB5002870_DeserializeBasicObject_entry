using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class MiningServicesEnumerator : IEnumerator
{
	private int currentIndex;

	private MiningServiceCollectionInternal miningServices;

	public MiningService Current
	{
		get
		{
			try
			{
				return miningServices[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => Current;

	internal MiningServicesEnumerator(MiningServiceCollectionInternal miningServices)
	{
		this.miningServices = miningServices;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= miningServices.Count)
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
