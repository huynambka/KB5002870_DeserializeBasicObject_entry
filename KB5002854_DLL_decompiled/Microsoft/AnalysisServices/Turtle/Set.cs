using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class Set : MetadataObject, INamedObject, IRenameObject
{
	private class Data
	{
		internal string Name;

		internal string Description;

		internal string Expression;

		internal bool IsDynamic;

		internal bool IsHidden;

		internal ObjectState State;

		internal DateTime ModifiedTime;

		internal DateTime StructureModifiedTime;

		internal string ErrorMessage;

		internal string DisplayFolder;

		internal ParentLink<Set, Table> TableID;

		internal bool Name_Changed;

		internal bool Description_Changed;

		internal bool Expression_Changed;

		internal bool IsDynamic_Changed;

		internal bool IsHidden_Changed;

		internal bool DisplayFolder_Changed;

		internal bool Name_ChangedThroughRenameAPI;

		internal Data(Set owner)
		{
			TableID = new ParentLink<Set, Table>(owner, "TableID", 1);
		}

		internal void ClearChangedFlags()
		{
			Name_Changed = false;
			Description_Changed = false;
			Expression_Changed = false;
			IsDynamic_Changed = false;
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
			if (!PropertyHelper.AreValuesIdentical_2262436(Expression, other.Expression))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Expression: expected {0}, got {1}", Expression, other.Expression);
			}
			if (!PropertyHelper.AreValuesIdentical(IsDynamic, other.IsDynamic))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsDynamic: expected {0}, got {1}", IsDynamic, other.IsDynamic);
			}
			if (!PropertyHelper.AreValuesIdentical(IsHidden, other.IsHidden))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsHidden: expected {0}, got {1}", IsHidden, other.IsHidden);
			}
			if (!PropertyHelper.AreValuesIdentical(State, other.State))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong State: expected {0}, got {1}", State, other.State);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(ErrorMessage, other.ErrorMessage))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong ErrorMessage: expected {0}, got {1}", ErrorMessage, other.ErrorMessage);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(DisplayFolder, other.DisplayFolder))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DisplayFolder: expected {0}, got {1}", DisplayFolder, other.DisplayFolder);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			Description = other.Description;
			Expression = other.Expression;
			IsDynamic = other.IsDynamic;
			IsHidden = other.IsHidden;
			State = other.State;
			ModifiedTime = other.ModifiedTime;
			StructureModifiedTime = other.StructureModifiedTime;
			ErrorMessage = other.ErrorMessage;
			DisplayFolder = other.DisplayFolder;
			if (copyIds)
			{
				TableID.CopyID(other.TableID);
			}
			Name_Changed = other.Name_Changed;
			Description_Changed = other.Description_Changed;
			Expression_Changed = other.Expression_Changed;
			IsDynamic_Changed = other.IsDynamic_Changed;
			IsHidden_Changed = other.IsHidden_Changed;
			DisplayFolder_Changed = other.DisplayFolder_Changed;
			Name_ChangedThroughRenameAPI = other.Name_ChangedThroughRenameAPI;
		}

		internal void MarkAllChanged()
		{
			Name_Changed = true;
			Description_Changed = true;
			Expression_Changed = true;
			IsDynamic_Changed = true;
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
		Expression,
		IsDynamic,
		IsHidden,
		State,
		ModifiedTime,
		StructureModifiedTime,
		ErrorMessage,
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
		Expression = 0x10,
		IsDynamic = 0x20,
		IsHidden = 0x40,
		State = 0x80,
		ModifiedTime = 0x100,
		StructureModifiedTime = 0x200,
		ErrorMessage = 0x400,
		DisplayFolder = 0x800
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
			mapping = new int[12];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("TableID");
			mapping[2] = tbl.Columns.IndexOf("Name");
			mapping[3] = tbl.Columns.IndexOf("Description");
			mapping[4] = tbl.Columns.IndexOf("Expression");
			mapping[5] = tbl.Columns.IndexOf("IsDynamic");
			mapping[6] = tbl.Columns.IndexOf("IsHidden");
			mapping[7] = tbl.Columns.IndexOf("State");
			mapping[8] = tbl.Columns.IndexOf("ModifiedTime");
			mapping[9] = tbl.Columns.IndexOf("StructureModifiedTime");
			mapping[10] = tbl.Columns.IndexOf("ErrorMessage");
			mapping[11] = tbl.Columns.IndexOf("DisplayFolder");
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

	public SetAnnotationCollection Annotations { get; private set; }

	public SetExtendedMetadataCollection ExtendedMetadatas { get; private set; }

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
				((Table)Parent).Sets.OnRename(this, value);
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

	public string Expression
	{
		get
		{
			return _data.Expression;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Expression, value))
			{
				EnsureDatabaseModelOperation();
				_data.Expression = value;
				_data.Expression_Changed = true;
			}
		}
	}

	public bool IsDynamic
	{
		get
		{
			return _data.IsDynamic;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.IsDynamic, value))
			{
				EnsureDatabaseModelOperation();
				_data.IsDynamic = value;
				_data.IsDynamic_Changed = true;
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

	public DateTime ModifiedTime => _data.ModifiedTime;

	public DateTime StructureModifiedTime => _data.StructureModifiedTime;

	public string ErrorMessage => _data.ErrorMessage;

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

	public override ObjectType ObjectType => ObjectType.Set;

	internal override string ClassName => "Set";

	internal override bool IsModified
	{
		get
		{
			if (!_data.Name_Changed && !_data.Description_Changed && !_data.Expression_Changed && !_data.IsDynamic_Changed && !_data.IsHidden_Changed)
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
			if (_data.Name_Changed && _data.Name_ChangedThroughRenameAPI && !_data.Description_Changed && !_data.Expression_Changed && !_data.IsDynamic_Changed && !_data.IsHidden_Changed)
			{
				return !_data.DisplayFolder_Changed;
			}
			return false;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public Set()
	{
		_data = new Data(this);
		_data.Name = "";
		_data.Description = "";
		_data.Expression = "";
		_data.State = PropertyHelper.ObjectStateDefaultFromXsd(1);
		_data.ErrorMessage = "";
		_data.DisplayFolder = "";
		Annotations = new SetAnnotationCollection(this);
		ExtendedMetadatas = new SetExtendedMetadataCollection(this);
	}

	public Set CloneSubTreeNoReferences()
	{
		Set set = new Set();
		set.CopyFrom(this);
		foreach (Annotation annotation in Annotations)
		{
			set.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			set.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return set;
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
		Set set = new Set();
		set.ID = base.ID;
		set._data.CopyData(_data, copyIds: true);
		return set;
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

	internal void CopyFrom(Set other)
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
		Set set = (Set)otherBase;
		base.ID = set.ID;
		base.IsNew = false;
		_data.CopyData(set._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Annotations.Update(set.Annotations, objectMap);
		ExtendedMetadatas.Update(set.ExtendedMetadatas, objectMap);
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
				_data.Expression = PropertyHelper.ConvertDataToString(obj3);
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.IsDynamic = PropertyHelper.ConvertDataToBoolean(obj4);
			}
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			if (!(obj5 is DBNull))
			{
				_data.IsHidden = PropertyHelper.ConvertDataToBoolean(obj5);
			}
		}
		int num7 = columnMapping[7];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			if (!(obj6 is DBNull))
			{
				_data.State = PropertyHelper.ConvertDataToObjectState(obj6);
			}
		}
		int num8 = columnMapping[8];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			if (!(obj7 is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj7);
			}
		}
		int num9 = columnMapping[9];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			if (!(obj8 is DBNull))
			{
				_data.StructureModifiedTime = PropertyHelper.ConvertDataToDateTime(obj8);
			}
		}
		int num10 = columnMapping[10];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			if (!(obj9 is DBNull))
			{
				_data.ErrorMessage = PropertyHelper.ConvertDataToString(obj9);
			}
		}
		int num11 = columnMapping[11];
		if (num11 != -1)
		{
			object obj10 = row[num11];
			if (!(obj10 is DBNull))
			{
				_data.DisplayFolder = PropertyHelper.ConvertDataToString(obj10);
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
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			string text3 = ((obj3 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj3));
			if (!PropertyHelper.AreValuesIdentical(_data.Expression, text3))
			{
				_data.Expression = text3;
				attributeMask |= AttributeMask.Expression;
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			bool flag = !(obj4 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj4);
			if (!PropertyHelper.AreValuesIdentical(_data.IsDynamic, flag))
			{
				_data.IsDynamic = flag;
				attributeMask |= AttributeMask.IsDynamic;
			}
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			bool flag2 = !(obj5 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj5);
			if (!PropertyHelper.AreValuesIdentical(_data.IsHidden, flag2))
			{
				_data.IsHidden = flag2;
				attributeMask |= AttributeMask.IsHidden;
			}
		}
		int num7 = columnMapping[7];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			ObjectState objectState = ((!(obj6 is DBNull)) ? PropertyHelper.ConvertDataToObjectState(obj6) : ((ObjectState)0));
			if (!PropertyHelper.AreValuesIdentical(_data.State, objectState))
			{
				_data.State = objectState;
				attributeMask |= AttributeMask.State;
			}
		}
		int num8 = columnMapping[8];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			DateTime dateTime = ((obj7 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj7));
			if (!PropertyHelper.AreValuesIdentical(_data.ModifiedTime, dateTime))
			{
				_data.ModifiedTime = dateTime;
				attributeMask |= AttributeMask.ModifiedTime;
			}
		}
		int num9 = columnMapping[9];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			DateTime dateTime2 = ((obj8 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj8));
			if (!PropertyHelper.AreValuesIdentical(_data.StructureModifiedTime, dateTime2))
			{
				_data.StructureModifiedTime = dateTime2;
				attributeMask |= AttributeMask.StructureModifiedTime;
			}
		}
		int num10 = columnMapping[10];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			string text4 = ((obj9 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj9));
			if (!PropertyHelper.AreValuesIdentical(_data.ErrorMessage, text4))
			{
				_data.ErrorMessage = text4;
				attributeMask |= AttributeMask.ErrorMessage;
			}
		}
		int num11 = columnMapping[11];
		if (num11 != -1)
		{
			object obj10 = row[num11];
			string text5 = ((obj10 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj10));
			if (!PropertyHelper.AreValuesIdentical(_data.DisplayFolder, text5))
			{
				_data.DisplayFolder = text5;
				attributeMask |= AttributeMask.DisplayFolder;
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
			_data.TableID.FixReferences(objectMap);
			Parent = _data.TableID.Object;
			if (Parent != null)
			{
				((Table)Parent).Sets.Add(this);
			}
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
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
		if ((_data.Name_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 2, mode))
		{
			DDLUtil.AddProperty(xElement, "Name", PropertyHelper.ConvertStringToXml(_data.Name));
		}
		if ((_data.Description_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 3, mode))
		{
			DDLUtil.AddProperty(xElement, "Description", PropertyHelper.ConvertStringToXml(_data.Description));
		}
		if ((_data.Expression_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 4, mode))
		{
			DDLUtil.AddProperty(xElement, "Expression", PropertyHelper.ConvertStringToXml(_data.Expression));
		}
		if ((_data.IsDynamic_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 5, mode))
		{
			DDLUtil.AddProperty(xElement, "IsDynamic", PropertyHelper.ConvertBooleanToXml(_data.IsDynamic));
		}
		if ((_data.IsHidden_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 6, mode))
		{
			DDLUtil.AddProperty(xElement, "IsHidden", PropertyHelper.ConvertBooleanToXml(_data.IsHidden));
		}
		if ((_data.DisplayFolder_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 11, mode))
		{
			DDLUtil.AddProperty(xElement, "DisplayFolder", PropertyHelper.ConvertStringToXml(_data.DisplayFolder));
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
		if (_data.Expression_Changed)
		{
			DDLUtil.AddProperty(xElement, "Expression", PropertyHelper.ConvertStringToXml(_data.Expression));
		}
		if (_data.IsDynamic_Changed)
		{
			DDLUtil.AddProperty(xElement, "IsDynamic", PropertyHelper.ConvertBooleanToXml(_data.IsDynamic));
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.Set, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			if (_data.Name_ChangedThroughRenameAPI)
			{
				requests.Add(new DDLRequest(DDLType.Rename, ObjectType.Set, FormatRenameRequest()));
			}
			if (!IsOnlyRenamed)
			{
				if (!Server.DisableValidation && _data.Name_ChangedThroughRenameAPI)
				{
					throw new OopsException("Can't combine Rename request with other changes. Need to call Update before and after calling Rename.");
				}
				if (mode != ScriptGenerationMode.Upgrade)
				{
					requests.Add(new DDLRequest(DDLType.Alter, ObjectType.Set, FormatAlterRequest()));
				}
				else
				{
					requests.Add(new DDLRequest(DDLType.Create, ObjectType.Set, FormatAlterRequest()));
				}
			}
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.Set, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		Set set = (Set)otherBase;
		if (Parent == null != (set.Parent == null))
		{
			throw new CompareSchemaException(this, set, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != set.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, set, "Different parent types: expected {0}, got {1}", Parent.ClassName, set.Parent.ClassName);
			}
			Parent.ComparePath(set.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)set).Name)
		{
			throw new CompareSchemaException(this, set, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)set).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		Set set = (Set)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != set.ID)
		{
			throw new CompareSchemaException(this, set, "Different object IDs: expected {0}, got {1}", base.ID, set.ID);
		}
		_data.CompareData(set._data, opts, this, set);
		Annotations.Compare(set.Annotations, opts);
		ExtendedMetadatas.Compare(set.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<Set ID={base.ID} \"{Name}\">";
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
