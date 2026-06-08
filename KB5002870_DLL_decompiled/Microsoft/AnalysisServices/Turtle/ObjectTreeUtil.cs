using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.AnalysisServices.Turtle;

public static class ObjectTreeUtil
{
	public class TypeComparer
	{
		private static ObjectType[] predefinedOrder;

		private static int[] order;

		static TypeComparer()
		{
			predefinedOrder = new ObjectType[41]
			{
				ObjectType.Null,
				ObjectType.Model,
				ObjectType.DataSource,
				ObjectType.Table,
				ObjectType.Partition,
				ObjectType.Measure,
				ObjectType.Column,
				ObjectType.Relationship,
				ObjectType.AttributeHierarchy,
				ObjectType.Hierarchy,
				ObjectType.Level,
				ObjectType.KPI,
				ObjectType.Culture,
				ObjectType.ObjectTranslation,
				ObjectType.Annotation,
				ObjectType.LinguisticMetadata,
				ObjectType.TableStorage,
				ObjectType.ColumnStorage,
				ObjectType.PartitionStorage,
				ObjectType.SegmentMapStorage,
				ObjectType.DictionaryStorage,
				ObjectType.ColumnPartitionStorage,
				ObjectType.SegmentStorage,
				ObjectType.RelationshipStorage,
				ObjectType.RelationshipIndexStorage,
				ObjectType.AttributeHierarchyStorage,
				ObjectType.HierarchyStorage,
				ObjectType.StorageFolder,
				ObjectType.StorageFile,
				ObjectType.Perspective,
				ObjectType.PerspectiveTable,
				ObjectType.PerspectiveColumn,
				ObjectType.PerspectiveHierarchy,
				ObjectType.PerspectiveMeasure,
				ObjectType.PerspectiveSet,
				ObjectType.Role,
				ObjectType.RoleMembership,
				ObjectType.TablePermission,
				ObjectType.Variation,
				ObjectType.Set,
				ObjectType.ExtendedMetadata
			};
			order = null;
			int[] array = new int[41];
			int num = 0;
			for (int i = 0; i < predefinedOrder.Length; i++)
			{
				array[(int)predefinedOrder[i]] = num++;
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j] == 0)
				{
					array[j] = num++;
				}
			}
			order = array;
		}

		public static int Compare(ObjectType type1, ObjectType type2)
		{
			return order[(int)type1] - order[(int)type2];
		}
	}

	private enum EngineImpactType
	{
		Modified,
		Deleted
	}

	private static void CloneObject(MetadataObject obj, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!obj.ID.IsNull);
		MetadataObject metadataObject = obj.CloneData();
		objectMap.Add(metadataObject.ID, metadataObject);
	}

	internal static Model CloneModel(Model model)
	{
		if (model == null)
		{
			return null;
		}
		Dictionary<ObjectId, MetadataObject> objectMap = new Dictionary<ObjectId, MetadataObject>();
		model.WalkTree(delegate(MetadataObject o)
		{
			CloneObject(o, objectMap);
		});
		List<MetadataObject> list = new List<MetadataObject>();
		foreach (MetadataObject value in objectMap.Values)
		{
			value.FixReferences(postLoad: true, objectMap, list);
		}
		Util.DebugVerify(list.Count == 1);
		return (Model)list[0];
	}

	internal static Dictionary<ObjectId, MetadataObject> GetObjectMap(Model model)
	{
		Dictionary<ObjectId, MetadataObject> dictionary = new Dictionary<ObjectId, MetadataObject>();
		model?.CollectObjects(dictionary);
		return dictionary;
	}

	private static void LoadImpactTable(DataTable tbl, TurtleTransactionImpact impact, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		ObjectType objectType = (ObjectType)Enum.Parse(typeof(ObjectType), tbl.TableName);
		CompatibilitySKU targetSKU = CompatibilityContext.GetTargetSKU();
		if (!Server.IncludeInternalObjects && DiscoverUtil.IsInternalObjectType(objectType))
		{
			return;
		}
		switch (objectType)
		{
		case ObjectType.Model:
			LoadImpactTable<Model>(tbl, new Model.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.DataSource:
			LoadImpactTable<DataSource>(tbl, new DataSource.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.Table:
			LoadImpactTable<Table>(tbl, new Table.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.Column:
			LoadImpactTable<Column>(tbl, new Column.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.AttributeHierarchy:
			LoadImpactTable<AttributeHierarchy>(tbl, new AttributeHierarchy.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.Partition:
			LoadImpactTable<Partition>(tbl, new Partition.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.Relationship:
			LoadImpactTable<Relationship>(tbl, new Relationship.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.Measure:
			LoadImpactTable<Measure>(tbl, new Measure.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.Hierarchy:
			LoadImpactTable<Hierarchy>(tbl, new Hierarchy.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.Level:
			LoadImpactTable<Level>(tbl, new Level.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.Annotation:
			LoadImpactTable<Annotation>(tbl, new Annotation.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.KPI:
			LoadImpactTable<KPI>(tbl, new KPI.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.Culture:
			LoadImpactTable<Culture>(tbl, new Culture.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.ObjectTranslation:
			LoadImpactTable<ObjectTranslation>(tbl, new ObjectTranslation.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.LinguisticMetadata:
			LoadImpactTable<LinguisticMetadata>(tbl, new LinguisticMetadata.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.StorageFolder:
			LoadImpactTable<StorageFolder>(tbl, new StorageFolder.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.StorageFile:
			LoadImpactTable<StorageFile>(tbl, new StorageFile.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.TableStorage:
			LoadImpactTable<TableStorage>(tbl, new TableStorage.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.ColumnStorage:
			LoadImpactTable<ColumnStorage>(tbl, new ColumnStorage.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.PartitionStorage:
			LoadImpactTable<PartitionStorage>(tbl, new PartitionStorage.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.SegmentMapStorage:
			LoadImpactTable<SegmentMapStorage>(tbl, new SegmentMapStorage.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.DictionaryStorage:
			LoadImpactTable<DictionaryStorage>(tbl, new DictionaryStorage.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.ColumnPartitionStorage:
			LoadImpactTable<ColumnPartitionStorage>(tbl, new ColumnPartitionStorage.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.SegmentStorage:
			LoadImpactTable<SegmentStorage>(tbl, new SegmentStorage.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.RelationshipStorage:
			LoadImpactTable<RelationshipStorage>(tbl, new RelationshipStorage.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.RelationshipIndexStorage:
			LoadImpactTable<RelationshipIndexStorage>(tbl, new RelationshipIndexStorage.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.AttributeHierarchyStorage:
			LoadImpactTable<AttributeHierarchyStorage>(tbl, new AttributeHierarchyStorage.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.HierarchyStorage:
			LoadImpactTable<HierarchyStorage>(tbl, new HierarchyStorage.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.Perspective:
			LoadImpactTable<Perspective>(tbl, new Perspective.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.PerspectiveTable:
			LoadImpactTable<PerspectiveTable>(tbl, new PerspectiveTable.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.PerspectiveColumn:
			LoadImpactTable<PerspectiveColumn>(tbl, new PerspectiveColumn.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.PerspectiveHierarchy:
			LoadImpactTable<PerspectiveHierarchy>(tbl, new PerspectiveHierarchy.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.PerspectiveMeasure:
			LoadImpactTable<PerspectiveMeasure>(tbl, new PerspectiveMeasure.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.Role:
			LoadImpactTable<Role>(tbl, new Role.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.RoleMembership:
			LoadImpactTable<RoleMembership>(tbl, new RoleMembership.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.TablePermission:
			LoadImpactTable<TablePermission>(tbl, new TablePermission.SchemaColumnMapper(tbl), impact, objectMap);
			break;
		case ObjectType.Variation:
			if ((targetSKU & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
			{
				LoadImpactTable<Variation>(tbl, new Variation.SchemaColumnMapper(tbl), impact, objectMap);
			}
			break;
		case ObjectType.Set:
			if ((targetSKU & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
			{
				LoadImpactTable<Set>(tbl, new Set.SchemaColumnMapper(tbl), impact, objectMap);
			}
			break;
		case ObjectType.PerspectiveSet:
			if ((targetSKU & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
			{
				LoadImpactTable<PerspectiveSet>(tbl, new PerspectiveSet.SchemaColumnMapper(tbl), impact, objectMap);
			}
			break;
		case ObjectType.ExtendedMetadata:
			if ((targetSKU & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
			{
				LoadImpactTable<ExtendedMetadata>(tbl, new ExtendedMetadata.SchemaColumnMapper(tbl), impact, objectMap);
			}
			break;
		default:
			Util.Oops("Unknown object type {0}", objectType);
			break;
		}
	}

	private static void LoadImpactTable<T>(DataTable tbl, ISchemaColumnMapper columnMapper, TurtleTransactionImpact impact, Dictionary<ObjectId, MetadataObject> objectMap) where T : MetadataObject, new()
	{
		foreach (DataRow row in tbl.Rows)
		{
			LoadImpactRow<T>(row, columnMapper, impact, objectMap);
		}
	}

	private static EngineImpactType ImpactTypeFromRow(DataRow row, int columnIndex)
	{
		object obj = row[columnIndex];
		Util.DebugVerify(obj is DBNull || obj is int);
		if (!(obj is DBNull))
		{
			return (EngineImpactType)(int)obj;
		}
		return EngineImpactType.Modified;
	}

	private static void LoadImpactRow<T>(DataRow row, ISchemaColumnMapper columnMapper, TurtleTransactionImpact impact, Dictionary<ObjectId, MetadataObject> objectMap) where T : MetadataObject, new()
	{
		ObjectId objectId = (ulong)row[columnMapper.ColumnID];
		EngineImpactType engineImpactType = ImpactTypeFromRow(row, columnMapper.ColumnImpactType);
		MetadataObject value = null;
		objectMap.TryGetValue(objectId, out value);
		if (value != null && !(value is T))
		{
			throw new Exception(string.Format("Got impact for {0} object {1}, but it's actually of type {2}", typeof(T).Name, value.GetType().Name));
		}
		switch (engineImpactType)
		{
		case EngineImpactType.Deleted:
			Util.Verify(value != null || !Server.IncludeInternalObjects, "Got impact for unknown {0} object {1}", typeof(T).Name, objectId);
			if (value != null)
			{
				HandleDeletedObject(value, impact, objectMap);
			}
			break;
		case EngineImpactType.Modified:
			if (value == null)
			{
				HandleNewObject<T>(objectId, row, columnMapper, impact, objectMap);
			}
			else
			{
				HandleModifiedObject(value, row, columnMapper, impact, objectMap);
			}
			break;
		default:
			throw new OopsException("Unknown impact type");
		}
	}

	private static void HandleNewObject<T>(ObjectId id, DataRow row, ISchemaColumnMapper columnMapper, TurtleTransactionImpact impact, Dictionary<ObjectId, MetadataObject> objectMap) where T : MetadataObject, new()
	{
		T val = new T();
		int[] columnMapping = columnMapper.ColumnMapping;
		val.Load(row, columnMapping);
		Util.DebugVerify(id == val.ID);
		if (!Server.IncludeInternalObjects && val.IsSystemObject)
		{
			return;
		}
		ObjectId objectId = ObjectId.Null;
		MetadataObject value = null;
		if (columnMapper.ColumnParentID >= 0)
		{
			objectId = (ulong)row[columnMapper.ColumnParentID];
		}
		if (!objectId.IsNull)
		{
			objectMap.TryGetValue(objectId, out value);
			if (value == null)
			{
				throw new OopsException("Got new {0} object with parent ID {1}, but such parent object does not exist", typeof(T).Name, objectId);
			}
		}
		else
		{
			Util.DebugVerify(typeof(T) == typeof(Model));
		}
		if (objectMap.ContainsKey(id))
		{
			Util.Oops("Duplicate object ID {0}, first in {1}, another one in {2}", id, objectMap[id], val);
		}
		objectMap.Add(id, val);
		impact.AllNewObjects.Add(val);
		if (value == null || !impact.AllNewObjects.Contains(value))
		{
			impact.NewSubTrees.Add(val);
		}
	}

	private static void HandleModifiedObject(MetadataObject obj, DataRow row, ISchemaColumnMapper columnMapper, TurtleTransactionImpact impact, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		MetadataObject oldObj = obj.CloneData();
		obj.ApplyImpact(row, columnMapper.ColumnMapping, out var attributeMask);
		impact.ModifiedObjects.Add(new ModificationImpactEntry(oldObj, obj, attributeMask));
	}

	private static void HandleDeletedObject(MetadataObject obj, TurtleTransactionImpact impact, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		if (!obj.IsDeleted)
		{
			impact.DeletedSubTrees.Add(new DeletedSubtreeImpactEntry(obj));
		}
		obj.isDeleted = true;
		impact.AllDeletedObjects.Add(obj);
		objectMap.Remove(obj.ID);
	}

	internal static void ApplyImpact(ref Model model, ImpactDataSet impactDataSet, out TurtleTransactionImpact impact, out Dictionary<ObjectId, MetadataObject> objectMap)
	{
		if (impactDataSet.BaseVersion == 0)
		{
			model = DiscoverUtil.LoadModelFromSchema(impactDataSet.Data, Server.IncludeInternalObjects, out objectMap, out var version);
			impact = TurtleTransactionImpact.CreateUnknown();
			Util.DebugVerify(model == null || version == impactDataSet.CurrentVersion);
			return;
		}
		impact = new TurtleTransactionImpact();
		objectMap = GetObjectMap(model);
		List<DataTable> list = new List<DataTable>();
		foreach (DataTable table in impactDataSet.Data.Tables)
		{
			list.Add(table);
		}
		list.Sort(CompareTables);
		foreach (DataTable table2 in impactDataSet.Data.Tables)
		{
			LoadImpactTable(table2, impact, objectMap);
		}
		MetadataObject value = null;
		objectMap.TryGetValue(ObjectId.Model, out value);
		if (value != null)
		{
			model = (Model)value;
			foreach (KeyValuePair<ObjectId, MetadataObject> item in objectMap)
			{
				item.Value.ShallowClearCollections();
			}
			List<MetadataObject> list2 = new List<MetadataObject>();
			foreach (MetadataObject value2 in objectMap.Values)
			{
				value2.FixReferences(postLoad: true, objectMap, list2);
			}
			Util.DebugVerify(list2.Count == 1 && list2[0] == model);
			{
				foreach (KeyValuePair<ObjectId, MetadataObject> item2 in objectMap)
				{
					item2.Value.ClearChangedFlags();
				}
				return;
			}
		}
		model = null;
		Util.DebugVerify(objectMap.Count == 0);
	}

	private static int CompareTables(DataTable tbl1, DataTable tbl2)
	{
		ObjectType type = (ObjectType)Enum.Parse(typeof(ObjectType), tbl1.TableName);
		ObjectType type2 = (ObjectType)Enum.Parse(typeof(ObjectType), tbl2.TableName);
		return TypeComparer.Compare(type, type2);
	}
}
