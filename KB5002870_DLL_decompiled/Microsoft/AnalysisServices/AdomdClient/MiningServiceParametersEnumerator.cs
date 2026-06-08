using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class MiningServiceParametersEnumerator : IEnumerator
{
	private int currentIndex;

	private MiningServiceParameterCollectionInternal miningServiceParameters;

	public MiningServiceParameter Current
	{
		get
		{
			try
			{
				return miningServiceParameters[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => miningServiceParameters[currentIndex];

	internal MiningServiceParametersEnumerator(MiningServiceParameterCollectionInternal miningServiceParameters)
	{
		this.miningServiceParameters = miningServiceParameters;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= miningServiceParameters.Count)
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
