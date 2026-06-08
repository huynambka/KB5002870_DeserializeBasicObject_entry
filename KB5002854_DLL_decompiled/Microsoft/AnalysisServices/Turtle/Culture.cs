using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class Culture : MetadataObject, INamedObject, IRenameObject
{
	private class Data
	{
		internal string Name;

		internal DateTime ModifiedTime;

		internal DateTime StructureModifiedTime;

		internal ParentLink<Culture, Model> ModelID;

		internal ChildLink<Culture, LinguisticMetadata> LinguisticMetadataID;

		internal bool Name_Changed;

		internal bool Name_ChangedThroughRenameAPI;

		internal Data(Culture owner)
		{
			ModelID = new ParentLink<Culture, Model>(owner, "ModelID", 1);
			LinguisticMetadataID = new ChildLink<Culture, LinguisticMetadata>(owner, "LinguisticMetadataID", 3);
		}

		internal void ClearChangedFlags()
		{
			Name_Changed = false;
			Name_ChangedThroughRenameAPI = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical_2262436(Name, other.Name))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Name: expected {0}, got {1}", Name, other.Name);
			}
			LinguisticMetadataID.Compare(other.LinguisticMetadataID, opts, thisObj, otherObj);
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			ModifiedTime = other.ModifiedTime;
			StructureModifiedTime = other.StructureModifiedTime;
			if (copyIds)
			{
				ModelID.CopyID(other.ModelID);
				LinguisticMetadataID.CopyID(other.LinguisticMetadataID);
			}
			Name_Changed = other.Name_Changed;
			Name_ChangedThroughRenameAPI = other.Name_ChangedThroughRenameAPI;
		}

		internal void MarkAllChanged()
		{
			Name_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		ModelID,
		Name,
		LinguisticMetadataID,
		ModifiedTime,
		StructureModifiedTime
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		ModelID = 2,
		Name = 4,
		LinguisticMetadataID = 8,
		ModifiedTime = 0x10,
		StructureModifiedTime = 0x20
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
			mapping = new int[6];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("ModelID");
			mapping[2] = tbl.Columns.IndexOf("Name");
			mapping[3] = tbl.Columns.IndexOf("LinguisticMetadataID");
			mapping[4] = tbl.Columns.IndexOf("ModifiedTime");
			mapping[5] = tbl.Columns.IndexOf("StructureModifiedTime");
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

	public CultureObjectTranslationCollection ObjectTranslations { get; private set; }

	public CultureAnnotationCollection Annotations { get; private set; }

	public CultureExtendedMetadataCollection ExtendedMetadatas { get; private set; }

	public LinguisticMetadata LinguisticMetadata
	{
		get
		{
			return _data.LinguisticMetadataID.Object;
		}
		set
		{
			EnsureDatabaseModelOperation();
			_data.LinguisticMetadataID.Object = value;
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
				((Model)Parent).Cultures.OnRename(this, value);
			}
			if (!PropertyHelper.AreValuesIdentical(_data.Name, value))
			{
				EnsureDatabaseModelOperation();
				_data.Name = value;
				_data.Name_Changed = true;
			}
		}
	}

	public DateTime ModifiedTime => _data.ModifiedTime;

	public DateTime StructureModifiedTime => _data.StructureModifiedTime;

	bool INamedObject.HasNameChanged => _data.Name_Changed;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.Culture;

	internal override string ClassName => "Culture";

	internal override bool IsModified => _data.Name_Changed;

	private bool IsOnlyRenamed
	{
		get
		{
			if (_data.Name_Changed)
			{
				return _data.Name_ChangedThroughRenameAPI;
			}
			return false;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public Culture()
	{
		_data = new Data(this);
		_data.Name = "";
		ObjectTranslations = new CultureObjectTranslationCollection(this);
		Annotations = new CultureAnnotationCollection(this);
		ExtendedMetadatas = new CultureExtendedMetadataCollection(this);
	}

	public Culture CloneSubTreeNoReferences()
	{
		Culture culture = new Culture();
		culture.CopyFrom(this);
		foreach (ObjectTranslation objectTranslation in ObjectTranslations)
		{
			culture.ObjectTranslations.Add(objectTranslation.CloneSubTreeNoReferences());
		}
		foreach (Annotation annotation in Annotations)
		{
			culture.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			culture.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		culture.LinguisticMetadata = ((LinguisticMetadata != null) ? LinguisticMetadata.CloneSubTreeNoReferences() : null);
		return culture;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		foreach (ObjectTranslation objectTranslation in ObjectTranslations)
		{
			objectTranslation.WalkTree(action);
		}
		foreach (Annotation annotation in Annotations)
		{
			annotation.WalkTree(action);
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			extendedMetadata.WalkTree(action);
		}
		if (LinguisticMetadata != null)
		{
			LinguisticMetadata.WalkTree(action);
		}
	}

	internal override MetadataObject CloneData()
	{
		Culture culture = new Culture();
		culture.ID = base.ID;
		culture._data.CopyData(_data, copyIds: true);
		return culture;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		foreach (ObjectTranslation objectTranslation in ObjectTranslations)
		{
			objectTranslation.CollectObjects(objectMap);
		}
		foreach (Annotation annotation in Annotations)
		{
			annotation.CollectObjects(objectMap);
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			extendedMetadata.CollectObjects(objectMap);
		}
		if (LinguisticMetadata != null)
		{
			LinguisticMetadata.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(Culture other)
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
		ObjectTranslations.ShallowClear();
		Annotations.ShallowClear();
		ExtendedMetadatas.ShallowClear();
	}

	internal override void Update(MetadataObject otherBase, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Culture culture = (Culture)otherBase;
		base.ID = culture.ID;
		base.IsNew = false;
		_data.CopyData(culture._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		ObjectTranslations.Update(culture.ObjectTranslations, objectMap);
		Annotations.Update(culture.Annotations, objectMap);
		ExtendedMetadatas.Update(culture.ExtendedMetadatas, objectMap);
		_data.LinguisticMetadataID.Update(culture._data.LinguisticMetadataID, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		ObjectTranslations.UpdateNew(objectMap);
		Annotations.UpdateNew(objectMap);
		ExtendedMetadatas.UpdateNew(objectMap);
		_data.LinguisticMetadataID.UpdateNew(objectMap);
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
		_data.LinguisticMetadataID.Load(row, columnMapping);
		int num3 = columnMapping[4];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			if (!(obj2 is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj2);
			}
		}
		int num4 = columnMapping[5];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.StructureModifiedTime = PropertyHelper.ConvertDataToDateTime(obj3);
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
		if (_data.LinguisticMetadataID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.LinguisticMetadataID;
		}
		int num3 = columnMapping[4];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			DateTime dateTime = ((obj2 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj2));
			if (!PropertyHelper.AreValuesIdentical(_data.ModifiedTime, dateTime))
			{
				_data.ModifiedTime = dateTime;
				attributeMask |= AttributeMask.ModifiedTime;
			}
		}
		int num4 = columnMapping[5];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			DateTime dateTime2 = ((obj3 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj3));
			if (!PropertyHelper.AreValuesIdentical(_data.StructureModifiedTime, dateTime2))
			{
				_data.StructureModifiedTime = dateTime2;
				attributeMask |= AttributeMask.StructureModifiedTime;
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
				((Model)Parent).Cultures.Add(this);
			}
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.LinguisticMetadataID.FixReferences(objectMap);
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.Culture, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			if (_data.Name_ChangedThroughRenameAPI)
			{
				requests.Add(new DDLRequest(DDLType.Rename, ObjectType.Culture, FormatRenameRequest()));
			}
			if (!IsOnlyRenamed)
			{
				if (!Server.DisableValidation && _data.Name_ChangedThroughRenameAPI)
				{
					throw new OopsException("Can't combine Rename request with other changes. Need to call Update before and after calling Rename.");
				}
				if (mode != ScriptGenerationMode.Upgrade)
				{
					requests.Add(new DDLRequest(DDLType.Alter, ObjectType.Culture, FormatAlterRequest()));
				}
				else
				{
					requests.Add(new DDLRequest(DDLType.Create, ObjectType.Culture, FormatAlterRequest()));
				}
			}
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.Culture, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		ObjectTranslations.CollectRequests(mode, requests);
		if (LinguisticMetadata != null && !DDLUtil.SkipObject(LinguisticMetadata, mode))
		{
			LinguisticMetadata.CollectRequests(mode, requests);
		}
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		Culture culture = (Culture)otherBase;
		if (Parent == null != (culture.Parent == null))
		{
			throw new CompareSchemaException(this, culture, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != culture.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, culture, "Different parent types: expected {0}, got {1}", Parent.ClassName, culture.Parent.ClassName);
			}
			Parent.ComparePath(culture.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)culture).Name)
		{
			throw new CompareSchemaException(this, culture, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)culture).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		Culture culture = (Culture)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != culture.ID)
		{
			throw new CompareSchemaException(this, culture, "Different object IDs: expected {0}, got {1}", base.ID, culture.ID);
		}
		_data.CompareData(culture._data, opts, this, culture);
		ObjectTranslations.Compare(culture.ObjectTranslations, opts);
		Annotations.Compare(culture.Annotations, opts);
		ExtendedMetadatas.Compare(culture.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<Culture ID={base.ID} \"{Name}\">";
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
