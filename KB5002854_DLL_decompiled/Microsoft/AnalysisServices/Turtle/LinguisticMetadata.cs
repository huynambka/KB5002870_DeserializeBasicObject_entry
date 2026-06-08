using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class LinguisticMetadata : MetadataObject
{
	private class Data
	{
		internal string Content;

		internal DateTime ModifiedTime;

		internal ParentLink<LinguisticMetadata, Culture> CultureID;

		internal bool Content_Changed;

		internal Data(LinguisticMetadata owner)
		{
			CultureID = new ParentLink<LinguisticMetadata, Culture>(owner, "CultureID", 1);
		}

		internal void ClearChangedFlags()
		{
			Content_Changed = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical_2262436(Content, other.Content))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Content: expected {0}, got {1}", Content, other.Content);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Content = other.Content;
			ModifiedTime = other.ModifiedTime;
			if (copyIds)
			{
				CultureID.CopyID(other.CultureID);
			}
			Content_Changed = other.Content_Changed;
		}

		internal void MarkAllChanged()
		{
			Content_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		CultureID,
		Content,
		ModifiedTime
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		CultureID = 2,
		Content = 4,
		ModifiedTime = 8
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
			mapping = new int[4];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("CultureID");
			mapping[2] = tbl.Columns.IndexOf("Content");
			mapping[3] = tbl.Columns.IndexOf("ModifiedTime");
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

	public LinguisticMetadataAnnotationCollection Annotations { get; private set; }

	public LinguisticMetadataExtendedMetadataCollection ExtendedMetadatas { get; private set; }

	public string Content
	{
		get
		{
			return _data.Content;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Content, value))
			{
				EnsureDatabaseModelOperation();
				_data.Content = value;
				_data.Content_Changed = true;
			}
		}
	}

	public DateTime ModifiedTime => _data.ModifiedTime;

	public override ObjectType ObjectType => ObjectType.LinguisticMetadata;

	internal override string ClassName => "LinguisticMetadata";

	internal override bool IsModified => _data.Content_Changed;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public LinguisticMetadata()
	{
		_data = new Data(this);
		_data.Content = "";
		Annotations = new LinguisticMetadataAnnotationCollection(this);
		ExtendedMetadatas = new LinguisticMetadataExtendedMetadataCollection(this);
	}

	public LinguisticMetadata CloneSubTreeNoReferences()
	{
		LinguisticMetadata linguisticMetadata = new LinguisticMetadata();
		linguisticMetadata.CopyFrom(this);
		foreach (Annotation annotation in Annotations)
		{
			linguisticMetadata.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			linguisticMetadata.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return linguisticMetadata;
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
		LinguisticMetadata linguisticMetadata = new LinguisticMetadata();
		linguisticMetadata.ID = base.ID;
		linguisticMetadata._data.CopyData(_data, copyIds: true);
		return linguisticMetadata;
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

	internal void CopyFrom(LinguisticMetadata other)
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
		LinguisticMetadata linguisticMetadata = (LinguisticMetadata)otherBase;
		base.ID = linguisticMetadata.ID;
		base.IsNew = false;
		_data.CopyData(linguisticMetadata._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Annotations.Update(linguisticMetadata.Annotations, objectMap);
		ExtendedMetadatas.Update(linguisticMetadata.ExtendedMetadatas, objectMap);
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
		_data.CultureID.Load(row, columnMapping);
		int num2 = columnMapping[2];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.Content = PropertyHelper.ConvertDataToString(obj);
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			if (!(obj2 is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj2);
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
			if (!PropertyHelper.AreValuesIdentical(_data.Content, text))
			{
				_data.Content = text;
				attributeMask |= AttributeMask.Content;
			}
		}
		int num3 = columnMapping[3];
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
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if (postLoad)
		{
			_data.CultureID.FixReferences(objectMap);
			Parent = _data.CultureID.Object;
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
		if ((_data.Content_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 2, mode))
		{
			DDLUtil.AddXmlProperty(xElement, "Content", PropertyHelper.ConvertStringToXml(_data.Content));
		}
		return xElement;
	}

	private XElement FormatAlterRequest()
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Alter);
		if (_data.Content_Changed)
		{
			DDLUtil.AddXmlProperty(xElement, "Content", PropertyHelper.ConvertStringToXml(_data.Content));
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.LinguisticMetadata, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			requests.Add(new DDLRequest(DDLType.Alter, ObjectType.LinguisticMetadata, FormatAlterRequest()));
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.LinguisticMetadata, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		LinguisticMetadata linguisticMetadata = (LinguisticMetadata)otherBase;
		if (Parent == null != (linguisticMetadata.Parent == null))
		{
			throw new CompareSchemaException(this, linguisticMetadata, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != linguisticMetadata.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, linguisticMetadata, "Different parent types: expected {0}, got {1}", Parent.ClassName, linguisticMetadata.Parent.ClassName);
			}
			Parent.ComparePath(linguisticMetadata.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		LinguisticMetadata linguisticMetadata = (LinguisticMetadata)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != linguisticMetadata.ID)
		{
			throw new CompareSchemaException(this, linguisticMetadata, "Different object IDs: expected {0}, got {1}", base.ID, linguisticMetadata.ID);
		}
		_data.CompareData(linguisticMetadata._data, opts, this, linguisticMetadata);
		Annotations.Compare(linguisticMetadata.Annotations, opts);
		ExtendedMetadatas.Compare(linguisticMetadata.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<LinguisticMetadata ID={base.ID}>";
	}
}
