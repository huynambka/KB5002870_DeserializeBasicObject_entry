using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class AttributeHierarchyStorage : MetadataObject
{
	private class Data
	{
		internal HierarchySortOrder SortOrder;

		internal HierarchyOptimizationLevel OptimizationLevel;

		internal AttributeHierarchyMaterializationType MaterializationType;

		internal long ColumnPositionToData;

		internal long ColumnDataToPosition;

		internal long DistinctDataCount;

		internal int DataVersion;

		internal ParentLink<AttributeHierarchyStorage, AttributeHierarchy> AttributeHierarchyID;

		internal ChildLink<AttributeHierarchyStorage, StorageFile> StorageFileID;

		internal GenericObjectLink<AttributeHierarchyStorage, Table> SystemTableID;

		internal Data(AttributeHierarchyStorage owner)
		{
			AttributeHierarchyID = new ParentLink<AttributeHierarchyStorage, AttributeHierarchy>(owner, "AttributeHierarchyID", 1);
			StorageFileID = new ChildLink<AttributeHierarchyStorage, StorageFile>(owner, "StorageFileID", 9);
			SystemTableID = new GenericObjectLink<AttributeHierarchyStorage, Table>(owner, "SystemTableID", 10);
		}

		internal void ClearChangedFlags()
		{
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical(SortOrder, other.SortOrder))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong SortOrder: expected {0}, got {1}", SortOrder, other.SortOrder);
			}
			if (!PropertyHelper.AreValuesIdentical(OptimizationLevel, other.OptimizationLevel))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong OptimizationLevel: expected {0}, got {1}", OptimizationLevel, other.OptimizationLevel);
			}
			if (!PropertyHelper.AreValuesIdentical(MaterializationType, other.MaterializationType))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong MaterializationType: expected {0}, got {1}", MaterializationType, other.MaterializationType);
			}
			if (!PropertyHelper.AreValuesIdentical(ColumnPositionToData, other.ColumnPositionToData))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong ColumnPositionToData: expected {0}, got {1}", ColumnPositionToData, other.ColumnPositionToData);
			}
			if (!PropertyHelper.AreValuesIdentical(ColumnDataToPosition, other.ColumnDataToPosition))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong ColumnDataToPosition: expected {0}, got {1}", ColumnDataToPosition, other.ColumnDataToPosition);
			}
			if (!PropertyHelper.AreValuesIdentical(DistinctDataCount, other.DistinctDataCount))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DistinctDataCount: expected {0}, got {1}", DistinctDataCount, other.DistinctDataCount);
			}
			if (!PropertyHelper.AreValuesIdentical(DataVersion, other.DataVersion))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DataVersion: expected {0}, got {1}", DataVersion, other.DataVersion);
			}
			StorageFileID.Compare(other.StorageFileID, opts, thisObj, otherObj);
			SystemTableID.Compare(other.SystemTableID, opts, thisObj, otherObj);
		}

		internal void CopyData(Data other, bool copyIds)
		{
			SortOrder = other.SortOrder;
			OptimizationLevel = other.OptimizationLevel;
			MaterializationType = other.MaterializationType;
			ColumnPositionToData = other.ColumnPositionToData;
			ColumnDataToPosition = other.ColumnDataToPosition;
			DistinctDataCount = other.DistinctDataCount;
			DataVersion = other.DataVersion;
			if (copyIds)
			{
				AttributeHierarchyID.CopyID(other.AttributeHierarchyID);
				StorageFileID.CopyID(other.StorageFileID);
				SystemTableID.CopyID(other.SystemTableID);
			}
		}

		internal void MarkAllChanged()
		{
		}
	}

	internal enum Attribute
	{
		ID,
		AttributeHierarchyID,
		SortOrder,
		OptimizationLevel,
		MaterializationType,
		ColumnPositionToData,
		ColumnDataToPosition,
		DistinctDataCount,
		DataVersion,
		StorageFileID,
		SystemTableID
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		AttributeHierarchyID = 2,
		SortOrder = 4,
		OptimizationLevel = 8,
		MaterializationType = 0x10,
		ColumnPositionToData = 0x20,
		ColumnDataToPosition = 0x40,
		DistinctDataCount = 0x80,
		DataVersion = 0x100,
		StorageFileID = 0x200,
		SystemTableID = 0x400
	}

	internal sealed class SchemaColumnMapper : ISchemaColumnMapper
	{
		private int[] mapping;

		private int impactTypeColumn;

		private int idColumn;

		private int parentIdColumn;

		public int[] ColumnMapping => mapping;

		public int ColumnID => idColumn;

		public int ColumnParentID => parentIdColumn;

		public int ColumnImpactType => impactTypeColumn;

		public SchemaColumnMapper(DataTable tbl)
		{
			mapping = new int[11];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("AttributeHierarchyID");
			mapping[2] = tbl.Columns.IndexOf("SortOrder");
			mapping[3] = tbl.Columns.IndexOf("OptimizationLevel");
			mapping[4] = tbl.Columns.IndexOf("MaterializationType");
			mapping[5] = tbl.Columns.IndexOf("ColumnPositionToData");
			mapping[6] = tbl.Columns.IndexOf("ColumnDataToPosition");
			mapping[7] = tbl.Columns.IndexOf("DistinctDataCount");
			mapping[8] = tbl.Columns.IndexOf("DataVersion");
			mapping[9] = tbl.Columns.IndexOf("StorageFileID");
			mapping[10] = tbl.Columns.IndexOf("SystemTableID");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("AttributeHierarchyID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.AttributeHierarchyID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is AttributeHierarchy);
			_data.AttributeHierarchyID.Object = (AttributeHierarchy)value;
		}
	}

	public StorageFile StorageFile
	{
		get
		{
			return _data.StorageFileID.Object;
		}
		internal set
		{
			EnsureDatabaseModelOperation();
			_data.StorageFileID.Object = value;
		}
	}

	public AttributeHierarchy AttributeHierarchy => _data.AttributeHierarchyID.Object;

	public HierarchySortOrder SortOrder => _data.SortOrder;

	public HierarchyOptimizationLevel OptimizationLevel => _data.OptimizationLevel;

	public AttributeHierarchyMaterializationType MaterializationType => _data.MaterializationType;

	public long ColumnPositionToData => _data.ColumnPositionToData;

	public long ColumnDataToPosition => _data.ColumnDataToPosition;

	public long DistinctDataCount => _data.DistinctDataCount;

	public int DataVersion => _data.DataVersion;

	public Table SystemTable => _data.SystemTableID.Object;

	public override ObjectType ObjectType => ObjectType.AttributeHierarchyStorage;

	internal override string ClassName => "AttributeHierarchyStorage";

	internal override bool IsModified => false;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => true;

	public AttributeHierarchyStorage()
	{
		_data = new Data(this);
		_data.SortOrder = PropertyHelper.HierarchySortOrderDefaultFromXsd(-1);
		_data.OptimizationLevel = PropertyHelper.HierarchyOptimizationLevelDefaultFromXsd(-1);
		_data.MaterializationType = PropertyHelper.AttributeHierarchyMaterializationTypeDefaultFromXsd(-1);
	}

	public AttributeHierarchyStorage CloneSubTreeNoReferences()
	{
		AttributeHierarchyStorage attributeHierarchyStorage = new AttributeHierarchyStorage();
		attributeHierarchyStorage.CopyFrom(this);
		attributeHierarchyStorage.StorageFile = ((StorageFile != null) ? StorageFile.CloneSubTreeNoReferences() : null);
		return attributeHierarchyStorage;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		if (StorageFile != null)
		{
			StorageFile.WalkTree(action);
		}
	}

	internal override MetadataObject CloneData()
	{
		AttributeHierarchyStorage attributeHierarchyStorage = new AttributeHierarchyStorage();
		attributeHierarchyStorage.ID = base.ID;
		attributeHierarchyStorage._data.CopyData(_data, copyIds: true);
		return attributeHierarchyStorage;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		if (StorageFile != null)
		{
			StorageFile.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(AttributeHierarchyStorage other)
	{
		_data.CopyData(other._data, copyIds: false);
		_data.MarkAllChanged();
	}

	internal override void ClearChangedFlags()
	{
		_data.ClearChangedFlags();
		ClearRefreshRequests();
	}

	internal override void ShallowClearCollections()
	{
	}

	internal override void Update(MetadataObject otherBase, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		AttributeHierarchyStorage attributeHierarchyStorage = (AttributeHierarchyStorage)otherBase;
		base.ID = attributeHierarchyStorage.ID;
		base.IsNew = false;
		_data.CopyData(attributeHierarchyStorage._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		_data.StorageFileID.Update(attributeHierarchyStorage._data.StorageFileID, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		_data.StorageFileID.UpdateNew(objectMap);
	}

	internal override void Load(DataRow row, int[] columnMapping)
	{
		int num = columnMapping[0];
		if (num < 0)
		{
			Util.Oops("ID column is missing in the discover result");
		}
		base.ID = (ulong)row[num];
		base.IsNew = false;
		_data.AttributeHierarchyID.Load(row, columnMapping);
		int num2 = columnMapping[2];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.SortOrder = PropertyHelper.ConvertDataToHierarchySortOrder(obj);
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			if (!(obj2 is DBNull))
			{
				_data.OptimizationLevel = PropertyHelper.ConvertDataToHierarchyOptimizationLevel(obj2);
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.MaterializationType = PropertyHelper.ConvertDataToAttributeHierarchyMaterializationType(obj3);
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.ColumnPositionToData = PropertyHelper.ConvertDataToInt64(obj4);
			}
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			if (!(obj5 is DBNull))
			{
				_data.ColumnDataToPosition = PropertyHelper.ConvertDataToInt64(obj5);
			}
		}
		int num7 = columnMapping[7];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			if (!(obj6 is DBNull))
			{
				_data.DistinctDataCount = PropertyHelper.ConvertDataToInt64(obj6);
			}
		}
		int num8 = columnMapping[8];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			if (!(obj7 is DBNull))
			{
				_data.DataVersion = PropertyHelper.ConvertDataToInt32(obj7);
			}
		}
		_data.StorageFileID.Load(row, columnMapping);
		_data.SystemTableID.Load(row, columnMapping);
	}

	internal override void ApplyImpact(DataRow row, int[] columnMapping, out ulong uAttributeMask)
	{
		int num = columnMapping[0];
		if (num < 0)
		{
			Util.Oops("ID column is missing in the discover result");
		}
		Util.DebugVerify((ulong)row[0] == base.ID);
		AttributeMask attributeMask = AttributeMask.None;
		if (_data.AttributeHierarchyID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.AttributeHierarchyID;
		}
		int num2 = columnMapping[2];
		if (num2 != -1)
		{
			object obj = row[num2];
			HierarchySortOrder hierarchySortOrder = ((!(obj is DBNull)) ? PropertyHelper.ConvertDataToHierarchySortOrder(obj) : HierarchySortOrder.Ascending);
			if (!PropertyHelper.AreValuesIdentical(_data.SortOrder, hierarchySortOrder))
			{
				_data.SortOrder = hierarchySortOrder;
				attributeMask |= AttributeMask.SortOrder;
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			HierarchyOptimizationLevel hierarchyOptimizationLevel = ((!(obj2 is DBNull)) ? PropertyHelper.ConvertDataToHierarchyOptimizationLevel(obj2) : HierarchyOptimizationLevel.Full);
			if (!PropertyHelper.AreValuesIdentical(_data.OptimizationLevel, hierarchyOptimizationLevel))
			{
				_data.OptimizationLevel = hierarchyOptimizationLevel;
				attributeMask |= AttributeMask.OptimizationLevel;
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			AttributeHierarchyMaterializationType attributeHierarchyMaterializationType = ((!(obj3 is DBNull)) ? PropertyHelper.ConvertDataToAttributeHierarchyMaterializationType(obj3) : AttributeHierarchyMaterializationType.TwoColumns);
			if (!PropertyHelper.AreValuesIdentical(_data.MaterializationType, attributeHierarchyMaterializationType))
			{
				_data.MaterializationType = attributeHierarchyMaterializationType;
				attributeMask |= AttributeMask.MaterializationType;
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			long num6 = ((obj4 is DBNull) ? 0 : PropertyHelper.ConvertDataToInt64(obj4));
			if (!PropertyHelper.AreValuesIdentical(_data.ColumnPositionToData, num6))
			{
				_data.ColumnPositionToData = num6;
				attributeMask |= AttributeMask.ColumnPositionToData;
			}
		}
		int num7 = columnMapping[6];
		if (num7 != -1)
		{
			object obj5 = row[num7];
			long num8 = ((obj5 is DBNull) ? 0 : PropertyHelper.ConvertDataToInt64(obj5));
			if (!PropertyHelper.AreValuesIdentical(_data.ColumnDataToPosition, num8))
			{
				_data.ColumnDataToPosition = num8;
				attributeMask |= AttributeMask.ColumnDataToPosition;
			}
		}
		int num9 = columnMapping[7];
		if (num9 != -1)
		{
			object obj6 = row[num9];
			long num10 = ((obj6 is DBNull) ? 0 : PropertyHelper.ConvertDataToInt64(obj6));
			if (!PropertyHelper.AreValuesIdentical(_data.DistinctDataCount, num10))
			{
				_data.DistinctDataCount = num10;
				attributeMask |= AttributeMask.DistinctDataCount;
			}
		}
		int num11 = columnMapping[8];
		if (num11 != -1)
		{
			object obj7 = row[num11];
			int num12 = ((!(obj7 is DBNull)) ? PropertyHelper.ConvertDataToInt32(obj7) : 0);
			if (!PropertyHelper.AreValuesIdentical(_data.DataVersion, num12))
			{
				_data.DataVersion = num12;
				attributeMask |= AttributeMask.DataVersion;
			}
		}
		if (_data.StorageFileID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.StorageFileID;
		}
		if (_data.SystemTableID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.SystemTableID;
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if (postLoad)
		{
			_data.AttributeHierarchyID.FixReferences(objectMap);
			Parent = _data.AttributeHierarchyID.Object;
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.StorageFileID.FixReferences(objectMap);
		_data.SystemTableID.FixReferences(objectMap);
	}

	private XElement FormatCreateRequest(ScriptGenerationMode mode)
	{
		throw new InvalidOperationException("This function should not be called for storage objects");
	}

	private XElement FormatAlterRequest()
	{
		throw new InvalidOperationException("This function should not be called for storage objects");
	}

	internal override void CollectRequests(ScriptGenerationMode mode, RequestCollection requests)
	{
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		AttributeHierarchyStorage attributeHierarchyStorage = (AttributeHierarchyStorage)otherBase;
		if (Parent == null != (attributeHierarchyStorage.Parent == null))
		{
			throw new CompareSchemaException(this, attributeHierarchyStorage, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != attributeHierarchyStorage.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, attributeHierarchyStorage, "Different parent types: expected {0}, got {1}", Parent.ClassName, attributeHierarchyStorage.Parent.ClassName);
			}
			Parent.ComparePath(attributeHierarchyStorage.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		AttributeHierarchyStorage attributeHierarchyStorage = (AttributeHierarchyStorage)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != attributeHierarchyStorage.ID)
		{
			throw new CompareSchemaException(this, attributeHierarchyStorage, "Different object IDs: expected {0}, got {1}", base.ID, attributeHierarchyStorage.ID);
		}
		_data.CompareData(attributeHierarchyStorage._data, opts, this, attributeHierarchyStorage);
	}

	public override string ToString()
	{
		return $"<AttributeHierarchyStorage ID={base.ID}>";
	}
}
