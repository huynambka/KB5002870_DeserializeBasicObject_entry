using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.Tabular.DataRefresh;

namespace Microsoft.AnalysisServices.Tabular;

internal static class DdlUtil
{
	private struct ObjectTypeInformation
	{
		private int minimalCompatLevel;

		private string xmlElementName;

		private string discoverSchemaName;

		public int MinimalCompatLevel => minimalCompatLevel;

		public string XmlElementName => xmlElementName;

		public string DiscoverSchemaName => discoverSchemaName;

		public ObjectTypeInformation(int minimalCompatLevel, string xmlElementName, string discoverSchemaName)
		{
			this.minimalCompatLevel = minimalCompatLevel;
			this.xmlElementName = xmlElementName;
			this.discoverSchemaName = discoverSchemaName;
		}
	}

	private const string VersionColumn = "Version";

	private const string ImpactTypeColumnName = "ImpactType";

	private const string IdColumnName = "ID";

	private static List<ObjectType> objectTypes;

	private static Dictionary<ObjectType, ObjectTypeInformation> objectTypeToInfoMap;

	static DdlUtil()
	{
		objectTypes = new List<ObjectType>
		{
			ObjectType.Model,
			ObjectType.DataSource,
			ObjectType.Table,
			ObjectType.Column,
			ObjectType.AttributeHierarchy,
			ObjectType.Partition,
			ObjectType.Relationship,
			ObjectType.Measure,
			ObjectType.Hierarchy,
			ObjectType.Level,
			ObjectType.Annotation,
			ObjectType.KPI,
			ObjectType.Culture,
			ObjectType.ObjectTranslation,
			ObjectType.LinguisticMetadata,
			ObjectType.Perspective,
			ObjectType.PerspectiveTable,
			ObjectType.PerspectiveColumn,
			ObjectType.PerspectiveHierarchy,
			ObjectType.PerspectiveMeasure,
			ObjectType.Role,
			ObjectType.RoleMembership,
			ObjectType.TablePermission
		};
		objectTypeToInfoMap = new Dictionary<ObjectType, ObjectTypeInformation>();
		objectTypeToInfoMap[ObjectType.Model] = new ObjectTypeInformation(1200, "Model", "TMSCHEMA_MODEL");
		objectTypeToInfoMap[ObjectType.DataSource] = new ObjectTypeInformation(1200, "DataSources", "TMSCHEMA_DATA_SOURCES");
		objectTypeToInfoMap[ObjectType.Table] = new ObjectTypeInformation(1200, "Tables", "TMSCHEMA_TABLES");
		objectTypeToInfoMap[ObjectType.Column] = new ObjectTypeInformation(1200, "Columns", "TMSCHEMA_COLUMNS");
		objectTypeToInfoMap[ObjectType.AttributeHierarchy] = new ObjectTypeInformation(1200, "AttributeHierarchies", "TMSCHEMA_ATTRIBUTE_HIERARCHIES");
		objectTypeToInfoMap[ObjectType.Partition] = new ObjectTypeInformation(1200, "Partitions", "TMSCHEMA_PARTITIONS");
		objectTypeToInfoMap[ObjectType.Relationship] = new ObjectTypeInformation(1200, "Relationships", "TMSCHEMA_RELATIONSHIPS");
		objectTypeToInfoMap[ObjectType.Measure] = new ObjectTypeInformation(1200, "Measures", "TMSCHEMA_MEASURES");
		objectTypeToInfoMap[ObjectType.Hierarchy] = new ObjectTypeInformation(1200, "Hierarchies", "TMSCHEMA_HIERARCHIES");
		objectTypeToInfoMap[ObjectType.Level] = new ObjectTypeInformation(1200, "Levels", "TMSCHEMA_LEVELS");
		objectTypeToInfoMap[ObjectType.Annotation] = new ObjectTypeInformation(1200, "Annotations", "TMSCHEMA_ANNOTATIONS");
		objectTypeToInfoMap[ObjectType.KPI] = new ObjectTypeInformation(1200, "Kpis", "TMSCHEMA_KPIS");
		objectTypeToInfoMap[ObjectType.Culture] = new ObjectTypeInformation(1200, "Cultures", "TMSCHEMA_CULTURES");
		objectTypeToInfoMap[ObjectType.ObjectTranslation] = new ObjectTypeInformation(1200, "ObjectTranslations", "TMSCHEMA_OBJECT_TRANSLATIONS");
		objectTypeToInfoMap[ObjectType.LinguisticMetadata] = new ObjectTypeInformation(1200, "LinguisticMetadata", "TMSCHEMA_LINGUISTIC_METADATA");
		objectTypeToInfoMap[ObjectType.Perspective] = new ObjectTypeInformation(1200, "Perspectives", "TMSCHEMA_PERSPECTIVES");
		objectTypeToInfoMap[ObjectType.PerspectiveTable] = new ObjectTypeInformation(1200, "PerspectiveTables", "TMSCHEMA_PERSPECTIVE_TABLES");
		objectTypeToInfoMap[ObjectType.PerspectiveColumn] = new ObjectTypeInformation(1200, "PerspectiveColumns", "TMSCHEMA_PERSPECTIVE_COLUMNS");
		objectTypeToInfoMap[ObjectType.PerspectiveHierarchy] = new ObjectTypeInformation(1200, "PerspectiveHierarchies", "TMSCHEMA_PERSPECTIVE_HIERARCHIES");
		objectTypeToInfoMap[ObjectType.PerspectiveMeasure] = new ObjectTypeInformation(1200, "PerspectiveMeasures", "TMSCHEMA_PERSPECTIVE_MEASURES");
		objectTypeToInfoMap[ObjectType.Role] = new ObjectTypeInformation(1200, "Roles", "TMSCHEMA_ROLES");
		objectTypeToInfoMap[ObjectType.RoleMembership] = new ObjectTypeInformation(1200, "RoleMemberships", "TMSCHEMA_ROLE_MEMBERSHIPS");
		objectTypeToInfoMap[ObjectType.TablePermission] = new ObjectTypeInformation(1200, "TablePermissions", "TMSCHEMA_TABLE_PERMISSIONS");
	}

