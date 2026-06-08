using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class Partition : MetadataObject, INamedObject, IRenameObject
{
	private class Data
	{
		internal string Name;

		internal string Description;

		internal string QueryDefinition;

		internal ObjectState State;

		internal PartitionSourceType Type;

		internal ModeType Mode;

		internal DataViewType DataView;

		internal DateTime ModifiedTime;

		internal DateTime RefreshedTime;

		internal SystemFlags SystemFlags;

		internal string ErrorMessage;

		internal ParentLink<Partition, Table> TableID;

		internal GenericObjectLink<Partition, DataSource> DataSourceID;

		internal ChildLink<Partition, PartitionStorage> PartitionStorageID;

		internal bool Name_Changed;

		internal bool Description_Changed;

		internal bool DataSourceID_Changed;

		internal bool QueryDefinition_Changed;

		internal bool Type_Changed;

		internal bool Mode_Changed;

		internal bool DataView_Changed;

		internal bool Name_ChangedThroughRenameAPI;

		internal Data(Partition owner)
		{
			TableID = new ParentLink<Partition, Table>(owner, "TableID", 1);
			DataSourceID = new GenericObjectLink<Partition, DataSource>(owner, "DataSourceID", 4);
			PartitionStorageID = new ChildLink<Partition, PartitionStorage>(owner, "PartitionStorageID", 8);
		}

		internal void ClearChangedFlags()
		{
			Name_Changed = false;
			Description_Changed = false;
			DataSourceID_Changed = false;
			QueryDefinition_Changed = false;
			Type_Changed = false;
			Mode_Changed = false;
			DataView_Changed = false;
			Name_ChangedThroughRenameAPI = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical_2262436(Name, other.Name))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Name: expected {0}, got {1}", Name, other.Name);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(Description, other.Description))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Description: expected {0}, got {1}", Description, other.Description);
			}
			DataSourceID.Compare(other.DataSourceID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical_2262436(QueryDefinition, other.QueryDefinition))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong QueryDefinition: expected {0}, got {1}", QueryDefinition, other.QueryDefinition);
			}
			if (!PropertyHelper.AreValuesIdentical(State, other.State))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong State: expected {0}, got {1}", State, other.State);
			}
			if (!PropertyHelper.AreValuesIdentical(Type, other.Type))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Type: expected {0}, got {1}", Type, other.Type);
			}
			PartitionStorageID.Compare(other.PartitionStorageID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical(Mode, other.Mode))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Mode: expected {0}, got {1}", Mode, other.Mode);
			}
			if (!PropertyHelper.AreValuesIdentical(DataView, other.DataView))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DataView: expected {0}, got {1}", DataView, other.DataView);
			}
			if (!PropertyHelper.AreValuesIdentical(SystemFlags, other.SystemFlags))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong SystemFlags: expected {0}, got {1}", SystemFlags, other.SystemFlags);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(ErrorMessage, other.ErrorMessage))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong ErrorMessage: expected {0}, got {1}", ErrorMessage, other.ErrorMessage);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			Description = other.Description;
			QueryDefinition = other.QueryDefinition;
			State = other.State;
			Type = other.Type;
			Mode = other.Mode;
			DataView = other.DataView;
			ModifiedTime = other.ModifiedTime;
			RefreshedTime = other.RefreshedTime;
			SystemFlags = other.SystemFlags;
			ErrorMessage = other.ErrorMessage;
			if (copyIds)
			{
				TableID.CopyID(other.TableID);
				DataSourceID.CopyID(other.DataSourceID);
				PartitionStorageID.CopyID(other.PartitionStorageID);
			}
			Name_Changed = other.Name_Changed;
			Description_Changed = other.Description_Changed;
			DataSourceID_Changed = other.DataSourceID_Changed;
			QueryDefinition_Changed = other.QueryDefinition_Changed;
			Type_Changed = other.Type_Changed;
			Mode_Changed = other.Mode_Changed;
			DataView_Changed = other.DataView_Changed;
			Name_ChangedThroughRenameAPI = other.Name_ChangedThroughRenameAPI;
		}

		internal void MarkAllChanged()
		{
			Name_Changed = true;
			Description_Changed = true;
			DataSourceID_Changed = true;
			QueryDefinition_Changed = true;
			Type_Changed = true;
			Mode_Changed = true;
			DataView_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		TableID,
		Name,
		Description,
		DataSourceID,
		QueryDefinition,
		State,
		Type,
		PartitionStorageID,
		Mode,
		DataView,
		ModifiedTime,
		RefreshedTime,
		SystemFlags,
		ErrorMessage
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		TableID = 2,
		Name = 4,
		Description = 8,
		DataSourceID = 0x10,
		QueryDefinition = 0x20,
		State = 0x40,
		Type = 0x80,
		PartitionStorageID = 0x100,
		Mode = 0x200,
		DataView = 0x400,
		ModifiedTime = 0x800,
		RefreshedTime = 0x1000,
		SystemFlags = 0x2000,
		ErrorMessage = 0x4000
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
			mapping = new int[15];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("TableID");
			mapping[2] = tbl.Columns.IndexOf("Name");
			mapping[3] = tbl.Columns.IndexOf("Description");
			mapping[4] = tbl.Columns.IndexOf("DataSourceID");
			mapping[5] = tbl.Columns.IndexOf("QueryDefinition");
			mapping[6] = tbl.Columns.IndexOf("State");
			mapping[7] = tbl.Columns.IndexOf("Type");
			mapping[8] = tbl.Columns.IndexOf("PartitionStorageID");
			mapping[9] = tbl.Columns.IndexOf("Mode");
			mapping[10] = tbl.Columns.IndexOf("DataView");
			mapping[11] = tbl.Columns.IndexOf("ModifiedTime");
			mapping[12] = tbl.Columns.IndexOf("RefreshedTime");
			mapping[13] = tbl.Columns.IndexOf("SystemFlags");
			mapping[14] = tbl.Columns.IndexOf("ErrorMessage");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("TableID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.TableID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is Table);
			_data.TableID.Object = (Table)value;
		}
	}

	public Table Table => (Table)Parent;

	public PartitionAnnotationCollection Annotations { get; private set; }

	public PartitionExtendedMetadataCollection ExtendedMetadatas { get; private set; }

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
				((Table)Parent).Partitions.OnRename(this, value);
			}
			if (!PropertyHelper.AreValuesIdentical(_data.Name, value))
			{
				EnsureDatabaseModelOperation();
				_data.Name = value;
				_data.Name_Changed = true;
			}
		}
	}

	public string Description
	{
		get
		{
			return _data.Description;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Description, value))
			{
				EnsureDatabaseModelOperation();
				_data.Description = value;
				_data.Description_Changed = true;
			}
		}
	}

	public DataSource DataSource
	{
		get
		{
			return _data.DataSourceID.Object;
		}
		set
		{
			if (!_data.DataSourceID.IsEqual(value))
			{
				EnsureDatabaseModelOperation();
				_data.DataSourceID.Object = value;
				_data.DataSourceID_Changed = true;
			}
		}
	}

	public string QueryDefinition
	{
		get
		{
			return _data.QueryDefinition;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.QueryDefinition, value))
			{
				EnsureDatabaseModelOperation();
				_data.QueryDefinition = value;
				_data.QueryDefinition_Changed = true;
			}
		}
	}

	public ObjectState State => _data.State;

	public PartitionSourceType Type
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

	public PartitionStorage PartitionStorage => _data.PartitionStorageID.Object;

	public ModeType Mode
	{
		get
		{
			return _data.Mode;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Mode, value))
			{
				EnsureDatabaseModelOperation();
				_data.Mode = value;
				_data.Mode_Changed = true;
			}
		}
	}

	public DataViewType DataView
	{
		get
		{
			return _data.DataView;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.DataView, value))
			{
				EnsureDatabaseModelOperation();
				_data.DataView = value;
				_data.DataView_Changed = true;
			}
		}
	}

	public DateTime ModifiedTime => _data.ModifiedTime;

	public DateTime RefreshedTime => _data.RefreshedTime;

	public SystemFlags SystemFlags => _data.SystemFlags;

	public string ErrorMessage => _data.ErrorMessage;

	bool INamedObject.HasNameChanged => _data.Name_Changed;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.Partition;

	internal override string ClassName => "Partition";

	internal override bool IsModified
	{
		get
		{
			if (!_data.Name_Changed && !_data.Description_Changed && !_data.DataSourceID_Changed && !_data.QueryDefinition_Changed && !_data.Type_Changed && !_data.Mode_Changed)
			{
				return _data.DataView_Changed;
			}
			return true;
		}
	}

	private bool IsOnlyRenamed
	{
		get
		{
			if (_data.Name_Changed && _data.Name_ChangedThroughRenameAPI && !_data.Description_Changed && !_data.DataSourceID_Changed && !_data.QueryDefinition_Changed && !_data.Type_Changed && !_data.Mode_Changed)
			{
				return !_data.DataView_Changed;
			}
			return false;
		}
	}

	public override bool IsSystemObject => (SystemFlags & SystemFlags.SystemObject) != 0;

	public override bool IsStorageObject => false;

	public Partition()
	{
		_data = new Data(this);
		_data.Name = "";
		_data.Description = "";
		_data.QueryDefinition = "";
		_data.State = PropertyHelper.ObjectStateDefaultFromXsd(3);
		_data.Type = PropertyHelper.PartitionSourceTypeDefaultFromXsd(3);
		_data.Mode = PropertyHelper.ModeTypeDefaultFromXsd(2);
		_data.DataView = PropertyHelper.DataViewTypeDefaultFromXsd(3);
		_data.SystemFlags = PropertyHelper.SystemFlagsDefaultFromXsd(0);
		_data.ErrorMessage = "";
		Annotations = new PartitionAnnotationCollection(this);
		ExtendedMetadatas = new PartitionExtendedMetadataCollection(this);
	}

	public Partition CloneSubTreeNoReferences()
	{
		Partition partition = new Partition();
		partition.CopyFrom(this);
		foreach (Annotation annotation in Annotations)
		{
			partition.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			partition.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return partition;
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
		if (PartitionStorage != null)
		{
			PartitionStorage.WalkTree(action);
		}
	}

	internal override MetadataObject CloneData()
	{
		Partition partition = new Partition();
		partition.ID = base.ID;
		partition._data.CopyData(_data, copyIds: true);
		return partition;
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
		if (PartitionStorage != null)
		{
			PartitionStorage.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(Partition other)
	{
		_data.CopyData(other._data, copyIds: false);
		_data.MarkAllChanged();
	}

	public void Refresh(RefreshType type)
	{
		AddRefreshRequest(type);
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
		Partition partition = (Partition)otherBase;
		base.ID = partition.ID;
		base.IsNew = false;
		_data.CopyData(partition._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Annotations.Update(partition.Annotations, objectMap);
		ExtendedMetadatas.Update(partition.ExtendedMetadatas, objectMap);
		_data.PartitionStorageID.Update(partition._data.PartitionStorageID, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		Annotations.UpdateNew(objectMap);
		ExtendedMetadatas.UpdateNew(objectMap);
		_data.PartitionStorageID.UpdateNew(objectMap);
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
		_data.TableID.Load(row, columnMapping);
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
				_data.Description = PropertyHelper.ConvertDataToString(obj2);
			}
		}
		_data.DataSourceID.Load(row, columnMapping);
		int num4 = columnMapping[5];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.QueryDefinition = PropertyHelper.ConvertDataToString(obj3);
			}
		}
		int num5 = columnMapping[6];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.State = PropertyHelper.ConvertDataToObjectState(obj4);
			}
		}
		int num6 = columnMapping[7];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			if (!(obj5 is DBNull))
			{
				_data.Type = PropertyHelper.ConvertDataToPartitionSourceType(obj5);
			}
		}
		_data.PartitionStorageID.Load(row, columnMapping);
		int num7 = columnMapping[9];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			if (!(obj6 is DBNull))
			{
				_data.Mode = PropertyHelper.ConvertDataToModeType(obj6);
			}
		}
		int num8 = columnMapping[10];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			if (!(obj7 is DBNull))
			{
				_data.DataView = PropertyHelper.ConvertDataToDataViewType(obj7);
			}
		}
		int num9 = columnMapping[11];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			if (!(obj8 is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj8);
			}
		}
		int num10 = columnMapping[12];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			if (!(obj9 is DBNull))
			{
				_data.RefreshedTime = PropertyHelper.ConvertDataToDateTime(obj9);
			}
		}
		int num11 = columnMapping[13];
		if (num11 != -1)
		{
			object obj10 = row[num11];
			if (!(obj10 is DBNull))
			{
				_data.SystemFlags = PropertyHelper.ConvertDataToSystemFlags(obj10);
			}
		}
		int num12 = columnMapping[14];
		if (num12 != -1)
		{
			object obj11 = row[num12];
			if (!(obj11 is DBNull))
			{
				_data.ErrorMessage = PropertyHelper.ConvertDataToString(obj11);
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
			string text2 = ((obj2 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj2));
			if (!PropertyHelper.AreValuesIdentical(_data.Description, text2))
			{
				_data.Description = text2;
				attributeMask |= AttributeMask.Description;
			}
		}
		if (_data.DataSourceID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.DataSourceID;
		}
		int num4 = columnMapping[5];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			string text3 = ((obj3 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj3));
			if (!PropertyHelper.AreValuesIdentical(_data.QueryDefinition, text3))
			{
				_data.QueryDefinition = text3;
				attributeMask |= AttributeMask.QueryDefinition;
			}
		}
		int num5 = columnMapping[6];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			ObjectState objectState = ((!(obj4 is DBNull)) ? PropertyHelper.ConvertDataToObjectState(obj4) : ((ObjectState)0));
			if (!PropertyHelper.AreValuesIdentical(_data.State, objectState))
			{
				_data.State = objectState;
				attributeMask |= AttributeMask.State;
			}
		}
		int num6 = columnMapping[7];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			PartitionSourceType partitionSourceType = ((!(obj5 is DBNull)) ? PropertyHelper.ConvertDataToPartitionSourceType(obj5) : ((PartitionSourceType)0));
			if (!PropertyHelper.AreValuesIdentical(_data.Type, partitionSourceType))
			{
				_data.Type = partitionSourceType;
				attributeMask |= AttributeMask.Type;
			}
		}
		if (_data.PartitionStorageID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.PartitionStorageID;
		}
		int num7 = columnMapping[9];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			ModeType modeType = ((!(obj6 is DBNull)) ? PropertyHelper.ConvertDataToModeType(obj6) : ModeType.Import);
			if (!PropertyHelper.AreValuesIdentical(_data.Mode, modeType))
			{
				_data.Mode = modeType;
				attributeMask |= AttributeMask.Mode;
			}
		}
		int num8 = columnMapping[10];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			DataViewType dataViewType = ((!(obj7 is DBNull)) ? PropertyHelper.ConvertDataToDataViewType(obj7) : DataViewType.Full);
			if (!PropertyHelper.AreValuesIdentical(_data.DataView, dataViewType))
			{
				_data.DataView = dataViewType;
				attributeMask |= AttributeMask.DataView;
			}
		}
		int num9 = columnMapping[11];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			DateTime dateTime = ((obj8 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj8));
			if (!PropertyHelper.AreValuesIdentical(_data.ModifiedTime, dateTime))
			{
				_data.ModifiedTime = dateTime;
				attributeMask |= AttributeMask.ModifiedTime;
			}
		}
		int num10 = columnMapping[12];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			DateTime dateTime2 = ((obj9 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj9));
			if (!PropertyHelper.AreValuesIdentical(_data.RefreshedTime, dateTime2))
			{
				_data.RefreshedTime = dateTime2;
				attributeMask |= AttributeMask.RefreshedTime;
			}
		}
		int num11 = columnMapping[13];
		if (num11 != -1)
		{
			object obj10 = row[num11];
			SystemFlags systemFlags = ((!(obj10 is DBNull)) ? PropertyHelper.ConvertDataToSystemFlags(obj10) : SystemFlags.None);
			if (!PropertyHelper.AreValuesIdentical(_data.SystemFlags, systemFlags))
			{
				_data.SystemFlags = systemFlags;
				attributeMask |= AttributeMask.SystemFlags;
			}
		}
		int num12 = columnMapping[14];
		if (num12 != -1)
		{
			object obj11 = row[num12];
			string text4 = ((obj11 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj11));
			if (!PropertyHelper.AreValuesIdentical(_data.ErrorMessage, text4))
			{
				_data.ErrorMessage = text4;
				attributeMask |= AttributeMask.ErrorMessage;
			}
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if (postLoad)
		{
			_data.TableID.FixReferences(objectMap);
			Parent = _data.TableID.Object;
			if (Parent != null)
			{
				((Table)Parent).Partitions.Add(this);
			}
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.DataSourceID.FixReferences(objectMap);
		_data.PartitionStorageID.FixReferences(objectMap);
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
		if ((_data.Description_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 3, mode))
		{
			DDLUtil.AddProperty(xElement, "Description", PropertyHelper.ConvertStringToXml(_data.Description));
		}
		if (_data.DataSourceID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.DataSourceID.AddToXml(xElement, mode);
		}
		if ((_data.QueryDefinition_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 5, mode))
		{
			DDLUtil.AddProperty(xElement, "QueryDefinition", PropertyHelper.ConvertStringToXml(_data.QueryDefinition));
		}
		if ((_data.Type_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 7, mode))
		{
			DDLUtil.AddProperty(xElement, "Type", PropertyHelper.ConvertPartitionSourceTypeToXml(_data.Type));
		}
		if ((_data.Mode_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 9, mode))
		{
			DDLUtil.AddProperty(xElement, "Mode", PropertyHelper.ConvertModeTypeToXml(_data.Mode));
		}
		if ((_data.DataView_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 10, mode))
		{
			DDLUtil.AddProperty(xElement, "DataView", PropertyHelper.ConvertDataViewTypeToXml(_data.DataView));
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
		if (_data.Description_Changed)
		{
			DDLUtil.AddProperty(xElement, "Description", PropertyHelper.ConvertStringToXml(_data.Description));
		}
		if (_data.DataSourceID_Changed)
		{
			_data.DataSourceID.AddToXml(xElement);
		}
		if (_data.QueryDefinition_Changed)
		{
			DDLUtil.AddProperty(xElement, "QueryDefinition", PropertyHelper.ConvertStringToXml(_data.QueryDefinition));
		}
		if (_data.Type_Changed)
		{
			DDLUtil.AddProperty(xElement, "Type", PropertyHelper.ConvertPartitionSourceTypeToXml(_data.Type));
		}
		if (_data.Mode_Changed)
		{
			DDLUtil.AddProperty(xElement, "Mode", PropertyHelper.ConvertModeTypeToXml(_data.Mode));
		}
		if (_data.DataView_Changed)
		{
			DDLUtil.AddProperty(xElement, "DataView", PropertyHelper.ConvertDataViewTypeToXml(_data.DataView));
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.Partition, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			if (_data.Name_ChangedThroughRenameAPI)
			{
				requests.Add(new DDLRequest(DDLType.Rename, ObjectType.Partition, FormatRenameRequest()));
			}
			if (!IsOnlyRenamed)
			{
				if (!Server.DisableValidation && _data.Name_ChangedThroughRenameAPI)
				{
					throw new OopsException("Can't combine Rename request with other changes. Need to call Update before and after calling Rename.");
				}
				if (mode != ScriptGenerationMode.Upgrade)
				{
					requests.Add(new DDLRequest(DDLType.Alter, ObjectType.Partition, FormatAlterRequest()));
				}
				else
				{
					requests.Add(new DDLRequest(DDLType.Create, ObjectType.Partition, FormatAlterRequest()));
				}
			}
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.Partition, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	protected override void AddOOLBindingProperties(XElement row, Dictionary<string, object> propValues)
	{
		int num = 0;
		if (propValues.TryGetValue("DataSource", out var value))
		{
			MetadataObject metadataObject = (MetadataObject)value;
			Util.Verify(metadataObject == null || !metadataObject.ID.IsNull);
			DDLUtil.AddProperty(row, "DataSourceID", (metadataObject != null) ? metadataObject.ID.ToString() : "0");
			num++;
		}
		if (propValues.TryGetValue("QueryDefinition", out var value2))
		{
			DDLUtil.AddProperty(row, "QueryDefinition", PropertyHelper.ConvertStringToXml((string)value2));
			num++;
		}
		if (propValues.TryGetValue("Type", out var value3))
		{
			DDLUtil.AddProperty(row, "Type", PropertyHelper.ConvertPartitionSourceTypeToXml((PartitionSourceType)value3));
			num++;
		}
		if (num != propValues.Count)
		{
			throw new Exception("Not all specified out-of-line properties were used, it means you tried to override a property which can't be overridden.");
		}
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		Partition partition = (Partition)otherBase;
		if (Parent == null != (partition.Parent == null))
		{
			throw new CompareSchemaException(this, partition, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != partition.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, partition, "Different parent types: expected {0}, got {1}", Parent.ClassName, partition.Parent.ClassName);
			}
			Parent.ComparePath(partition.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)partition).Name)
		{
			throw new CompareSchemaException(this, partition, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)partition).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		Partition partition = (Partition)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != partition.ID)
		{
			throw new CompareSchemaException(this, partition, "Different object IDs: expected {0}, got {1}", base.ID, partition.ID);
		}
		_data.CompareData(partition._data, opts, this, partition);
		Annotations.Compare(partition.Annotations, opts);
		ExtendedMetadatas.Compare(partition.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<Partition ID={base.ID} \"{Name}\">";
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
