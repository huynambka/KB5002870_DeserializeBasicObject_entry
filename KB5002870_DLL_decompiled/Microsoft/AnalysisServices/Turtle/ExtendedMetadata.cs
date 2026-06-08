using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class ExtendedMetadata : MetadataObject, INamedObject, IRenameObject
{
	private class Data
	{
		internal string Name;

		internal ExtendedMetadataValueType ValueType;

		internal string Value;

		internal DateTime ModifiedTime;

		internal UntypedParentLink<ExtendedMetadata> ObjectID;

		internal bool Name_Changed;

		internal bool ValueType_Changed;

		internal bool Value_Changed;

		internal bool Name_ChangedThroughRenameAPI;

		internal Data(ExtendedMetadata owner)
		{
			ObjectID = new UntypedParentLink<ExtendedMetadata>(owner, "ObjectID", "ObjectType", 1, 2);
		}

		internal void ClearChangedFlags()
		{
			Name_Changed = false;
			ValueType_Changed = false;
			Value_Changed = false;
			Name_ChangedThroughRenameAPI = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical_2262436(Name, other.Name))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Name: expected {0}, got {1}", Name, other.Name);
			}
			if (!PropertyHelper.AreValuesIdentical(ValueType, other.ValueType))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong ValueType: expected {0}, got {1}", ValueType, other.ValueType);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(Value, other.Value))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Value: expected {0}, got {1}", Value, other.Value);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			ValueType = other.ValueType;
			Value = other.Value;
			ModifiedTime = other.ModifiedTime;
			if (copyIds)
			{
				ObjectID.CopyID(other.ObjectID);
			}
			Name_Changed = other.Name_Changed;
			ValueType_Changed = other.ValueType_Changed;
			Value_Changed = other.Value_Changed;
			Name_ChangedThroughRenameAPI = other.Name_ChangedThroughRenameAPI;
		}

		internal void MarkAllChanged()
		{
			Name_Changed = true;
			ValueType_Changed = true;
			Value_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		ObjectID,
		ObjectType,
		Name,
		ValueType,
		Value,
		ModifiedTime
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		ObjectID = 2,
		ObjectType = 4,
		Name = 8,
		ValueType = 0x10,
		Value = 0x20,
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
			if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
			{
				throw new InvalidOperationException("Cannot create a mapper for an object violating the compatibility SKU");
			}
			mapping = new int[7];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("ObjectID");
			mapping[2] = tbl.Columns.IndexOf("ObjectType");
			mapping[3] = tbl.Columns.IndexOf("Name");
			mapping[4] = tbl.Columns.IndexOf("ValueType");
			mapping[5] = tbl.Columns.IndexOf("Value");
			mapping[6] = tbl.Columns.IndexOf("ModifiedTime");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("ObjectID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.ObjectID.Object;
		}
		internal set
		{
			_data.ObjectID.Object = value;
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
				switch (Parent.ObjectType)
				{
				case ObjectType.Model:
					((Model)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.DataSource:
					((DataSource)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.Table:
					((Table)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.Partition:
					((Partition)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.Column:
					((Column)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.AttributeHierarchy:
					((AttributeHierarchy)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.Hierarchy:
					((Hierarchy)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.Level:
					((Level)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.Measure:
					((Measure)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.Relationship:
					((Relationship)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.KPI:
					((KPI)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.Culture:
					((Culture)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.LinguisticMetadata:
					((LinguisticMetadata)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.Perspective:
					((Perspective)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.PerspectiveTable:
					((PerspectiveTable)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.PerspectiveColumn:
					((PerspectiveColumn)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.PerspectiveMeasure:
					((PerspectiveMeasure)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.PerspectiveHierarchy:
					((PerspectiveHierarchy)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.Variation:
					((Variation)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.Role:
					((Role)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.RoleMembership:
					((RoleMembership)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.TablePermission:
					((TablePermission)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.Set:
					((Set)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				case ObjectType.PerspectiveSet:
					((PerspectiveSet)Parent).ExtendedMetadatas.OnRename(this, value);
					break;
				default:
					throw new Exception($"Got a parent object of unexpected type: {Parent.GetType().Name}");
				}
			}
			if (!PropertyHelper.AreValuesIdentical(_data.Name, value))
			{
				EnsureDatabaseModelOperation();
				_data.Name = value;
				_data.Name_Changed = true;
			}
		}
	}

	public ExtendedMetadataValueType ValueType
	{
		get
		{
			return _data.ValueType;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.ValueType, value))
			{
				EnsureDatabaseModelOperation();
				_data.ValueType = value;
				_data.ValueType_Changed = true;
			}
		}
	}

	public string Value
	{
		get
		{
			return _data.Value;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Value, value))
			{
				EnsureDatabaseModelOperation();
				_data.Value = value;
				_data.Value_Changed = true;
			}
		}
	}

	public DateTime ModifiedTime => _data.ModifiedTime;

	bool INamedObject.HasNameChanged => _data.Name_Changed;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.ExtendedMetadata;

	internal override string ClassName => "ExtendedMetadata";

	internal override bool IsModified
	{
		get
		{
			if (!_data.Name_Changed && !_data.ValueType_Changed)
			{
				return _data.Value_Changed;
			}
			return true;
		}
	}

	private bool IsOnlyRenamed
	{
		get
		{
			if (_data.Name_Changed && _data.Name_ChangedThroughRenameAPI && !_data.ValueType_Changed)
			{
				return !_data.Value_Changed;
			}
			return false;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public ExtendedMetadata()
	{
		_data = new Data(this);
		_data.Name = "";
		_data.ValueType = PropertyHelper.ExtendedMetadataValueTypeDefaultFromXsd(0);
		_data.Value = "";
	}

	public ExtendedMetadata CloneSubTreeNoReferences()
	{
		ExtendedMetadata extendedMetadata = new ExtendedMetadata();
		extendedMetadata.CopyFrom(this);
		return extendedMetadata;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
	}

	internal override MetadataObject CloneData()
	{
		ExtendedMetadata extendedMetadata = new ExtendedMetadata();
		extendedMetadata.ID = base.ID;
		extendedMetadata._data.CopyData(_data, copyIds: true);
		return extendedMetadata;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
	}

	internal void CopyFrom(ExtendedMetadata other)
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
		ExtendedMetadata extendedMetadata = (ExtendedMetadata)otherBase;
		base.ID = extendedMetadata.ID;
		base.IsNew = false;
		_data.CopyData(extendedMetadata._data, copyIds: true);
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
		_data.ObjectID.Load(row, columnMapping);
		int num2 = columnMapping[3];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.Name = PropertyHelper.ConvertDataToString(obj);
			}
		}
		int num3 = columnMapping[4];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			if (!(obj2 is DBNull))
			{
				_data.ValueType = PropertyHelper.ConvertDataToExtendedMetadataValueType(obj2);
			}
		}
		int num4 = columnMapping[5];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.Value = PropertyHelper.ConvertDataToString(obj3);
			}
		}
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
		int num2 = columnMapping[3];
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
		int num3 = columnMapping[4];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			ExtendedMetadataValueType extendedMetadataValueType = ((!(obj2 is DBNull)) ? PropertyHelper.ConvertDataToExtendedMetadataValueType(obj2) : ExtendedMetadataValueType.Unknown);
			if (!PropertyHelper.AreValuesIdentical(_data.ValueType, extendedMetadataValueType))
			{
				_data.ValueType = extendedMetadataValueType;
				attributeMask |= AttributeMask.ValueType;
			}
		}
		int num4 = columnMapping[5];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			string text2 = ((obj3 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj3));
			if (!PropertyHelper.AreValuesIdentical(_data.Value, text2))
			{
				_data.Value = text2;
				attributeMask |= AttributeMask.Value;
			}
		}
		int num5 = columnMapping[6];
		if (num5 != -1)
		{
			object obj4 = row[num5];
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
		if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
		{
			throw new InvalidOperationException("Cannot fix references in an object violating the compatibility SKU");
		}
		if (!postLoad)
		{
			return;
		}
		_data.ObjectID.FixReferences(objectMap);
		Parent = _data.ObjectID.Object;
		if (Parent != null)
		{
			switch (Parent.ObjectType)
			{
			case ObjectType.Model:
				((Model)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.DataSource:
				((DataSource)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.Table:
				((Table)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.Partition:
				((Partition)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.Column:
				((Column)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.AttributeHierarchy:
				((AttributeHierarchy)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.Hierarchy:
				((Hierarchy)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.Level:
				((Level)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.Measure:
				((Measure)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.Relationship:
				((Relationship)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.KPI:
				((KPI)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.Culture:
				((Culture)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.LinguisticMetadata:
				((LinguisticMetadata)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.Perspective:
				((Perspective)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.PerspectiveTable:
				((PerspectiveTable)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.PerspectiveColumn:
				((PerspectiveColumn)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.PerspectiveMeasure:
				((PerspectiveMeasure)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.PerspectiveHierarchy:
				((PerspectiveHierarchy)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.Variation:
				if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
				{
					throw new InvalidOperationException("Cannot be parented by an object violating the compatibility SKU");
				}
				((Variation)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.Role:
				((Role)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.RoleMembership:
				((RoleMembership)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.TablePermission:
				((TablePermission)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.Set:
				if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
				{
					throw new InvalidOperationException("Cannot be parented by an object violating the compatibility SKU");
				}
				((Set)Parent).ExtendedMetadatas.Add(this);
				break;
			case ObjectType.PerspectiveSet:
				if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
				{
					throw new InvalidOperationException("Cannot be parented by an object violating the compatibility SKU");
				}
				((PerspectiveSet)Parent).ExtendedMetadatas.Add(this);
				break;
			default:
				throw new Exception($"Got a parent object of unexpected type: {Parent.GetType().Name}");
			}
		}
		if (Parent == null)
		{
			rootObjects.Add(this);
		}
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
		if ((_data.Name_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 3, mode))
		{
			DDLUtil.AddProperty(xElement, "Name", PropertyHelper.ConvertStringToXml(_data.Name));
		}
		if ((_data.ValueType_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 4, mode))
		{
			DDLUtil.AddProperty(xElement, "ValueType", PropertyHelper.ConvertExtendedMetadataValueTypeToXml(_data.ValueType));
		}
		if ((_data.Value_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 5, mode))
		{
			DDLUtil.AddProperty(xElement, "Value", PropertyHelper.ConvertStringToXml(_data.Value));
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
		if (_data.ValueType_Changed)
		{
			DDLUtil.AddProperty(xElement, "ValueType", PropertyHelper.ConvertExtendedMetadataValueTypeToXml(_data.ValueType));
		}
		if (_data.Value_Changed)
		{
			DDLUtil.AddProperty(xElement, "Value", PropertyHelper.ConvertStringToXml(_data.Value));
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.ExtendedMetadata, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			if (_data.Name_ChangedThroughRenameAPI)
			{
				requests.Add(new DDLRequest(DDLType.Rename, ObjectType.ExtendedMetadata, FormatRenameRequest()));
			}
			if (!IsOnlyRenamed)
			{
				if (!Server.DisableValidation && _data.Name_ChangedThroughRenameAPI)
				{
					throw new OopsException("Can't combine Rename request with other changes. Need to call Update before and after calling Rename.");
				}
				if (mode != ScriptGenerationMode.Upgrade)
				{
					requests.Add(new DDLRequest(DDLType.Alter, ObjectType.ExtendedMetadata, FormatAlterRequest()));
				}
				else
				{
					requests.Add(new DDLRequest(DDLType.Create, ObjectType.ExtendedMetadata, FormatAlterRequest()));
				}
			}
		}
		if (base.RefreshRequests == null || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			return;
		}
		foreach (RefreshType refreshRequest in base.RefreshRequests)
		{
			requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.ExtendedMetadata, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
		}
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		ExtendedMetadata extendedMetadata = (ExtendedMetadata)otherBase;
		if (Parent == null != (extendedMetadata.Parent == null))
		{
			throw new CompareSchemaException(this, extendedMetadata, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != extendedMetadata.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, extendedMetadata, "Different parent types: expected {0}, got {1}", Parent.ClassName, extendedMetadata.Parent.ClassName);
			}
			Parent.ComparePath(extendedMetadata.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)extendedMetadata).Name)
		{
			throw new CompareSchemaException(this, extendedMetadata, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)extendedMetadata).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		ExtendedMetadata extendedMetadata = (ExtendedMetadata)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != extendedMetadata.ID)
		{
			throw new CompareSchemaException(this, extendedMetadata, "Different object IDs: expected {0}, got {1}", base.ID, extendedMetadata.ID);
		}
		_data.CompareData(extendedMetadata._data, opts, this, extendedMetadata);
	}

	public override string ToString()
	{
		return $"<ExtendedMetadata ID={base.ID} \"{Name}\">";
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
