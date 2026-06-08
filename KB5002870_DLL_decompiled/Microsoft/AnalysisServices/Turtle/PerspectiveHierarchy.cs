using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class PerspectiveHierarchy : MetadataObject, INamedObject
{
	private class Data
	{
		internal DateTime ModifiedTime;

		internal ParentLink<PerspectiveHierarchy, PerspectiveTable> PerspectiveTableID;

		internal GenericObjectLink<PerspectiveHierarchy, Hierarchy> HierarchyID;

		internal bool HierarchyID_Changed;

		internal Data(PerspectiveHierarchy owner)
		{
			PerspectiveTableID = new ParentLink<PerspectiveHierarchy, PerspectiveTable>(owner, "PerspectiveTableID", 1);
			HierarchyID = new GenericObjectLink<PerspectiveHierarchy, Hierarchy>(owner, "HierarchyID", 2);
		}

		internal void ClearChangedFlags()
		{
			HierarchyID_Changed = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			HierarchyID.Compare(other.HierarchyID, opts, thisObj, otherObj);
		}

		internal void CopyData(Data other, bool copyIds)
		{
			ModifiedTime = other.ModifiedTime;
			if (copyIds)
			{
				PerspectiveTableID.CopyID(other.PerspectiveTableID);
				HierarchyID.CopyID(other.HierarchyID);
			}
			HierarchyID_Changed = other.HierarchyID_Changed;
		}

		internal void MarkAllChanged()
		{
			HierarchyID_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		PerspectiveTableID,
		HierarchyID,
		ModifiedTime
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		PerspectiveTableID = 2,
		HierarchyID = 4,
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
			mapping[2] = tbl.Columns.IndexOf("HierarchyID");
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

	public PerspectiveHierarchyAnnotationCollection Annotations { get; private set; }

	public PerspectiveHierarchyExtendedMetadataCollection ExtendedMetadatas { get; private set; }

	public string Name
	{
		get
		{
			if (Hierarchy == null)
			{
				return null;
			}
			return Hierarchy.Name;
		}
	}

	public Hierarchy Hierarchy
	{
		get
		{
			return _data.HierarchyID.Object;
		}
		set
		{
			if (!_data.HierarchyID.IsEqual(value))
			{
				EnsureDatabaseModelOperation();
				_data.HierarchyID.Object = value;
				_data.HierarchyID_Changed = true;
			}
		}
	}

	public DateTime ModifiedTime => _data.ModifiedTime;

	bool INamedObject.HasNameChanged => false;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.PerspectiveHierarchy;

	internal override string ClassName => "PerspectiveHierarchy";

	internal override bool IsModified => _data.HierarchyID_Changed;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public PerspectiveHierarchy()
	{
		_data = new Data(this);
		Annotations = new PerspectiveHierarchyAnnotationCollection(this);
		ExtendedMetadatas = new PerspectiveHierarchyExtendedMetadataCollection(this);
	}

	public PerspectiveHierarchy CloneSubTreeNoReferences()
	{
		PerspectiveHierarchy perspectiveHierarchy = new PerspectiveHierarchy();
		perspectiveHierarchy.CopyFrom(this);
		foreach (Annotation annotation in Annotations)
		{
			perspectiveHierarchy.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			perspectiveHierarchy.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return perspectiveHierarchy;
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
		PerspectiveHierarchy perspectiveHierarchy = new PerspectiveHierarchy();
		perspectiveHierarchy.ID = base.ID;
		perspectiveHierarchy._data.CopyData(_data, copyIds: true);
		return perspectiveHierarchy;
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

	internal void CopyFrom(PerspectiveHierarchy other)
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
		PerspectiveHierarchy perspectiveHierarchy = (PerspectiveHierarchy)otherBase;
		base.ID = perspectiveHierarchy.ID;
		base.IsNew = false;
		_data.CopyData(perspectiveHierarchy._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Annotations.Update(perspectiveHierarchy.Annotations, objectMap);
		ExtendedMetadatas.Update(perspectiveHierarchy.ExtendedMetadatas, objectMap);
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
		_data.HierarchyID.Load(row, columnMapping);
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
		if (_data.HierarchyID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.HierarchyID;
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
		_data.HierarchyID.FixReferences(objectMap);
		if (postLoad)
		{
			_data.PerspectiveTableID.FixReferences(objectMap);
			Parent = _data.PerspectiveTableID.Object;
			if (Parent != null)
			{
				((PerspectiveTable)Parent).PerspectiveHierarchies.Add(this);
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
		if (_data.HierarchyID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.HierarchyID.AddToXml(xElement, mode);
		}
		return xElement;
	}

	private XElement FormatAlterRequest()
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Alter);
		if (_data.HierarchyID_Changed)
		{
			_data.HierarchyID.AddToXml(xElement);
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.PerspectiveHierarchy, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			requests.Add(new DDLRequest(DDLType.Alter, ObjectType.PerspectiveHierarchy, FormatAlterRequest()));
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.PerspectiveHierarchy, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		PerspectiveHierarchy perspectiveHierarchy = (PerspectiveHierarchy)otherBase;
		if (Parent == null != (perspectiveHierarchy.Parent == null))
		{
			throw new CompareSchemaException(this, perspectiveHierarchy, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != perspectiveHierarchy.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, perspectiveHierarchy, "Different parent types: expected {0}, got {1}", Parent.ClassName, perspectiveHierarchy.Parent.ClassName);
			}
			Parent.ComparePath(perspectiveHierarchy.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)perspectiveHierarchy).Name)
		{
			throw new CompareSchemaException(this, perspectiveHierarchy, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)perspectiveHierarchy).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		PerspectiveHierarchy perspectiveHierarchy = (PerspectiveHierarchy)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != perspectiveHierarchy.ID)
		{
			throw new CompareSchemaException(this, perspectiveHierarchy, "Different object IDs: expected {0}, got {1}", base.ID, perspectiveHierarchy.ID);
		}
		_data.CompareData(perspectiveHierarchy._data, opts, this, perspectiveHierarchy);
		Annotations.Compare(perspectiveHierarchy.Annotations, opts);
		ExtendedMetadatas.Compare(perspectiveHierarchy.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<PerspectiveHierarchy ID={base.ID} \"{Name}\">";
	}
}
