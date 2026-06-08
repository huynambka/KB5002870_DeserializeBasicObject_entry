using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class PerspectiveMeasure : MetadataObject, INamedObject
{
	private class Data
	{
		internal DateTime ModifiedTime;

		internal ParentLink<PerspectiveMeasure, PerspectiveTable> PerspectiveTableID;

		internal GenericObjectLink<PerspectiveMeasure, Measure> MeasureID;

		internal bool MeasureID_Changed;

		internal Data(PerspectiveMeasure owner)
		{
			PerspectiveTableID = new ParentLink<PerspectiveMeasure, PerspectiveTable>(owner, "PerspectiveTableID", 1);
			MeasureID = new GenericObjectLink<PerspectiveMeasure, Measure>(owner, "MeasureID", 2);
		}

		internal void ClearChangedFlags()
		{
			MeasureID_Changed = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			MeasureID.Compare(other.MeasureID, opts, thisObj, otherObj);
		}

		internal void CopyData(Data other, bool copyIds)
		{
			ModifiedTime = other.ModifiedTime;
			if (copyIds)
			{
				PerspectiveTableID.CopyID(other.PerspectiveTableID);
				MeasureID.CopyID(other.MeasureID);
			}
			MeasureID_Changed = other.MeasureID_Changed;
		}

		internal void MarkAllChanged()
		{
			MeasureID_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		PerspectiveTableID,
		MeasureID,
		ModifiedTime
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		PerspectiveTableID = 2,
		MeasureID = 4,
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
			mapping[2] = tbl.Columns.IndexOf("MeasureID");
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

	public PerspectiveMeasureAnnotationCollection Annotations { get; private set; }

	public PerspectiveMeasureExtendedMetadataCollection ExtendedMetadatas { get; private set; }

	public string Name
	{
		get
		{
			if (Measure == null)
			{
				return null;
			}
			return Measure.Name;
		}
	}

	public Measure Measure
	{
		get
		{
			return _data.MeasureID.Object;
		}
		set
		{
			if (!_data.MeasureID.IsEqual(value))
			{
				EnsureDatabaseModelOperation();
				_data.MeasureID.Object = value;
				_data.MeasureID_Changed = true;
			}
		}
	}

	public DateTime ModifiedTime => _data.ModifiedTime;

	bool INamedObject.HasNameChanged => false;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.PerspectiveMeasure;

	internal override string ClassName => "PerspectiveMeasure";

	internal override bool IsModified => _data.MeasureID_Changed;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public PerspectiveMeasure()
	{
		_data = new Data(this);
		Annotations = new PerspectiveMeasureAnnotationCollection(this);
		ExtendedMetadatas = new PerspectiveMeasureExtendedMetadataCollection(this);
	}

	public PerspectiveMeasure CloneSubTreeNoReferences()
	{
		PerspectiveMeasure perspectiveMeasure = new PerspectiveMeasure();
		perspectiveMeasure.CopyFrom(this);
		foreach (Annotation annotation in Annotations)
		{
			perspectiveMeasure.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			perspectiveMeasure.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return perspectiveMeasure;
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
		PerspectiveMeasure perspectiveMeasure = new PerspectiveMeasure();
		perspectiveMeasure.ID = base.ID;
		perspectiveMeasure._data.CopyData(_data, copyIds: true);
		return perspectiveMeasure;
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

	internal void CopyFrom(PerspectiveMeasure other)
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
		PerspectiveMeasure perspectiveMeasure = (PerspectiveMeasure)otherBase;
		base.ID = perspectiveMeasure.ID;
		base.IsNew = false;
		_data.CopyData(perspectiveMeasure._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Annotations.Update(perspectiveMeasure.Annotations, objectMap);
		ExtendedMetadatas.Update(perspectiveMeasure.ExtendedMetadatas, objectMap);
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
		_data.MeasureID.Load(row, columnMapping);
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
		if (_data.MeasureID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.MeasureID;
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
		_data.MeasureID.FixReferences(objectMap);
		if (postLoad)
		{
			_data.PerspectiveTableID.FixReferences(objectMap);
			Parent = _data.PerspectiveTableID.Object;
			if (Parent != null)
			{
				((PerspectiveTable)Parent).PerspectiveMeasures.Add(this);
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
		if (_data.MeasureID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.MeasureID.AddToXml(xElement, mode);
		}
		return xElement;
	}

	private XElement FormatAlterRequest()
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Alter);
		if (_data.MeasureID_Changed)
		{
			_data.MeasureID.AddToXml(xElement);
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.PerspectiveMeasure, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			requests.Add(new DDLRequest(DDLType.Alter, ObjectType.PerspectiveMeasure, FormatAlterRequest()));
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.PerspectiveMeasure, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		PerspectiveMeasure perspectiveMeasure = (PerspectiveMeasure)otherBase;
		if (Parent == null != (perspectiveMeasure.Parent == null))
		{
			throw new CompareSchemaException(this, perspectiveMeasure, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != perspectiveMeasure.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, perspectiveMeasure, "Different parent types: expected {0}, got {1}", Parent.ClassName, perspectiveMeasure.Parent.ClassName);
			}
			Parent.ComparePath(perspectiveMeasure.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)perspectiveMeasure).Name)
		{
			throw new CompareSchemaException(this, perspectiveMeasure, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)perspectiveMeasure).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		PerspectiveMeasure perspectiveMeasure = (PerspectiveMeasure)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != perspectiveMeasure.ID)
		{
			throw new CompareSchemaException(this, perspectiveMeasure, "Different object IDs: expected {0}, got {1}", base.ID, perspectiveMeasure.ID);
		}
		_data.CompareData(perspectiveMeasure._data, opts, this, perspectiveMeasure);
		Annotations.Compare(perspectiveMeasure.Annotations, opts);
		ExtendedMetadatas.Compare(perspectiveMeasure.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<PerspectiveMeasure ID={base.ID} \"{Name}\">";
	}
}
