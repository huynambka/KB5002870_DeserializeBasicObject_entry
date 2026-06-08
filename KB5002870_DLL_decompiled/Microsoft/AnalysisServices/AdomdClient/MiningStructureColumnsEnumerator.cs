using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class MiningStructureColumnsEnumerator : IEnumerator
{
	private int currentIndex;

	private MiningStructureColumnCollectionInternal miningStructureColumns;

	public MiningStructureColumn Current
	{
		get
		{
			try
			{
				return miningStructureColumns[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => miningStructureColumns[currentIndex];

	internal MiningStructureColumnsEnumerator(MiningStructureColumnCollectionInternal miningStructureColumns)
	{
		this.miningStructureColumns = miningStructureColumns;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= miningStructureColumns.Count)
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
