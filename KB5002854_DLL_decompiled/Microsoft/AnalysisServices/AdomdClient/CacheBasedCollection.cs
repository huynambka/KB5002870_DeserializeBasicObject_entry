using System;
using System.Collections;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal abstract class CacheBasedCollection : ICollection, IEnumerable
{
	protected IObjectCache objectCache;

	private string catalog;

	private string sessionId;

	private AdomdConnection connection;

	internal string Catalog => catalog;

	internal string SessionId => sessionId;

	protected AdomdConnection Connection => connection;

	protected virtual bool isPopulated
	{
		get
		{
			if (objectCache != null)
			{
				return objectCache.IsPopulated;
			}
			return true;
		}
	}

	public abstract object SyncRoot { get; }

	public abstract int Count { get; }

	public abstract bool IsSynchronized { get; }

	internal CacheBasedCollection(AdomdConnection connection, IObjectCache objectCache)
	{
		this.objectCache = objectCache;
		this.connection = connection;
		if (this.connection != null && this.connection.State == ConnectionState.Open)
		{
			catalog = this.connection.CatalogConnectionStringProperty;
			sessionId = this.connection.SessionID;
		}
	}

	internal CacheBasedCollection(AdomdConnection connection)
		: this(connection, null)
	{
	}

	internal CacheBasedCollection(AdomdConnection connection, InternalObjectType objectType, IMetadataCache metadataCache)
		: this(connection, metadataCache.GetObjectCache(objectType))
	{
	}

	protected void Initialize(IObjectCache objectCache)
	{
		this.objectCache = objectCache;
	}

	internal virtual void CheckCache()
	{
		objectCache.CheckCacheIsValid();
	}

	internal virtual void MarkCacheAsNeedCheckForValidness()
	{
		if (isPopulated && objectCache != null)
		{
			objectCache.MarkNeedCheckForValidness();
		}
	}

	public abstract void CopyTo(Array array, int index);

	public abstract IEnumerator GetEnumerator();

	protected abstract void PopulateCollection();

	internal DataRow FindObjectByName(string name, DataRow parentRow, string nameColumn)
	{
		PopulateCollection();
		string dataTableFilter = AdomdUtils.GetDataTableFilter(nameColumn, name);
		DataRow[] filteredRows = objectCache.GetFilteredRows(parentRow, dataTableFilter);
		if (filteredRows.Length <= 0)
		{
			return null;
		}
		return filteredRows[0];
	}

	internal virtual void AbandonCache()
	{
		if (objectCache != null)
		{
			objectCache.MarkAbandoned();
		}
	}
}
