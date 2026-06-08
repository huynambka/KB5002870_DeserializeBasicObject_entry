using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class ObjectTranslation : MetadataObject
{
	private class Data
	{
		internal TranslatedProperty Property;

		internal string Value;

		internal DateTime ModifiedTime;

		internal ParentLink<ObjectTranslation, Culture> CultureID;

		internal UntypedGenericObjectLink<ObjectTranslation> ObjectID;

		internal bool ObjectID_Changed;

		internal bool Property_Changed;

		internal bool Value_Changed;

		internal Data(ObjectTranslation owner)
		{
			CultureID = new ParentLink<ObjectTranslation, Culture>(owner, "CultureID", 1);
			ObjectID = new UntypedGenericObjectLink<ObjectTranslation>(owner, "ObjectID", "ObjectType", 2, 3);
		}

		internal void ClearChangedFlags()
		{
			ObjectID_Changed = false;
			Property_Changed = false;
			Value_Changed = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			ObjectID.Compare(other.ObjectID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical(Property, other.Property))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Property: expected {0}, got {1}", Property, other.Property);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(Value, other.Value))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Value: expected {0}, got {1}", Value, other.Value);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Property = other.Property;
			Value = other.Value;
			ModifiedTime = other.ModifiedTime;
			if (copyIds)
			{
				CultureID.CopyID(other.CultureID);
				ObjectID.CopyID(other.ObjectID);
			}
			ObjectID_Changed = other.ObjectID_Changed;
			Property_Changed = other.Property_Changed;
			Value_Changed = other.Value_Changed;
		}

		internal void MarkAllChanged()
		{
			ObjectID_Changed = true;
			Property_Changed = true;
			Value_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		CultureID,
		ObjectID,
		ObjectType,
		Property,
		Value,
		ModifiedTime
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		CultureID = 2,
		ObjectID = 4,
		ObjectType = 8,
		Property = 0x10,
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
			mapping = new int[7];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("CultureID");
			mapping[2] = tbl.Columns.IndexOf("ObjectID");
			mapping[3] = tbl.Columns.IndexOf("ObjectType");
			mapping[4] = tbl.Columns.IndexOf("Property");
			mapping[5] = tbl.Columns.IndexOf("Value");
			mapping[6] = tbl.Columns.IndexOf("ModifiedTime");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("CultureID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.CultureID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is Culture);
			_data.CultureID.Object = (Culture)value;
		}
	}

	public Culture Culture => (Culture)Parent;

	public MetadataObject Object
	{
		get
		{
			return _data.ObjectID.Object;
		}
		set
		{
			if (!_data.ObjectID.IsEqual(value))
			{
				if (!base.IsNew)
				{
					throw new InvalidOperationException("Cannot modify read-only property 'ObjectID' of object ObjectTranslation");
				}
				EnsureDatabaseModelOperation();
				_data.ObjectID.Object = value;
				_data.ObjectID_Changed = true;
			}
		}
	}

	public TranslatedProperty Property
	{
		get
		{
			return _data.Property;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Property, value))
			{
				if (!base.IsNew)
				{
					throw new InvalidOperationException("Cannot modify read-only property 'Property' of object ObjectTranslation");
				}
				EnsureDatabaseModelOperation();
				_data.Property = value;
				_data.Property_Changed = true;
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

	public override ObjectType ObjectType => ObjectType.ObjectTranslation;

	internal override string ClassName => "ObjectTranslation";

	internal override bool IsModified
	{
		get
		{
			if (!_data.ObjectID_Changed && !_data.Property_Changed)
			{
				return _data.Value_Changed;
			}
			return true;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public ObjectTranslation()
	{
		_data = new Data(this);
		_data.Property = PropertyHelper.TranslatedPropertyDefaultFromXsd(-1);
		_data.Value = "";
	}

	public ObjectTranslation CloneSubTreeNoReferences()
	{
		ObjectTranslation objectTranslation = new ObjectTranslation();
		objectTranslation.CopyFrom(this);
		return objectTranslation;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
	}

	internal override MetadataObject CloneData()
	{
		ObjectTranslation objectTranslation = new ObjectTranslation();
		objectTranslation.ID = base.ID;
		objectTranslation._data.CopyData(_data, copyIds: true);
		return objectTranslation;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
	}

	internal void CopyFrom(ObjectTranslation other)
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
		ObjectTranslation objectTranslation = (ObjectTranslation)otherBase;
		base.ID = objectTranslation.ID;
		base.IsNew = false;
		_data.CopyData(objectTranslation._data, copyIds: true);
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
		_data.CultureID.Load(row, columnMapping);
		_data.ObjectID.Load(row, columnMapping);
		int num2 = columnMapping[4];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.Property = PropertyHelper.ConvertDataToTranslatedProperty(obj);
			}
		}
		int num3 = columnMapping[5];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			if (!(obj2 is DBNull))
			{
				_data.Value = PropertyHelper.ConvertDataToString(obj2);
			}
		}
		int num4 = columnMapping[6];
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
		if (_data.ObjectID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.ObjectID;
		}
		int num2 = columnMapping[4];
		if (num2 != -1)
		{
			object obj = row[num2];
			TranslatedProperty translatedProperty = ((!(obj is DBNull)) ? PropertyHelper.ConvertDataToTranslatedProperty(obj) : ((TranslatedProperty)0));
			if (!PropertyHelper.AreValuesIdentical(_data.Property, translatedProperty))
			{
				_data.Property = translatedProperty;
				attributeMask |= AttributeMask.Property;
			}
		}
		int num3 = columnMapping[5];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			string text = ((obj2 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj2));
			if (!PropertyHelper.AreValuesIdentical(_data.Value, text))
			{
				_data.Value = text;
				attributeMask |= AttributeMask.Value;
			}
		}
		int num4 = columnMapping[6];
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
			_data.CultureID.FixReferences(objectMap);
			Parent = _data.CultureID.Object;
			if (Parent != null)
			{
				((Culture)Parent).ObjectTranslations.Add(this);
			}
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.ObjectID.FixReferences(objectMap);
	}

	private XElement FormatCreateRequest(ScriptGenerationMode mode)
	{
		if (mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Regular && mode != ScriptGenerationMode.Upgrade)
		{
			Util.Oops("Unknown script generation mode {0}", mode);
		}
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Create, mode);
		if (_data.ObjectID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.ObjectID.AddToXml(xElement, mode);
		}
		if ((_data.Property_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 4, mode))
		{
			DDLUtil.AddProperty(xElement, "Property", PropertyHelper.ConvertTranslatedPropertyToXml(_data.Property));
		}
		if ((_data.Value_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 5, mode))
		{
			DDLUtil.AddProperty(xElement, "Value", PropertyHelper.ConvertStringToXml(_data.Value));
		}
		return xElement;
	}

	private XElement FormatAlterRequest()
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Alter);
		if (_data.ObjectID_Changed)
		{
			Util.Oops("read-only attribute was modified");
		}
		if (_data.Property_Changed)
		{
			Util.Oops("read-only attribute was modified");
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.ObjectTranslation, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			requests.Add(new DDLRequest(DDLType.Alter, ObjectType.ObjectTranslation, FormatAlterRequest()));
		}
		if (base.RefreshRequests == null || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			return;
		}
		foreach (RefreshType refreshRequest in base.RefreshRequests)
		{
			requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.ObjectTranslation, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
		}
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		ObjectTranslation objectTranslation = (ObjectTranslation)otherBase;
		if (Parent == null != (objectTranslation.Parent == null))
		{
			throw new CompareSchemaException(this, objectTranslation, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != objectTranslation.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, objectTranslation, "Different parent types: expected {0}, got {1}", Parent.ClassName, objectTranslation.Parent.ClassName);
			}
			Parent.ComparePath(objectTranslation.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		ObjectTranslation objectTranslation = (ObjectTranslation)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != objectTranslation.ID)
		{
			throw new CompareSchemaException(this, objectTranslation, "Different object IDs: expected {0}, got {1}", base.ID, objectTranslation.ID);
		}
		_data.CompareData(objectTranslation._data, opts, this, objectTranslation);
	}

	public override string ToString()
	{
		return $"<ObjectTranslation ID={base.ID}>";
	}
}
