using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class Hierarchy : MetadataObject, INamedObject, IRenameObject
{
	private class Data
	{
		internal string Name;

		internal string Description;

		internal bool IsHidden;

		internal ObjectState State;

		internal DateTime ModifiedTime;

		internal DateTime StructureModifiedTime;

		internal DateTime RefreshedTime;

		internal string DisplayFolder;

		internal ParentLink<Hierarchy, Table> TableID;

		internal ChildLink<Hierarchy, HierarchyStorage> HierarchyStorageID;

		internal bool Name_Changed;

		internal bool Description_Changed;

		internal bool IsHidden_Changed;

		internal bool DisplayFolder_Changed;

		internal bool Name_ChangedThroughRenameAPI;

		internal Data(Hierarchy owner)
		{
			TableID = new ParentLink<Hierarchy, Table>(owner, "TableID", 1);
			HierarchyStorageID = new ChildLink<Hierarchy, HierarchyStorage>(owner, "HierarchyStorageID", 6);
		}

		internal void ClearChangedFlags()
		{
			Name_Changed = false;
			Description_Changed = false;
			IsHidden_Changed = false;
			DisplayFolder_Changed = false;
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
			if (!PropertyHelper.AreValuesIdentical(IsHidden, other.IsHidden))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsHidden: expected {0}, got {1}", IsHidden, other.IsHidden);
			}
			if (!PropertyHelper.AreValuesIdentical(State, other.State))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong State: expected {0}, got {1}", State, other.State);
			}
			HierarchyStorageID.Compare(other.HierarchyStorageID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical_2262436(DisplayFolder, other.DisplayFolder))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DisplayFolder: expected {0}, got {1}", DisplayFolder, other.DisplayFolder);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			Description = other.Description;
			IsHidden = other.IsHidden;
			State = other.State;
			ModifiedTime = other.ModifiedTime;
			StructureModifiedTime = other.StructureModifiedTime;
			RefreshedTime = other.RefreshedTime;
			DisplayFolder = other.DisplayFolder;
			if (copyIds)
			{
				TableID.CopyID(other.TableID);
				HierarchyStorageID.CopyID(other.HierarchyStorageID);
			}
			Name_Changed = other.Name_Changed;
			Description_Changed = other.Description_Changed;
			IsHidden_Changed = other.IsHidden_Changed;
			DisplayFolder_Changed = other.DisplayFolder_Changed;
			Name_ChangedThroughRenameAPI = other.Name_ChangedThroughRenameAPI;
		}

		internal void MarkAllChanged()
		{
			Name_Changed = true;
			Description_Changed = true;
			IsHidden_Changed = true;
			DisplayFolder_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		TableID,
		Name,
		Description,
		IsHidden,
		State,
		HierarchyStorageID,
		ModifiedTime,
		StructureModifiedTime,
		RefreshedTime,
		DisplayFolder
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		TableID = 2,
		Name = 4,
		Description = 8,
		IsHidden = 0x10,
		State = 0x20,
		HierarchyStorageID = 0x40,
		ModifiedTime = 0x80,
		StructureModifiedTime = 0x100,
		RefreshedTime = 0x200,
		DisplayFolder = 0x400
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
			mapping[1] = tbl.Columns.IndexOf("TableID");
			mapping[2] = tbl.Columns.IndexOf("Name");
			mapping[3] = tbl.Columns.IndexOf("Description");
			mapping[4] = tbl.Columns.IndexOf("IsHidden");
			mapping[5] = tbl.Columns.IndexOf("State");
			mapping[6] = tbl.Columns.IndexOf("HierarchyStorageID");
			mapping[7] = tbl.Columns.IndexOf("ModifiedTime");
			mapping[8] = tbl.Columns.IndexOf("StructureModifiedTime");
			mapping[9] = tbl.Columns.IndexOf("RefreshedTime");
			mapping[10] = tbl.Columns.IndexOf("DisplayFolder");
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

	public HierarchyLevelCollection Levels { get; private set; }

	public HierarchyAnnotationCollection Annotations { get; private set; }

	public HierarchyExtendedMetadataCollection ExtendedMetadatas { get; private set; }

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
				((Table)Parent).Hierarchies.OnRename(this, value);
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

	public bool IsHidden
	{
		get
		{
			return _data.IsHidden;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.IsHidden, value))
			{
				EnsureDatabaseModelOperation();
				_data.IsHidden = value;
				_data.IsHidden_Changed = true;
			}
		}
	}

	public ObjectState State => _data.State;

	public HierarchyStorage HierarchyStorage => _data.HierarchyStorageID.Object;

	public DateTime ModifiedTime => _data.ModifiedTime;

	public DateTime StructureModifiedTime => _data.StructureModifiedTime;

	public DateTime RefreshedTime => _data.RefreshedTime;

	public string DisplayFolder
	{
		get
		{
			return _data.DisplayFolder;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.DisplayFolder, value))
			{
				EnsureDatabaseModelOperation();
				_data.DisplayFolder = value;
				_data.DisplayFolder_Changed = true;
			}
		}
	}

	bool INamedObject.HasNameChanged => _data.Name_Changed;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.Hierarchy;

	internal override string ClassName => "Hierarchy";

	internal override bool IsModified
	{
		get
		{
			if (!_data.Name_Changed && !_data.Description_Changed && !_data.IsHidden_Changed)
			{
				return _data.DisplayFolder_Changed;
			}
			return true;
		}
	}

	private bool IsOnlyRenamed
	{
		get
		{
			if (_data.Name_Changed && _data.Name_ChangedThroughRenameAPI && !_data.Description_Changed && !_data.IsHidden_Changed)
			{
				return !_data.DisplayFolder_Changed;
			}
			return false;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public Hierarchy()
	{
		_data = new Data(this);
		_data.Name = "";
		_data.Description = "";
		_data.State = PropertyHelper.ObjectStateDefaultFromXsd(4);
		_data.DisplayFolder = "";
		Levels = new HierarchyLevelCollection(this);
		Annotations = new HierarchyAnnotationCollection(this);
		ExtendedMetadatas = new HierarchyExtendedMetadataCollection(this);
	}

	public Hierarchy CloneSubTreeNoReferences()
	{
		Hierarchy hierarchy = new Hierarchy();
		hierarchy.CopyFrom(this);
		foreach (Level level in Levels)
		{
			hierarchy.Levels.Add(level.CloneSubTreeNoReferences());
		}
		foreach (Annotation annotation in Annotations)
		{
			hierarchy.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			hierarchy.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return hierarchy;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		foreach (Level level in Levels)
		{
			level.WalkTree(action);
		}
		foreach (Annotation annotation in Annotations)
		{
			annotation.WalkTree(action);
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			extendedMetadata.WalkTree(action);
		}
		if (HierarchyStorage != null)
		{
			HierarchyStorage.WalkTree(action);
		}
	}

	internal override MetadataObject CloneData()
	{
		Hierarchy hierarchy = new Hierarchy();
		hierarchy.ID = base.ID;
		hierarchy._data.CopyData(_data, copyIds: true);
		return hierarchy;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		foreach (Level level in Levels)
		{
			level.CollectObjects(objectMap);
		}
		foreach (Annotation annotation in Annotations)
		{
			annotation.CollectObjects(objectMap);
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			extendedMetadata.CollectObjects(objectMap);
		}
		if (HierarchyStorage != null)
		{
			HierarchyStorage.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(Hierarchy other)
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
		Levels.ShallowClear();
		Annotations.ShallowClear();
		ExtendedMetadatas.ShallowClear();
	}

	internal override void Update(MetadataObject otherBase, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Hierarchy hierarchy = (Hierarchy)otherBase;
		base.ID = hierarchy.ID;
		base.IsNew = false;
		_data.CopyData(hierarchy._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Levels.Update(hierarchy.Levels, objectMap);
		Annotations.Update(hierarchy.Annotations, objectMap);
		ExtendedMetadatas.Update(hierarchy.ExtendedMetadatas, objectMap);
		_data.HierarchyStorageID.Update(hierarchy._data.HierarchyStorageID, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		Levels.UpdateNew(objectMap);
		Annotations.UpdateNew(objectMap);
		ExtendedMetadatas.UpdateNew(objectMap);
		_data.HierarchyStorageID.UpdateNew(objectMap);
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
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.IsHidden = PropertyHelper.ConvertDataToBoolean(obj3);
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.State = PropertyHelper.ConvertDataToObjectState(obj4);
			}
		}
		_data.HierarchyStorageID.Load(row, columnMapping);
		int num6 = columnMapping[7];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			if (!(obj5 is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj5);
			}
		}
		int num7 = columnMapping[8];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			if (!(obj6 is DBNull))
			{
				_data.StructureModifiedTime = PropertyHelper.ConvertDataToDateTime(obj6);
			}
		}
		int num8 = columnMapping[9];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			if (!(obj7 is DBNull))
			{
				_data.RefreshedTime = PropertyHelper.ConvertDataToDateTime(obj7);
			}
		}
		int num9 = columnMapping[10];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			if (!(obj8 is DBNull))
			{
				_data.DisplayFolder = PropertyHelper.ConvertDataToString(obj8);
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
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			bool flag = !(obj3 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj3);
			if (!PropertyHelper.AreValuesIdentical(_data.IsHidden, flag))
			{
				_data.IsHidden = flag;
				attributeMask |= AttributeMask.IsHidden;
			}
		}
		int num5 = columnMapping[5];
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
		if (_data.HierarchyStorageID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.HierarchyStorageID;
		}
		int num6 = columnMapping[7];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			DateTime dateTime = ((obj5 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj5));
			if (!PropertyHelper.AreValuesIdentical(_data.ModifiedTime, dateTime))
			{
				_data.ModifiedTime = dateTime;
				attributeMask |= AttributeMask.ModifiedTime;
			}
		}
		int num7 = columnMapping[8];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			DateTime dateTime2 = ((obj6 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj6));
			if (!PropertyHelper.AreValuesIdentical(_data.StructureModifiedTime, dateTime2))
			{
				_data.StructureModifiedTime = dateTime2;
				attributeMask |= AttributeMask.StructureModifiedTime;
			}
		}
		int num8 = columnMapping[9];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			DateTime dateTime3 = ((obj7 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj7));
			if (!PropertyHelper.AreValuesIdentical(_data.RefreshedTime, dateTime3))
			{
				_data.RefreshedTime = dateTime3;
				attributeMask |= AttributeMask.RefreshedTime;
			}
		}
		int num9 = columnMapping[10];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			string text3 = ((obj8 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj8));
			if (!PropertyHelper.AreValuesIdentical(_data.DisplayFolder, text3))
			{
				_data.DisplayFolder = text3;
				attributeMask |= AttributeMask.DisplayFolder;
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
				((Table)Parent).Hierarchies.Add(this);
			}
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.HierarchyStorageID.FixReferences(objectMap);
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
		if ((_data.IsHidden_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 4, mode))
		{
			DDLUtil.AddProperty(xElement, "IsHidden", PropertyHelper.ConvertBooleanToXml(_data.IsHidden));
		}
		if ((_data.DisplayFolder_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 10, mode))
		{
			DDLUtil.AddProperty(xElement, "DisplayFolder", PropertyHelper.ConvertStringToXml(_data.DisplayFolder));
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
		if (_data.IsHidden_Changed)
		{
			DDLUtil.AddProperty(xElement, "IsHidden", PropertyHelper.ConvertBooleanToXml(_data.IsHidden));
		}
		if (_data.DisplayFolder_Changed)
		{
			DDLUtil.AddProperty(xElement, "DisplayFolder", PropertyHelper.ConvertStringToXml(_data.DisplayFolder));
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.Hierarchy, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			if (_data.Name_ChangedThroughRenameAPI)
			{
				requests.Add(new DDLRequest(DDLType.Rename, ObjectType.Hierarchy, FormatRenameRequest()));
			}
			if (!IsOnlyRenamed)
			{
				if (!Server.DisableValidation && _data.Name_ChangedThroughRenameAPI)
				{
					throw new OopsException("Can't combine Rename request with other changes. Need to call Update before and after calling Rename.");
				}
				if (mode != ScriptGenerationMode.Upgrade)
				{
					requests.Add(new DDLRequest(DDLType.Alter, ObjectType.Hierarchy, FormatAlterRequest()));
				}
				else
				{
					requests.Add(new DDLRequest(DDLType.Create, ObjectType.Hierarchy, FormatAlterRequest()));
				}
			}
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.Hierarchy, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Levels.CollectRequests(mode, requests);
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		Hierarchy hierarchy = (Hierarchy)otherBase;
		if (Parent == null != (hierarchy.Parent == null))
		{
			throw new CompareSchemaException(this, hierarchy, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != hierarchy.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, hierarchy, "Different parent types: expected {0}, got {1}", Parent.ClassName, hierarchy.Parent.ClassName);
			}
			Parent.ComparePath(hierarchy.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)hierarchy).Name)
		{
			throw new CompareSchemaException(this, hierarchy, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)hierarchy).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		Hierarchy hierarchy = (Hierarchy)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != hierarchy.ID)
		{
			throw new CompareSchemaException(this, hierarchy, "Different object IDs: expected {0}, got {1}", base.ID, hierarchy.ID);
		}
		_data.CompareData(hierarchy._data, opts, this, hierarchy);
		Levels.Compare(hierarchy.Levels, opts);
		Annotations.Compare(hierarchy.Annotations, opts);
		ExtendedMetadatas.Compare(hierarchy.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<Hierarchy ID={base.ID} \"{Name}\">";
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
