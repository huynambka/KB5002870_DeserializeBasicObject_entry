using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class Perspective : MetadataObject, INamedObject, IRenameObject
{
	private class Data
	{
		internal string Name;

		internal string Description;

		internal DateTime ModifiedTime;

		internal ParentLink<Perspective, Model> ModelID;

		internal bool Name_Changed;

		internal bool Description_Changed;

		internal bool Name_ChangedThroughRenameAPI;

		internal Data(Perspective owner)
		{
			ModelID = new ParentLink<Perspective, Model>(owner, "ModelID", 1);
		}

		internal void ClearChangedFlags()
		{
			Name_Changed = false;
			Description_Changed = false;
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
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			Description = other.Description;
			ModifiedTime = other.ModifiedTime;
			if (copyIds)
			{
				ModelID.CopyID(other.ModelID);
			}
			Name_Changed = other.Name_Changed;
			Description_Changed = other.Description_Changed;
			Name_ChangedThroughRenameAPI = other.Name_ChangedThroughRenameAPI;
		}

		internal void MarkAllChanged()
		{
			Name_Changed = true;
			Description_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		ModelID,
		Name,
		Description,
		ModifiedTime
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		ModelID = 2,
		Name = 4,
		Description = 8,
		ModifiedTime = 0x10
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
			mapping = new int[5];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("ModelID");
			mapping[2] = tbl.Columns.IndexOf("Name");
			mapping[3] = tbl.Columns.IndexOf("Description");
			mapping[4] = tbl.Columns.IndexOf("ModifiedTime");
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

	public PerspectivePerspectiveTableCollection PerspectiveTables { get; private set; }

	public PerspectiveAnnotationCollection Annotations { get; private set; }

	public PerspectiveExtendedMetadataCollection ExtendedMetadatas { get; private set; }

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
				((Model)Parent).Perspectives.OnRename(this, value);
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

	public DateTime ModifiedTime => _data.ModifiedTime;

	bool INamedObject.HasNameChanged => _data.Name_Changed;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.Perspective;

	internal override string ClassName => "Perspective";

	internal override bool IsModified
	{
		get
		{
			if (!_data.Name_Changed)
			{
				return _data.Description_Changed;
			}
			return true;
		}
	}

	private bool IsOnlyRenamed
	{
		get
		{
			if (_data.Name_Changed && _data.Name_ChangedThroughRenameAPI)
			{
				return !_data.Description_Changed;
			}
			return false;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public Perspective()
	{
		_data = new Data(this);
		_data.Name = "";
		_data.Description = "";
		PerspectiveTables = new PerspectivePerspectiveTableCollection(this);
		Annotations = new PerspectiveAnnotationCollection(this);
		ExtendedMetadatas = new PerspectiveExtendedMetadataCollection(this);
	}

	public Perspective CloneSubTreeNoReferences()
	{
		Perspective perspective = new Perspective();
		perspective.CopyFrom(this);
		foreach (PerspectiveTable perspectiveTable in PerspectiveTables)
		{
			perspective.PerspectiveTables.Add(perspectiveTable.CloneSubTreeNoReferences());
		}
		foreach (Annotation annotation in Annotations)
		{
			perspective.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			perspective.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return perspective;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		foreach (PerspectiveTable perspectiveTable in PerspectiveTables)
		{
			perspectiveTable.WalkTree(action);
		}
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
		Perspective perspective = new Perspective();
		perspective.ID = base.ID;
		perspective._data.CopyData(_data, copyIds: true);
		return perspective;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		foreach (PerspectiveTable perspectiveTable in PerspectiveTables)
		{
			perspectiveTable.CollectObjects(objectMap);
		}
		foreach (Annotation annotation in Annotations)
		{
			annotation.CollectObjects(objectMap);
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			extendedMetadata.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(Perspective other)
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
		PerspectiveTables.ShallowClear();
		Annotations.ShallowClear();
		ExtendedMetadatas.ShallowClear();
	}

	internal override void Update(MetadataObject otherBase, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Perspective perspective = (Perspective)otherBase;
		base.ID = perspective.ID;
		base.IsNew = false;
		_data.CopyData(perspective._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		PerspectiveTables.Update(perspective.PerspectiveTables, objectMap);
		Annotations.Update(perspective.Annotations, objectMap);
		ExtendedMetadatas.Update(perspective.ExtendedMetadatas, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		PerspectiveTables.UpdateNew(objectMap);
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
				_data.Description = PropertyHelper.ConvertDataToString(obj2);
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj3);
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
			DateTime dateTime = ((obj3 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj3));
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
			_data.ModelID.FixReferences(objectMap);
			Parent = _data.ModelID.Object;
			if (Parent != null)
			{
				((Model)Parent).Perspectives.Add(this);
			}
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.Perspective, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			if (_data.Name_ChangedThroughRenameAPI)
			{
				requests.Add(new DDLRequest(DDLType.Rename, ObjectType.Perspective, FormatRenameRequest()));
			}
			if (!IsOnlyRenamed)
			{
				if (!Server.DisableValidation && _data.Name_ChangedThroughRenameAPI)
				{
					throw new OopsException("Can't combine Rename request with other changes. Need to call Update before and after calling Rename.");
				}
				if (mode != ScriptGenerationMode.Upgrade)
				{
					requests.Add(new DDLRequest(DDLType.Alter, ObjectType.Perspective, FormatAlterRequest()));
				}
				else
				{
					requests.Add(new DDLRequest(DDLType.Create, ObjectType.Perspective, FormatAlterRequest()));
				}
			}
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.Perspective, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		PerspectiveTables.CollectRequests(mode, requests);
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		Perspective perspective = (Perspective)otherBase;
		if (Parent == null != (perspective.Parent == null))
		{
			throw new CompareSchemaException(this, perspective, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != perspective.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, perspective, "Different parent types: expected {0}, got {1}", Parent.ClassName, perspective.Parent.ClassName);
			}
			Parent.ComparePath(perspective.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)perspective).Name)
		{
			throw new CompareSchemaException(this, perspective, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)perspective).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		Perspective perspective = (Perspective)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != perspective.ID)
		{
			throw new CompareSchemaException(this, perspective, "Different object IDs: expected {0}, got {1}", base.ID, perspective.ID);
		}
		_data.CompareData(perspective._data, opts, this, perspective);
		PerspectiveTables.Compare(perspective.PerspectiveTables, opts);
		Annotations.Compare(perspective.Annotations, opts);
		ExtendedMetadatas.Compare(perspective.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<Perspective ID={base.ID} \"{Name}\">";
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
