using System;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class ObjectMetadataCache : IObjectCache
{
	private const string objectColumn = "ObjectColumn_ADOMDInternal$$";

	private DataTable cacheTable;

	private DateTime lastCacheValidationTime;

	private DataTable cacheValidationTable;

	private string[] cacheValidationColumnNames;

	private static readonly string[] columnNamesForCubeValidation = new string[2]
	{
		CubeDef.cubeNameColumn,
		CubeDef.lastSchemaUpdateColumn
	};

	private bool isInitialized;

	private MetadataCacheState cacheState;

	private string requestType;

	private IMetadataCache metadataCache;

	private AdomdConnection connection;

	private ListDictionary restrictions;

	private string relationColumn;

	private DataRelation relation;

	private InternalObjectType objectType;

	private bool isNestedSchema;

	private DataSet cacheDataSet;

	private AdomdUtils.GetInvalidatedMessageDelegate msgDelegate;

	internal bool IsInitialized => isInitialized;

	internal bool IsPopulated => cacheState != MetadataCacheState.Empty;

	internal string RelationColumn => relationColumn;

	internal DataRelation Relation
	{
		get
		{
			return relation;
		}
		set
		{
			relation = value;
		}
	}

	internal DataTable CacheTable => cacheTable;

	bool IObjectCache.IsPopulated => IsPopulated;

	DataSet IObjectCache.CacheDataSet => cacheDataSet;

	internal ObjectMetadataCache(AdomdConnection connection, InternalObjectType objectType, string requestType, ListDictionary restrictions)
		: this(connection, objectType, requestType, restrictions, isNestedSchema: false)
	{
	}

	internal ObjectMetadataCache(AdomdConnection connection, InternalObjectType objectType, string requestType, ListDictionary restrictions, bool isNestedSchema)
		: this(null, connection, objectType, requestType, restrictions, null)
	{
		this.isNestedSchema = isNestedSchema;
	}

	internal ObjectMetadataCache(IMetadataCache metadataCache, AdomdConnection connection, SchemaRowsetCacheData rowsetData, ListDictionary restrictions)
		: this(metadataCache, connection, rowsetData?.ObjectType ?? InternalObjectType.InternalTypeMemberProperty, rowsetData?.RequestType, restrictions, rowsetData?.RelationColumnName)
	{
	}

	internal ObjectMetadataCache(IMetadataCache metadataCache, AdomdConnection connection, InternalObjectType objectType, string requestType, ListDictionary restrictions, string relationColumn)
	{
		msgDelegate = GetMessageForCacheExpiration;
		isInitialized = false;
		cacheState = MetadataCacheState.Empty;
		this.metadataCache = metadataCache;
		this.connection = connection;
		this.objectType = objectType;
		this.requestType = requestType;
		this.restrictions = restrictions;
		this.relationColumn = relationColumn;
	}

	internal void PopulateSelf()
	{
		if (connection == null)
		{
			throw new NotSupportedException(SR.NotSupportedWhenConnectionMissing);
		}
		AdomdUtils.CheckConnectionOpened(connection);
		if (!IsInitialized)
		{
			cacheTable = new DataTable();
			cacheTable.Locale = CultureInfo.InvariantCulture;
			cacheTable.Columns.Add("ObjectColumn_ADOMDInternal$$", typeof(object));
		}
		if (isNestedSchema)
		{
			DiscoverNested(connection, requestType, restrictions, out cacheDataSet);
			cacheTable.Columns.Add("__RowIndex__", typeof(int));
			object[] array = new object[2];
			for (int i = 0; i < cacheDataSet.Tables[0].Rows.Count; i++)
			{
				array[0] = null;
				array[1] = i;
				cacheTable.Rows.Add(array);
			}
		}
		else
		{
			Discover(connection, requestType, restrictions, cacheTable, !isInitialized);
		}
		cacheState = MetadataCacheState.UpToDate;
		isInitialized = true;
	}

	internal void RefreshSelf()
	{
		if (cacheState != MetadataCacheState.Empty)
		{
			if (cacheTable != null)
			{
				DataTable dataTable = cacheTable.Clone();
				cacheTable = dataTable;
			}
			cacheState = MetadataCacheState.Empty;
		}
	}

	internal void MarkAbandonedSelf()
	{
		cacheState = MetadataCacheState.Abandoned;
	}

	internal static void Discover(AdomdConnection connection, string requestType, ListDictionary restrictions, DataTable destinationTable, bool doCreate)
	{
		if (!doCreate)
		{
			connection.IDiscoverProvider.DiscoverData(requestType, restrictions, destinationTable);
		}
		else
		{
			connection.IDiscoverProvider.Discover(requestType, restrictions, destinationTable);
		}
	}

	internal static void DiscoverNested(AdomdConnection connection, string requestType, ListDictionary restrictions, out DataSet destinationDS)
	{
		RowsetFormatter rowsetFormatter = connection.IDiscoverProvider.Discover(requestType, restrictions);
		destinationDS = rowsetFormatter.RowsetDataset;
	}

	void IObjectCache.Populate()
	{
		if (!IsPopulated)
		{
			if (metadataCache != null)
			{
				metadataCache.Populate(objectType);
				return;
			}
			EnsureNotAbandoned();
			EnsureValid();
			PopulateSelf();
		}
	}

	void IObjectCache.Refresh()
	{
		if (IsPopulated)
		{
			if (metadataCache != null)
			{
				metadataCache.Refresh(objectType);
				return;
			}
			EnsureNotAbandoned();
			EnsureValid();
			RefreshSelf();
		}
	}

	DataRowCollection IObjectCache.GetNonFilteredRows()
	{
		return cacheTable.Rows;
	}

	DataRow[] IObjectCache.GetFilteredRows(DataRow parentRow, string filter)
	{
		if (filter == null && Relation != null && parentRow != null)
		{
			return parentRow.GetChildRows(Relation);
		}
		return GetRows(parentRow, filter);
	}

	void IObjectCache.CheckCacheIsValid()
	{
		if (!IsPopulated)
		{
			return;
		}
		if (metadataCache != null)
		{
			metadataCache.CheckCacheIsValid();
			return;
		}
		EnsureNotAbandoned();
		EnsureValid();
		if (!NeedCheckForRefresh())
		{
			return;
		}
		bool flag = true;
		if (cacheValidationTable == null)
		{
			cacheValidationTable = cacheTable.Clone();
			cacheValidationColumnNames = GetColumnNamesToCompareForUpdate(objectType);
		}
		else
		{
			cacheValidationTable.Clear();
		}
		Discover(cacheValidationTable, doCreate: false);
		if (cacheTable.Rows.Count != cacheValidationTable.Rows.Count)
		{
			flag = false;
		}
		else if (cacheValidationColumnNames != null)
		{
			for (int i = 0; i < cacheValidationTable.Rows.Count; i++)
			{
				DataRow dataRow = cacheTable.Rows[i];
				string[] array = cacheValidationColumnNames;
				foreach (string columnName in array)
				{
					if (!object.Equals(dataRow[columnName], cacheValidationTable.Rows[i][columnName]))
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					break;
				}
			}
		}
		lastCacheValidationTime = DateTime.Now;
		if (!flag)
		{
			cacheState = MetadataCacheState.Invalid;
		}
		else
		{
			cacheState = MetadataCacheState.UpToDate;
		}
		EnsureValid();
	}

	void IObjectCache.MarkNeedCheckForValidness()
	{
		if (metadataCache != null)
		{
			metadataCache.MarkNeedCheckForValidness();
		}
		else if (cacheState == MetadataCacheState.UpToDate)
		{
			cacheState = MetadataCacheState.NeedsValidnessCheck;
		}
	}

	void IObjectCache.MarkAbandoned()
	{
		if (metadataCache != null)
		{
			metadataCache.MarkAbandoned();
		}
		else
		{
			cacheState = MetadataCacheState.Abandoned;
		}
	}

	private void EnsureValid()
	{
		AdomdUtils.EnsureCacheNotInvalid(cacheState, msgDelegate);
	}

	private void EnsureNotAbandoned()
	{
		AdomdUtils.EnsureCacheNotAbandoned(cacheState);
	}

	private void Discover(DataTable destinationTable, bool doCreate)
	{
		Discover(connection, requestType, restrictions, destinationTable, doCreate);
	}

	private DataRow[] GetRows(DataRow parentRow, string filter)
	{
		string text;
		if (parentRow != null)
		{
			text = AdomdUtils.GetDataTableFilter(relationColumn, parentRow[relationColumn].ToString());
			if (filter != null)
			{
				text = "(" + text + " and " + filter + ")";
			}
		}
		else
		{
			text = filter;
		}
		return cacheTable.Select(text);
	}

	private bool NeedCheckForRefresh()
	{
		if (cacheState != MetadataCacheState.NeedsValidnessCheck)
		{
			return connection.HasAutoSyncTimeElapsed(lastCacheValidationTime, DateTime.Now);
		}
		return true;
	}

	private static string[] GetColumnNamesToCompareForUpdate(InternalObjectType objectType)
	{
		if (objectType == InternalObjectType.InternalTypeCube)
		{
			return columnNamesForCubeValidation;
		}
		return null;
	}

	private string GetMessageForCacheExpiration()
	{
		return objectType switch
		{
			InternalObjectType.InternalTypeCube => SR.Metadata_CubesCollectionHasbeenUpdated, 
			InternalObjectType.InternalTypeMiningService => SR.Metadata_MiningServicesCollectionHasbeenUpdated, 
			_ => null, 
		};
	}
}
