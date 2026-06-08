using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class Level : MetadataObject, INamedObject, IRenameObject
{
	private class Data
	{
		internal int Ordinal;

		internal string Name;

		internal string Description;

		internal DateTime ModifiedTime;

		internal ParentLink<Level, Hierarchy> HierarchyID;

		internal GenericObjectLink<Level, Column> ColumnID;

		internal bool Ordinal_Changed;

		internal bool Name_Changed;

		internal bool Description_Changed;

		internal bool ColumnID_Changed;

		internal bool Name_ChangedThroughRenameAPI;

		internal Data(Level owner)
		{
			HierarchyID = new ParentLink<Level, Hierarchy>(owner, "HierarchyID", 1);
			ColumnID = new GenericObjectLink<Level, Column>(owner, "ColumnID", 5);
		}

		internal void ClearChangedFlags()
		{
			Ordinal_Changed = false;
			Name_Changed = false;
			Description_Changed = false;
			ColumnID_Changed = false;
			Name_ChangedThroughRenameAPI = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical(Ordinal, other.Ordinal))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Ordinal: expected {0}, got {1}", Ordinal, other.Ordinal);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(Name, other.Name))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Name: expected {0}, got {1}", Name, other.Name);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(Description, other.Description))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Description: expected {0}, got {1}", Description, other.Description);
			}
			ColumnID.Compare(other.ColumnID, opts, thisObj, otherObj);
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Ordinal = other.Ordinal;
			Name = other.Name;
			Description = other.Description;
			ModifiedTime = other.ModifiedTime;
			if (copyIds)
			{
				HierarchyID.CopyID(other.HierarchyID);
				ColumnID.CopyID(other.ColumnID);
			}
			Ordinal_Changed = other.Ordinal_Changed;
			Name_Changed = other.Name_Changed;
			Description_Changed = other.Description_Changed;
			ColumnID_Changed = other.ColumnID_Changed;
			Name_ChangedThroughRenameAPI = other.Name_ChangedThroughRenameAPI;
		}

		internal void MarkAllChanged()
		{
			Ordinal_Changed = true;
			Name_Changed = true;
			Description_Changed = true;
			ColumnID_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		HierarchyID,
		Ordinal,
		Name,
		Description,
		ColumnID,
		ModifiedTime
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		HierarchyID = 2,
		Ordinal = 4,
		Name = 8,
		Description = 0x10,
		ColumnID = 0x20,
		ModifiedTime = 0x40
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
			mapping[2] = tbl.Columns.IndexOf("Ordinal");
			mapping[3] = tbl.Columns.IndexOf("Name");
			mapping[4] = tbl.Columns.IndexOf("Description");
			mapping[5] = tbl.Columns.IndexOf("ColumnID");
			mapping[6] = tbl.Columns.IndexOf("ModifiedTime");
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

	public Hierarchy Hierarchy => (Hierarchy)Parent;

	public LevelAnnotationCollection Annotations { get; private set; }

	public LevelExtendedMetadataCollection ExtendedMetadatas { get; private set; }

	public int Ordinal
	{
		get
		{
			return _data.Ordinal;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Ordinal, value))
			{
				EnsureDatabaseModelOperation();
				_data.Ordinal = value;
				_data.Ordinal_Changed = true;
			}
		}
	}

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
				((Hierarchy)Parent).Levels.OnRename(this, value);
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

	public Column Column
	{
		get
		{
			return _data.ColumnID.Object;
		}
		set
		{
			if (!_data.ColumnID.IsEqual(value))
			{
				EnsureDatabaseModelOperation();
				_data.ColumnID.Object = value;
				_data.ColumnID_Changed = true;
			}
		}
	}

	public DateTime ModifiedTime => _data.ModifiedTime;

	bool INamedObject.HasNameChanged => _data.Name_Changed;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.Level;

	internal override string ClassName => "Level";

	internal override bool IsModified
	{
		get
		{
			if (!_data.Ordinal_Changed && !_data.Name_Changed && !_data.Description_Changed)
			{
				return _data.ColumnID_Changed;
			}
			return true;
		}
	}

	private bool IsOnlyRenamed
	{
		get
		{
			if (!_data.Ordinal_Changed && _data.Name_Changed && _data.Name_ChangedThroughRenameAPI && !_data.Description_Changed)
			{
				return !_data.ColumnID_Changed;
			}
			return false;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public Level()
	{
		_data = new Data(this);
		_data.Ordinal = PropertyHelper.Int32DefaultFromXsd(-1);
		_data.Name = "";
		_data.Description = "";
		Annotations = new LevelAnnotationCollection(this);
		ExtendedMetadatas = new LevelExtendedMetadataCollection(this);
	}

	public Level CloneSubTreeNoReferences()
	{
		Level level = new Level();
		level.CopyFrom(this);
		foreach (Annotation annotation in Annotations)
		{
			level.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			level.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return level;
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
	}

	internal override MetadataObject CloneData()
	{
		Level level = new Level();
		level.ID = base.ID;
		level._data.CopyData(_data, copyIds: true);
		return level;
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
	}

	internal void CopyFrom(Level other)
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
		Level level = (Level)otherBase;
		base.ID = level.ID;
		base.IsNew = false;
		_data.CopyData(level._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Annotations.Update(level.Annotations, objectMap);
		ExtendedMetadatas.Update(level.ExtendedMetadatas, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		Annotations.UpdateNew(objectMap);
		ExtendedMetadatas.UpdateNew(objectMap);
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
				_data.Ordinal = PropertyHelper.ConvertDataToInt32(obj);
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			if (!(obj2 is DBNull))
			{
				_data.Name = PropertyHelper.ConvertDataToString(obj2);
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.Description = PropertyHelper.ConvertDataToString(obj3);
			}
		}
		_data.ColumnID.Load(row, columnMapping);
		int num5 = columnMapping[6];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj4);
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
			int num3 = ((!(obj is DBNull)) ? PropertyHelper.ConvertDataToInt32(obj) : 0);
			if (!PropertyHelper.AreValuesIdentical(_data.Ordinal, num3))
			{
				_data.Ordinal = num3;
				attributeMask |= AttributeMask.Ordinal;
			}
		}
		int num4 = columnMapping[3];
		if (num4 != -1)
		{
			object obj2 = row[num4];
			string text = ((obj2 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj2));
			if (!PropertyHelper.AreValuesIdentical(_data.Name, text))
			{
				_data.Name = text;
				attributeMask |= AttributeMask.Name;
			}
		}
		int num5 = columnMapping[4];
		if (num5 != -1)
		{
			object obj3 = row[num5];
			string text2 = ((obj3 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj3));
			if (!PropertyHelper.AreValuesIdentical(_data.Description, text2))
			{
				_data.Description = text2;
				attributeMask |= AttributeMask.Description;
			}
		}
		if (_data.ColumnID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.ColumnID;
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj4 = row[num6];
			DateTime dateTime = ((obj4 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj4));
			if (!PropertyHelper.AreValuesIdentical(_data.ModifiedTime, dateTime))
			{
				_data.ModifiedTime = dateTime;
				attributeMask |= AttributeMask.ModifiedTime;
			}
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if (postLoad)
		{
			_data.HierarchyID.FixReferences(objectMap);
			Parent = _data.HierarchyID.Object;
			if (Parent != null)
			{
				((Hierarchy)Parent).Levels.Add(this);
			}
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.ColumnID.FixReferences(objectMap);
	}

	private XElement FormatCreateRequest(ScriptGenerationMode mode)
	{
		if (mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Regular && mode != ScriptGenerationMode.Upgrade)
		{
			Util.Oops("Unknown script generation mode {0}", mode);
		}
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Create, mode);
		if ((_data.Ordinal_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 2, mode))
		{
			DDLUtil.AddProperty(xElement, "Ordinal", PropertyHelper.ConvertInt32ToXml(_data.Ordinal));
		}
		if ((_data.Name_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 3, mode))
		{
			DDLUtil.AddProperty(xElement, "Name", PropertyHelper.ConvertStringToXml(_data.Name));
		}
		if ((_data.Description_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 4, mode))
		{
			DDLUtil.AddProperty(xElement, "Description", PropertyHelper.ConvertStringToXml(_data.Description));
		}
		if (_data.ColumnID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.ColumnID.AddToXml(xElement, mode);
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
		if (_data.Ordinal_Changed)
		{
			DDLUtil.AddProperty(xElement, "Ordinal", PropertyHelper.ConvertInt32ToXml(_data.Ordinal));
		}
		if (_data.Name_Changed && !_data.Name_ChangedThroughRenameAPI)
		{
			DDLUtil.AddProperty(xElement, "Name", PropertyHelper.ConvertStringToXml(_data.Name));
		}
		if (_data.Description_Changed)
		{
			DDLUtil.AddProperty(xElement, "Description", PropertyHelper.ConvertStringToXml(_data.Description));
		}
		if (_data.ColumnID_Changed)
		{
			_data.ColumnID.AddToXml(xElement);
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.Level, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			if (_data.Name_ChangedThroughRenameAPI)
			{
				requests.Add(new DDLRequest(DDLType.Rename, ObjectType.Level, FormatRenameRequest()));
			}
			if (!IsOnlyRenamed)
			{
				if (!Server.DisableValidation && _data.Name_ChangedThroughRenameAPI)
				{
					throw new OopsException("Can't combine Rename request with other changes. Need to call Update before and after calling Rename.");
				}
				if (mode != ScriptGenerationMode.Upgrade)
				{
					requests.Add(new DDLRequest(DDLType.Alter, ObjectType.Level, FormatAlterRequest()));
				}
				else
				{
					requests.Add(new DDLRequest(DDLType.Create, ObjectType.Level, FormatAlterRequest()));
				}
			}
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.Level, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		Level level = (Level)otherBase;
		if (Parent == null != (level.Parent == null))
		{
			throw new CompareSchemaException(this, level, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != level.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, level, "Different parent types: expected {0}, got {1}", Parent.ClassName, level.Parent.ClassName);
			}
			Parent.ComparePath(level.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)level).Name)
		{
			throw new CompareSchemaException(this, level, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)level).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		Level level = (Level)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != level.ID)
		{
			throw new CompareSchemaException(this, level, "Different object IDs: expected {0}, got {1}", base.ID, level.ID);
		}
		_data.CompareData(level._data, opts, this, level);
		Annotations.Compare(level.Annotations, opts);
		ExtendedMetadatas.Compare(level.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<Level ID={base.ID} \"{Name}\">";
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