	public static XElement GenerateDiscoverBatch(int dbCompatibilityLevel, string dbName, out ObjectType[] objectTypes)
	{
		XElement xElement = new XElement(XmlaConstants.XNS.ddl + "Batch", new XAttribute("Transaction", "false"));
		List<ObjectType> list = new List<ObjectType>();
		for (int i = 0; i < DdlUtil.objectTypes.Count; i++)
		{
			ObjectType objectType = DdlUtil.objectTypes[i];
			ObjectTypeInformation objectTypeInformation = objectTypeToInfoMap[objectType];
			if (objectTypeInformation.MinimalCompatLevel <= dbCompatibilityLevel)
			{
				list.Add(objectType);
				xElement.Add(GenerateDiscoverRequest(objectTypeInformation.DiscoverSchemaName, dbName));
			}
		}
		objectTypes = list.ToArray();
		return xElement;
	}

	private static XElement GenerateDiscoverRequest(string schemaName, string dbName)
	{
		XElement content = new XElement(XmlaConstants.XNS.ana + "RestrictionList", new XElement(XmlaConstants.XNS.ana + "DatabaseName", dbName));
		return new XElement(XmlaConstants.XNS.ana + "Discover", new XElement(XmlaConstants.XNS.ana + "RequestType", schemaName), new XElement(XmlaConstants.XNS.ana + "Restrictions", content), new XElement(XmlaConstants.XNS.ana + "Properties", new XElement(XmlaConstants.XNS.ana + "PropertyList")));
	}

