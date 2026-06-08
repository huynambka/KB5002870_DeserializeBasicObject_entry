using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class Variation : MetadataObject, INamedObject, IRenameObject
{
	private class Data
	{
		internal string Name;

		internal string Description;

		internal bool IsDefault;

		internal ParentLink<Variation, Column> ColumnID;

		internal GenericObjectLink<Variation, Relationship> RelationshipID;

		internal GenericObjectLink<Variation, Hierarchy> DefaultHierarchyID;

		internal GenericObjectLink<Variation, Column> DefaultColumnID;

		internal bool Name_Changed;

		internal bool Description_Changed;

		internal bool RelationshipID_Changed;

		internal bool DefaultHierarchyID_Changed;

		internal bool DefaultColumnID_Changed;

		internal bool IsDefault_Changed;

		internal bool Name_ChangedThroughRenameAPI;

		internal Data(Variation owner)
		{
			ColumnID = new ParentLink<Variation, Column>(owner, "ColumnID", 1);
			RelationshipID = new GenericObjectLink<Variation, Relationship>(owner, "RelationshipID", 4);
			DefaultHierarchyID = new GenericObjectLink<Variation, Hierarchy>(owner, "DefaultHierarchyID", 5);
			DefaultColumnID = new GenericObjectLink<Variation, Column>(owner, "DefaultColumnID", 6);
		}

		internal void ClearChangedFlags()
		{
			Name_Changed = false;
			Description_Changed = false;
			RelationshipID_Changed = false;
			DefaultHierarchyID_Changed = false;
			DefaultColumnID_Changed = false;
			IsDefault_Changed = false;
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
			RelationshipID.Compare(other.RelationshipID, opts, thisObj, otherObj);
			DefaultHierarchyID.Compare(other.DefaultHierarchyID, opts, thisObj, otherObj);
			DefaultColumnID.Compare(other.DefaultColumnID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical(IsDefault, other.IsDefault))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsDefault: expected {0}, got {1}", IsDefault, other.IsDefault);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			Description = other.Description;
			IsDefault = other.IsDefault;
			if (copyIds)
			{
				ColumnID.CopyID(other.ColumnID);
				RelationshipID.CopyID(other.RelationshipID);
				DefaultHierarchyID.CopyID(other.DefaultHierarchyID);
				DefaultColumnID.CopyID(other.DefaultColumnID);
			}
			Name_Changed = other.Name_Changed;
			Description_Changed = other.Description_Changed;
			RelationshipID_Changed = other.RelationshipID_Changed;
			DefaultHierarchyID_Changed = other.DefaultHierarchyID_Changed;
			DefaultColumnID_Changed = other.DefaultColumnID_Changed;
			IsDefault_Changed = other.IsDefault_Changed;
			Name_ChangedThroughRenameAPI = other.Name_ChangedThroughRenameAPI;
		}

		internal void MarkAllChanged()
		{
			Name_Changed = true;
			Description_Changed = true;
			RelationshipID_Changed = true;
			DefaultHierarchyID_Changed = true;
			DefaultColumnID_Changed = true;
			IsDefault_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		ColumnID,
		Name,
		Description,
		RelationshipID,
		DefaultHierarchyID,
		DefaultColumnID,
		IsDefault
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		ColumnID = 2,
		Name = 4,
		Description = 8,
		RelationshipID = 0x10,
		DefaultHierarchyID = 0x20,
		DefaultColumnID = 0x40,
		IsDefault = 0x80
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
			if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
			{
				throw new InvalidOperationException("Cannot create a mapper for an object violating the compatibility SKU");
			}
			mapping = new int[8];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("ColumnID");
			mapping[2] = tbl.Columns.IndexOf("Name");
			mapping[3] = tbl.Columns.IndexOf("Description");
			mapping[4] = tbl.Columns.IndexOf("RelationshipID");
			mapping[5] = tbl.Columns.IndexOf("DefaultHierarchyID");
			mapping[6] = tbl.Columns.IndexOf("DefaultColumnID");
			mapping[7] = tbl.Columns.IndexOf("IsDefault");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("ColumnID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.ColumnID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is Column);
			_data.ColumnID.Object = (Column)value;
		}
	}

	public Column Column => (Column)Parent;

	public VariationAnnotationCollection Annotations { get; private set; }

	public VariationExtendedMetadataCollection ExtendedMetadatas { get; private set; }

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
				((Column)Parent).Variations.OnRename(this, value);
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

	public Relationship Relationship
	{
		get
		{
			return _data.RelationshipID.Object;
		}
		set
		{
			if (!_data.RelationshipID.IsEqual(value))
			{
				EnsureDatabaseModelOperation();
				_data.RelationshipID.Object = value;
				_data.RelationshipID_Changed = true;
			}
		}
	}

	public Hierarchy DefaultHierarchy
	{
		get
		{
			return _data.DefaultHierarchyID.Object;
		}
		set
		{
			if (!_data.DefaultHierarchyID.IsEqual(value))
			{
				EnsureDatabaseModelOperation();
				_data.DefaultHierarchyID.Object = value;
				_data.DefaultHierarchyID_Changed = true;
			}
		}
	}

	public Column DefaultColumn
	{
		get
		{
			return _data.DefaultColumnID.Object;
		}
		set
		{
			if (!_data.DefaultColumnID.IsEqual(value))
			{
				EnsureDatabaseModelOperation();
				_data.DefaultColumnID.Object = value;
				_data.DefaultColumnID_Changed = true;
			}
		}
	}

	public bool IsDefault
	{
		get
		{
			return _data.IsDefault;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.IsDefault, value))
			{
				EnsureDatabaseModelOperation();
				_data.IsDefault = value;
				_data.IsDefault_Changed = true;
			}
		}
	}

	bool INamedObject.HasNameChanged => _data.Name_Changed;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.Variation;

	internal override string ClassName => "Variation";

	internal override bool IsModified
	{
		get
		{
			if (!_data.Name_Changed && !_data.Description_Changed && !_data.RelationshipID_Changed && !_data.DefaultHierarchyID_Changed && !_data.DefaultColumnID_Changed)
			{
				return _data.IsDefault_Changed;
			}
			return true;
		}
	}

	private bool IsOnlyRenamed
	{
		get
		{
			if (_data.Name_Changed && _data.Name_ChangedThroughRenameAPI && !_data.Description_Changed && !_data.RelationshipID_Changed && !_data.DefaultHierarchyID_Changed && !_data.DefaultColumnID_Changed)
			{
				return !_data.IsDefault_Changed;
			}
			return false;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public Variation()
	{
		_data = new Data(this);
		_data.Name = "";
		_data.Description = "";
		_data.IsDefault = PropertyHelper.BooleanDefaultFromXsd(value: false);
		Annotations = new VariationAnnotationCollection(this);
		ExtendedMetadatas = new VariationExtendedMetadataCollection(this);
	}

	public Variation CloneSubTreeNoReferences()
	{
		Variation variation = new Variation();
		variation.CopyFrom(this);
		foreach (Annotation annotation in Annotations)
		{
			variation.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			variation.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return variation;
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
		Variation variation = new Variation();
		variation.ID = base.ID;
		variation._data.CopyData(_data, copyIds: true);
		return variation;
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

	internal void CopyFrom(Variation other)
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
		Variation variation = (Variation)otherBase;
		base.ID = variation.ID;
		base.IsNew = false;
		_data.CopyData(variation._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Annotations.Update(variation.Annotations, objectMap);
		ExtendedMetadatas.Update(variation.ExtendedMetadatas, objectMap);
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
		if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
		{
			throw new InvalidOperationException("Cannot load an object violating the compatibility SKU");
		}
		int num = columnMapping[0];
		if (num < 0)
		{
			Util.Oops("ID column is missing in the discover result");
		}
		base.ID = (ulong)row[num];
		base.IsNew = false;
		_data.ColumnID.Load(row, columnMapping);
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
		_data.RelationshipID.Load(row, columnMapping);
		_data.DefaultHierarchyID.Load(row, columnMapping);
		_data.DefaultColumnID.Load(row, columnMapping);
		int num4 = columnMapping[7];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.IsDefault = PropertyHelper.ConvertDataToBoolean(obj3);
			}
		}
	}

	internal override void ApplyImpact(DataRow row, int[] columnMapping, out ulong uAttributeMask)
	{
		if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
		{
			throw new InvalidOperationException("Cannot load an object violating the compatibility SKU");
		}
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
		if (_data.RelationshipID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.RelationshipID;
		}
		if (_data.DefaultHierarchyID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.DefaultHierarchyID;
		}
		if (_data.DefaultColumnID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.DefaultColumnID;
		}
		int num4 = columnMapping[7];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			bool flag = !(obj3 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj3);
			if (!PropertyHelper.AreValuesIdentical(_data.IsDefault, flag))
			{
				_data.IsDefault = flag;
				attributeMask |= AttributeMask.IsDefault;
			}
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
		{
			throw new InvalidOperationException("Cannot fix references in an object violating the compatibility SKU");
		}
		if (postLoad)
		{
			_data.ColumnID.FixReferences(objectMap);
			Parent = _data.ColumnID.Object;
			if (Parent != null)
			{
				((Column)Parent).Variations.Add(this);
			}
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.RelationshipID.FixReferences(objectMap);
		_data.DefaultHierarchyID.FixReferences(objectMap);
		_data.DefaultColumnID.FixReferences(objectMap);
	}

	private XElement FormatCreateRequest(ScriptGenerationMode mode)
	{
		if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
		{
			throw new InvalidOperationException("Cannot format a DDL request for an object violating the compatibility SKU");
		}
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
		if (_data.RelationshipID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.RelationshipID.AddToXml(xElement, mode);
		}
		if (_data.DefaultHierarchyID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.DefaultHierarchyID.AddToXml(xElement, mode);
		}
		if (_data.DefaultColumnID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.DefaultColumnID.AddToXml(xElement, mode);
		}
		if ((_data.IsDefault_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 7, mode))
		{
			DDLUtil.AddProperty(xElement, "IsDefault", PropertyHelper.ConvertBooleanToXml(_data.IsDefault));
		}
		return xElement;
	}

	private XElement FormatRenameRequest()
	{
		if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
		{
			throw new InvalidOperationException("Cannot format a DDL request for an object violating the compatibility SKU");
		}
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Rename);
		DDLUtil.AddProperty(xElement, "Name", PropertyHelper.ConvertStringToXml(_data.Name));
		return xElement;
	}

	private XElement FormatAlterRequest()
	{
		if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
		{
			throw new InvalidOperationException("Cannot format a DDL request for an object violating the compatibility SKU");
		}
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
		if (_data.RelationshipID_Changed)
		{
			_data.RelationshipID.AddToXml(xElement);
		}
		if (_data.DefaultHierarchyID_Changed)
		{
			_data.DefaultHierarchyID.AddToXml(xElement);
		}
		if (_data.DefaultColumnID_Changed)
		{
			_data.DefaultColumnID.AddToXml(xElement);
		}
		if (_data.IsDefault_Changed)
		{
			DDLUtil.AddProperty(xElement, "IsDefault", PropertyHelper.ConvertBooleanToXml(_data.IsDefault));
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.Variation, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			if (_data.Name_ChangedThroughRenameAPI)
			{
				requests.Add(new DDLRequest(DDLType.Rename, ObjectType.Variation, FormatRenameRequest()));
			}
			if (!IsOnlyRenamed)
			{
				if (!Server.DisableValidation && _data.Name_ChangedThroughRenameAPI)
				{
					throw new OopsException("Can't combine Rename request with other changes. Need to call Update before and after calling Rename.");
				}
				if (mode != ScriptGenerationMode.Upgrade)
				{
					requests.Add(new DDLRequest(DDLType.Alter, ObjectType.Variation, FormatAlterRequest()));
				}
				else
				{
					requests.Add(new DDLRequest(DDLType.Create, ObjectType.Variation, FormatAlterRequest()));
				}
			}
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.Variation, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		Variation variation = (Variation)otherBase;
		if (Parent == null != (variation.Parent == null))
		{
			throw new CompareSchemaException(this, variation, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != variation.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, variation, "Different parent types: expected {0}, got {1}", Parent.ClassName, variation.Parent.ClassName);
			}
			Parent.ComparePath(variation.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)variation).Name)
		{
			throw new CompareSchemaException(this, variation, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)variation).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		Variation variation = (Variation)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != variation.ID)
		{
			throw new CompareSchemaException(this, variation, "Different object IDs: expected {0}, got {1}", base.ID, variation.ID);
		}
		_data.CompareData(variation._data, opts, this, variation);
		Annotations.Compare(variation.Annotations, opts);
		ExtendedMetadatas.Compare(variation.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<Variation ID={base.ID} \"{Name}\">";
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
