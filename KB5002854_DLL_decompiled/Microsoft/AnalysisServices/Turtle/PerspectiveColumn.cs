using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class PerspectiveColumn : MetadataObject, INamedObject
{
	private class Data
	{
		internal DateTime ModifiedTime;

		internal ParentLink<PerspectiveColumn, PerspectiveTable> PerspectiveTableID;

		internal GenericObjectLink<PerspectiveColumn, Column> ColumnID;

		internal bool ColumnID_Changed;

		internal Data(PerspectiveColumn owner)
		{
			PerspectiveTableID = new ParentLink<PerspectiveColumn, PerspectiveTable>(owner, "PerspectiveTableID", 1);
			ColumnID = new GenericObjectLink<PerspectiveColumn, Column>(owner, "ColumnID", 2);
		}

		internal void ClearChangedFlags()
		{
			ColumnID_Changed = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			ColumnID.Compare(other.ColumnID, opts, thisObj, otherObj);
		}

		internal void CopyData(Data other, bool copyIds)
		{
			ModifiedTime = other.ModifiedTime;
			if (copyIds)
			{
				PerspectiveTableID.CopyID(other.PerspectiveTableID);
				ColumnID.CopyID(other.ColumnID);
			}
			ColumnID_Changed = other.ColumnID_Changed;
		}

		internal void MarkAllChanged()
		{
			ColumnID_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		PerspectiveTableID,
		ColumnID,
		ModifiedTime
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		PerspectiveTableID = 2,
		ColumnID = 4,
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
			mapping[1] = tbl.Columns.IndexOf("PerspectiveTableID");
			mapping[2] = tbl.Columns.IndexOf("ColumnID");
			mapping[3] = tbl.Columns.IndexOf("ModifiedTime");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("PerspectiveTableID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.PerspectiveTableID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is PerspectiveTable);
			_data.PerspectiveTableID.Object = (PerspectiveTable)value;
		}
	}

	public PerspectiveTable PerspectiveTable => (PerspectiveTable)Parent;

	public PerspectiveColumnAnnotationCollection Annotations { get; private set; }

	public PerspectiveColumnExtendedMetadataCollection ExtendedMetadatas { get; private set; }

	public string Name
	{
		get
		{
			if (Column == null)
			{
				return null;
			}
			return Column.Name;
		}
	}

	public Column Column
	{
		get
		{
			return _data.ColumnID.Object;
		}
		set
		{
			if (!_data.ColumnID.IsEqual(value))
			{
				EnsureDatabaseModelOperation();
				_data.ColumnID.Object = value;
				_data.ColumnID_Changed = true;
			}
		}
	}

	public DateTime ModifiedTime => _data.ModifiedTime;

	bool INamedObject.HasNameChanged => false;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.PerspectiveColumn;

	internal override string ClassName => "PerspectiveColumn";

	internal override bool IsModified => _data.ColumnID_Changed;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public PerspectiveColumn()
	{
		_data = new Data(this);
		Annotations = new PerspectiveColumnAnnotationCollection(this);
		ExtendedMetadatas = new PerspectiveColumnExtendedMetadataCollection(this);
	}

	public PerspectiveColumn CloneSubTreeNoReferences()
	{
		PerspectiveColumn perspectiveColumn = new PerspectiveColumn();
		perspectiveColumn.CopyFrom(this);
		foreach (Annotation annotation in Annotations)
		{
			perspectiveColumn.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			perspectiveColumn.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return perspectiveColumn;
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
		PerspectiveColumn perspectiveColumn = new PerspectiveColumn();
		perspectiveColumn.ID = base.ID;
		perspectiveColumn._data.CopyData(_data, copyIds: true);
		return perspectiveColumn;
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

	internal void CopyFrom(PerspectiveColumn other)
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
		PerspectiveColumn perspectiveColumn = (PerspectiveColumn)otherBase;
		base.ID = perspectiveColumn.ID;
		base.IsNew = false;
		_data.CopyData(perspectiveColumn._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Annotations.Update(perspectiveColumn.Annotations, objectMap);
		ExtendedMetadatas.Update(perspectiveColumn.ExtendedMetadatas, objectMap);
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
		_data.PerspectiveTableID.Load(row, columnMapping);
		_data.ColumnID.Load(row, columnMapping);
		int num2 = columnMapping[3];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj);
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
		if (_data.ColumnID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.ColumnID;
		}
		int num2 = columnMapping[3];
		if (num2 != -1)
		{
			object obj = row[num2];
			DateTime dateTime = ((obj is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj));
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
		_data.ColumnID.FixReferences(objectMap);
		if (postLoad)
		{
			_data.PerspectiveTableID.FixReferences(objectMap);
			Parent = _data.PerspectiveTableID.Object;
			if (Parent != null)
			{
				((PerspectiveTable)Parent).PerspectiveColumns.Add(this);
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
		if (_data.ColumnID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.ColumnID.AddToXml(xElement, mode);
		}
		return xElement;
	}

	private XElement FormatAlterRequest()
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Alter);
		if (_data.ColumnID_Changed)
		{
			_data.ColumnID.AddToXml(xElement);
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.PerspectiveColumn, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			requests.Add(new DDLRequest(DDLType.Alter, ObjectType.PerspectiveColumn, FormatAlterRequest()));
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.PerspectiveColumn, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		PerspectiveColumn perspectiveColumn = (PerspectiveColumn)otherBase;
		if (Parent == null != (perspectiveColumn.Parent == null))
		{
			throw new CompareSchemaException(this, perspectiveColumn, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != perspectiveColumn.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, perspectiveColumn, "Different parent types: expected {0}, got {1}", Parent.ClassName, perspectiveColumn.Parent.ClassName);
			}
			Parent.ComparePath(perspectiveColumn.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)perspectiveColumn).Name)
		{
			throw new CompareSchemaException(this, perspectiveColumn, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)perspectiveColumn).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		PerspectiveColumn perspectiveColumn = (PerspectiveColumn)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != perspectiveColumn.ID)
		{
			throw new CompareSchemaException(this, perspectiveColumn, "Different object IDs: expected {0}, got {1}", base.ID, perspectiveColumn.ID);
		}
		_data.CompareData(perspectiveColumn._data, opts, this, perspectiveColumn);
		Annotations.Compare(perspectiveColumn.Annotations, opts);
		ExtendedMetadatas.Compare(perspectiveColumn.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<PerspectiveColumn ID={base.ID} \"{Name}\">";
	}
}
