using System;
using System.Collections;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class MiningDistributionCollectionInternal : ICollection, IEnumerable
{
	private object[] internalObjectCollection;

	private DataRow[] internalCollection;

	private MiningContentNode parentNode;

	private AdomdConnection connection;

	public MiningDistribution this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataRow row = internalCollection[index];
			MiningDistribution miningDistribution = null;
			if (internalObjectCollection[index] == null)
			{
				miningDistribution = GetMiningDistributionByRow(connection, row, parentNode);
				internalObjectCollection[index] = miningDistribution;
				miningDistribution.ordinal = index;
			}
			else
			{
				miningDistribution = (MiningDistribution)internalObjectCollection[index];
			}
			return miningDistribution;
		}
	}

	public int Count => internalCollection.Length;

	public bool IsSynchronized => false;

	public object SyncRoot => internalCollection.SyncRoot;

	internal MiningDistributionCollectionInternal(AdomdConnection connection, MiningContentNode parentNode, DataRow[] rows)
	{
		this.parentNode = parentNode;
		internalCollection = rows;
		internalObjectCollection = new object[rows.Length];
	}

	public IEnumerator GetEnumerator()
	{
		return new MiningDistributionsEnumerator(this);
	}

	internal static MiningDistribution GetMiningDistributionByRow(AdomdConnection connection, DataRow row, MiningContentNode parentNode)
	{
		return new MiningDistribution(connection, row, parentNode);
	}

	public void CopyTo(Array array, int index)
	{
		internalCollection.CopyTo(array, index);
	}
}
