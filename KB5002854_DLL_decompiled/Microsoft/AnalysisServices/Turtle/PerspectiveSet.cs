using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class PerspectiveSet : MetadataObject, INamedObject
{
	private class Data
	{
		internal DateTime ModifiedTime;

		internal ParentLink<PerspectiveSet, PerspectiveTable> PerspectiveTableID;

		internal GenericObjectLink<PerspectiveSet, Set> SetID;

		internal bool SetID_Changed;

		internal Data(PerspectiveSet owner)
		{
			PerspectiveTableID = new ParentLink<PerspectiveSet, PerspectiveTable>(owner, "PerspectiveTableID", 1);
			SetID = new GenericObjectLink<PerspectiveSet, Set>(owner, "SetID", 2);
		}

		internal void ClearChangedFlags()
		{
			SetID_Changed = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			SetID.Compare(other.SetID, opts, thisObj, otherObj);
		}

		internal void CopyData(Data other, bool copyIds)
		{
			ModifiedTime = other.ModifiedTime;
			if (copyIds)
			{
				PerspectiveTableID.CopyID(other.PerspectiveTableID);
				SetID.CopyID(other.SetID);
			}
			SetID_Changed = other.SetID_Changed;
		}

		internal void MarkAllChanged()
		{
			SetID_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		PerspectiveTableID,
		SetID,
		ModifiedTime
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		PerspectiveTableID = 2,
		SetID = 4,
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
			if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
			{
				throw new InvalidOperationException("Cannot create a mapper for an object violating the compatibility SKU");
			}
			mapping = new int[4];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("PerspectiveTableID");
			mapping[2] = tbl.Columns.IndexOf("SetID");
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

	public PerspectiveSetAnnotationCollection Annotations { get; private set; }

	public PerspectiveSetExtendedMetadataCollection ExtendedMetadatas { get; private set; }

	public string Name
	{
		get
		{
			if (Set == null)
			{
				return null;
			}
			return Set.Name;
		}
	}

	public Set Set
	{
		get
		{
			return _data.SetID.Object;
		}
		set
		{
			if (!_data.SetID.IsEqual(value))
			{
				EnsureDatabaseModelOperation();
				_data.SetID.Object = value;
				_data.SetID_Changed = true;
			}
		}
	}

	public DateTime ModifiedTime => _data.ModifiedTime;

	bool INamedObject.HasNameChanged => false;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.PerspectiveSet;

	internal override string ClassName => "PerspectiveSet";

	internal override bool IsModified => _data.SetID_Changed;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public PerspectiveSet()
	{
		_data = new Data(this);
		Annotations = new PerspectiveSetAnnotationCollection(this);
		ExtendedMetadatas = new PerspectiveSetExtendedMetadataCollection(this);
	}

	public PerspectiveSet CloneSubTreeNoReferences()
	{
		PerspectiveSet perspectiveSet = new PerspectiveSet();
		perspectiveSet.CopyFrom(this);
		foreach (Annotation annotation in Annotations)
		{
			perspectiveSet.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			perspectiveSet.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return perspectiveSet;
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
		PerspectiveSet perspectiveSet = new PerspectiveSet();
		perspectiveSet.ID = base.ID;
		perspectiveSet._data.CopyData(_data, copyIds: true);
		return perspectiveSet;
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

	internal void CopyFrom(PerspectiveSet other)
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
		PerspectiveSet perspectiveSet = (PerspectiveSet)otherBase;
		base.ID = perspectiveSet.ID;
		base.IsNew = false;
		_data.CopyData(perspectiveSet._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Annotations.Update(perspectiveSet.Annotations, objectMap);
		ExtendedMetadatas.Update(perspectiveSet.ExtendedMetadatas, objectMap);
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
		_data.PerspectiveTableID.Load(row, columnMapping);
		_data.SetID.Load(row, columnMapping);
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
		if (_data.SetID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.SetID;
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
		if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
		{
			throw new InvalidOperationException("Cannot fix references in an object violating the compatibility SKU");
		}
		_data.SetID.FixReferences(objectMap);
		if (postLoad)
		{
			_data.PerspectiveTableID.FixReferences(objectMap);
			Parent = _data.PerspectiveTableID.Object;
			if (Parent != null)
			{
				((PerspectiveTable)Parent).PerspectiveSets.Add(this);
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
		if (_data.SetID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.SetID.AddToXml(xElement, mode);
		}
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
		if (_data.SetID_Changed)
		{
			_data.SetID.AddToXml(xElement);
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.PerspectiveSet, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			requests.Add(new DDLRequest(DDLType.Alter, ObjectType.PerspectiveSet, FormatAlterRequest()));
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.PerspectiveSet, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		PerspectiveSet perspectiveSet = (PerspectiveSet)otherBase;
		if (Parent == null != (perspectiveSet.Parent == null))
		{
			throw new CompareSchemaException(this, perspectiveSet, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != perspectiveSet.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, perspectiveSet, "Different parent types: expected {0}, got {1}", Parent.ClassName, perspectiveSet.Parent.ClassName);
			}
			Parent.ComparePath(perspectiveSet.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)perspectiveSet).Name)
		{
			throw new CompareSchemaException(this, perspectiveSet, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)perspectiveSet).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		PerspectiveSet perspectiveSet = (PerspectiveSet)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != perspectiveSet.ID)
		{
			throw new CompareSchemaException(this, perspectiveSet, "Different object IDs: expected {0}, got {1}", base.ID, perspectiveSet.ID);
		}
		_data.CompareData(perspectiveSet._data, opts, this, perspectiveSet);
		Annotations.Compare(perspectiveSet.Annotations, opts);
		ExtendedMetadatas.Compare(perspectiveSet.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<PerspectiveSet ID={base.ID} \"{Name}\">";
	}
}
