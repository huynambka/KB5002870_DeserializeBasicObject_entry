using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class HierarchyStorage : MetadataObject
{
	private class Data
	{
		internal string Name;

		internal string LevelDefinition;

		internal HierarchyMaterializationType MaterializationType;

		internal HierarchyStructureType StructureType;

		internal ParentLink<HierarchyStorage, Hierarchy> HierarchyID;

		internal GenericObjectLink<HierarchyStorage, Table> SystemTableID;

		internal Data(HierarchyStorage owner)
		{
			HierarchyID = new ParentLink<HierarchyStorage, Hierarchy>(owner, "HierarchyID", 1);
			SystemTableID = new GenericObjectLink<HierarchyStorage, Table>(owner, "SystemTableID", 6);
		}

		internal void ClearChangedFlags()
		{
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical_2262436(Name, other.Name))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Name: expected {0}, got {1}", Name, other.Name);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(LevelDefinition, other.LevelDefinition))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong LevelDefinition: expected {0}, got {1}", LevelDefinition, other.LevelDefinition);
			}
			if (!PropertyHelper.AreValuesIdentical(MaterializationType, other.MaterializationType))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong MaterializationType: expected {0}, got {1}", MaterializationType, other.MaterializationType);
			}
			if (!PropertyHelper.AreValuesIdentical(StructureType, other.StructureType))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong StructureType: expected {0}, got {1}", StructureType, other.StructureType);
			}
			SystemTableID.Compare(other.SystemTableID, opts, thisObj, otherObj);
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			LevelDefinition = other.LevelDefinition;
			MaterializationType = other.MaterializationType;
			StructureType = other.StructureType;
			if (copyIds)
			{
				HierarchyID.CopyID(other.HierarchyID);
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
		HierarchyID,
		Name,
		LevelDefinition,
		MaterializationType,
		StructureType,
		SystemTableID
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		HierarchyID = 2,
		Name = 4,
		LevelDefinition = 8,
		MaterializationType = 0x10,
		StructureType = 0x20,
		SystemTableID = 0x40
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
			mapping = new int[7];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("HierarchyID");
			mapping[2] = tbl.Columns.IndexOf("Name");
			mapping[3] = tbl.Columns.IndexOf("LevelDefinition");
			mapping[4] = tbl.Columns.IndexOf("MaterializationType");
			mapping[5] = tbl.Columns.IndexOf("StructureType");
			mapping[6] = tbl.Columns.IndexOf("SystemTableID");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("HierarchyID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.HierarchyID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is Hierarchy);
			_data.HierarchyID.Object = (Hierarchy)value;
		}
	}

	public Hierarchy Hierarchy => _data.HierarchyID.Object;

	public string Name => _data.Name;

	public string LevelDefinition => _data.LevelDefinition;

	public HierarchyMaterializationType MaterializationType => _data.MaterializationType;

	public HierarchyStructureType StructureType => _data.StructureType;

	public Table SystemTable => _data.SystemTableID.Object;

	public override ObjectType ObjectType => ObjectType.HierarchyStorage;

	internal override string ClassName => "HierarchyStorage";

	internal override bool IsModified => false;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => true;

	public HierarchyStorage()
	{
		_data = new Data(this);
		_data.Name = "";
		_data.LevelDefinition = "";
		_data.MaterializationType = PropertyHelper.HierarchyMaterializationTypeDefaultFromXsd(-1);
		_data.StructureType = PropertyHelper.HierarchyStructureTypeDefaultFromXsd(0);
	}

	public HierarchyStorage CloneSubTreeNoReferences()
	{
		HierarchyStorage hierarchyStorage = new HierarchyStorage();
		hierarchyStorage.CopyFrom(this);
		return hierarchyStorage;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
	}

	internal override MetadataObject CloneData()
	{
		HierarchyStorage hierarchyStorage = new HierarchyStorage();
		hierarchyStorage.ID = base.ID;
		hierarchyStorage._data.CopyData(_data, copyIds: true);
		return hierarchyStorage;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
	}

	internal void CopyFrom(HierarchyStorage other)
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
		HierarchyStorage hierarchyStorage = (HierarchyStorage)otherBase;
		base.ID = hierarchyStorage.ID;
		base.IsNew = false;
		_data.CopyData(hierarchyStorage._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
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
		_data.HierarchyID.Load(row, columnMapping);
		int num2 = columnMapping[2];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.Name = PropertyHelper.ConvertDataToString(obj);
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			if (!(obj2 is DBNull))
			{
				_data.LevelDefinition = PropertyHelper.ConvertDataToString(obj2);
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.MaterializationType = PropertyHelper.ConvertDataToHierarchyMaterializationType(obj3);
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.StructureType = PropertyHelper.ConvertDataToHierarchyStructureType(obj4);
			}
		}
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
		if (_data.HierarchyID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.HierarchyID;
		}
		int num2 = columnMapping[2];
		if (num2 != -1)
		{
			object obj = row[num2];
			string text = ((obj is DBNull) ? null : PropertyHelper.ConvertDataToString(obj));
			if (!PropertyHelper.AreValuesIdentical(_data.Name, text))
			{
				_data.Name = text;
				attributeMask |= AttributeMask.Name;
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			string text2 = ((obj2 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj2));
			if (!PropertyHelper.AreValuesIdentical(_data.LevelDefinition, text2))
			{
				_data.LevelDefinition = text2;
				attributeMask |= AttributeMask.LevelDefinition;
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			HierarchyMaterializationType hierarchyMaterializationType = ((!(obj3 is DBNull)) ? PropertyHelper.ConvertDataToHierarchyMaterializationType(obj3) : HierarchyMaterializationType.Table);
			if (!PropertyHelper.AreValuesIdentical(_data.MaterializationType, hierarchyMaterializationType))
			{
				_data.MaterializationType = hierarchyMaterializationType;
				attributeMask |= AttributeMask.MaterializationType;
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			HierarchyStructureType hierarchyStructureType = ((!(obj4 is DBNull)) ? PropertyHelper.ConvertDataToHierarchyStructureType(obj4) : HierarchyStructureType.Empty);
			if (!PropertyHelper.AreValuesIdentical(_data.StructureType, hierarchyStructureType))
			{
				_data.StructureType = hierarchyStructureType;
				attributeMask |= AttributeMask.StructureType;
			}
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
			_data.HierarchyID.FixReferences(objectMap);
			Parent = _data.HierarchyID.Object;
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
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
		HierarchyStorage hierarchyStorage = (HierarchyStorage)otherBase;
		if (Parent == null != (hierarchyStorage.Parent == null))
		{
			throw new CompareSchemaException(this, hierarchyStorage, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != hierarchyStorage.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, hierarchyStorage, "Different parent types: expected {0}, got {1}", Parent.ClassName, hierarchyStorage.Parent.ClassName);
			}
			Parent.ComparePath(hierarchyStorage.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		HierarchyStorage hierarchyStorage = (HierarchyStorage)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != hierarchyStorage.ID)
		{
			throw new CompareSchemaException(this, hierarchyStorage, "Different object IDs: expected {0}, got {1}", base.ID, hierarchyStorage.ID);
		}
		_data.CompareData(hierarchyStorage._data, opts, this, hierarchyStorage);
	}

	public override string ToString()
	{
		return $"<HierarchyStorage ID={base.ID}>";
	}
}
