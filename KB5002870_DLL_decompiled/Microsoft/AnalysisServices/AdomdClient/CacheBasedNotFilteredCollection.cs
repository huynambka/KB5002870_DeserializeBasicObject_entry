using System;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal abstract class CacheBasedNotFilteredCollection : CacheBasedCollection
{
	protected DataRowCollection internalCollection;

	protected DataSet nestedDataset;

	protected DateTime populatedTime;

	public override int Count
	{
		get
		{
			PopulateCollection();
			return internalCollection.Count;
		}
	}

	public override bool IsSynchronized => false;

	public override object SyncRoot
	{
		get
		{
			PopulateCollection();
			return internalCollection.SyncRoot;
		}
	}

	protected override bool isPopulated
	{
		get
		{
			if (base.isPopulated)
			{
				return internalCollection != null;
			}
			return false;
		}
	}

	internal CacheBasedNotFilteredCollection(AdomdConnection connection, InternalObjectType objectType, IMetadataCache metadataCache)
		: base(connection, objectType, metadataCache)
	{
	}

	internal CacheBasedNotFilteredCollection(AdomdConnection connection)
		: base(connection)
	{
	}

	public override void CopyTo(Array array, int index)
	{
		PopulateCollection();
		internalCollection.CopyTo(array, index);
	}

	protected override void PopulateCollection()
	{
		if (!isPopulated)
		{
			if (!base.isPopulated)
			{
				objectCache.Populate();
			}
			internalCollection = objectCache.GetNonFilteredRows();
			nestedDataset = objectCache.CacheDataSet;
			populatedTime = DateTime.Now;
		}
	}

	internal void Refresh()
	{
		objectCache.Refresh();
		PopulateCollection();
	}
}
