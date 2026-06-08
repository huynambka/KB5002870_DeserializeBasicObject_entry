using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class RelationshipStorage : MetadataObject
{
	private class Data
	{
		internal string Name;

		internal RelationshipDefinitionType DefinitionType;

		internal RelationshipStorageCardinality Cardinality;

		internal ulong Flags;

		internal ParentLink<RelationshipStorage, Relationship> RelationshipID;

		internal ChildLink<RelationshipStorage, RelationshipIndexStorage> RelationshipIndexStorageID;

		internal Data(RelationshipStorage owner)
		{
			RelationshipID = new ParentLink<RelationshipStorage, Relationship>(owner, "RelationshipID", 1);
			RelationshipIndexStorageID = new ChildLink<RelationshipStorage, RelationshipIndexStorage>(owner, "RelationshipIndexStorageID", 6);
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
			if (!PropertyHelper.AreValuesIdentical(DefinitionType, other.DefinitionType))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DefinitionType: expected {0}, got {1}", DefinitionType, other.DefinitionType);
			}
			if (!PropertyHelper.AreValuesIdentical(Cardinality, other.Cardinality))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Cardinality: expected {0}, got {1}", Cardinality, other.Cardinality);
			}
			if (!PropertyHelper.AreValuesIdentical(Flags, other.Flags))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Flags: expected {0}, got {1}", Flags, other.Flags);
			}
			RelationshipIndexStorageID.Compare(other.RelationshipIndexStorageID, opts, thisObj, otherObj);
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			DefinitionType = other.DefinitionType;
			Cardinality = other.Cardinality;
			Flags = other.Flags;
			if (copyIds)
			{
				RelationshipID.CopyID(other.RelationshipID);
				RelationshipIndexStorageID.CopyID(other.RelationshipIndexStorageID);
			}
		}

		internal void MarkAllChanged()
		{
		}
	}

	internal enum Attribute
	{
		ID,
		RelationshipID,
		Name,
		DefinitionType,
		Cardinality,
		Flags,
		RelationshipIndexStorageID
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		RelationshipID = 2,
		Name = 4,
		DefinitionType = 8,
		Cardinality = 0x10,
		Flags = 0x20,
		RelationshipIndexStorageID = 0x40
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
			mapping[1] = tbl.Columns.IndexOf("RelationshipID");
			mapping[2] = tbl.Columns.IndexOf("Name");
			mapping[3] = tbl.Columns.IndexOf("DefinitionType");
			mapping[4] = tbl.Columns.IndexOf("Cardinality");
			mapping[5] = tbl.Columns.IndexOf("Flags");
			mapping[6] = tbl.Columns.IndexOf("RelationshipIndexStorageID");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("RelationshipID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.RelationshipID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is Relationship);
			_data.RelationshipID.Object = (Relationship)value;
		}
	}

	public RelationshipIndexStorage RelationshipIndexStorage
	{
		get
		{
			return _data.RelationshipIndexStorageID.Object;
		}
		internal set
		{
			EnsureDatabaseModelOperation();
			_data.RelationshipIndexStorageID.Object = value;
		}
	}

	public Relationship Relationship => _data.RelationshipID.Object;

	public string Name => _data.Name;

	public RelationshipDefinitionType DefinitionType => _data.DefinitionType;

	public RelationshipStorageCardinality Cardinality => _data.Cardinality;

	public ulong Flags => _data.Flags;

	public override ObjectType ObjectType => ObjectType.RelationshipStorage;

	internal override string ClassName => "RelationshipStorage";

	internal override bool IsModified => false;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => true;

	public RelationshipStorage()
	{
		_data = new Data(this);
		_data.Name = "";
		_data.DefinitionType = PropertyHelper.RelationshipDefinitionTypeDefaultFromXsd(-1);
		_data.Cardinality = PropertyHelper.RelationshipStorageCardinalityDefaultFromXsd(-1);
	}

	public RelationshipStorage CloneSubTreeNoReferences()
	{
		RelationshipStorage relationshipStorage = new RelationshipStorage();
		relationshipStorage.CopyFrom(this);
		relationshipStorage.RelationshipIndexStorage = ((RelationshipIndexStorage != null) ? RelationshipIndexStorage.CloneSubTreeNoReferences() : null);
		return relationshipStorage;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		if (RelationshipIndexStorage != null)
		{
			RelationshipIndexStorage.WalkTree(action);
		}
	}

	internal override MetadataObject CloneData()
	{
		RelationshipStorage relationshipStorage = new RelationshipStorage();
		relationshipStorage.ID = base.ID;
		relationshipStorage._data.CopyData(_data, copyIds: true);
		return relationshipStorage;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		if (RelationshipIndexStorage != null)
		{
			RelationshipIndexStorage.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(RelationshipStorage other)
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
		RelationshipStorage relationshipStorage = (RelationshipStorage)otherBase;
		base.ID = relationshipStorage.ID;
		base.IsNew = false;
		_data.CopyData(relationshipStorage._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		_data.RelationshipIndexStorageID.Update(relationshipStorage._data.RelationshipIndexStorageID, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		_data.RelationshipIndexStorageID.UpdateNew(objectMap);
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
		_data.RelationshipID.Load(row, columnMapping);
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
				_data.DefinitionType = PropertyHelper.ConvertDataToRelationshipDefinitionType(obj2);
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.Cardinality = PropertyHelper.ConvertDataToRelationshipStorageCardinality(obj3);
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.Flags = PropertyHelper.ConvertDataToUInt64(obj4);
			}
		}
		_data.RelationshipIndexStorageID.Load(row, columnMapping);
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
		if (_data.RelationshipID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.RelationshipID;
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
			RelationshipDefinitionType relationshipDefinitionType = ((!(obj2 is DBNull)) ? PropertyHelper.ConvertDataToRelationshipDefinitionType(obj2) : RelationshipDefinitionType.Identity);
			if (!PropertyHelper.AreValuesIdentical(_data.DefinitionType, relationshipDefinitionType))
			{
				_data.DefinitionType = relationshipDefinitionType;
				attributeMask |= AttributeMask.DefinitionType;
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			RelationshipStorageCardinality relationshipStorageCardinality = ((!(obj3 is DBNull)) ? PropertyHelper.ConvertDataToRelationshipStorageCardinality(obj3) : RelationshipStorageCardinality.ManyToOne);
			if (!PropertyHelper.AreValuesIdentical(_data.Cardinality, relationshipStorageCardinality))
			{
				_data.Cardinality = relationshipStorageCardinality;
				attributeMask |= AttributeMask.Cardinality;
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			ulong num6 = ((obj4 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj4));
			if (!PropertyHelper.AreValuesIdentical(_data.Flags, num6))
			{
				_data.Flags = num6;
				attributeMask |= AttributeMask.Flags;
			}
		}
		if (_data.RelationshipIndexStorageID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.RelationshipIndexStorageID;
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if (postLoad)
		{
			_data.RelationshipID.FixReferences(objectMap);
			Parent = _data.RelationshipID.Object;
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.RelationshipIndexStorageID.FixReferences(objectMap);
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
		RelationshipStorage relationshipStorage = (RelationshipStorage)otherBase;
		if (Parent == null != (relationshipStorage.Parent == null))
		{
			throw new CompareSchemaException(this, relationshipStorage, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != relationshipStorage.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, relationshipStorage, "Different parent types: expected {0}, got {1}", Parent.ClassName, relationshipStorage.Parent.ClassName);
			}
			Parent.ComparePath(relationshipStorage.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		RelationshipStorage relationshipStorage = (RelationshipStorage)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != relationshipStorage.ID)
		{
			throw new CompareSchemaException(this, relationshipStorage, "Different object IDs: expected {0}, got {1}", base.ID, relationshipStorage.ID);
		}
		_data.CompareData(relationshipStorage._data, opts, this, relationshipStorage);
	}

	public override string ToString()
	{
		return $"<RelationshipStorage ID={base.ID}>";
	}
}
