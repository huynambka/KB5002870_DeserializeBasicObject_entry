using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Xml.Linq;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Turtle;

public static class DiscoverUtil
{
	[Flags]
	public enum Options
	{
		None = 0,
		IncludeSystemObjects = 1,
		IncludeStorageObjects = 2,
		IncludeColumnPartitions = 4,
		IncludePersistenceObjects = 8,
		IncludeTableStorage = 0x10,
		IncludeCubeTimestamps = 0x20
	}

	private const string VersionColumn = "Version";

	internal static bool IsInternalObjectType(ObjectType objectType)
	{
		return objectType switch
		{
			ObjectType.Model => false, 
			ObjectType.DataSource => false, 
			ObjectType.Table => false, 
			ObjectType.Column => false, 
			ObjectType.AttributeHierarchy => false, 
			ObjectType.Partition => false, 
			ObjectType.Relationship => false, 
			ObjectType.Measure => false, 
			ObjectType.Hierarchy => false, 
			ObjectType.Level => false, 
			ObjectType.Annotation => false, 
			ObjectType.KPI => false, 
			ObjectType.Culture => false, 
			ObjectType.ObjectTranslation => false, 
			ObjectType.LinguisticMetadata => false, 
			ObjectType.StorageFolder => true, 
			ObjectType.StorageFile => true, 
			ObjectType.TableStorage => true, 
			ObjectType.ColumnStorage => true, 
			ObjectType.PartitionStorage => true, 
			ObjectType.SegmentMapStorage => true, 
			ObjectType.DictionaryStorage => true, 
			ObjectType.ColumnPartitionStorage => true, 
			ObjectType.SegmentStorage => true, 
			ObjectType.RelationshipStorage => true, 
			ObjectType.RelationshipIndexStorage => true, 
			ObjectType.AttributeHierarchyStorage => true, 
			ObjectType.HierarchyStorage => true, 
			ObjectType.Perspective => false, 
			ObjectType.PerspectiveTable => false, 
			ObjectType.PerspectiveColumn => false, 
			ObjectType.PerspectiveHierarchy => false, 
			ObjectType.PerspectiveMeasure => false, 
			ObjectType.Role => false, 
			ObjectType.RoleMembership => false, 
			ObjectType.TablePermission => false, 
			ObjectType.Variation => false, 
			ObjectType.Set => false, 
			ObjectType.PerspectiveSet => false, 
			ObjectType.ExtendedMetadata => false, 
			_ => throw new OopsException("Unknown object type {0}", objectType), 
		};
	}