	internal static DataSet DiscoverModelDataset(Database db, out ObjectType[] objectTypes, out string dbNameForUsedDiscover)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		dbNameForUsedDiscover = db.NameOnServer ?? ((NamedComponent)db).Name;
		XElement xElement = GenerateDiscoverBatch(db.CompatibilityLevel, dbNameForUsedDiscover, out objectTypes);
		DataSet dataSet = new DataSet();
		XmlaResultCollection val2 = default(XmlaResultCollection);
		AmoDataReader val = db.Parent.ExecuteReader(xElement.ToString(), ref val2, (IDictionary)null, true);
		try
		{
			if (val2 != null && val2.ContainsErrors)
			{
				throw new OperationException(TomSR.Exception_DiscoverModelFailed(val2.GetAggregatedMessage()));
			}
			if (val != null)
			{
				AmoDataAdapter val3 = new AmoDataAdapter(val);
				((DataAdapter)(object)val3).Fill(dataSet);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return dataSet;
	}

	internal static Model DiscoverModel(Database db)
	{
		ObjectType[] array;
		string dbNameForUsedDiscover;
		DataSet dataSet = DiscoverModelDataset(db, out array, out dbNameForUsedDiscover);
		DataTable dataTable = dataSet.Tables["Model"];
		if (dataTable == null || dataTable.Rows.Count == 0)
		{
			throw new TomException(TomSR.Exception_DiscoverModelFailedBadDb(dbNameForUsedDiscover));
		}
		Utils.Verify(dataTable.Rows[0]["Culture"] != null, "Culture can not be null for Model table");
		Utils.Verify(dataTable.Rows[0]["Collation"] != null, "Collation can not be null for Model table");
		string culture = dataTable.Rows[0]["Culture"].ToString();
		string collation = dataTable.Rows[0]["Collation"].ToString();
		Dictionary<ObjectId, MetadataObject> objectMap;
		return LoadModelFromSchema(dataSet, array, out objectMap, GetStringComparer(culture, collation));
	}

	internal static StringComparerInfo GetStringComparer(string culture, string collation)
	{
		bool ignoreCase = true;
		if (collation != null)
		{
			ignoreCase = !collation.Contains("_CS_") && !collation.EndsWith("_CS");
		}
		CultureInfo cultureInfo = ((culture == null) ? CultureInfo.CurrentCulture : CultureInfo.CreateSpecificCulture(culture));
		return new StringComparerInfo(cultureInfo, ignoreCase);
	}

	internal static Model LoadModelFromSchema(DataSet schema, ObjectType[] objectTypes, out Dictionary<ObjectId, MetadataObject> objectMap, StringComparerInfo comparerInfo)
	{
		List<MetadataObject> list = LoadObjectsFromSchema(schema, objectTypes, out objectMap, comparerInfo);
		Utils.Verify(list.Count > 0, "Because Model must exist on Server, we expect positive 'roots.Count' value");
		List<Model> list2 = new List<Model>(from o in list
			where o is Model
			select (Model)o);
		Utils.Verify(list2.Count == 1, "Expected a single toplevel Model object, got {0}", (list2.Count == 0) ? "none" : "more than one");
		return list2[0];
	}

	internal static List<MetadataObject> LoadObjectsFromSchema(DataSet schema, ObjectType[] types, out Dictionary<ObjectId, MetadataObject> objectMap, StringComparerInfo comparerInfo)
	{
		objectMap = new Dictionary<ObjectId, MetadataObject>();
		for (int i = 0; i < schema.Tables.Count; i++)
		{
			ObjectType objectType = ((types != null) ? types[i] : ((ObjectType)(i + 1)));
			DataTable dataTable = schema.Tables[i];
			LoadDataTable(objectType, dataTable, objectMap, comparerInfo);
			if (objectType == ObjectType.Model && dataTable.Rows.Count > 0)
			{
				Model model = (Model)objectMap[ObjectId.Model];
				model.Version = GetVersionFromDataTable(dataTable);
			}
		}
		List<MetadataObject> list = new List<MetadataObject>();
		foreach (KeyValuePair<ObjectId, MetadataObject> item in objectMap)
		{
			item.Value.ResolveLinks(objectMap, throwIfCantResolve: true);
			if (item.Value.Parent == null)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	private static long GetVersionFromDataTable(DataTable tbl)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (tbl.Rows.Count == 0)
		{
			return 0L;
		}
		if (!tbl.Columns.Contains("Version"))
		{
			throw new ResponseFormatException(TomSR.Exception_NoVersionColumnInRowset);
		}
		System.Data.DataColumn dataColumn = tbl.Columns["Version"];
		object obj = tbl.Rows[0].ItemArray[dataColumn.Ordinal];
		Utils.Verify(obj is long);
		return (long)obj;
	}

	internal static void LoadImpactFromSchema(DataSet schema, ServerImpact serverImpact, StringComparerInfo comparerInfo)
	{
		foreach (DataTable table in schema.Tables)
		{
			LoadImpactFromTable(table, serverImpact, comparerInfo);
		}
	}

	private static void LoadImpactFromTable(DataTable tbl, ServerImpact serverImpact, StringComparerInfo comparerInfo)
	{
		if (Utils.EnumTryParse<ObjectType>(tbl.TableName, out var result))
		{
			LoadImpactTable(result, tbl, serverImpact, comparerInfo);
		}
	}

	private static void LoadImpactTable(ObjectType objectType, DataTable tbl, ServerImpact impact, StringComparerInfo comparerInfo)
	{
		RowsetPropertyReader rowsetPropertyReader = new RowsetPropertyReader();
		foreach (DataRow row in tbl.Rows)
		{
			rowsetPropertyReader.SetDataDow(row);
			LoadImpactRow(objectType, rowsetPropertyReader, impact, comparerInfo);
		}
	}

	private static void LoadImpactRow(ObjectType objectType, RowsetPropertyReader rowsetPropReader, ServerImpact serverImpact, StringComparerInfo comparerInfo)
	{
		ServerImpactType serverImpactType = ImpactTypeFromRow(rowsetPropReader.Row);
		switch (serverImpactType)
		{
		case ServerImpactType.Deleted:
		{
			ObjectId item = ObjectIdFromRow(rowsetPropReader.Row);
			serverImpact.DeletedObjectIds.Add(item);
			break;
		}
		case ServerImpactType.Modified:
		{
			MetadataObject metadataObject = ObjectFactory.CreateObjectFromRowset(objectType, rowsetPropReader, comparerInfo);
			metadataObject.ReadAllBodyProperties(rowsetPropReader);
			serverImpact.AffectedObjects.Add(metadataObject);
			break;
		}
		default:
			throw Utils.CreateOopsException("Unknown impact type '{0}'", serverImpactType.ToString());
		}
	}

	private static ServerImpactType ImpactTypeFromRow(DataRow row)
	{
		int columnIndex = row.Table.Columns.IndexOf("ImpactType");
		object obj = row[columnIndex];
		if (!(obj is DBNull))
		{
			return (ServerImpactType)(int)obj;
		}
		return ServerImpactType.Modified;
	}

	private static ObjectId ObjectIdFromRow(DataRow row)
	{
		int columnIndex = row.Table.Columns.IndexOf("ID");
		object obj = row[columnIndex];
		return ObjectId.FromUInt64((ulong)obj);
	}

	private static void LoadDataTable(ObjectType objectType, DataTable table, Dictionary<ObjectId, MetadataObject> objectMap, StringComparerInfo comparerInfo)
	{
		if (table.Rows.Count == 0)
		{
			return;
		}
		RowsetPropertyReader rowsetPropertyReader = new RowsetPropertyReader();
		foreach (DataRow row in table.Rows)
		{
			rowsetPropertyReader.SetDataDow(row);
			MetadataObject metadataObject = ObjectFactory.CreateObjectFromRowset(objectType, rowsetPropertyReader, comparerInfo);
			metadataObject.ReadAllBodyProperties(rowsetPropertyReader);
			ObjectId id = metadataObject.Id;
			if (objectMap.ContainsKey(id))
			{
				throw Utils.CreateOopsException("Duplicate object ID {0}, first in {1}, another one in {2}", id, objectMap[id], metadataObject);
			}
			objectMap.Add(id, metadataObject);
		}
	}

	internal static XElement GetBatchElement(bool isTransactional)
	{
		return new XElement(XmlaConstants.XNS.ddl + "Batch", new XAttribute("Transaction", isTransactional ? "true" : "false"));
	}

	internal static string FormatBatchWithCommands(IEnumerable<string> commands, bool isTransactional)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, new XmlWriterSettings
		{
			Indent = true,
			ConformanceLevel = ConformanceLevel.Fragment
		}))
		{
			xmlWriter.WriteStartElement("Batch", "http://schemas.microsoft.com/analysisservices/2003/engine");
			xmlWriter.WriteAttributeString("Transaction", XmlConvert.ToString(isTransactional));
			foreach (string command in commands)
			{
				xmlWriter.WriteRaw(command);
			}
			xmlWriter.WriteEndElement();
		}
		return stringBuilder.ToString();
	}

	internal static XElement FormatCreate(string databaseId, int dbCompatibilityLevel, IEnumerable<MetadataObject> newObjects, WriteOptions writeOptions)
	{
		XElement xElement = new XElement(GetDDLRequestElement(DDLType.Create));
		xElement.Add(GetDatabaseIDElement(databaseId));
		DdlPropertyWriter ddlPropertyWriter = new DdlPropertyWriter();
		Dictionary<ObjectType, List<MetadataObject>> dictionary = (from obj in newObjects
			where !ObjectTreeHelper.IsInferredObject(obj)
			group obj by obj.ObjectType).ToDictionary((IGrouping<ObjectType, MetadataObject> g) => g.Key, (IGrouping<ObjectType, MetadataObject> g) => g.ToList());
		List<ObjectType> list = dictionary.Keys.ToList();
		list.Sort((ObjectType t1, ObjectType t2) => ObjectTreeHelper.GetObjectTypeTopologicalOrder(t1) - ObjectTreeHelper.GetObjectTypeTopologicalOrder(t2));
		foreach (ObjectType item in list)
		{
			XElement objectTypeContainerElement = GetObjectTypeContainerElement(item);
			xElement.Add(objectTypeContainerElement);
			IObjectRowsetSchema objectRowsetSchema = DdlUtils.FormatSchema(item, DDLRowsetType.Create, dbCompatibilityLevel);
			objectTypeContainerElement.Add(new XElement(objectRowsetSchema.XmlSchema));
			foreach (MetadataObject item2 in dictionary[item])
			{
				XElement xElement2 = CreateRowElement();
				ddlPropertyWriter.SetParentElement(xElement2);
				ddlPropertyWriter.SetSchema(objectRowsetSchema);
				ddlPropertyWriter.BeginWrite();
				item2.WriteAllBodyProperties(ddlPropertyWriter, writeOptions, dbCompatibilityLevel);
				ddlPropertyWriter.EndWrite();
				objectTypeContainerElement.Add(xElement2);
				ddlPropertyWriter.SetParentElement(null);
			}
		}
		return xElement;
	}

	internal static XElement FormatAlter(string databaseId, int dbCompatibilityLevel, IEnumerable<PropertyChangeEntry> propChanges)
	{
		XElement xElement = new XElement(GetDDLRequestElement(DDLType.Alter));
		xElement.Add(GetDatabaseIDElement(databaseId));
		foreach (PropertyChangeEntry item in propChanges.Where((PropertyChangeEntry p) => p.IsUserProperty))
		{
			ValidationUtil.ValidatePropertyChange(item);
		}
		Dictionary<ObjectType, Dictionary<MetadataObject, List<PropertyChangeEntry>>> dictionary = (from p in propChanges
			where p.IsDDLProperty && !p.IsReadOnlyProperty
			group p by p.Object.ObjectType).ToDictionary((IGrouping<ObjectType, PropertyChangeEntry> g) => g.Key, (IGrouping<ObjectType, PropertyChangeEntry> g) => (from p in g
			group p by p.Object).ToDictionary((IGrouping<MetadataObject, PropertyChangeEntry> grouping) => grouping.Key, (IGrouping<MetadataObject, PropertyChangeEntry> source) => source.ToList()));
		DdlPropertyWriter ddlPropertyWriter = new DdlPropertyWriter();
		foreach (ObjectType key in dictionary.Keys)
		{
			XElement objectTypeContainerElement = GetObjectTypeContainerElement(key);
			xElement.Add(objectTypeContainerElement);
			IObjectRowsetSchema objectRowsetSchema = DdlUtils.FormatSchema(key, DDLRowsetType.Alter, dbCompatibilityLevel);
			objectTypeContainerElement.Add(new XElement(objectRowsetSchema.XmlSchema));
			foreach (MetadataObject key2 in dictionary[key].Keys)
			{
				XElement xElement2 = CreateRowElement();
				ddlPropertyWriter.SetParentElement(xElement2);
				ddlPropertyWriter.SetSchema(objectRowsetSchema);
				ddlPropertyWriter.BeginWrite();
				MetadataObject.WriteObjectId(ddlPropertyWriter, "ID", key2);
				foreach (PropertyChangeEntry item2 in dictionary[key][key2])
				{
					((IPropertyWriter)ddlPropertyWriter).WriteProperty(item2.PropertyName, item2.PropertyType, item2.NewValue);
				}
				ddlPropertyWriter.EndWrite();
				objectTypeContainerElement.Add(xElement2);
			}
		}
		return xElement;
	}

	internal static XElement FormatAlterSingleObject(string databaseId, int dbCompatibilityLevel, MetadataObject obj)
	{
		XElement xElement = new XElement(GetDDLRequestElement(DDLType.Alter));
		xElement.Add(GetDatabaseIDElement(databaseId));
		DdlPropertyWriter ddlPropertyWriter = new DdlPropertyWriter();
		ObjectType objectType = obj.ObjectType;
		XElement objectTypeContainerElement = GetObjectTypeContainerElement(objectType);
		xElement.Add(objectTypeContainerElement);
		IObjectRowsetSchema objectRowsetSchema = DdlUtils.FormatSchema(objectType, DDLRowsetType.Alter, dbCompatibilityLevel);
		objectTypeContainerElement.Add(new XElement(objectRowsetSchema.XmlSchema));
		XElement xElement2 = CreateRowElement();
		ddlPropertyWriter.SetParentElement(xElement2);
		ddlPropertyWriter.SetSchema(objectRowsetSchema);
		ddlPropertyWriter.BeginWrite();
		obj.WriteAllBodyProperties(ddlPropertyWriter, WriteOptions.Default, dbCompatibilityLevel);
		ddlPropertyWriter.EndWrite();
		objectTypeContainerElement.Add(xElement2);
		ddlPropertyWriter.SetParentElement(null);
		return xElement;
	}

	internal static XElement FormatDelete(string databaseId, int dbCompatibilityLevel, IEnumerable<MetadataObject> deletedObjects)
	{
		XElement xElement = new XElement(GetDDLRequestElement(DDLType.Delete));
		xElement.Add(GetDatabaseIDElement(databaseId));
		DdlPropertyWriter ddlPropertyWriter = new DdlPropertyWriter();
		Dictionary<ObjectType, List<MetadataObject>> dictionary = (from obj in deletedObjects
			where !ObjectTreeHelper.IsInferredObject(obj)
			group obj by obj.ObjectType).ToDictionary((IGrouping<ObjectType, MetadataObject> g) => g.Key, (IGrouping<ObjectType, MetadataObject> g) => g.ToList());
		foreach (ObjectType key in dictionary.Keys)
		{
			XElement objectTypeContainerElement = GetObjectTypeContainerElement(key);
			xElement.Add(objectTypeContainerElement);
			IObjectRowsetSchema objectRowsetSchema = DdlUtils.FormatSchema(key, DDLRowsetType.Delete, dbCompatibilityLevel);
			objectTypeContainerElement.Add(new XElement(objectRowsetSchema.XmlSchema));
			foreach (MetadataObject item in dictionary[key])
			{
				XElement xElement2 = CreateRowElement();
				ddlPropertyWriter.SetParentElement(xElement2);
				ddlPropertyWriter.SetSchema(objectRowsetSchema);
				ddlPropertyWriter.BeginWrite();
				MetadataObject.WriteObjectId(ddlPropertyWriter, "ID", item);
				ddlPropertyWriter.EndWrite();
				objectTypeContainerElement.Add(xElement2);
			}
		}
		return xElement;
	}

	internal static XElement FormatMergePartitions(string databaseId, int dbCompatibilityLevel, MetadataObject objToMergePartitions)
	{
		Partition partition = (Partition)objToMergePartitions;
		IEnumerable<Partition> mergePartitionSources = objToMergePartitions.MergePartitionSources;
		XElement xElement = new XElement(GetDDLRequestElement(DDLType.MergePartitions));
		xElement.Add(GetDatabaseIDElement(databaseId));
		xElement.Add(GetTableNameElement(partition.Table.Name));
		xElement.Add(GetPartitionNameElement(partition.Name));
		DdlPropertyWriter ddlPropertyWriter = new DdlPropertyWriter();
		XElement objectTypeContainerElement = GetObjectTypeContainerElement(partition.ObjectType);
		xElement.Add(objectTypeContainerElement);
		IObjectRowsetSchema objectRowsetSchema = DdlUtils.FormatSchema(partition.ObjectType, DDLRowsetType.MergePartitions, dbCompatibilityLevel);
		objectTypeContainerElement.Add(new XElement(objectRowsetSchema.XmlSchema));
		foreach (Partition item in mergePartitionSources)
		{
			XElement xElement2 = CreateRowElement();
			ddlPropertyWriter.SetParentElement(xElement2);
			ddlPropertyWriter.SetSchema(objectRowsetSchema);
			ddlPropertyWriter.BeginWrite();
			((IPropertyWriter)ddlPropertyWriter).WriteProperty("ID", typeof(MetadataObject), (object)item);
			ddlPropertyWriter.EndWrite();
			objectTypeContainerElement.Add(xElement2);
			ddlPropertyWriter.SetParentElement(null);
		}
		return xElement;
	}

	internal static XElement FormatRename(string databaseId, int dbCompatibilityLevel, IEnumerable<MetadataObject> renamedObjects)
	{
		XElement xElement = new XElement(GetDDLRequestElement(DDLType.Rename));
		xElement.Add(GetDatabaseIDElement(databaseId));
		Dictionary<ObjectType, List<MetadataObject>> dictionary = (from obj in renamedObjects
			group obj by obj.ObjectType).ToDictionary((IGrouping<ObjectType, MetadataObject> g) => g.Key, (IGrouping<ObjectType, MetadataObject> g) => g.ToList());
		DdlPropertyWriter ddlPropertyWriter = new DdlPropertyWriter();
		foreach (ObjectType key in dictionary.Keys)
		{
			XElement objectTypeContainerElement = GetObjectTypeContainerElement(key);
			xElement.Add(objectTypeContainerElement);
			IObjectRowsetSchema objectRowsetSchema = DdlUtils.FormatSchema(key, DDLRowsetType.Rename, dbCompatibilityLevel);
			objectTypeContainerElement.Add(new XElement(objectRowsetSchema.XmlSchema));
			foreach (MetadataObject item in dictionary[key])
			{
				NamedMetadataObject namedMetadataObject = (NamedMetadataObject)item;
				XElement xElement2 = CreateRowElement();
				ddlPropertyWriter.SetParentElement(xElement2);
				ddlPropertyWriter.SetSchema(objectRowsetSchema);
				ddlPropertyWriter.BeginWrite();
				((IPropertyWriter)ddlPropertyWriter).WriteProperty("ID", typeof(MetadataObject), (object)item);
				((IPropertyWriter)ddlPropertyWriter).WriteProperty(Utils.GetNamePropertyForObjectType(item.ObjectType), typeof(string), (object)namedMetadataObject.Name);
				ddlPropertyWriter.EndWrite();
				objectTypeContainerElement.Add(xElement2);
				ddlPropertyWriter.SetParentElement(null);
			}
		}
		return xElement;
	}

	internal static XElement FormatRefresh(string databaseId, int dbCompatibilityLevel, IEnumerable<MetadataObject> objectsToRefresh, int maxParallelism)
	{
		XElement xElement = new XElement(GetDDLRequestElement(DDLType.Refresh));
		xElement.Add(GetDatabaseIDElement(databaseId));
		if (maxParallelism > 0)
		{
			xElement.Add(GetMaxParallelismElement(maxParallelism));
		}
		Dictionary<ObjectType, List<MetadataObject>> dictionary = (from obj in objectsToRefresh
			group obj by obj.ObjectType).ToDictionary((IGrouping<ObjectType, MetadataObject> g) => g.Key, (IGrouping<ObjectType, MetadataObject> g) => g.ToList());
		DdlPropertyWriter ddlPropertyWriter = new DdlPropertyWriter();
		foreach (ObjectType key in dictionary.Keys)
		{
			XElement objectTypeContainerElement = GetObjectTypeContainerElement(key);
			xElement.Add(objectTypeContainerElement);
			IObjectRowsetSchema objectRowsetSchema = DdlUtils.FormatSchema(key, DDLRowsetType.Refresh, dbCompatibilityLevel);
			objectTypeContainerElement.Add(new XElement(objectRowsetSchema.XmlSchema));
			foreach (MetadataObject item in dictionary[key])
			{
				foreach (RefreshType item2 in Utils.ConvertRefreshMaskToType(item.RequestedRefreshMask))
				{
					XElement xElement2 = CreateRowElement();
					ddlPropertyWriter.SetParentElement(xElement2);
					ddlPropertyWriter.SetSchema(objectRowsetSchema);
					ddlPropertyWriter.BeginWrite();
					if (item.ObjectType != ObjectType.Model)
					{
						((IPropertyWriter)ddlPropertyWriter).WriteProperty("ID", typeof(MetadataObject), (object)item);
					}
					((IPropertyWriter)ddlPropertyWriter).WriteProperty("RefreshType", typeof(RefreshType), (object)item2);
					ddlPropertyWriter.EndWrite();
					objectTypeContainerElement.Add(xElement2);
					ddlPropertyWriter.SetParentElement(null);
				}
			}
		}
		IEnumerable<OverrideCollection> overrides = objectsToRefresh.Where((MetadataObject o) => o.Overrides != null).SelectMany((MetadataObject o) => o.Overrides).Distinct();
		FormatOolBindings(xElement, dbCompatibilityLevel, overrides);
		return xElement;
	}

	private static void FormatOolBindings(XElement refreshElem, int dbCompatibilityLevel, IEnumerable<OverrideCollection> overrides)
	{
		if (!overrides.Any())
		{
			return;
		}
		XElement xElement = new XElement(XmlaConstants.XNS.tmddl + "Bindings");
		foreach (OverrideCollection @override in overrides)
		{
			xElement.Add(FormatOolBinding(dbCompatibilityLevel, @override));
		}
		refreshElem.Add(xElement);
	}

	private static XElement FormatOolBinding(int dbCompatibilityLevel, OverrideCollection overrideCollection)
	{
		Utils.Verify(overrideCollection != null);
		Utils.Verify(overrideCollection.Scope != null);
		XElement xElement = new XElement(XmlaConstants.XNS.tmddl + "Binding");
		FormatOolBindingTarget(xElement, overrideCollection.Scope);
		if (overrideCollection.DataSources.Any())
		{
			xElement.Add(FormatOolObjectCollection(ObjectType.DataSource, dbCompatibilityLevel, overrideCollection.DataSources.Cast<IObjectOverride>()));
		}
		if (overrideCollection.Columns.Any())
		{
			xElement.Add(FormatOolObjectCollection(ObjectType.Column, dbCompatibilityLevel, overrideCollection.Columns.Cast<IObjectOverride>()));
		}
		if (overrideCollection.Partitions.Any())
		{
			xElement.Add(FormatOolObjectCollection(ObjectType.Partition, dbCompatibilityLevel, overrideCollection.Partitions.Cast<IObjectOverride>()));
		}
		return xElement;
	}

	private static void FormatOolBindingTarget(XElement bindingElem, MetadataObject targetObj)
	{
		if (!targetObj.Id.IsNull)
		{
			bindingElem.Add(new XElement(XmlaConstants.XNS.tmddl + "ObjectID", targetObj.Id));
			return;
		}
		switch (targetObj.ObjectType)
		{
		case ObjectType.Partition:
		{
			Partition partition = (Partition)targetObj;
			Utils.Verify(partition.Table != null);
			bindingElem.Add(new XElement(XmlaConstants.XNS.tmddl + "TableName", partition.Table.Name), new XElement(XmlaConstants.XNS.tmddl + "PartitionName", partition.Name));
			break;
		}
		case ObjectType.Table:
		{
			Table table = (Table)targetObj;
			bindingElem.Add(new XElement(XmlaConstants.XNS.tmddl + "TableName", table.Name));
			break;
		}
		default:
			throw Utils.CreateOopsException("Object '{0}' cannot be a target of out-of-line bindings. This must be validated earlier.", targetObj.ObjectType.ToString());
		case ObjectType.Model:
			break;
		}
	}

	private static XElement FormatOolObjectCollection(ObjectType objectType, int dbCompatibilityLevel, IEnumerable<IObjectOverride> overrideObjects)
	{
		DdlPropertyWriter ddlPropertyWriter = new DdlPropertyWriter();
		XElement objectTypeContainerElement = GetObjectTypeContainerElement(objectType);
		IObjectRowsetSchema objectRowsetSchema = DdlUtils.FormatSchema(objectType, DDLRowsetType.Bindings, dbCompatibilityLevel);
		objectTypeContainerElement.Add(new XElement(objectRowsetSchema.XmlSchema));
		foreach (IObjectOverride overrideObject in overrideObjects)
		{
			Utils.Verify(overrideObject.ObjectType == objectType);
			XElement xElement = CreateRowElement();
			ddlPropertyWriter.SetParentElement(xElement);
			ddlPropertyWriter.SetSchema(objectRowsetSchema);
			ddlPropertyWriter.BeginWrite();
			MetadataObject originalObject = overrideObject.OriginalObject;
			Utils.Verify(originalObject != null);
			MetadataObject.WriteObjectId(ddlPropertyWriter, "ID", originalObject);
			MetadataObject replacementObject = overrideObject.ReplacementObject;
			Utils.Verify(replacementObject != null);
			replacementObject.WriteAllBodyProperties(ddlPropertyWriter, WriteOptions.Default, dbCompatibilityLevel);
			ddlPropertyWriter.EndWrite();
			objectTypeContainerElement.Add(xElement);
			ddlPropertyWriter.SetParentElement(null);
		}
		return objectTypeContainerElement;
	}

	private static XElement FormatSequencePoint(string databaseId)
	{
		return new XElement(GetDDLRequestElement(DDLType.SequencePoint), new XElement(XmlaConstants.XNS.tmddl + "DatabaseID", databaseId));
	}

	internal static XElement FormatUpgrade(string databaseId, int dbCompatibilityLevel, IEnumerable<MetadataObject> newObjects, WriteOptions writeOptions)
	{
		XElement xElement = new XElement(GetDDLRequestElement(DDLType.Upgrade));
		xElement.Add(GetDatabaseIDElement(databaseId));
		DdlPropertyWriter ddlPropertyWriter = new DdlPropertyWriter();
		Dictionary<ObjectType, List<MetadataObject>> dictionary = (from obj in newObjects
			where !ObjectTreeHelper.IsInferredObject(obj)
			group obj by obj.ObjectType).ToDictionary((IGrouping<ObjectType, MetadataObject> g) => g.Key, (IGrouping<ObjectType, MetadataObject> g) => g.ToList());
		List<ObjectType> list = dictionary.Keys.ToList();
		list.Sort((ObjectType t1, ObjectType t2) => ObjectTreeHelper.GetObjectTypeTopologicalOrder(t1) - ObjectTreeHelper.GetObjectTypeTopologicalOrder(t2));
		foreach (ObjectType item in list)
		{
			XElement objectTypeContainerElement = GetObjectTypeContainerElement(item);
			xElement.Add(objectTypeContainerElement);
			IObjectRowsetSchema objectRowsetSchema = DdlUtils.FormatSchema(item, DDLRowsetType.Create, dbCompatibilityLevel);
			objectTypeContainerElement.Add(new XElement(objectRowsetSchema.XmlSchema));
			foreach (MetadataObject item2 in dictionary[item])
			{
				XElement xElement2 = CreateRowElement();
				ddlPropertyWriter.SetParentElement(xElement2);
				ddlPropertyWriter.SetSchema(objectRowsetSchema);
				ddlPropertyWriter.BeginWrite();
				item2.WriteAllBodyProperties(ddlPropertyWriter, writeOptions, dbCompatibilityLevel);
				ddlPropertyWriter.EndWrite();
				objectTypeContainerElement.Add(xElement2);
				ddlPropertyWriter.SetParentElement(null);
			}
		}
		return xElement;
	}

	internal static IEnumerable<XElement> GetTabularRequests(string databaseId, int dbCompatibilityLevel, ObjectChangelist changelist, SaveOptions saveOptions, WriteOptions writeOptions = WriteOptions.Default)
	{
		bool triggerSequencePoint = false;
		if ((saveOptions.SaveFlags & SaveFlags.ForceValidation) == SaveFlags.ForceValidation)
		{
			triggerSequencePoint = true;
		}
		if (!changelist.IsEmpty && (saveOptions.SaveFlags & SaveFlags.DelayValidation) != SaveFlags.DelayValidation)
		{
			triggerSequencePoint = true;
		}
		if (changelist.PropChanges.Where((PropertyChangeEntry p) => p.Object.ObjectType == ObjectType.Model).Any())
		{
			yield return FormatAlter(databaseId, dbCompatibilityLevel, changelist.PropChanges.Where((PropertyChangeEntry p) => p.Object.ObjectType == ObjectType.Model));
		}
		if (changelist.RemovedSubtreeRoots.Count > 0)
		{
			yield return FormatDelete(databaseId, dbCompatibilityLevel, changelist.RemovedSubtreeRoots);
		}
		if (changelist.AddedObjects.Count > 0)
		{
			yield return FormatCreate(databaseId, dbCompatibilityLevel, changelist.AddedObjects, writeOptions);
		}
		if (changelist.PropChanges.Where((PropertyChangeEntry p) => p.Object.ObjectType != ObjectType.Model).Any())
		{
			yield return FormatAlter(databaseId, dbCompatibilityLevel, changelist.PropChanges.Where((PropertyChangeEntry p) => p.Object.ObjectType != ObjectType.Model));
		}
		if (changelist.RefreshObjects.Count > 0)
		{
			yield return FormatRefresh(databaseId, dbCompatibilityLevel, changelist.RefreshObjects, saveOptions.MaxParallelism);
		}
		if (changelist.PartitionMergedObjects.Count > 0)
		{
			foreach (MetadataObject obj in changelist.PartitionMergedObjects)
			{
				yield return FormatMergePartitions(databaseId, dbCompatibilityLevel, obj);
			}
		}
		if (changelist.RenamedObjects.Count > 0)
		{
			yield return FormatRename(databaseId, dbCompatibilityLevel, changelist.RenamedObjects.Cast<MetadataObject>());
		}
		if (triggerSequencePoint)
		{
			yield return FormatSequencePoint(databaseId);
		}
	}

	internal static void AddProperty(XElement row, string name, string value)
	{
		row.Add(new XElement(XmlaConstants.XNS.rst + name, value));
	}

	private static XElement GetObjectTypeContainerElement(ObjectType type)
	{
		if (!objectTypeToInfoMap.TryGetValue(type, out var value))
		{
			throw Utils.CreateOopsException("Can't send Create/Alter/Delete requests for objects of type '{0}'. No matching container element found.", type);
		}
		return new XElement(XmlaConstants.XNS.tmddl + value.XmlElementName);
	}

	private static XName GetDDLRequestElement(DDLType ddlType)
	{
		return ddlType switch
		{
			DDLType.Create => XmlaConstants.DDLConstants.Create, 
			DDLType.Alter => XmlaConstants.DDLConstants.Alter, 
			DDLType.Delete => XmlaConstants.DDLConstants.Delete, 
			DDLType.Refresh => XmlaConstants.DDLConstants.Refresh, 
			DDLType.Rename => XmlaConstants.DDLConstants.Rename, 
			DDLType.SequencePoint => XmlaConstants.DDLConstants.SequencePoint, 
			DDLType.Upgrade => XmlaConstants.DDLConstants.Upgrade, 
			DDLType.MergePartitions => XmlaConstants.DDLConstants.MergePartitions, 
			_ => throw Utils.CreateOopsException("Unknown ddl request type {0}", ddlType), 
		};
	}

	private static XElement CreateRowElement()
	{
		return new XElement(XmlaConstants.XNS.rst + "row");
	}

	private static XElement GetDatabaseIDElement(string databaseId)
	{
		return new XElement(XmlaConstants.XNS.tmddl + "DatabaseID", databaseId);
	}

	private static XElement GetTableNameElement(string tableName)
	{
		return new XElement(XmlaConstants.XNS.tmddl + "TableName", tableName);
	}

	private static XElement GetPartitionNameElement(string partitionName)
	{
		return new XElement(XmlaConstants.XNS.tmddl + "PartitionName", partitionName);
	}

	private static XElement GetMaxParallelismElement(int maxParallelism)
	{
		return new XElement(XmlaConstants.XNS.tmddl + "MaxParallelism", maxParallelism.ToString());
	}
}
