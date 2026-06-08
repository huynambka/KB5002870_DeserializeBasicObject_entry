using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class KPI : MetadataObject
{
	private class Data
	{
		internal string Description;

		internal string TargetDescription;

		internal string TargetExpression;

		internal string TargetFormatString;

		internal string StatusGraphic;

		internal string StatusDescription;

		internal string StatusExpression;

		internal string TrendGraphic;

		internal string TrendDescription;

		internal string TrendExpression;

		internal DateTime ModifiedTime;

		internal ParentLink<KPI, Measure> MeasureID;

		internal bool Description_Changed;

		internal bool TargetDescription_Changed;

		internal bool TargetExpression_Changed;

		internal bool TargetFormatString_Changed;

		internal bool StatusGraphic_Changed;

		internal bool StatusDescription_Changed;

		internal bool StatusExpression_Changed;

		internal bool TrendGraphic_Changed;

		internal bool TrendDescription_Changed;

		internal bool TrendExpression_Changed;

		internal Data(KPI owner)
		{
			MeasureID = new ParentLink<KPI, Measure>(owner, "MeasureID", 1);
		}

		internal void ClearChangedFlags()
		{
			Description_Changed = false;
			TargetDescription_Changed = false;
			TargetExpression_Changed = false;
			TargetFormatString_Changed = false;
			StatusGraphic_Changed = false;
			StatusDescription_Changed = false;
			StatusExpression_Changed = false;
			TrendGraphic_Changed = false;
			TrendDescription_Changed = false;
			TrendExpression_Changed = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical_2262436(Description, other.Description))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Description: expected {0}, got {1}", Description, other.Description);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(TargetDescription, other.TargetDescription))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong TargetDescription: expected {0}, got {1}", TargetDescription, other.TargetDescription);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(TargetExpression, other.TargetExpression))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong TargetExpression: expected {0}, got {1}", TargetExpression, other.TargetExpression);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(TargetFormatString, other.TargetFormatString))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong TargetFormatString: expected {0}, got {1}", TargetFormatString, other.TargetFormatString);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(StatusGraphic, other.StatusGraphic))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong StatusGraphic: expected {0}, got {1}", StatusGraphic, other.StatusGraphic);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(StatusDescription, other.StatusDescription))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong StatusDescription: expected {0}, got {1}", StatusDescription, other.StatusDescription);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(StatusExpression, other.StatusExpression))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong StatusExpression: expected {0}, got {1}", StatusExpression, other.StatusExpression);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(TrendGraphic, other.TrendGraphic))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong TrendGraphic: expected {0}, got {1}", TrendGraphic, other.TrendGraphic);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(TrendDescription, other.TrendDescription))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong TrendDescription: expected {0}, got {1}", TrendDescription, other.TrendDescription);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(TrendExpression, other.TrendExpression))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong TrendExpression: expected {0}, got {1}", TrendExpression, other.TrendExpression);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Description = other.Description;
			TargetDescription = other.TargetDescription;
			TargetExpression = other.TargetExpression;
			TargetFormatString = other.TargetFormatString;
			StatusGraphic = other.StatusGraphic;
			StatusDescription = other.StatusDescription;
			StatusExpression = other.StatusExpression;
			TrendGraphic = other.TrendGraphic;
			TrendDescription = other.TrendDescription;
			TrendExpression = other.TrendExpression;
			ModifiedTime = other.ModifiedTime;
			if (copyIds)
			{
				MeasureID.CopyID(other.MeasureID);
			}
			Description_Changed = other.Description_Changed;
			TargetDescription_Changed = other.TargetDescription_Changed;
			TargetExpression_Changed = other.TargetExpression_Changed;
			TargetFormatString_Changed = other.TargetFormatString_Changed;
			StatusGraphic_Changed = other.StatusGraphic_Changed;
			StatusDescription_Changed = other.StatusDescription_Changed;
			StatusExpression_Changed = other.StatusExpression_Changed;
			TrendGraphic_Changed = other.TrendGraphic_Changed;
			TrendDescription_Changed = other.TrendDescription_Changed;
			TrendExpression_Changed = other.TrendExpression_Changed;
		}

		internal void MarkAllChanged()
		{
			Description_Changed = true;
			TargetDescription_Changed = true;
			TargetExpression_Changed = true;
			TargetFormatString_Changed = true;
			StatusGraphic_Changed = true;
			StatusDescription_Changed = true;
			StatusExpression_Changed = true;
			TrendGraphic_Changed = true;
			TrendDescription_Changed = true;
			TrendExpression_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		MeasureID,
		Description,
		TargetDescription,
		TargetExpression,
		TargetFormatString,
		StatusGraphic,
		StatusDescription,
		StatusExpression,
		TrendGraphic,
		TrendDescription,
		TrendExpression,
		ModifiedTime
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		MeasureID = 2,
		Description = 4,
		TargetDescription = 8,
		TargetExpression = 0x10,
		TargetFormatString = 0x20,
		StatusGraphic = 0x40,
		StatusDescription = 0x80,
		StatusExpression = 0x100,
		TrendGraphic = 0x200,
		TrendDescription = 0x400,
		TrendExpression = 0x800,
		ModifiedTime = 0x1000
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
			mapping = new int[13];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("MeasureID");
			mapping[2] = tbl.Columns.IndexOf("Description");
			mapping[3] = tbl.Columns.IndexOf("TargetDescription");
			mapping[4] = tbl.Columns.IndexOf("TargetExpression");
			mapping[5] = tbl.Columns.IndexOf("TargetFormatString");
			mapping[6] = tbl.Columns.IndexOf("StatusGraphic");
			mapping[7] = tbl.Columns.IndexOf("StatusDescription");
			mapping[8] = tbl.Columns.IndexOf("StatusExpression");
			mapping[9] = tbl.Columns.IndexOf("TrendGraphic");
			mapping[10] = tbl.Columns.IndexOf("TrendDescription");
			mapping[11] = tbl.Columns.IndexOf("TrendExpression");
			mapping[12] = tbl.Columns.IndexOf("ModifiedTime");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("MeasureID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.MeasureID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is Measure);
			_data.MeasureID.Object = (Measure)value;
		}
	}

	public Measure Measure => (Measure)Parent;

	public KPIAnnotationCollection Annotations { get; private set; }

	public KPIExtendedMetadataCollection ExtendedMetadatas { get; private set; }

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

	public string TargetDescription
	{
		get
		{
			return _data.TargetDescription;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.TargetDescription, value))
			{
				EnsureDatabaseModelOperation();
				_data.TargetDescription = value;
				_data.TargetDescription_Changed = true;
			}
		}
	}

	public string TargetExpression
	{
		get
		{
			return _data.TargetExpression;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.TargetExpression, value))
			{
				EnsureDatabaseModelOperation();
				_data.TargetExpression = value;
				_data.TargetExpression_Changed = true;
			}
		}
	}

	public string TargetFormatString
	{
		get
		{
			return _data.TargetFormatString;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.TargetFormatString, value))
			{
				EnsureDatabaseModelOperation();
				_data.TargetFormatString = value;
				_data.TargetFormatString_Changed = true;
			}
		}
	}

	public string StatusGraphic
	{
		get
		{
			return _data.StatusGraphic;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.StatusGraphic, value))
			{
				EnsureDatabaseModelOperation();
				_data.StatusGraphic = value;
				_data.StatusGraphic_Changed = true;
			}
		}
	}

	public string StatusDescription
	{
		get
		{
			return _data.StatusDescription;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.StatusDescription, value))
			{
				EnsureDatabaseModelOperation();
				_data.StatusDescription = value;
				_data.StatusDescription_Changed = true;
			}
		}
	}

	public string StatusExpression
	{
		get
		{
			return _data.StatusExpression;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.StatusExpression, value))
			{
				EnsureDatabaseModelOperation();
				_data.StatusExpression = value;
				_data.StatusExpression_Changed = true;
			}
		}
	}

	public string TrendGraphic
	{
		get
		{
			return _data.TrendGraphic;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.TrendGraphic, value))
			{
				EnsureDatabaseModelOperation();
				_data.TrendGraphic = value;
				_data.TrendGraphic_Changed = true;
			}
		}
	}

	public string TrendDescription
	{
		get
		{
			return _data.TrendDescription;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.TrendDescription, value))
			{
				EnsureDatabaseModelOperation();
				_data.TrendDescription = value;
				_data.TrendDescription_Changed = true;
			}
		}
	}

	public string TrendExpression
	{
		get
		{
			return _data.TrendExpression;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.TrendExpression, value))
			{
				EnsureDatabaseModelOperation();
				_data.TrendExpression = value;
				_data.TrendExpression_Changed = true;
			}
		}
	}

	public DateTime ModifiedTime => _data.ModifiedTime;

	public override ObjectType ObjectType => ObjectType.KPI;

	internal override string ClassName => "KPI";

	internal override bool IsModified
	{
		get
		{
			if (!_data.Description_Changed && !_data.TargetDescription_Changed && !_data.TargetExpression_Changed && !_data.TargetFormatString_Changed && !_data.StatusGraphic_Changed && !_data.StatusDescription_Changed && !_data.StatusExpression_Changed && !_data.TrendGraphic_Changed && !_data.TrendDescription_Changed)
			{
				return _data.TrendExpression_Changed;
			}
			return true;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public KPI()
	{
		_data = new Data(this);
		_data.Description = "";
		_data.TargetDescription = "";
		_data.TargetExpression = "";
		_data.TargetFormatString = "";
		_data.StatusGraphic = "";
		_data.StatusDescription = "";
		_data.StatusExpression = "";
		_data.TrendGraphic = "";
		_data.TrendDescription = "";
		_data.TrendExpression = "";
		Annotations = new KPIAnnotationCollection(this);
		ExtendedMetadatas = new KPIExtendedMetadataCollection(this);
	}

	public KPI CloneSubTreeNoReferences()
	{
		KPI kPI = new KPI();
		kPI.CopyFrom(this);
		foreach (Annotation annotation in Annotations)
		{
			kPI.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			kPI.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return kPI;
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
		KPI kPI = new KPI();
		kPI.ID = base.ID;
		kPI._data.CopyData(_data, copyIds: true);
		return kPI;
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

	internal void CopyFrom(KPI other)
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
		KPI kPI = (KPI)otherBase;
		base.ID = kPI.ID;
		base.IsNew = false;
		_data.CopyData(kPI._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Annotations.Update(kPI.Annotations, objectMap);
		ExtendedMetadatas.Update(kPI.ExtendedMetadatas, objectMap);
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
		_data.MeasureID.Load(row, columnMapping);
		int num2 = columnMapping[2];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.Description = PropertyHelper.ConvertDataToString(obj);
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			if (!(obj2 is DBNull))
			{
				_data.TargetDescription = PropertyHelper.ConvertDataToString(obj2);
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.TargetExpression = PropertyHelper.ConvertDataToString(obj3);
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.TargetFormatString = PropertyHelper.ConvertDataToString(obj4);
			}
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			if (!(obj5 is DBNull))
			{
				_data.StatusGraphic = PropertyHelper.ConvertDataToString(obj5);
			}
		}
		int num7 = columnMapping[7];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			if (!(obj6 is DBNull))
			{
				_data.StatusDescription = PropertyHelper.ConvertDataToString(obj6);
			}
		}
		int num8 = columnMapping[8];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			if (!(obj7 is DBNull))
			{
				_data.StatusExpression = PropertyHelper.ConvertDataToString(obj7);
			}
		}
		int num9 = columnMapping[9];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			if (!(obj8 is DBNull))
			{
				_data.TrendGraphic = PropertyHelper.ConvertDataToString(obj8);
			}
		}
		int num10 = columnMapping[10];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			if (!(obj9 is DBNull))
			{
				_data.TrendDescription = PropertyHelper.ConvertDataToString(obj9);
			}
		}
		int num11 = columnMapping[11];
		if (num11 != -1)
		{
			object obj10 = row[num11];
			if (!(obj10 is DBNull))
			{
				_data.TrendExpression = PropertyHelper.ConvertDataToString(obj10);
			}
		}
		int num12 = columnMapping[12];
		if (num12 != -1)
		{
			object obj11 = row[num12];
			if (!(obj11 is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj11);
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
			if (!PropertyHelper.AreValuesIdentical(_data.Description, text))
			{
				_data.Description = text;
				attributeMask |= AttributeMask.Description;
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			string text2 = ((obj2 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj2));
			if (!PropertyHelper.AreValuesIdentical(_data.TargetDescription, text2))
			{
				_data.TargetDescription = text2;
				attributeMask |= AttributeMask.TargetDescription;
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			string text3 = ((obj3 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj3));
			if (!PropertyHelper.AreValuesIdentical(_data.TargetExpression, text3))
			{
				_data.TargetExpression = text3;
				attributeMask |= AttributeMask.TargetExpression;
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			string text4 = ((obj4 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj4));
			if (!PropertyHelper.AreValuesIdentical(_data.TargetFormatString, text4))
			{
				_data.TargetFormatString = text4;
				attributeMask |= AttributeMask.TargetFormatString;
			}
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			string text5 = ((obj5 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj5));
			if (!PropertyHelper.AreValuesIdentical(_data.StatusGraphic, text5))
			{
				_data.StatusGraphic = text5;
				attributeMask |= AttributeMask.StatusGraphic;
			}
		}
		int num7 = columnMapping[7];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			string text6 = ((obj6 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj6));
			if (!PropertyHelper.AreValuesIdentical(_data.StatusDescription, text6))
			{
				_data.StatusDescription = text6;
				attributeMask |= AttributeMask.StatusDescription;
			}
		}
		int num8 = columnMapping[8];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			string text7 = ((obj7 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj7));
			if (!PropertyHelper.AreValuesIdentical(_data.StatusExpression, text7))
			{
				_data.StatusExpression = text7;
				attributeMask |= AttributeMask.StatusExpression;
			}
		}
		int num9 = columnMapping[9];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			string text8 = ((obj8 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj8));
			if (!PropertyHelper.AreValuesIdentical(_data.TrendGraphic, text8))
			{
				_data.TrendGraphic = text8;
				attributeMask |= AttributeMask.TrendGraphic;
			}
		}
		int num10 = columnMapping[10];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			string text9 = ((obj9 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj9));
			if (!PropertyHelper.AreValuesIdentical(_data.TrendDescription, text9))
			{
				_data.TrendDescription = text9;
				attributeMask |= AttributeMask.TrendDescription;
			}
		}
		int num11 = columnMapping[11];
		if (num11 != -1)
		{
			object obj10 = row[num11];
			string text10 = ((obj10 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj10));
			if (!PropertyHelper.AreValuesIdentical(_data.TrendExpression, text10))
			{
				_data.TrendExpression = text10;
				attributeMask |= AttributeMask.TrendExpression;
			}
		}
		int num12 = columnMapping[12];
		if (num12 != -1)
		{
			object obj11 = row[num12];
			DateTime dateTime = ((obj11 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj11));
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
			_data.MeasureID.FixReferences(objectMap);
			Parent = _data.MeasureID.Object;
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
		if ((_data.Description_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 2, mode))
		{
			DDLUtil.AddProperty(xElement, "Description", PropertyHelper.ConvertStringToXml(_data.Description));
		}
		if ((_data.TargetDescription_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 3, mode))
		{
			DDLUtil.AddProperty(xElement, "TargetDescription", PropertyHelper.ConvertStringToXml(_data.TargetDescription));
		}
		if ((_data.TargetExpression_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 4, mode))
		{
			DDLUtil.AddProperty(xElement, "TargetExpression", PropertyHelper.ConvertStringToXml(_data.TargetExpression));
		}
		if ((_data.TargetFormatString_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 5, mode))
		{
			DDLUtil.AddProperty(xElement, "TargetFormatString", PropertyHelper.ConvertStringToXml(_data.TargetFormatString));
		}
		if ((_data.StatusGraphic_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 6, mode))
		{
			DDLUtil.AddProperty(xElement, "StatusGraphic", PropertyHelper.ConvertStringToXml(_data.StatusGraphic));
		}
		if ((_data.StatusDescription_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 7, mode))
		{
			DDLUtil.AddProperty(xElement, "StatusDescription", PropertyHelper.ConvertStringToXml(_data.StatusDescription));
		}
		if ((_data.StatusExpression_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 8, mode))
		{
			DDLUtil.AddProperty(xElement, "StatusExpression", PropertyHelper.ConvertStringToXml(_data.StatusExpression));
		}
		if ((_data.TrendGraphic_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 9, mode))
		{
			DDLUtil.AddProperty(xElement, "TrendGraphic", PropertyHelper.ConvertStringToXml(_data.TrendGraphic));
		}
		if ((_data.TrendDescription_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 10, mode))
		{
			DDLUtil.AddProperty(xElement, "TrendDescription", PropertyHelper.ConvertStringToXml(_data.TrendDescription));
		}
		if ((_data.TrendExpression_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 11, mode))
		{
			DDLUtil.AddProperty(xElement, "TrendExpression", PropertyHelper.ConvertStringToXml(_data.TrendExpression));
		}
		return xElement;
	}

	private XElement FormatAlterRequest()
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Alter);
		if (_data.Description_Changed)
		{
			DDLUtil.AddProperty(xElement, "Description", PropertyHelper.ConvertStringToXml(_data.Description));
		}
		if (_data.TargetDescription_Changed)
		{
			DDLUtil.AddProperty(xElement, "TargetDescription", PropertyHelper.ConvertStringToXml(_data.TargetDescription));
		}
		if (_data.TargetExpression_Changed)
		{
			DDLUtil.AddProperty(xElement, "TargetExpression", PropertyHelper.ConvertStringToXml(_data.TargetExpression));
		}
		if (_data.TargetFormatString_Changed)
		{
			DDLUtil.AddProperty(xElement, "TargetFormatString", PropertyHelper.ConvertStringToXml(_data.TargetFormatString));
		}
		if (_data.StatusGraphic_Changed)
		{
			DDLUtil.AddProperty(xElement, "StatusGraphic", PropertyHelper.ConvertStringToXml(_data.StatusGraphic));
		}
		if (_data.StatusDescription_Changed)
		{
			DDLUtil.AddProperty(xElement, "StatusDescription", PropertyHelper.ConvertStringToXml(_data.StatusDescription));
		}
		if (_data.StatusExpression_Changed)
		{
			DDLUtil.AddProperty(xElement, "StatusExpression", PropertyHelper.ConvertStringToXml(_data.StatusExpression));
		}
		if (_data.TrendGraphic_Changed)
		{
			DDLUtil.AddProperty(xElement, "TrendGraphic", PropertyHelper.ConvertStringToXml(_data.TrendGraphic));
		}
		if (_data.TrendDescription_Changed)
		{
			DDLUtil.AddProperty(xElement, "TrendDescription", PropertyHelper.ConvertStringToXml(_data.TrendDescription));
		}
		if (_data.TrendExpression_Changed)
		{
			DDLUtil.AddProperty(xElement, "TrendExpression", PropertyHelper.ConvertStringToXml(_data.TrendExpression));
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.KPI, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			requests.Add(new DDLRequest(DDLType.Alter, ObjectType.KPI, FormatAlterRequest()));
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.KPI, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		KPI kPI = (KPI)otherBase;
		if (Parent == null != (kPI.Parent == null))
		{
			throw new CompareSchemaException(this, kPI, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != kPI.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, kPI, "Different parent types: expected {0}, got {1}", Parent.ClassName, kPI.Parent.ClassName);
			}
			Parent.ComparePath(kPI.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		KPI kPI = (KPI)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != kPI.ID)
		{
			throw new CompareSchemaException(this, kPI, "Different object IDs: expected {0}, got {1}", base.ID, kPI.ID);
		}
		_data.CompareData(kPI._data, opts, this, kPI);
		Annotations.Compare(kPI.Annotations, opts);
		ExtendedMetadatas.Compare(kPI.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<KPI ID={base.ID}>";
	}
}
