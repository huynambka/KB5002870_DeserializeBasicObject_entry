using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class MiningContentNodesEnumerator : IEnumerator
{
	private int currentIndex;

	private MiningContentNodeCollectionInternal miningContentNodes;

	public MiningContentNode Current
	{
		get
		{
			try
			{
				return miningContentNodes[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => Current;

	internal MiningContentNodesEnumerator(MiningContentNodeCollectionInternal miningContentNodes)
	{
		this.miningContentNodes = miningContentNodes;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= miningContentNodes.Count)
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
