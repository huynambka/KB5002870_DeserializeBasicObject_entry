using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class CubeMetadataCache : IMetadataCache
{
	private static readonly Dictionary<InternalObjectType, int> internalTypeMap;

	private static readonly SchemaRowsetCacheData[] SchemaRowsetsData;

	private DataSet cacheDataset;

	private AdomdConnection connection;

	private ObjectMetadataCache[] objectMetadataCaches;

	private ListDictionary restrictions;

	private CubeDef parentCube;

	private DateTime lastCacheValidationTime;

	private DataTable cubeInfoTable;

	private DataColumn originalTimeColumn;

	private DataColumn currentTimeColumn;

	private MetadataCacheState cacheState = MetadataCacheState.UpToDate;

	private AdomdUtils.GetInvalidatedMessageDelegate msgDelegate;

	static CubeMetadataCache()
	{
		SchemaRowsetsData = new SchemaRowsetCacheData[8]
		{
			new SchemaRowsetCacheData(InternalObjectType.InternalTypeDimension, DimensionCollectionInternal.schemaName, null, new string[2]
			{
				Dimension.dimensionNameColumn,
				Dimension.uniqueNameColumn
			}, Dimension.uniqueNameColumn),
			new SchemaRowsetCacheData(InternalObjectType.InternalTypeHierarchy, HierarchyCollectionInternal.schemaName, DimensionCollectionInternal.dimUNameRest, new string[2]
			{
				Hierarchy.uniqueNameColumn,
				Hierarchy.isAttribHierColumn
			}, Hierarchy.uniqueNameColumn),
			new SchemaRowsetCacheData(InternalObjectType.InternalTypeLevel, LevelCollectionInternal.schemaName, HierarchyCollectionInternal.hierUNameRest, new string[2]
			{
				Level.levelNameColumn,
				Level.uniqueNameColumn
			}, Level.uniqueNameColumn),
			new SchemaRowsetCacheData(InternalObjectType.InternalTypeMember, "MDSCHEMA_MEMBERS", null, new string[0], "MEMBER_UNIQUE_NAME"),
			new SchemaRowsetCacheData(InternalObjectType.InternalTypeMeasure, MeasureCollectionInternal.schemaName, null, new string[2]
			{
				Measure.measureNameColumn,
				Measure.uniqueNameColumn
			}, Measure.uniqueNameColumn),
			new SchemaRowsetCacheData(InternalObjectType.InternalTypeNamedSet, NamedSetCollectionInternal.schemaName, null, new string[1] { "SET_NAME" }, "SET_NAME"),
			new SchemaRowsetCacheData(InternalObjectType.InternalTypeLevelProperty, "MDSCHEMA_PROPERTIES", LevelCollectionInternal.levelUNameRest, new string[2]
			{
				Level.uniqueNameColumn,
				LevelProperty.levelPropNameColumn
			}, LevelProperty.levelPropNameColumn, new KeyValuePair<string, string>[1]
			{
				new KeyValuePair<string, string>("PROPERTY_TYPE", 1.ToString(CultureInfo.InvariantCulture))
			}),
			new SchemaRowsetCacheData(InternalObjectType.InternalTypeKpi, KpiCollectionInternal.schemaName, null, new string[1] { Kpi.kpiNameColumn }, Kpi.kpiNameColumn)
		};
		internalTypeMap = new Dictionary<InternalObjectType, int>(8);
		internalTypeMap[InternalObjectType.InternalTypeDimension] = 0;
		internalTypeMap[InternalObjectType.InternalTypeHierarchy] = 1;
		internalTypeMap[InternalObjectType.InternalTypeLevel] = 2;
		internalTypeMap[InternalObjectType.InternalTypeMember] = 3;
		internalTypeMap[InternalObjectType.InternalTypeMeasure] = 4;
		internalTypeMap[InternalObjectType.InternalTypeNamedSet] = 5;
		internalTypeMap[InternalObjectType.InternalTypeLevelProperty] = 6;
		internalTypeMap[InternalObjectType.InternalTypeKpi] = 7;
	}

	private static int GetIndexForInternalType(InternalObjectType objectType)
	{
		return internalTypeMap[objectType];
	}

	internal CubeMetadataCache(AdomdConnection connection, CubeDef parentCube)
	{
		msgDelegate = GetCubesUpdatedMessage;
		this.connection = connection;
		this.parentCube = parentCube;
		cacheState = MetadataCacheState.UpToDate;
		cacheDataset = new DataSet();
		cacheDataset.Locale = CultureInfo.InvariantCulture;
		restrictions = new ListDictionary();
		restrictions.Add(CubeCollectionInternal.cubeNameRest, parentCube.Name);
		AdomdUtils.AddCubeSourceRestrictionIfApplicable(this.connection, restrictions);
		int count = internalTypeMap.Count;
		objectMetadataCaches = new ObjectMetadataCache[count];
		bool flag = AdomdUtils.ShouldAddObjectVisibilityRestriction(this.connection);
		for (int i = 0; i < count; i++)
		{
			ListDictionary destinationRestrictions;
			if (flag || SchemaRowsetsData[i].HasAdditionalRestrictions)
			{
				destinationRestrictions = new ListDictionary();
				AdomdUtils.CopyRestrictions(restrictions, destinationRestrictions);
				if (SchemaRowsetsData[i].HasAdditionalRestrictions)
				{
					AddSpecificRestrictions(SchemaRowsetsData[i], destinationRestrictions);
				}
				if (flag)
				{
					AdomdUtils.AddObjectVisibilityRestrictionIfApplicable(this.connection, SchemaRowsetsData[i].RequestType, destinationRestrictions);
				}
			}
			else
			{
				destinationRestrictions = restrictions;
			}
			objectMetadataCaches[i] = new ObjectMetadataCache(this, connection, SchemaRowsetsData[i], destinationRestrictions);
		}
		lastCacheValidationTime = parentCube.PopulatedTime;
		cubeInfoTable = new DataTable();
		cubeInfoTable.Locale = CultureInfo.InvariantCulture;
		cubeInfoTable = ((DataRow)((IAdomdBaseObject)parentCube).MetadataData).Table.Clone();
		originalTimeColumn = ((DataRow)((IAdomdBaseObject)parentCube).MetadataData).Table.Columns[CubeDef.lastSchemaUpdateColumn];
		currentTimeColumn = cubeInfoTable.Columns[CubeDef.lastSchemaUpdateColumn];
	}

	IObjectCache IMetadataCache.GetObjectCache(InternalObjectType objectType)
	{
		return GetObjectCache(objectType);
	}

	void IMetadataCache.Populate(InternalObjectType objectType)
	{
		EnsureNotAbandoned();
		EnsureValid();
		Populate(objectType);
	}

	void IMetadataCache.Refresh(InternalObjectType objectType)
	{
		EnsureNotAbandoned();
		EnsureValid();
		Refresh(objectType);
	}

	void IMetadataCache.CheckCacheIsValid()
	{
		EnsureNotAbandoned();
		EnsureValid();
		CheckCacheIsValid();
	}

	void IMetadataCache.MarkNeedCheckForValidness()
	{
		if (cacheState == MetadataCacheState.UpToDate)
		{
			cacheState = MetadataCacheState.NeedsValidnessCheck;
		}
	}

	void IMetadataCache.MarkAbandoned()
	{
		cacheState = MetadataCacheState.Abandoned;
		ObjectMetadataCache[] array = objectMetadataCaches;
		foreach (ObjectMetadataCache objectMetadataCache in array)
		{
			objectMetadataCache.MarkAbandonedSelf();
		}
	}

	DataRow IMetadataCache.FindObjectByUniqueName(SchemaObjectType objectType, string nameUnique)
	{
		Populate((InternalObjectType)objectType);
		ObjectMetadataCache objectCache = GetObjectCache((InternalObjectType)objectType);
		string dataTableFilter = AdomdUtils.GetDataTableFilter(GetUniqueNameColumn((InternalObjectType)objectType), nameUnique);
		DataRow[] filteredRows = ((IObjectCache)objectCache).GetFilteredRows((DataRow)null, dataTableFilter);
		if (filteredRows.Length <= 0)
		{
			return null;
		}
		return filteredRows[0];
	}

	private void EnsureValid()
	{
		AdomdUtils.EnsureCacheNotInvalid(cacheState, msgDelegate);
	}

	private string GetCubesUpdatedMessage()
	{
		return SR.Metadata_CubeHasbeenUpdated(parentCube.Name);
	}

	private void EnsureNotAbandoned()
	{
		AdomdUtils.EnsureCacheNotAbandoned(cacheState);
	}

	private void Populate(InternalObjectType objectType)
	{
		ObjectMetadataCache objectCache = GetObjectCache(objectType);
		bool isInitialized = objectCache.IsInitialized;
		bool isPopulated = objectCache.IsPopulated;
		if (!isInitialized || !isPopulated)
		{
			DataTable dataTable = null;
			objectCache.PopulateSelf();
			if (!isInitialized)
			{
				CreatePrimaryKeys(objectCache.CacheTable, objectType);
				cacheDataset.Tables.Add(objectCache.CacheTable);
			}
			dataTable = GetObjectsParentTable(objectType);
			if (dataTable != null)
			{
				objectCache.Relation = CreateRelation(dataTable, objectCache.CacheTable, objectCache.RelationColumn);
			}
			ObjectMetadataCache objectsChildObjectCache = GetObjectsChildObjectCache(objectType);
			if (GetObjectTable(objectsChildObjectCache) != null)
			{
				objectsChildObjectCache.Relation = CreateRelation(objectCache.CacheTable, objectsChildObjectCache.CacheTable, objectsChildObjectCache.RelationColumn);
			}
		}
	}

	private void Refresh(InternalObjectType objectType)
	{
		ObjectMetadataCache objectCache = GetObjectCache(objectType);
		objectCache.RefreshSelf();
	}

	private void CheckCacheIsValid()
	{
		if (NeedCheckForRefresh())
		{
			CheckCacheValid();
		}
	}

	private bool NeedCheckForRefresh()
	{
		if (cacheState != MetadataCacheState.NeedsValidnessCheck)
		{
			return connection.HasAutoSyncTimeElapsed(lastCacheValidationTime, DateTime.Now);
		}
		return true;
	}

	private void CheckCacheValid()
	{
		bool flag = true;
		cubeInfoTable.Clear();
		ObjectMetadataCache.Discover(connection, CubeCollectionInternal.schemaName, restrictions, cubeInfoTable, doCreate: false);
		if (cubeInfoTable.Rows.Count <= 0)
		{
			flag = false;
		}
		else
		{
			DataRow dataRow = cubeInfoTable.Rows[0];
			flag = dataRow[currentTimeColumn].Equals(((DataRow)((IAdomdBaseObject)parentCube).MetadataData)[originalTimeColumn]);
		}
		lastCacheValidationTime = DateTime.Now;
		if (flag)
		{
			cacheState = MetadataCacheState.UpToDate;
		}
		else
		{
			cacheState = MetadataCacheState.Invalid;
		}
		EnsureValid();
	}

	private DataRelation CreateRelation(DataTable parentTable, DataTable childTable, string relationColumn)
	{
		DataColumn parentColumn = parentTable.Columns[relationColumn];
		DataColumn childColumn = childTable.Columns[relationColumn];
		DataRelation dataRelation = new DataRelation(relationColumn, parentColumn, childColumn);
		cacheDataset.Relations.Add(dataRelation);
		return dataRelation;
	}

	private void CreatePrimaryKeys(DataTable table, InternalObjectType objectType)
	{
		SchemaRowsetCacheData schemaRowsetCacheData = SchemaRowsetsData[GetIndexForInternalType(objectType)];
		DataColumn[] array = new DataColumn[schemaRowsetCacheData.PrimaryKeyColumns.Length];
		for (int i = 0; i < schemaRowsetCacheData.PrimaryKeyColumns.Length; i++)
		{
			array[i] = table.Columns[schemaRowsetCacheData.PrimaryKeyColumns[i]];
		}
		table.PrimaryKey = array;
	}

	private DataTable GetObjectTable(ObjectMetadataCache cache)
	{
		if (cache != null && cache.IsInitialized)
		{
			return cache.CacheTable;
		}
		return null;
	}

	private ObjectMetadataCache GetObjectsParentObjectCache(InternalObjectType objectType)
	{
		switch (objectType)
		{
		case InternalObjectType.InternalTypeDimension:
		case InternalObjectType.InternalTypeMeasure:
		case InternalObjectType.InternalTypeKpi:
		case InternalObjectType.InternalTypeNamedSet:
			return null;
		case InternalObjectType.InternalTypeMember:
			return null;
		case InternalObjectType.InternalTypeHierarchy:
			return GetObjectCache(InternalObjectType.InternalTypeDimension);
		case InternalObjectType.InternalTypeLevel:
			return GetObjectCache(InternalObjectType.InternalTypeHierarchy);
		case InternalObjectType.InternalTypeLevelProperty:
			return GetObjectCache(InternalObjectType.InternalTypeLevel);
		default:
			return null;
		}
	}

	private ObjectMetadataCache GetObjectsChildObjectCache(InternalObjectType objectType)
	{
		switch (objectType)
		{
		case InternalObjectType.InternalTypeMeasure:
		case InternalObjectType.InternalTypeKpi:
		case InternalObjectType.InternalTypeNamedSet:
		case InternalObjectType.InternalTypeLevelProperty:
			return null;
		case InternalObjectType.InternalTypeMember:
			return null;
		case InternalObjectType.InternalTypeDimension:
			return GetObjectCache(InternalObjectType.InternalTypeHierarchy);
		case InternalObjectType.InternalTypeHierarchy:
			return GetObjectCache(InternalObjectType.InternalTypeLevel);
		case InternalObjectType.InternalTypeLevel:
			return GetObjectCache(InternalObjectType.InternalTypeLevelProperty);
		default:
			return null;
		}
	}

	private DataTable GetObjectsParentTable(InternalObjectType objectType)
	{
		return GetObjectTable(GetObjectsParentObjectCache(objectType));
	}

	private string GetUniqueNameColumn(InternalObjectType objectType)
	{
		SchemaRowsetCacheData schemaRowsetCacheData = SchemaRowsetsData[GetIndexForInternalType(objectType)];
		return schemaRowsetCacheData.UniqueNameColumnName;
	}

	private ObjectMetadataCache GetObjectCache(InternalObjectType objectType)
	{
		return objectMetadataCaches[GetIndexForInternalType(objectType)];
	}

	private static bool IsSupportedInternalType(InternalObjectType objectType)
	{
		return internalTypeMap.ContainsKey(objectType);
	}

	private static void AddSpecificRestrictions(SchemaRowsetCacheData data, ListDictionary restrictions)
	{
		if (data.AdditionalStaticRestrictions != null)
		{
			KeyValuePair<string, string>[] additionalStaticRestrictions = data.AdditionalStaticRestrictions;
			for (int i = 0; i < additionalStaticRestrictions.Length; i++)
			{
				KeyValuePair<string, string> keyValuePair = additionalStaticRestrictions[i];
				restrictions[keyValuePair.Key] = keyValuePair.Value;
			}
		}
	}
}
