using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class Annotation : MetadataObject, INamedObject, IRenameObject
{
	private class Data
	{
		internal string Name;

		internal string Value;

		internal DateTime ModifiedTime;

		internal UntypedParentLink<Annotation> ObjectID;

		internal bool Name_Changed;

		internal bool Value_Changed;

		internal bool Name_ChangedThroughRenameAPI;

		internal Data(Annotation owner)
		{
			ObjectID = new UntypedParentLink<Annotation>(owner, "ObjectID", "ObjectType", 1, 2);
		}

		internal void ClearChangedFlags()
		{
			Name_Changed = false;
			Value_Changed = false;
			Name_ChangedThroughRenameAPI = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical_2262436(Name, other.Name))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Name: expected {0}, got {1}", Name, other.Name);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(Value, other.Value))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Value: expected {0}, got {1}", Value, other.Value);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			Value = other.Value;
			ModifiedTime = other.ModifiedTime;
			if (copyIds)
			{
				ObjectID.CopyID(other.ObjectID);
			}
			Name_Changed = other.Name_Changed;
			Value_Changed = other.Value_Changed;
			Name_ChangedThroughRenameAPI = other.Name_ChangedThroughRenameAPI;
		}

		internal void MarkAllChanged()
		{
			Name_Changed = true;
			Value_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		ObjectID,
		ObjectType,
		Name,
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
		Value = 0x10,
		ModifiedTime = 0x20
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
			mapping[1] = tbl.Columns.IndexOf("ObjectID");
			mapping[2] = tbl.Columns.IndexOf("ObjectType");
			mapping[3] = tbl.Columns.IndexOf("Name");
			mapping[4] = tbl.Columns.IndexOf("Value");
			mapping[5] = tbl.Columns.IndexOf("ModifiedTime");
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
					((Model)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.DataSource:
					((DataSource)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.Table:
					((Table)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.Partition:
					((Partition)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.Column:
					((Column)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.AttributeHierarchy:
					((AttributeHierarchy)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.Hierarchy:
					((Hierarchy)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.Level:
					((Level)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.Measure:
					((Measure)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.Relationship:
					((Relationship)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.KPI:
					((KPI)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.Culture:
					((Culture)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.LinguisticMetadata:
					((LinguisticMetadata)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.Perspective:
					((Perspective)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.PerspectiveTable:
					((PerspectiveTable)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.PerspectiveColumn:
					((PerspectiveColumn)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.PerspectiveMeasure:
					((PerspectiveMeasure)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.PerspectiveHierarchy:
					((PerspectiveHierarchy)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.Variation:
					((Variation)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.Role:
					((Role)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.RoleMembership:
					((RoleMembership)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.TablePermission:
					((TablePermission)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.Set:
					((Set)Parent).Annotations.OnRename(this, value);
					break;
				case ObjectType.PerspectiveSet:
					((PerspectiveSet)Parent).Annotations.OnRename(this, value);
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

	public override ObjectType ObjectType => ObjectType.Annotation;

	internal override string ClassName => "Annotation";

	internal override bool IsModified
	{
		get
		{
			if (!_data.Name_Changed)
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
			if (_data.Name_Changed && _data.Name_ChangedThroughRenameAPI)
			{
				return !_data.Value_Changed;
			}
			return false;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public Annotation()
	{
		_data = new Data(this);
		_data.Name = "";
		_data.Value = "";
	}

	public Annotation CloneSubTreeNoReferences()
	{
		Annotation annotation = new Annotation();
		annotation.CopyFrom(this);
		return annotation;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
	}

	internal override MetadataObject CloneData()
	{
		Annotation annotation = new Annotation();
		annotation.ID = base.ID;
		annotation._data.CopyData(_data, copyIds: true);
		return annotation;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
	}

	internal void CopyFrom(Annotation other)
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
		Annotation annotation = (Annotation)otherBase;
		base.ID = annotation.ID;
		base.IsNew = false;
		_data.CopyData(annotation._data, copyIds: true);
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
				_data.Value = PropertyHelper.ConvertDataToString(obj2);
			}
		}
		int num4 = columnMapping[5];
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
			string text2 = ((obj2 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj2));
			if (!PropertyHelper.AreValuesIdentical(_data.Value, text2))
			{
				_data.Value = text2;
				attributeMask |= AttributeMask.Value;
			}
		}
		int num4 = columnMapping[5];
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
				((Model)Parent).Annotations.Add(this);
				break;
			case ObjectType.DataSource:
				((DataSource)Parent).Annotations.Add(this);
				break;
			case ObjectType.Table:
				((Table)Parent).Annotations.Add(this);
				break;
			case ObjectType.Partition:
				((Partition)Parent).Annotations.Add(this);
				break;
			case ObjectType.Column:
				((Column)Parent).Annotations.Add(this);
				break;
			case ObjectType.AttributeHierarchy:
				((AttributeHierarchy)Parent).Annotations.Add(this);
				break;
			case ObjectType.Hierarchy:
				((Hierarchy)Parent).Annotations.Add(this);
				break;
			case ObjectType.Level:
				((Level)Parent).Annotations.Add(this);
				break;
			case ObjectType.Measure:
				((Measure)Parent).Annotations.Add(this);
				break;
			case ObjectType.Relationship:
				((Relationship)Parent).Annotations.Add(this);
				break;
			case ObjectType.KPI:
				((KPI)Parent).Annotations.Add(this);
				break;
			case ObjectType.Culture:
				((Culture)Parent).Annotations.Add(this);
				break;
			case ObjectType.LinguisticMetadata:
				((LinguisticMetadata)Parent).Annotations.Add(this);
				break;
			case ObjectType.Perspective:
				((Perspective)Parent).Annotations.Add(this);
				break;
			case ObjectType.PerspectiveTable:
				((PerspectiveTable)Parent).Annotations.Add(this);
				break;
			case ObjectType.PerspectiveColumn:
				((PerspectiveColumn)Parent).Annotations.Add(this);
				break;
			case ObjectType.PerspectiveMeasure:
				((PerspectiveMeasure)Parent).Annotations.Add(this);
				break;
			case ObjectType.PerspectiveHierarchy:
				((PerspectiveHierarchy)Parent).Annotations.Add(this);
				break;
			case ObjectType.Variation:
				if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
				{
					throw new InvalidOperationException("Cannot be parented by an object violating the compatibility SKU");
				}
				((Variation)Parent).Annotations.Add(this);
				break;
			case ObjectType.Role:
				((Role)Parent).Annotations.Add(this);
				break;
			case ObjectType.RoleMembership:
				((RoleMembership)Parent).Annotations.Add(this);
				break;
			case ObjectType.TablePermission:
				((TablePermission)Parent).Annotations.Add(this);
				break;
			case ObjectType.Set:
				if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
				{
					throw new InvalidOperationException("Cannot be parented by an object violating the compatibility SKU");
				}
				((Set)Parent).Annotations.Add(this);
				break;
			case ObjectType.PerspectiveSet:
				if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
				{
					throw new InvalidOperationException("Cannot be parented by an object violating the compatibility SKU");
				}
				((PerspectiveSet)Parent).Annotations.Add(this);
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
		if ((_data.Value_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 4, mode))
		{
			DDLUtil.AddProperty(xElement, "Value", PropertyHelper.ConvertStringToXml(_data.Value));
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.Annotation, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			if (_data.Name_ChangedThroughRenameAPI)
			{
				requests.Add(new DDLRequest(DDLType.Rename, ObjectType.Annotation, FormatRenameRequest()));
			}
			if (!IsOnlyRenamed)
			{
				if (!Server.DisableValidation && _data.Name_ChangedThroughRenameAPI)
				{
					throw new OopsException("Can't combine Rename request with other changes. Need to call Update before and after calling Rename.");
				}
				if (mode != ScriptGenerationMode.Upgrade)
				{
					requests.Add(new DDLRequest(DDLType.Alter, ObjectType.Annotation, FormatAlterRequest()));
				}
				else
				{
					requests.Add(new DDLRequest(DDLType.Create, ObjectType.Annotation, FormatAlterRequest()));
				}
			}
		}
		if (base.RefreshRequests == null || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			return;
		}
		foreach (RefreshType refreshRequest in base.RefreshRequests)
		{
			requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.Annotation, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
		}
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		Annotation annotation = (Annotation)otherBase;
		if (Parent == null != (annotation.Parent == null))
		{
			throw new CompareSchemaException(this, annotation, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != annotation.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, annotation, "Different parent types: expected {0}, got {1}", Parent.ClassName, annotation.Parent.ClassName);
			}
			Parent.ComparePath(annotation.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)annotation).Name)
		{
			throw new CompareSchemaException(this, annotation, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)annotation).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		Annotation annotation = (Annotation)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != annotation.ID)
		{
			throw new CompareSchemaException(this, annotation, "Different object IDs: expected {0}, got {1}", base.ID, annotation.ID);
		}
		_data.CompareData(annotation._data, opts, this, annotation);
	}

	public override string ToString()
	{
		return $"<Annotation ID={base.ID} \"{Name}\">";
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
