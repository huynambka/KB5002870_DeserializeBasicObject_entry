using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class MiningParametersEnumerator : IEnumerator
{
	private int currentIndex;

	private MiningParameterCollectionInternal miningParameters;

	public MiningParameter Current
	{
		get
		{
			try
			{
				return miningParameters[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => Current;

	internal MiningParametersEnumerator(MiningParameterCollectionInternal miningParameters)
	{
		this.miningParameters = miningParameters;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= miningParameters.Count)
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
