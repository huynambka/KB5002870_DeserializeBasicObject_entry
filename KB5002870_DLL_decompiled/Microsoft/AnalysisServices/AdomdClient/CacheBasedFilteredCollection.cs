using System;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal abstract class CacheBasedFilteredCollection : CacheBasedCollection
{
	protected DataRow[] internalCollection;

	private DataRow parentRow;

	private string filter;

	public override int Count
	{
		get
		{
			PopulateCollection();
			return internalCollection.Length;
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

	internal CacheBasedFilteredCollection(AdomdConnection connection, IObjectCache objectCache)
		: base(connection, objectCache)
	{
	}

	internal CacheBasedFilteredCollection(AdomdConnection connection, InternalObjectType objectType, IMetadataCache metadataCache)
		: this(connection, metadataCache.GetObjectCache(objectType))
	{
	}

	internal CacheBasedFilteredCollection(AdomdConnection connection)
		: base(connection, null)
	{
	}

	internal void Initialize(DataRow parentRow, string filter)
	{
		this.parentRow = parentRow;
		this.filter = filter;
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
			internalCollection = objectCache.GetFilteredRows(parentRow, filter);
		}
	}
}