	internal static List<MetadataObject> LoadObjectsFromSchema(DataSet schema, bool includeInternalObjects, out Dictionary<ObjectId, MetadataObject> objectMap, out long dbVersion)
	{
		dbVersion = 0L;
		objectMap = new Dictionary<ObjectId, MetadataObject>();
		CompatibilitySKU targetSKU = CompatibilityContext.GetTargetSKU();
		for (int i = 0; i < schema.Tables.Count; i++)
		{
			DataTable dataTable = schema.Tables[i];
			ObjectType objectType = (ObjectType)Enum.Parse(typeof(ObjectType), dataTable.TableName);
			if (!includeInternalObjects && IsInternalObjectType(objectType))
			{
				continue;
			}
			if (objectType == ObjectType.Model)
			{
				dbVersion = GetVersionFromDataTable(dataTable);
			}
			switch (objectType)
			{
			case ObjectType.Model:
				LoadDataTable<Model>(dataTable, new Model.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.DataSource:
				LoadDataTable<DataSource>(dataTable, new DataSource.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.Table:
				LoadDataTable<Table>(dataTable, new Table.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.Column:
				LoadDataTable<Column>(dataTable, new Column.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.AttributeHierarchy:
				LoadDataTable<AttributeHierarchy>(dataTable, new AttributeHierarchy.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.Partition:
				LoadDataTable<Partition>(dataTable, new Partition.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.Relationship:
				LoadDataTable<Relationship>(dataTable, new Relationship.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.Measure:
				LoadDataTable<Measure>(dataTable, new Measure.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.Hierarchy:
				LoadDataTable<Hierarchy>(dataTable, new Hierarchy.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.Level:
				LoadDataTable<Level>(dataTable, new Level.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.Annotation:
				LoadDataTable<Annotation>(dataTable, new Annotation.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.KPI:
				LoadDataTable<KPI>(dataTable, new KPI.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.Culture:
				LoadDataTable<Culture>(dataTable, new Culture.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.ObjectTranslation:
				LoadDataTable<ObjectTranslation>(dataTable, new ObjectTranslation.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.LinguisticMetadata:
				LoadDataTable<LinguisticMetadata>(dataTable, new LinguisticMetadata.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.StorageFolder:
				LoadDataTable<StorageFolder>(dataTable, new StorageFolder.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.StorageFile:
				LoadDataTable<StorageFile>(dataTable, new StorageFile.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.TableStorage:
				LoadDataTable<TableStorage>(dataTable, new TableStorage.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.ColumnStorage:
				LoadDataTable<ColumnStorage>(dataTable, new ColumnStorage.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.PartitionStorage:
				LoadDataTable<PartitionStorage>(dataTable, new PartitionStorage.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.SegmentMapStorage:
				LoadDataTable<SegmentMapStorage>(dataTable, new SegmentMapStorage.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.DictionaryStorage:
				LoadDataTable<DictionaryStorage>(dataTable, new DictionaryStorage.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.ColumnPartitionStorage:
				LoadDataTable<ColumnPartitionStorage>(dataTable, new ColumnPartitionStorage.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.SegmentStorage:
				LoadDataTable<SegmentStorage>(dataTable, new SegmentStorage.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.RelationshipStorage:
				LoadDataTable<RelationshipStorage>(dataTable, new RelationshipStorage.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.RelationshipIndexStorage:
				LoadDataTable<RelationshipIndexStorage>(dataTable, new RelationshipIndexStorage.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.AttributeHierarchyStorage:
				LoadDataTable<AttributeHierarchyStorage>(dataTable, new AttributeHierarchyStorage.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.HierarchyStorage:
				LoadDataTable<HierarchyStorage>(dataTable, new HierarchyStorage.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.Perspective:
				LoadDataTable<Perspective>(dataTable, new Perspective.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.PerspectiveTable:
				LoadDataTable<PerspectiveTable>(dataTable, new PerspectiveTable.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.PerspectiveColumn:
				LoadDataTable<PerspectiveColumn>(dataTable, new PerspectiveColumn.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.PerspectiveHierarchy:
				LoadDataTable<PerspectiveHierarchy>(dataTable, new PerspectiveHierarchy.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.PerspectiveMeasure:
				LoadDataTable<PerspectiveMeasure>(dataTable, new PerspectiveMeasure.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.Role:
				LoadDataTable<Role>(dataTable, new Role.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.RoleMembership:
				LoadDataTable<RoleMembership>(dataTable, new RoleMembership.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.TablePermission:
				LoadDataTable<TablePermission>(dataTable, new TablePermission.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				break;
			case ObjectType.Variation:
				if ((targetSKU & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
				{
					LoadDataTable<Variation>(dataTable, new Variation.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				}
				break;
			case ObjectType.Set:
				if ((targetSKU & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
				{
					LoadDataTable<Set>(dataTable, new Set.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				}
				break;
			case ObjectType.PerspectiveSet:
				if ((targetSKU & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
				{
					LoadDataTable<PerspectiveSet>(dataTable, new PerspectiveSet.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				}
				break;
			case ObjectType.ExtendedMetadata:
				if ((targetSKU & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
				{
					LoadDataTable<ExtendedMetadata>(dataTable, new ExtendedMetadata.SchemaColumnMapper(dataTable), includeInternalObjects, objectMap);
				}
				break;
			default:
				Util.Oops("Unknown object type {0}", objectType);
				break;
			}
		}
		List<MetadataObject> list = new List<MetadataObject>();
		foreach (KeyValuePair<ObjectId, MetadataObject> item in objectMap)
		{
			item.Value.FixReferences(postLoad: true, objectMap, list);
		}
		Util.Verify(objectMap.Count == 0 || list.Count > 0, "No toplevel objects???");
		return list;
	}

	private static long GetVersionFromDataTable(DataTable tbl)
	{
		if (tbl.Rows.Count == 0)
		{
			return 0L;
		}
		if (!tbl.Columns.Contains("Version"))
		{
			throw new Exception("No Version column in the rowset");
		}
		DataColumn dataColumn = tbl.Columns["Version"];
		object obj = tbl.Rows[0].ItemArray[dataColumn.Ordinal];
		Util.Verify(obj is long);
		return (long)obj;
	}

	internal static Model LoadModelFromSchema(DataSet schema, bool includeInternalObjects, out Dictionary<ObjectId, MetadataObject> objectMap, out long version)
	{
		List<MetadataObject> list = LoadObjectsFromSchema(schema, includeInternalObjects, out objectMap, out version);
		if (list.Count > 0)
		{
			List<Model> list2 = new List<Model>(from o in list
				where o is Model
				select (Model)o);
			if (list2.Count != 1)
			{
				Util.Oops("Expected a single toplevel Model object, got {0}", (list2.Count == 0) ? "none" : "more than one");
			}
			return list2[0];
		}
		return null;
	}

	public static Model LoadModelFromSchema(DataSet schema, bool includeInternalObjects = false)
	{
		Dictionary<ObjectId, MetadataObject> objectMap;
		long version;
		return LoadModelFromSchema(schema, includeInternalObjects, out objectMap, out version);
	}

	private static XElement GenerateDiscoverRequest(string schemaName, string dbName, bool addDatabaseNameRestriction, out XElement restrictionList)
	{
		restrictionList = new XElement(XNS.ana + "RestrictionList");
		if (addDatabaseNameRestriction)
		{
			restrictionList.Add(new XElement(XNS.ana + "DatabaseName", dbName));
		}
		return new XElement(XNS.ana + "Discover", new XElement(XNS.ana + "RequestType", schemaName), new XElement(XNS.ana + "Restrictions", restrictionList), new XElement(XNS.ana + "Properties", new XElement(XNS.ana + "PropertyList", new XElement(XNS.ana + "Catalog", dbName))));
	}

	private static XElement GenerateDiscoverRequest(string schemaName, string dbName)
	{
		XElement restrictionList;
		return GenerateDiscoverRequest(schemaName, dbName, addDatabaseNameRestriction: true, out restrictionList);
	}

	private static XElement GenerateDiscoverRequest(string schemaName, SystemObjectType objTypeRestriction, string dbName)
	{
		XElement restrictionList;
		XElement result = GenerateDiscoverRequest(schemaName, dbName, addDatabaseNameRestriction: true, out restrictionList);
		XElement xElement = restrictionList;
		XName name = XNS.ana + "SystemObjectType";
		int num = (int)objTypeRestriction;
		xElement.Add(new XElement(name, num.ToString()));
		return result;
	}

	internal static XElement GenerateDiscoverRequestBatch(string dbName, Options options)
	{
		bool flag = (options & Options.IncludeSystemObjects) != 0;
		bool flag2 = (options & Options.IncludeStorageObjects) != 0;
		bool flag3 = (options & Options.IncludeColumnPartitions) != 0;
		bool flag4 = (options & Options.IncludePersistenceObjects) != 0;
		bool flag5 = (options & Options.IncludeTableStorage) != 0;
		CompatibilitySKU targetSKU = CompatibilityContext.GetTargetSKU();
		SystemObjectType systemObjectType = SystemObjectType.User;
		if (flag)
		{
			systemObjectType |= SystemObjectType.Storage;
		}
		XElement xElement = new XElement(XNS.ddl + "Batch", new XAttribute("Transaction", "false"));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_MODEL", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_DATA_SOURCES", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_TABLES", systemObjectType, dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_COLUMNS", systemObjectType, dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_ATTRIBUTE_HIERARCHIES", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_PARTITIONS", systemObjectType, dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_RELATIONSHIPS", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_MEASURES", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_HIERARCHIES", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_LEVELS", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_ANNOTATIONS", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_KPIS", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_CULTURES", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_OBJECT_TRANSLATIONS", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_LINGUISTIC_METADATA", dbName));
		if (flag2 || flag4)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_STORAGE_FOLDERS", dbName));
		}
		if (flag2 || flag4)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_STORAGE_FILES", dbName));
		}
		if (flag2 || flag5)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_TABLE_STORAGES", dbName));
		}
		if (flag2)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_COLUMN_STORAGES", dbName));
		}
		if (flag2)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_PARTITION_STORAGES", dbName));
		}
		if (flag2)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_SEGMENT_MAP_STORAGES", dbName));
		}
		if (flag2)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_DICTIONARY_STORAGES", dbName));
		}
		if (flag2 || flag3)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_COLUMN_PARTITION_STORAGES", dbName));
		}
		if (flag2)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_SEGMENT_STORAGES", dbName));
		}
		if (flag2)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_RELATIONSHIP_STORAGES", dbName));
		}
		if (flag2)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_RELATIONSHIP_INDEX_STORAGES", dbName));
		}
		if (flag2)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_ATTRIBUTE_HIERARCHY_STORAGES", dbName));
		}
		if (flag2)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_HIERARCHY_STORAGES", dbName));
		}
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_PERSPECTIVES", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_PERSPECTIVE_TABLES", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_PERSPECTIVE_COLUMNS", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_PERSPECTIVE_HIERARCHIES", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_PERSPECTIVE_MEASURES", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_ROLES", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_ROLE_MEMBERSHIPS", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_TABLE_PERMISSIONS", dbName));
		if ((targetSKU & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_VARIATIONS", dbName));
		}
		if ((targetSKU & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_SETS", dbName));
		}
		if ((targetSKU & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_PERSPECTIVE_SETS", dbName));
		}
		if ((targetSKU & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
		{
			xElement.Add(GenerateDiscoverRequest("TMSCHEMA_EXTENDED_METADATAS", dbName));
		}
		return xElement;
	}

	public static ModelDataSet DiscoverModelDataset(string dbName, Options options, Server server)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		ModelDataSet modelDataSet = new ModelDataSet();
		modelDataSet.Options = options;
		XElement xElement = GenerateDiscoverRequestBatch(dbName, options);
		modelDataSet.DataSet = new DataSet();
		XmlaResultCollection results = default(XmlaResultCollection);
		AmoDataReader val = ((Server)server).ExecuteReader(xElement.ToString(), ref results, (IDictionary)null, true);
		try
		{
			Util.CheckErrors(results);
			AmoDataAdapter val2 = new AmoDataAdapter(val);
			((DataAdapter)(object)val2).Fill(modelDataSet.DataSet);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if ((options & Options.IncludeCubeTimestamps) != Options.None)
		{
			DiscoverCubeTimestamps(modelDataSet, dbName, server);
		}
		return modelDataSet;
	}

	private static void DiscoverCubeTimestamps(ModelDataSet ds, string dbName, Server server)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		XElement restrictionList;
		XElement xElement = GenerateDiscoverRequest("MDSCHEMA_CUBES", dbName, addDatabaseNameRestriction: false, out restrictionList);
		restrictionList.Add(new XElement(XNS.ana + "CATALOG_NAME", dbName));
		restrictionList.Add(new XElement(XNS.ana + "BASE_CUBE_NAME", ""));
		DataSet dataSet = new DataSet();
		XmlaResultCollection results = default(XmlaResultCollection);
		AmoDataReader val = ((Server)server).ExecuteReader(xElement.ToString(), ref results, (IDictionary)null, false);
		try
		{
			Util.CheckErrors(results);
			AmoDataAdapter val2 = new AmoDataAdapter(val);
			((DataAdapter)(object)val2).Fill(dataSet);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		DataTable dataTable = dataSet.Tables[0];
		if (dataTable.Rows.Count == 0)
		{
			ds.LastCubeSchemaUpdate = DateTime.MinValue;
			ds.LastCubeDataUpdate = DateTime.MinValue;
			return;
		}
		if (dataTable.Rows.Count == 1)
		{
			DataRow dataRow = dataTable.Rows[0];
			ds.LastCubeSchemaUpdate = (DateTime)dataRow["LAST_SCHEMA_UPDATE"];
			ds.LastCubeDataUpdate = (DateTime)dataRow["LAST_DATA_UPDATE"];
			return;
		}
		throw new OopsException("Got more than one cube in the database");
	}

	public static IEnumerable<MetadataObject> DiscoverPersistenceObjects(string dbName, AdomdConnection conn)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		Dictionary<ObjectId, MetadataObject> dictionary = new Dictionary<ObjectId, MetadataObject>();
		XElement xElement = new XElement(XNS.ddl + "Batch", new XAttribute("Transaction", "false"));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_STORAGE_FOLDERS", dbName));
		xElement.Add(GenerateDiscoverRequest("TMSCHEMA_STORAGE_FILES", dbName));
		DataSet dataSet = new DataSet();
		AdomdDataAdapter val = new AdomdDataAdapter(xElement.ToString(), conn);
		try
		{
			((DataAdapter)(object)val).Fill(dataSet);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		LoadDataTable<StorageFolder>(dataSet.Tables[0], new StorageFolder.SchemaColumnMapper(dataSet.Tables[0]), includeInternalObjects: true, dictionary);
		LoadDataTable<StorageFile>(dataSet.Tables[1], new StorageFile.SchemaColumnMapper(dataSet.Tables[1]), includeInternalObjects: true, dictionary);
		foreach (MetadataObject value in dictionary.Values)
		{
			value.FixReferences(postLoad: false, dictionary, null);
		}
		return dictionary.Values;
	}

	public static Model LoadModel(string dbName, Options options, Server server, out Dictionary<ObjectId, MetadataObject> objectMap)
	{
		long version;
		return LoadModel(dbName, options, server, out objectMap, out version);
	}

	internal static Model LoadModel(string dbName, Options options, Server server, out Dictionary<ObjectId, MetadataObject> objectMap, out long version)
	{
		DataSet dataSet = DiscoverModelDataset(dbName, options, server).DataSet;
		return LoadModelFromSchema(dataSet, options != Options.None, out objectMap, out version);
	}

	public static Model LoadModel(ModelDataSet dataSet, out Dictionary<ObjectId, MetadataObject> objectMap)
	{
		long version;
		return LoadModelFromSchema(dataSet.DataSet, dataSet.Options != Options.None, out objectMap, out version);
	}

	private static void LoadDataTable<T>(DataTable table, ISchemaColumnMapper colMapper, bool includeInternalObjects, Dictionary<ObjectId, MetadataObject> objectMap) where T : MetadataObject, new()
	{
		if (table.Rows.Count == 0)
		{
			return;
		}
		int[] columnMapping = colMapper.ColumnMapping;
		foreach (DataRow row in table.Rows)
		{
			T val = new T();
			val.Load(row, columnMapping);
			if (includeInternalObjects || !val.IsSystemObject)
			{
				ObjectId iD = val.ID;
				if (objectMap.ContainsKey(iD))
				{
					Util.Oops("Duplicate object ID {0}, first in {1}, another one in {2}", iD, objectMap[iD], val);
				}
				objectMap.Add(iD, val);
			}
		}
	}
}
