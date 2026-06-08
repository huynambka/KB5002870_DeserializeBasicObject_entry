using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class Measure : MetadataObject, INamedObject, IRenameObject
{
	private class Data
	{
		internal string Name;

		internal string Description;

		internal DataType DataType;

		internal string Expression;

		internal string FormatString;

		internal bool IsHidden;

		internal ObjectState State;

		internal DateTime ModifiedTime;

		internal DateTime StructureModifiedTime;

		internal bool IsSimpleMeasure;

		internal string ErrorMessage;

		internal string DisplayFolder;

		internal ParentLink<Measure, Table> TableID;

		internal ChildLink<Measure, KPI> KPIID;

		internal bool Name_Changed;

		internal bool Description_Changed;

		internal bool Expression_Changed;

		internal bool FormatString_Changed;

		internal bool IsHidden_Changed;

		internal bool IsSimpleMeasure_Changed;

		internal bool DisplayFolder_Changed;

		internal bool Name_ChangedThroughRenameAPI;

		internal Data(Measure owner)
		{
			TableID = new ParentLink<Measure, Table>(owner, "TableID", 1);
			KPIID = new ChildLink<Measure, KPI>(owner, "KPIID", 11);
		}

		internal void ClearChangedFlags()
		{
			Name_Changed = false;
			Description_Changed = false;
			Expression_Changed = false;
			FormatString_Changed = false;
			IsHidden_Changed = false;
			IsSimpleMeasure_Changed = false;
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
			if (!PropertyHelper.AreValuesIdentical(DataType, other.DataType))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DataType: expected {0}, got {1}", DataType, other.DataType);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(Expression, other.Expression))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Expression: expected {0}, got {1}", Expression, other.Expression);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(FormatString, other.FormatString))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong FormatString: expected {0}, got {1}", FormatString, other.FormatString);
			}
			if (!PropertyHelper.AreValuesIdentical(IsHidden, other.IsHidden))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsHidden: expected {0}, got {1}", IsHidden, other.IsHidden);
			}
			if (!PropertyHelper.AreValuesIdentical(State, other.State))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong State: expected {0}, got {1}", State, other.State);
			}
			KPIID.Compare(other.KPIID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical(IsSimpleMeasure, other.IsSimpleMeasure))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsSimpleMeasure: expected {0}, got {1}", IsSimpleMeasure, other.IsSimpleMeasure);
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
			DataType = other.DataType;
			Expression = other.Expression;
			FormatString = other.FormatString;
			IsHidden = other.IsHidden;
			State = other.State;
			ModifiedTime = other.ModifiedTime;
			StructureModifiedTime = other.StructureModifiedTime;
			IsSimpleMeasure = other.IsSimpleMeasure;
			ErrorMessage = other.ErrorMessage;
			DisplayFolder = other.DisplayFolder;
			if (copyIds)
			{
				TableID.CopyID(other.TableID);
				KPIID.CopyID(other.KPIID);
			}
			Name_Changed = other.Name_Changed;
			Description_Changed = other.Description_Changed;
			Expression_Changed = other.Expression_Changed;
			FormatString_Changed = other.FormatString_Changed;
			IsHidden_Changed = other.IsHidden_Changed;
			IsSimpleMeasure_Changed = other.IsSimpleMeasure_Changed;
			DisplayFolder_Changed = other.DisplayFolder_Changed;
			Name_ChangedThroughRenameAPI = other.Name_ChangedThroughRenameAPI;
		}

		internal void MarkAllChanged()
		{
			Name_Changed = true;
			Description_Changed = true;
			Expression_Changed = true;
			FormatString_Changed = true;
			IsHidden_Changed = true;
			IsSimpleMeasure_Changed = true;
			DisplayFolder_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		TableID,
		Name,
		Description,
		DataType,
		Expression,
		FormatString,
		IsHidden,
		State,
		ModifiedTime,
		StructureModifiedTime,
		KPIID,
		IsSimpleMeasure,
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
		DataType = 0x10,
		Expression = 0x20,
		FormatString = 0x40,
		IsHidden = 0x80,
		State = 0x100,
		ModifiedTime = 0x200,
		StructureModifiedTime = 0x400,
		KPIID = 0x800,
		IsSimpleMeasure = 0x1000,
		ErrorMessage = 0x2000,
		DisplayFolder = 0x4000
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
			mapping[4] = tbl.Columns.IndexOf("DataType");
			mapping[5] = tbl.Columns.IndexOf("Expression");
			mapping[6] = tbl.Columns.IndexOf("FormatString");
			mapping[7] = tbl.Columns.IndexOf("IsHidden");
			mapping[8] = tbl.Columns.IndexOf("State");
			mapping[9] = tbl.Columns.IndexOf("ModifiedTime");
			mapping[10] = tbl.Columns.IndexOf("StructureModifiedTime");
			mapping[11] = tbl.Columns.IndexOf("KPIID");
			mapping[12] = tbl.Columns.IndexOf("IsSimpleMeasure");
			mapping[13] = tbl.Columns.IndexOf("ErrorMessage");
			mapping[14] = tbl.Columns.IndexOf("DisplayFolder");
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

	public MeasureAnnotationCollection Annotations { get; private set; }

	public MeasureExtendedMetadataCollection ExtendedMetadatas { get; private set; }

	public KPI KPI
	{
		get
		{
			return _data.KPIID.Object;
		}
		set
		{
			EnsureDatabaseModelOperation();
			_data.KPIID.Object = value;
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
				((Table)Parent).Measures.OnRename(this, value);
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

	public DataType DataType => _data.DataType;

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

	public string FormatString
	{
		get
		{
			return _data.FormatString;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.FormatString, value))
			{
				EnsureDatabaseModelOperation();
				_data.FormatString = value;
				_data.FormatString_Changed = true;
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

	public bool IsSimpleMeasure
	{
		get
		{
			return _data.IsSimpleMeasure;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.IsSimpleMeasure, value))
			{
				EnsureDatabaseModelOperation();
				_data.IsSimpleMeasure = value;
				_data.IsSimpleMeasure_Changed = true;
			}
		}
	}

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

	public override ObjectType ObjectType => ObjectType.Measure;

	internal override string ClassName => "Measure";

	internal override bool IsModified
	{
		get
		{
			if (!_data.Name_Changed && !_data.Description_Changed && !_data.Expression_Changed && !_data.FormatString_Changed && !_data.IsHidden_Changed && !_data.IsSimpleMeasure_Changed)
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
			if (_data.Name_Changed && _data.Name_ChangedThroughRenameAPI && !_data.Description_Changed && !_data.Expression_Changed && !_data.FormatString_Changed && !_data.IsHidden_Changed && !_data.IsSimpleMeasure_Changed)
			{
				return !_data.DisplayFolder_Changed;
			}
			return false;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public Measure()
	{
		_data = new Data(this);
		_data.Name = "";
		_data.Description = "";
		_data.DataType = PropertyHelper.DataTypeDefaultFromXsd(19);
		_data.Expression = "";
		_data.FormatString = "";
		_data.State = PropertyHelper.ObjectStateDefaultFromXsd(1);
		_data.ErrorMessage = "";
		_data.DisplayFolder = "";
		Annotations = new MeasureAnnotationCollection(this);
		ExtendedMetadatas = new MeasureExtendedMetadataCollection(this);
	}

	public Measure CloneSubTreeNoReferences()
	{
		Measure measure = new Measure();
		measure.CopyFrom(this);
		foreach (Annotation annotation in Annotations)
		{
			measure.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			measure.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		measure.KPI = ((KPI != null) ? KPI.CloneSubTreeNoReferences() : null);
		return measure;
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
		if (KPI != null)
		{
			KPI.WalkTree(action);
		}
	}

	internal override MetadataObject CloneData()
	{
		Measure measure = new Measure();
		measure.ID = base.ID;
		measure._data.CopyData(_data, copyIds: true);
		return measure;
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
		if (KPI != null)
		{
			KPI.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(Measure other)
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
		Measure measure = (Measure)otherBase;
		base.ID = measure.ID;
		base.IsNew = false;
		_data.CopyData(measure._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Annotations.Update(measure.Annotations, objectMap);
		ExtendedMetadatas.Update(measure.ExtendedMetadatas, objectMap);
		_data.KPIID.Update(measure._data.KPIID, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		Annotations.UpdateNew(objectMap);
		ExtendedMetadatas.UpdateNew(objectMap);
		_data.KPIID.UpdateNew(objectMap);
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
				_data.DataType = PropertyHelper.ConvertDataToDataType(obj3);
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.Expression = PropertyHelper.ConvertDataToString(obj4);
			}
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			if (!(obj5 is DBNull))
			{
				_data.FormatString = PropertyHelper.ConvertDataToString(obj5);
			}
		}
		int num7 = columnMapping[7];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			if (!(obj6 is DBNull))
			{
				_data.IsHidden = PropertyHelper.ConvertDataToBoolean(obj6);
			}
		}
		int num8 = columnMapping[8];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			if (!(obj7 is DBNull))
			{
				_data.State = PropertyHelper.ConvertDataToObjectState(obj7);
			}
		}
		int num9 = columnMapping[9];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			if (!(obj8 is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj8);
			}
		}
		int num10 = columnMapping[10];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			if (!(obj9 is DBNull))
			{
				_data.StructureModifiedTime = PropertyHelper.ConvertDataToDateTime(obj9);
			}
		}
		_data.KPIID.Load(row, columnMapping);
		int num11 = columnMapping[12];
		if (num11 != -1)
		{
			object obj10 = row[num11];
			if (!(obj10 is DBNull))
			{
				_data.IsSimpleMeasure = PropertyHelper.ConvertDataToBoolean(obj10);
			}
		}
		int num12 = columnMapping[13];
		if (num12 != -1)
		{
			object obj11 = row[num12];
			if (!(obj11 is DBNull))
			{
				_data.ErrorMessage = PropertyHelper.ConvertDataToString(obj11);
			}
		}
		int num13 = columnMapping[14];
		if (num13 != -1)
		{
			object obj12 = row[num13];
			if (!(obj12 is DBNull))
			{
				_data.DisplayFolder = PropertyHelper.ConvertDataToString(obj12);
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
			DataType dataType = ((!(obj3 is DBNull)) ? PropertyHelper.ConvertDataToDataType(obj3) : ((DataType)0));
			if (!PropertyHelper.AreValuesIdentical(_data.DataType, dataType))
			{
				_data.DataType = dataType;
				attributeMask |= AttributeMask.DataType;
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			string text3 = ((obj4 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj4));
			if (!PropertyHelper.AreValuesIdentical(_data.Expression, text3))
			{
				_data.Expression = text3;
				attributeMask |= AttributeMask.Expression;
			}
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			string text4 = ((obj5 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj5));
			if (!PropertyHelper.AreValuesIdentical(_data.FormatString, text4))
			{
				_data.FormatString = text4;
				attributeMask |= AttributeMask.FormatString;
			}
		}
		int num7 = columnMapping[7];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			bool flag = !(obj6 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj6);
			if (!PropertyHelper.AreValuesIdentical(_data.IsHidden, flag))
			{
				_data.IsHidden = flag;
				attributeMask |= AttributeMask.IsHidden;
			}
		}
		int num8 = columnMapping[8];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			ObjectState objectState = ((!(obj7 is DBNull)) ? PropertyHelper.ConvertDataToObjectState(obj7) : ((ObjectState)0));
			if (!PropertyHelper.AreValuesIdentical(_data.State, objectState))
			{
				_data.State = objectState;
				attributeMask |= AttributeMask.State;
			}
		}
		int num9 = columnMapping[9];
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
		int num10 = columnMapping[10];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			DateTime dateTime2 = ((obj9 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj9));
			if (!PropertyHelper.AreValuesIdentical(_data.StructureModifiedTime, dateTime2))
			{
				_data.StructureModifiedTime = dateTime2;
				attributeMask |= AttributeMask.StructureModifiedTime;
			}
		}
		if (_data.KPIID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.KPIID;
		}
		int num11 = columnMapping[12];
		if (num11 != -1)
		{
			object obj10 = row[num11];
			bool flag2 = !(obj10 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj10);
			if (!PropertyHelper.AreValuesIdentical(_data.IsSimpleMeasure, flag2))
			{
				_data.IsSimpleMeasure = flag2;
				attributeMask |= AttributeMask.IsSimpleMeasure;
			}
		}
		int num12 = columnMapping[13];
		if (num12 != -1)
		{
			object obj11 = row[num12];
			string text5 = ((obj11 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj11));
			if (!PropertyHelper.AreValuesIdentical(_data.ErrorMessage, text5))
			{
				_data.ErrorMessage = text5;
				attributeMask |= AttributeMask.ErrorMessage;
			}
		}
		int num13 = columnMapping[14];
		if (num13 != -1)
		{
			object obj12 = row[num13];
			string text6 = ((obj12 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj12));
			if (!PropertyHelper.AreValuesIdentical(_data.DisplayFolder, text6))
			{
				_data.DisplayFolder = text6;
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
				((Table)Parent).Measures.Add(this);
			}
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.KPIID.FixReferences(objectMap);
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
		if ((_data.Expression_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 5, mode))
		{
			DDLUtil.AddProperty(xElement, "Expression", PropertyHelper.ConvertStringToXml(_data.Expression));
		}
		if ((_data.FormatString_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 6, mode))
		{
			DDLUtil.AddProperty(xElement, "FormatString", PropertyHelper.ConvertStringToXml(_data.FormatString));
		}
		if ((_data.IsHidden_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 7, mode))
		{
			DDLUtil.AddProperty(xElement, "IsHidden", PropertyHelper.ConvertBooleanToXml(_data.IsHidden));
		}
		if ((_data.IsSimpleMeasure_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 12, mode))
		{
			DDLUtil.AddProperty(xElement, "IsSimpleMeasure", PropertyHelper.ConvertBooleanToXml(_data.IsSimpleMeasure));
		}
		if ((_data.DisplayFolder_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 14, mode))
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
		if (_data.Expression_Changed)
		{
			DDLUtil.AddProperty(xElement, "Expression", PropertyHelper.ConvertStringToXml(_data.Expression));
		}
		if (_data.FormatString_Changed)
		{
			DDLUtil.AddProperty(xElement, "FormatString", PropertyHelper.ConvertStringToXml(_data.FormatString));
		}
		if (_data.IsHidden_Changed)
		{
			DDLUtil.AddProperty(xElement, "IsHidden", PropertyHelper.ConvertBooleanToXml(_data.IsHidden));
		}
		if (_data.IsSimpleMeasure_Changed)
		{
			DDLUtil.AddProperty(xElement, "IsSimpleMeasure", PropertyHelper.ConvertBooleanToXml(_data.IsSimpleMeasure));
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.Measure, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			if (_data.Name_ChangedThroughRenameAPI)
			{
				requests.Add(new DDLRequest(DDLType.Rename, ObjectType.Measure, FormatRenameRequest()));
			}
			if (!IsOnlyRenamed)
			{
				if (!Server.DisableValidation && _data.Name_ChangedThroughRenameAPI)
				{
					throw new OopsException("Can't combine Rename request with other changes. Need to call Update before and after calling Rename.");
				}
				if (mode != ScriptGenerationMode.Upgrade)
				{
					requests.Add(new DDLRequest(DDLType.Alter, ObjectType.Measure, FormatAlterRequest()));
				}
				else
				{
					requests.Add(new DDLRequest(DDLType.Create, ObjectType.Measure, FormatAlterRequest()));
				}
			}
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.Measure, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Annotations.CollectRequests(mode, requests);
		if (KPI != null && !DDLUtil.SkipObject(KPI, mode))
		{
			KPI.CollectRequests(mode, requests);
		}
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		Measure measure = (Measure)otherBase;
		if (Parent == null != (measure.Parent == null))
		{
			throw new CompareSchemaException(this, measure, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != measure.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, measure, "Different parent types: expected {0}, got {1}", Parent.ClassName, measure.Parent.ClassName);
			}
			Parent.ComparePath(measure.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)measure).Name)
		{
			throw new CompareSchemaException(this, measure, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)measure).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		Measure measure = (Measure)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != measure.ID)
		{
			throw new CompareSchemaException(this, measure, "Different object IDs: expected {0}, got {1}", base.ID, measure.ID);
		}
		_data.CompareData(measure._data, opts, this, measure);
		Annotations.Compare(measure.Annotations, opts);
		ExtendedMetadatas.Compare(measure.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<Measure ID={base.ID} \"{Name}\">";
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
