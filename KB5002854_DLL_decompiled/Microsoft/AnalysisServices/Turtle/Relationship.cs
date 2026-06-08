using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class Relationship : MetadataObject, INamedObject, IRenameObject
{
	private class Data
	{
		internal string Name;

		internal bool IsActive;

		internal RelationshipType Type;

		internal CrossFilteringBehavior CrossFilteringBehavior;

		internal DateTimeRelationshipBehavior JoinOnDateBehavior;

		internal bool RelyOnReferentialIntegrity;

		internal RelationshipEndCardinality FromCardinality;

		internal RelationshipEndCardinality ToCardinality;

		internal ObjectState State;

		internal DateTime ModifiedTime;

		internal DateTime RefreshedTime;

		internal SecurityFilteringBehavior SecurityFilteringBehavior;

		internal ParentLink<Relationship, Model> ModelID;

		internal GenericObjectLink<Relationship, Table> FromTableID;

		internal GenericObjectLink<Relationship, Column> FromColumnID;

		internal GenericObjectLink<Relationship, Table> ToTableID;

		internal GenericObjectLink<Relationship, Column> ToColumnID;

		internal ChildLink<Relationship, RelationshipStorage> RelationshipStorageID;

		internal ChildLink<Relationship, RelationshipStorage> RelationshipStorage2ID;

		internal bool Name_Changed;

		internal bool IsActive_Changed;

		internal bool Type_Changed;

		internal bool CrossFilteringBehavior_Changed;

		internal bool JoinOnDateBehavior_Changed;

		internal bool RelyOnReferentialIntegrity_Changed;

		internal bool FromTableID_Changed;

		internal bool FromColumnID_Changed;

		internal bool FromCardinality_Changed;

		internal bool ToTableID_Changed;

		internal bool ToColumnID_Changed;

		internal bool ToCardinality_Changed;

		internal bool SecurityFilteringBehavior_Changed;

		internal bool Name_ChangedThroughRenameAPI;

		internal Data(Relationship owner)
		{
			ModelID = new ParentLink<Relationship, Model>(owner, "ModelID", 1);
			FromTableID = new GenericObjectLink<Relationship, Table>(owner, "FromTableID", 8);
			FromColumnID = new GenericObjectLink<Relationship, Column>(owner, "FromColumnID", 9);
			ToTableID = new GenericObjectLink<Relationship, Table>(owner, "ToTableID", 11);
			ToColumnID = new GenericObjectLink<Relationship, Column>(owner, "ToColumnID", 12);
			RelationshipStorageID = new ChildLink<Relationship, RelationshipStorage>(owner, "RelationshipStorageID", 15);
			RelationshipStorage2ID = new ChildLink<Relationship, RelationshipStorage>(owner, "RelationshipStorage2ID", 16);
		}

		internal void ClearChangedFlags()
		{
			Name_Changed = false;
			IsActive_Changed = false;
			Type_Changed = false;
			CrossFilteringBehavior_Changed = false;
			JoinOnDateBehavior_Changed = false;
			RelyOnReferentialIntegrity_Changed = false;
			FromTableID_Changed = false;
			FromColumnID_Changed = false;
			FromCardinality_Changed = false;
			ToTableID_Changed = false;
			ToColumnID_Changed = false;
			ToCardinality_Changed = false;
			SecurityFilteringBehavior_Changed = false;
			Name_ChangedThroughRenameAPI = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical_2262436(Name, other.Name))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Name: expected {0}, got {1}", Name, other.Name);
			}
			if (!PropertyHelper.AreValuesIdentical(IsActive, other.IsActive))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsActive: expected {0}, got {1}", IsActive, other.IsActive);
			}
			if (!PropertyHelper.AreValuesIdentical(Type, other.Type))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Type: expected {0}, got {1}", Type, other.Type);
			}
			if (!PropertyHelper.AreValuesIdentical(CrossFilteringBehavior, other.CrossFilteringBehavior))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong CrossFilteringBehavior: expected {0}, got {1}", CrossFilteringBehavior, other.CrossFilteringBehavior);
			}
			if (!PropertyHelper.AreValuesIdentical(JoinOnDateBehavior, other.JoinOnDateBehavior))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong JoinOnDateBehavior: expected {0}, got {1}", JoinOnDateBehavior, other.JoinOnDateBehavior);
			}
			if (!PropertyHelper.AreValuesIdentical(RelyOnReferentialIntegrity, other.RelyOnReferentialIntegrity))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong RelyOnReferentialIntegrity: expected {0}, got {1}", RelyOnReferentialIntegrity, other.RelyOnReferentialIntegrity);
			}
			FromTableID.Compare(other.FromTableID, opts, thisObj, otherObj);
			FromColumnID.Compare(other.FromColumnID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical(FromCardinality, other.FromCardinality))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong FromCardinality: expected {0}, got {1}", FromCardinality, other.FromCardinality);
			}
			ToTableID.Compare(other.ToTableID, opts, thisObj, otherObj);
			ToColumnID.Compare(other.ToColumnID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical(ToCardinality, other.ToCardinality))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong ToCardinality: expected {0}, got {1}", ToCardinality, other.ToCardinality);
			}
			if (!PropertyHelper.AreValuesIdentical(State, other.State))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong State: expected {0}, got {1}", State, other.State);
			}
			RelationshipStorageID.Compare(other.RelationshipStorageID, opts, thisObj, otherObj);
			RelationshipStorage2ID.Compare(other.RelationshipStorage2ID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical(SecurityFilteringBehavior, other.SecurityFilteringBehavior))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong SecurityFilteringBehavior: expected {0}, got {1}", SecurityFilteringBehavior, other.SecurityFilteringBehavior);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			IsActive = other.IsActive;
			Type = other.Type;
			CrossFilteringBehavior = other.CrossFilteringBehavior;
			JoinOnDateBehavior = other.JoinOnDateBehavior;
			RelyOnReferentialIntegrity = other.RelyOnReferentialIntegrity;
			FromCardinality = other.FromCardinality;
			ToCardinality = other.ToCardinality;
			State = other.State;
			ModifiedTime = other.ModifiedTime;
			RefreshedTime = other.RefreshedTime;
			SecurityFilteringBehavior = other.SecurityFilteringBehavior;
			if (copyIds)
			{
				ModelID.CopyID(other.ModelID);
				FromTableID.CopyID(other.FromTableID);
				FromColumnID.CopyID(other.FromColumnID);
				ToTableID.CopyID(other.ToTableID);
				ToColumnID.CopyID(other.ToColumnID);
				RelationshipStorageID.CopyID(other.RelationshipStorageID);
				RelationshipStorage2ID.CopyID(other.RelationshipStorage2ID);
			}
			Name_Changed = other.Name_Changed;
			IsActive_Changed = other.IsActive_Changed;
			Type_Changed = other.Type_Changed;
			CrossFilteringBehavior_Changed = other.CrossFilteringBehavior_Changed;
			JoinOnDateBehavior_Changed = other.JoinOnDateBehavior_Changed;
			RelyOnReferentialIntegrity_Changed = other.RelyOnReferentialIntegrity_Changed;
			FromTableID_Changed = other.FromTableID_Changed;
			FromColumnID_Changed = other.FromColumnID_Changed;
			FromCardinality_Changed = other.FromCardinality_Changed;
			ToTableID_Changed = other.ToTableID_Changed;
			ToColumnID_Changed = other.ToColumnID_Changed;
			ToCardinality_Changed = other.ToCardinality_Changed;
			SecurityFilteringBehavior_Changed = other.SecurityFilteringBehavior_Changed;
			Name_ChangedThroughRenameAPI = other.Name_ChangedThroughRenameAPI;
		}

		internal void MarkAllChanged()
		{
			Name_Changed = true;
			IsActive_Changed = true;
			Type_Changed = true;
			CrossFilteringBehavior_Changed = true;
			JoinOnDateBehavior_Changed = true;
			RelyOnReferentialIntegrity_Changed = true;
			FromTableID_Changed = true;
			FromColumnID_Changed = true;
			FromCardinality_Changed = true;
			ToTableID_Changed = true;
			ToColumnID_Changed = true;
			ToCardinality_Changed = true;
			SecurityFilteringBehavior_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		ModelID,
		Name,
		IsActive,
		Type,
		CrossFilteringBehavior,
		JoinOnDateBehavior,
		RelyOnReferentialIntegrity,
		FromTableID,
		FromColumnID,
		FromCardinality,
		ToTableID,
		ToColumnID,
		ToCardinality,
		State,
		RelationshipStorageID,
		RelationshipStorage2ID,
		ModifiedTime,
		RefreshedTime,
		SecurityFilteringBehavior
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		ModelID = 2,
		Name = 4,
		IsActive = 8,
		Type = 0x10,
		CrossFilteringBehavior = 0x20,
		JoinOnDateBehavior = 0x40,
		RelyOnReferentialIntegrity = 0x80,
		FromTableID = 0x100,
		FromColumnID = 0x200,
		FromCardinality = 0x400,
		ToTableID = 0x800,
		ToColumnID = 0x1000,
		ToCardinality = 0x2000,
		State = 0x4000,
		RelationshipStorageID = 0x8000,
		RelationshipStorage2ID = 0x10000,
		ModifiedTime = 0x20000,
		RefreshedTime = 0x40000,
		SecurityFilteringBehavior = 0x80000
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
			mapping = new int[20];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("ModelID");
			mapping[2] = tbl.Columns.IndexOf("Name");
			mapping[3] = tbl.Columns.IndexOf("IsActive");
			mapping[4] = tbl.Columns.IndexOf("Type");
			mapping[5] = tbl.Columns.IndexOf("CrossFilteringBehavior");
			mapping[6] = tbl.Columns.IndexOf("JoinOnDateBehavior");
			mapping[7] = tbl.Columns.IndexOf("RelyOnReferentialIntegrity");
			mapping[8] = tbl.Columns.IndexOf("FromTableID");
			mapping[9] = tbl.Columns.IndexOf("FromColumnID");
			mapping[10] = tbl.Columns.IndexOf("FromCardinality");
			mapping[11] = tbl.Columns.IndexOf("ToTableID");
			mapping[12] = tbl.Columns.IndexOf("ToColumnID");
			mapping[13] = tbl.Columns.IndexOf("ToCardinality");
			mapping[14] = tbl.Columns.IndexOf("State");
			mapping[15] = tbl.Columns.IndexOf("RelationshipStorageID");
			mapping[16] = tbl.Columns.IndexOf("RelationshipStorage2ID");
			mapping[17] = tbl.Columns.IndexOf("ModifiedTime");
			mapping[18] = tbl.Columns.IndexOf("RefreshedTime");
			mapping[19] = tbl.Columns.IndexOf("SecurityFilteringBehavior");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("ModelID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.ModelID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is Model);
			_data.ModelID.Object = (Model)value;
		}
	}

	public Model Model => (Model)Parent;

	public RelationshipAnnotationCollection Annotations { get; private set; }

	public RelationshipExtendedMetadataCollection ExtendedMetadatas { get; private set; }

	public string Name
	{
		get
		{
			return _data.Name;
		}
		set
		{
			if (Parent != null)
			{
				((Model)Parent).Relationships.OnRename(this, value);
			}
			if (!PropertyHelper.AreValuesIdentical(_data.Name, value))
			{
				EnsureDatabaseModelOperation();
				_data.Name = value;
				_data.Name_Changed = true;
			}
		}
	}

	public bool IsActive
	{
		get
		{
			return _data.IsActive;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.IsActive, value))
			{
				EnsureDatabaseModelOperation();
				_data.IsActive = value;
				_data.IsActive_Changed = true;
			}
		}
	}

	public RelationshipType Type
	{
		get
		{
			return _data.Type;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Type, value))
			{
				EnsureDatabaseModelOperation();
				_data.Type = value;
				_data.Type_Changed = true;
			}
		}
	}

	public CrossFilteringBehavior CrossFilteringBehavior
	{
		get
		{
			return _data.CrossFilteringBehavior;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.CrossFilteringBehavior, value))
			{
				EnsureDatabaseModelOperation();
				_data.CrossFilteringBehavior = value;
				_data.CrossFilteringBehavior_Changed = true;
			}
		}
	}

	public DateTimeRelationshipBehavior JoinOnDateBehavior
	{
		get
		{
			return _data.JoinOnDateBehavior;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.JoinOnDateBehavior, value))
			{
				EnsureDatabaseModelOperation();
				_data.JoinOnDateBehavior = value;
				_data.JoinOnDateBehavior_Changed = true;
			}
		}
	}

	public bool RelyOnReferentialIntegrity
	{
		get
		{
			return _data.RelyOnReferentialIntegrity;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.RelyOnReferentialIntegrity, value))
			{
				EnsureDatabaseModelOperation();
				_data.RelyOnReferentialIntegrity = value;
				_data.RelyOnReferentialIntegrity_Changed = true;
			}
		}
	}

	public Table FromTable
	{
		get
		{
			return _data.FromTableID.Object;
		}
		set
		{
			if (!_data.FromTableID.IsEqual(value))
			{
				EnsureDatabaseModelOperation();
				_data.FromTableID.Object = value;
				_data.FromTableID_Changed = true;
			}
		}
	}

	public Column FromColumn
	{
		get
		{
			return _data.FromColumnID.Object;
		}
		set
		{
			if (!_data.FromColumnID.IsEqual(value))
			{
				EnsureDatabaseModelOperation();
				_data.FromColumnID.Object = value;
				_data.FromColumnID_Changed = true;
			}
		}
	}

	public RelationshipEndCardinality FromCardinality
	{
		get
		{
			return _data.FromCardinality;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.FromCardinality, value))
			{
				EnsureDatabaseModelOperation();
				_data.FromCardinality = value;
				_data.FromCardinality_Changed = true;
			}
		}
	}

	public Table ToTable
	{
		get
		{
			return _data.ToTableID.Object;
		}
		set
		{
			if (!_data.ToTableID.IsEqual(value))
			{
				EnsureDatabaseModelOperation();
				_data.ToTableID.Object = value;
				_data.ToTableID_Changed = true;
			}
		}
	}

	public Column ToColumn
	{
		get
		{
			return _data.ToColumnID.Object;
		}
		set
		{
			if (!_data.ToColumnID.IsEqual(value))
			{
				EnsureDatabaseModelOperation();
				_data.ToColumnID.Object = value;
				_data.ToColumnID_Changed = true;
			}
		}
	}

	public RelationshipEndCardinality ToCardinality
	{
		get
		{
			return _data.ToCardinality;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.ToCardinality, value))
			{
				EnsureDatabaseModelOperation();
				_data.ToCardinality = value;
				_data.ToCardinality_Changed = true;
			}
		}
	}

	public ObjectState State => _data.State;

	public RelationshipStorage RelationshipStorage => _data.RelationshipStorageID.Object;

	public RelationshipStorage RelationshipStorage2 => _data.RelationshipStorage2ID.Object;

	public DateTime ModifiedTime => _data.ModifiedTime;

	public DateTime RefreshedTime => _data.RefreshedTime;

	public SecurityFilteringBehavior SecurityFilteringBehavior
	{
		get
		{
			return _data.SecurityFilteringBehavior;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.SecurityFilteringBehavior, value))
			{
				EnsureDatabaseModelOperation();
				_data.SecurityFilteringBehavior = value;
				_data.SecurityFilteringBehavior_Changed = true;
			}
		}
	}

	bool INamedObject.HasNameChanged => _data.Name_Changed;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.Relationship;

	internal override string ClassName => "Relationship";

	internal override bool IsModified
	{
		get
		{
			if (!_data.Name_Changed && !_data.IsActive_Changed && !_data.Type_Changed && !_data.CrossFilteringBehavior_Changed && !_data.JoinOnDateBehavior_Changed && !_data.RelyOnReferentialIntegrity_Changed && !_data.FromTableID_Changed && !_data.FromColumnID_Changed && !_data.FromCardinality_Changed && !_data.ToTableID_Changed && !_data.ToColumnID_Changed && !_data.ToCardinality_Changed)
			{
				return _data.SecurityFilteringBehavior_Changed;
			}
			return true;
		}
	}

	private bool IsOnlyRenamed
	{
		get
		{
			if (_data.Name_Changed && _data.Name_ChangedThroughRenameAPI && !_data.IsActive_Changed && !_data.Type_Changed && !_data.CrossFilteringBehavior_Changed && !_data.JoinOnDateBehavior_Changed && !_data.RelyOnReferentialIntegrity_Changed && !_data.FromTableID_Changed && !_data.FromColumnID_Changed && !_data.FromCardinality_Changed && !_data.ToTableID_Changed && !_data.ToColumnID_Changed && !_data.ToCardinality_Changed)
			{
				return !_data.SecurityFilteringBehavior_Changed;
			}
			return false;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public Relationship()
	{
		_data = new Data(this);
		_data.Name = "";
		_data.IsActive = PropertyHelper.BooleanDefaultFromXsd(value: true);
		_data.Type = PropertyHelper.RelationshipTypeDefaultFromXsd(1);
		_data.CrossFilteringBehavior = PropertyHelper.CrossFilteringBehaviorDefaultFromXsd(1);
		_data.JoinOnDateBehavior = PropertyHelper.DateTimeRelationshipBehaviorDefaultFromXsd(1);
		_data.RelyOnReferentialIntegrity = PropertyHelper.BooleanDefaultFromXsd(value: false);
		_data.FromCardinality = PropertyHelper.RelationshipEndCardinalityDefaultFromXsd(0);
		_data.ToCardinality = PropertyHelper.RelationshipEndCardinalityDefaultFromXsd(0);
		_data.State = PropertyHelper.ObjectStateDefaultFromXsd(4);
		_data.SecurityFilteringBehavior = PropertyHelper.SecurityFilteringBehaviorDefaultFromXsd(1);
		Annotations = new RelationshipAnnotationCollection(this);
		ExtendedMetadatas = new RelationshipExtendedMetadataCollection(this);
	}

	public Relationship CloneSubTreeNoReferences()
	{
		Relationship relationship = new Relationship();
		relationship.CopyFrom(this);
		foreach (Annotation annotation in Annotations)
		{
			relationship.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			relationship.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return relationship;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		foreach (Annotation annotation in Annotations)
		{
			annotation.WalkTree(action);
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			extendedMetadata.WalkTree(action);
		}
		if (RelationshipStorage != null)
		{
			RelationshipStorage.WalkTree(action);
		}
	}

	internal override MetadataObject CloneData()
	{
		Relationship relationship = new Relationship();
		relationship.ID = base.ID;
		relationship._data.CopyData(_data, copyIds: true);
		return relationship;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		foreach (Annotation annotation in Annotations)
		{
			annotation.CollectObjects(objectMap);
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			extendedMetadata.CollectObjects(objectMap);
		}
		if (RelationshipStorage != null)
		{
			RelationshipStorage.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(Relationship other)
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
		Annotations.ShallowClear();
		ExtendedMetadatas.ShallowClear();
	}

	internal override void Update(MetadataObject otherBase, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Relationship relationship = (Relationship)otherBase;
		base.ID = relationship.ID;
		base.IsNew = false;
		_data.CopyData(relationship._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Annotations.Update(relationship.Annotations, objectMap);
		ExtendedMetadatas.Update(relationship.ExtendedMetadatas, objectMap);
		_data.RelationshipStorageID.Update(relationship._data.RelationshipStorageID, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		Annotations.UpdateNew(objectMap);
		ExtendedMetadatas.UpdateNew(objectMap);
		_data.RelationshipStorageID.UpdateNew(objectMap);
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
		_data.ModelID.Load(row, columnMapping);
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
				_data.IsActive = PropertyHelper.ConvertDataToBoolean(obj2);
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.Type = PropertyHelper.ConvertDataToRelationshipType(obj3);
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.CrossFilteringBehavior = PropertyHelper.ConvertDataToCrossFilteringBehavior(obj4);
			}
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			if (!(obj5 is DBNull))
			{
				_data.JoinOnDateBehavior = PropertyHelper.ConvertDataToDateTimeRelationshipBehavior(obj5);
			}
		}
		int num7 = columnMapping[7];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			if (!(obj6 is DBNull))
			{
				_data.RelyOnReferentialIntegrity = PropertyHelper.ConvertDataToBoolean(obj6);
			}
		}
		_data.FromTableID.Load(row, columnMapping);
		_data.FromColumnID.Load(row, columnMapping);
		int num8 = columnMapping[10];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			if (!(obj7 is DBNull))
			{
				_data.FromCardinality = PropertyHelper.ConvertDataToRelationshipEndCardinality(obj7);
			}
		}
		_data.ToTableID.Load(row, columnMapping);
		_data.ToColumnID.Load(row, columnMapping);
		int num9 = columnMapping[13];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			if (!(obj8 is DBNull))
			{
				_data.ToCardinality = PropertyHelper.ConvertDataToRelationshipEndCardinality(obj8);
			}
		}
		int num10 = columnMapping[14];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			if (!(obj9 is DBNull))
			{
				_data.State = PropertyHelper.ConvertDataToObjectState(obj9);
			}
		}
		_data.RelationshipStorageID.Load(row, columnMapping);
		_data.RelationshipStorage2ID.Load(row, columnMapping);
		int num11 = columnMapping[17];
		if (num11 != -1)
		{
			object obj10 = row[num11];
			if (!(obj10 is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj10);
			}
		}
		int num12 = columnMapping[18];
		if (num12 != -1)
		{
			object obj11 = row[num12];
			if (!(obj11 is DBNull))
			{
				_data.RefreshedTime = PropertyHelper.ConvertDataToDateTime(obj11);
			}
		}
		int num13 = columnMapping[19];
		if (num13 != -1)
		{
			object obj12 = row[num13];
			if (!(obj12 is DBNull))
			{
				_data.SecurityFilteringBehavior = PropertyHelper.ConvertDataToSecurityFilteringBehavior(obj12);
			}
		}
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
			bool flag = !(obj2 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj2);
			if (!PropertyHelper.AreValuesIdentical(_data.IsActive, flag))
			{
				_data.IsActive = flag;
				attributeMask |= AttributeMask.IsActive;
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			RelationshipType relationshipType = ((!(obj3 is DBNull)) ? PropertyHelper.ConvertDataToRelationshipType(obj3) : ((RelationshipType)0));
			if (!PropertyHelper.AreValuesIdentical(_data.Type, relationshipType))
			{
				_data.Type = relationshipType;
				attributeMask |= AttributeMask.Type;
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			CrossFilteringBehavior crossFilteringBehavior = ((!(obj4 is DBNull)) ? PropertyHelper.ConvertDataToCrossFilteringBehavior(obj4) : ((CrossFilteringBehavior)0));
			if (!PropertyHelper.AreValuesIdentical(_data.CrossFilteringBehavior, crossFilteringBehavior))
			{
				_data.CrossFilteringBehavior = crossFilteringBehavior;
				attributeMask |= AttributeMask.CrossFilteringBehavior;
			}
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			DateTimeRelationshipBehavior dateTimeRelationshipBehavior = ((!(obj5 is DBNull)) ? PropertyHelper.ConvertDataToDateTimeRelationshipBehavior(obj5) : ((DateTimeRelationshipBehavior)0));
			if (!PropertyHelper.AreValuesIdentical(_data.JoinOnDateBehavior, dateTimeRelationshipBehavior))
			{
				_data.JoinOnDateBehavior = dateTimeRelationshipBehavior;
				attributeMask |= AttributeMask.JoinOnDateBehavior;
			}
		}
		int num7 = columnMapping[7];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			bool flag2 = !(obj6 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj6);
			if (!PropertyHelper.AreValuesIdentical(_data.RelyOnReferentialIntegrity, flag2))
			{
				_data.RelyOnReferentialIntegrity = flag2;
				attributeMask |= AttributeMask.RelyOnReferentialIntegrity;
			}
		}
		if (_data.FromTableID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.FromTableID;
		}
		if (_data.FromColumnID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.FromColumnID;
		}
		int num8 = columnMapping[10];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			RelationshipEndCardinality relationshipEndCardinality = ((!(obj7 is DBNull)) ? PropertyHelper.ConvertDataToRelationshipEndCardinality(obj7) : RelationshipEndCardinality.None);
			if (!PropertyHelper.AreValuesIdentical(_data.FromCardinality, relationshipEndCardinality))
			{
				_data.FromCardinality = relationshipEndCardinality;
				attributeMask |= AttributeMask.FromCardinality;
			}
		}
		if (_data.ToTableID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.ToTableID;
		}
		if (_data.ToColumnID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.ToColumnID;
		}
		int num9 = columnMapping[13];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			RelationshipEndCardinality relationshipEndCardinality2 = ((!(obj8 is DBNull)) ? PropertyHelper.ConvertDataToRelationshipEndCardinality(obj8) : RelationshipEndCardinality.None);
			if (!PropertyHelper.AreValuesIdentical(_data.ToCardinality, relationshipEndCardinality2))
			{
				_data.ToCardinality = relationshipEndCardinality2;
				attributeMask |= AttributeMask.ToCardinality;
			}
		}
		int num10 = columnMapping[14];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			ObjectState objectState = ((!(obj9 is DBNull)) ? PropertyHelper.ConvertDataToObjectState(obj9) : ((ObjectState)0));
			if (!PropertyHelper.AreValuesIdentical(_data.State, objectState))
			{
				_data.State = objectState;
				attributeMask |= AttributeMask.State;
			}
		}
		if (_data.RelationshipStorageID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.RelationshipStorageID;
		}
		if (_data.RelationshipStorage2ID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.RelationshipStorage2ID;
		}
		int num11 = columnMapping[17];
		if (num11 != -1)
		{
			object obj10 = row[num11];
			DateTime dateTime = ((obj10 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj10));
			if (!PropertyHelper.AreValuesIdentical(_data.ModifiedTime, dateTime))
			{
				_data.ModifiedTime = dateTime;
				attributeMask |= AttributeMask.ModifiedTime;
			}
		}
		int num12 = columnMapping[18];
		if (num12 != -1)
		{
			object obj11 = row[num12];
			DateTime dateTime2 = ((obj11 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj11));
			if (!PropertyHelper.AreValuesIdentical(_data.RefreshedTime, dateTime2))
			{
				_data.RefreshedTime = dateTime2;
				attributeMask |= AttributeMask.RefreshedTime;
			}
		}
		int num13 = columnMapping[19];
		if (num13 != -1)
		{
			object obj12 = row[num13];
			SecurityFilteringBehavior securityFilteringBehavior = ((!(obj12 is DBNull)) ? PropertyHelper.ConvertDataToSecurityFilteringBehavior(obj12) : ((SecurityFilteringBehavior)0));
			if (!PropertyHelper.AreValuesIdentical(_data.SecurityFilteringBehavior, securityFilteringBehavior))
			{
				_data.SecurityFilteringBehavior = securityFilteringBehavior;
				attributeMask |= AttributeMask.SecurityFilteringBehavior;
			}
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if (postLoad)
		{
			_data.ModelID.FixReferences(objectMap);
			Parent = _data.ModelID.Object;
			if (Parent != null)
			{
				((Model)Parent).Relationships.Add(this);
			}
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.FromTableID.FixReferences(objectMap);
		_data.FromColumnID.FixReferences(objectMap);
		_data.ToTableID.FixReferences(objectMap);
		_data.ToColumnID.FixReferences(objectMap);
		_data.RelationshipStorageID.FixReferences(objectMap);
		_data.RelationshipStorage2ID.FixReferences(objectMap);
	}

	private XElement FormatCreateRequest(ScriptGenerationMode mode)
	{
		if (mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Regular && mode != ScriptGenerationMode.Upgrade)
		{
			Util.Oops("Unknown script generation mode {0}", mode);
		}
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Create, mode);
		if ((_data.Name_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 2, mode))
		{
			DDLUtil.AddProperty(xElement, "Name", PropertyHelper.ConvertStringToXml(_data.Name));
		}
		if ((_data.IsActive_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 3, mode))
		{
			DDLUtil.AddProperty(xElement, "IsActive", PropertyHelper.ConvertBooleanToXml(_data.IsActive));
		}
		if ((_data.Type_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 4, mode))
		{
			DDLUtil.AddProperty(xElement, "Type", PropertyHelper.ConvertRelationshipTypeToXml(_data.Type));
		}
		if ((_data.CrossFilteringBehavior_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 5, mode))
		{
			DDLUtil.AddProperty(xElement, "CrossFilteringBehavior", PropertyHelper.ConvertCrossFilteringBehaviorToXml(_data.CrossFilteringBehavior));
		}
		if ((_data.JoinOnDateBehavior_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 6, mode))
		{
			DDLUtil.AddProperty(xElement, "JoinOnDateBehavior", PropertyHelper.ConvertDateTimeRelationshipBehaviorToXml(_data.JoinOnDateBehavior));
		}
		if ((_data.RelyOnReferentialIntegrity_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 7, mode))
		{
			DDLUtil.AddProperty(xElement, "RelyOnReferentialIntegrity", PropertyHelper.ConvertBooleanToXml(_data.RelyOnReferentialIntegrity));
		}
		if (_data.FromTableID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.FromTableID.AddToXml(xElement, mode);
		}
		if (_data.FromColumnID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.FromColumnID.AddToXml(xElement, mode);
		}
		if ((_data.FromCardinality_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 10, mode))
		{
			DDLUtil.AddProperty(xElement, "FromCardinality", PropertyHelper.ConvertRelationshipEndCardinalityToXml(_data.FromCardinality));
		}
		if (_data.ToTableID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.ToTableID.AddToXml(xElement, mode);
		}
		if (_data.ToColumnID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.ToColumnID.AddToXml(xElement, mode);
		}
		if ((_data.ToCardinality_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 13, mode))
		{
			DDLUtil.AddProperty(xElement, "ToCardinality", PropertyHelper.ConvertRelationshipEndCardinalityToXml(_data.ToCardinality));
		}
		if ((_data.SecurityFilteringBehavior_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 19, mode))
		{
			DDLUtil.AddProperty(xElement, "SecurityFilteringBehavior", PropertyHelper.ConvertSecurityFilteringBehaviorToXml(_data.SecurityFilteringBehavior));
		}
		return xElement;
	}

	private XElement FormatRenameRequest()
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Rename);
		DDLUtil.AddProperty(xElement, "Name", PropertyHelper.ConvertStringToXml(_data.Name));
		return xElement;
	}

	private XElement FormatAlterRequest()
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Alter);
		if (_data.Name_Changed && !_data.Name_ChangedThroughRenameAPI)
		{
			DDLUtil.AddProperty(xElement, "Name", PropertyHelper.ConvertStringToXml(_data.Name));
		}
		if (_data.IsActive_Changed)
		{
			DDLUtil.AddProperty(xElement, "IsActive", PropertyHelper.ConvertBooleanToXml(_data.IsActive));
		}
		if (_data.Type_Changed)
		{
			DDLUtil.AddProperty(xElement, "Type", PropertyHelper.ConvertRelationshipTypeToXml(_data.Type));
		}
		if (_data.CrossFilteringBehavior_Changed)
		{
			DDLUtil.AddProperty(xElement, "CrossFilteringBehavior", PropertyHelper.ConvertCrossFilteringBehaviorToXml(_data.CrossFilteringBehavior));
		}
		if (_data.JoinOnDateBehavior_Changed)
		{
			DDLUtil.AddProperty(xElement, "JoinOnDateBehavior", PropertyHelper.ConvertDateTimeRelationshipBehaviorToXml(_data.JoinOnDateBehavior));
		}
		if (_data.RelyOnReferentialIntegrity_Changed)
		{
			DDLUtil.AddProperty(xElement, "RelyOnReferentialIntegrity", PropertyHelper.ConvertBooleanToXml(_data.RelyOnReferentialIntegrity));
		}
		if (_data.FromTableID_Changed)
		{
			_data.FromTableID.AddToXml(xElement);
		}
		if (_data.FromColumnID_Changed)
		{
			_data.FromColumnID.AddToXml(xElement);
		}
		if (_data.FromCardinality_Changed)
		{
			DDLUtil.AddProperty(xElement, "FromCardinality", PropertyHelper.ConvertRelationshipEndCardinalityToXml(_data.FromCardinality));
		}
		if (_data.ToTableID_Changed)
		{
			_data.ToTableID.AddToXml(xElement);
		}
		if (_data.ToColumnID_Changed)
		{
			_data.ToColumnID.AddToXml(xElement);
		}
		if (_data.ToCardinality_Changed)
		{
			DDLUtil.AddProperty(xElement, "ToCardinality", PropertyHelper.ConvertRelationshipEndCardinalityToXml(_data.ToCardinality));
		}
		if (_data.SecurityFilteringBehavior_Changed)
		{
			DDLUtil.AddProperty(xElement, "SecurityFilteringBehavior", PropertyHelper.ConvertSecurityFilteringBehaviorToXml(_data.SecurityFilteringBehavior));
		}
		return xElement;
	}

	internal override void CollectRequests(ScriptGenerationMode mode, RequestCollection requests)
	{
		if (mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Regular && mode != ScriptGenerationMode.Upgrade)
		{
			Util.Oops("Unknown script generation mode {0}", mode);
		}
		if (base.IsNew || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.Relationship, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			if (_data.Name_ChangedThroughRenameAPI)
			{
				requests.Add(new DDLRequest(DDLType.Rename, ObjectType.Relationship, FormatRenameRequest()));
			}
			if (!IsOnlyRenamed)
			{
				if (!Server.DisableValidation && _data.Name_ChangedThroughRenameAPI)
				{
					throw new OopsException("Can't combine Rename request with other changes. Need to call Update before and after calling Rename.");
				}
				if (mode != ScriptGenerationMode.Upgrade)
				{
					requests.Add(new DDLRequest(DDLType.Alter, ObjectType.Relationship, FormatAlterRequest()));
				}
				else
				{
					requests.Add(new DDLRequest(DDLType.Create, ObjectType.Relationship, FormatAlterRequest()));
				}
			}
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.Relationship, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		Relationship relationship = (Relationship)otherBase;
		if (Parent == null != (relationship.Parent == null))
		{
			throw new CompareSchemaException(this, relationship, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != relationship.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, relationship, "Different parent types: expected {0}, got {1}", Parent.ClassName, relationship.Parent.ClassName);
			}
			Parent.ComparePath(relationship.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)relationship).Name)
		{
			throw new CompareSchemaException(this, relationship, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)relationship).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		Relationship relationship = (Relationship)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != relationship.ID)
		{
			throw new CompareSchemaException(this, relationship, "Different object IDs: expected {0}, got {1}", base.ID, relationship.ID);
		}
		_data.CompareData(relationship._data, opts, this, relationship);
		Annotations.Compare(relationship.Annotations, opts);
		ExtendedMetadatas.Compare(relationship.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<Relationship ID={base.ID} \"{Name}\">";
	}

	public void Rename(string newName)
	{
		if (!Server.DisableValidation && base.Database.HasRequestsPending)
		{
			throw new OopsException("There should be no pending changes before calling Rename. Please call Server.Update to send any pending changes to server before calling Rename");
		}
		Name = newName;
		_data.Name_ChangedThroughRenameAPI = true;
	}
}
