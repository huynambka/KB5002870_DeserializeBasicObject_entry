using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class PerspectiveTable : MetadataObject, INamedObject
{
	private class Data
	{
		internal bool IncludeAll;

		internal DateTime ModifiedTime;

		internal ParentLink<PerspectiveTable, Perspective> PerspectiveID;

		internal GenericObjectLink<PerspectiveTable, Table> TableID;

		internal bool TableID_Changed;

		internal bool IncludeAll_Changed;

		internal Data(PerspectiveTable owner)
		{
			PerspectiveID = new ParentLink<PerspectiveTable, Perspective>(owner, "PerspectiveID", 1);
			TableID = new GenericObjectLink<PerspectiveTable, Table>(owner, "TableID", 2);
		}

		internal void ClearChangedFlags()
		{
			TableID_Changed = false;
			IncludeAll_Changed = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			TableID.Compare(other.TableID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical(IncludeAll, other.IncludeAll))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IncludeAll: expected {0}, got {1}", IncludeAll, other.IncludeAll);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			IncludeAll = other.IncludeAll;
			ModifiedTime = other.ModifiedTime;
			if (copyIds)
			{
				PerspectiveID.CopyID(other.PerspectiveID);
				TableID.CopyID(other.TableID);
			}
			TableID_Changed = other.TableID_Changed;
			IncludeAll_Changed = other.IncludeAll_Changed;
		}

		internal void MarkAllChanged()
		{
			TableID_Changed = true;
			IncludeAll_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		PerspectiveID,
		TableID,
		IncludeAll,
		ModifiedTime
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		PerspectiveID = 2,
		TableID = 4,
		IncludeAll = 8,
		ModifiedTime = 0x10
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
			mapping = new int[5];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("PerspectiveID");
			mapping[2] = tbl.Columns.IndexOf("TableID");
			mapping[3] = tbl.Columns.IndexOf("IncludeAll");
			mapping[4] = tbl.Columns.IndexOf("ModifiedTime");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("PerspectiveID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.PerspectiveID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is Perspective);
			_data.PerspectiveID.Object = (Perspective)value;
		}
	}

	public Perspective Perspective => (Perspective)Parent;

	public PerspectiveTablePerspectiveColumnCollection PerspectiveColumns { get; private set; }

	public PerspectiveTablePerspectiveMeasureCollection PerspectiveMeasures { get; private set; }

	public PerspectiveTablePerspectiveHierarchyCollection PerspectiveHierarchies { get; private set; }

	public PerspectiveTablePerspectiveSetCollection PerspectiveSets { get; private set; }

	public PerspectiveTableAnnotationCollection Annotations { get; private set; }

	public PerspectiveTableExtendedMetadataCollection ExtendedMetadatas { get; private set; }

	public string Name
	{
		get
		{
			if (Table == null)
			{
				return null;
			}
			return Table.Name;
		}
	}

	public Table Table
	{
		get
		{
			return _data.TableID.Object;
		}
		set
		{
			if (!_data.TableID.IsEqual(value))
			{
				EnsureDatabaseModelOperation();
				_data.TableID.Object = value;
				_data.TableID_Changed = true;
			}
		}
	}

	public bool IncludeAll
	{
		get
		{
			return _data.IncludeAll;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.IncludeAll, value))
			{
				EnsureDatabaseModelOperation();
				_data.IncludeAll = value;
				_data.IncludeAll_Changed = true;
			}
		}
	}

	public DateTime ModifiedTime => _data.ModifiedTime;

	bool INamedObject.HasNameChanged => false;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.PerspectiveTable;

	internal override string ClassName => "PerspectiveTable";

	internal override bool IsModified
	{
		get
		{
			if (!_data.TableID_Changed)
			{
				return _data.IncludeAll_Changed;
			}
			return true;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public PerspectiveTable()
	{
		_data = new Data(this);
		PerspectiveColumns = new PerspectiveTablePerspectiveColumnCollection(this);
		PerspectiveMeasures = new PerspectiveTablePerspectiveMeasureCollection(this);
		PerspectiveHierarchies = new PerspectiveTablePerspectiveHierarchyCollection(this);
		PerspectiveSets = new PerspectiveTablePerspectiveSetCollection(this);
		Annotations = new PerspectiveTableAnnotationCollection(this);
		ExtendedMetadatas = new PerspectiveTableExtendedMetadataCollection(this);
	}

	public PerspectiveTable CloneSubTreeNoReferences()
	{
		PerspectiveTable perspectiveTable = new PerspectiveTable();
		perspectiveTable.CopyFrom(this);
		foreach (PerspectiveColumn perspectiveColumn in PerspectiveColumns)
		{
			perspectiveTable.PerspectiveColumns.Add(perspectiveColumn.CloneSubTreeNoReferences());
		}
		foreach (PerspectiveMeasure perspectiveMeasure in PerspectiveMeasures)
		{
			perspectiveTable.PerspectiveMeasures.Add(perspectiveMeasure.CloneSubTreeNoReferences());
		}
		foreach (PerspectiveHierarchy perspectiveHierarchy in PerspectiveHierarchies)
		{
			perspectiveTable.PerspectiveHierarchies.Add(perspectiveHierarchy.CloneSubTreeNoReferences());
		}
		foreach (PerspectiveSet perspectiveSet in PerspectiveSets)
		{
			perspectiveTable.PerspectiveSets.Add(perspectiveSet.CloneSubTreeNoReferences());
		}
		foreach (Annotation annotation in Annotations)
		{
			perspectiveTable.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			perspectiveTable.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return perspectiveTable;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		foreach (PerspectiveColumn perspectiveColumn in PerspectiveColumns)
		{
			perspectiveColumn.WalkTree(action);
		}
		foreach (PerspectiveMeasure perspectiveMeasure in PerspectiveMeasures)
		{
			perspectiveMeasure.WalkTree(action);
		}
		foreach (PerspectiveHierarchy perspectiveHierarchy in PerspectiveHierarchies)
		{
			perspectiveHierarchy.WalkTree(action);
		}
		foreach (PerspectiveSet perspectiveSet in PerspectiveSets)
		{
			perspectiveSet.WalkTree(action);
		}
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
		PerspectiveTable perspectiveTable = new PerspectiveTable();
		perspectiveTable.ID = base.ID;
		perspectiveTable._data.CopyData(_data, copyIds: true);
		return perspectiveTable;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		foreach (PerspectiveColumn perspectiveColumn in PerspectiveColumns)
		{
			perspectiveColumn.CollectObjects(objectMap);
		}
		foreach (PerspectiveMeasure perspectiveMeasure in PerspectiveMeasures)
		{
			perspectiveMeasure.CollectObjects(objectMap);
		}
		foreach (PerspectiveHierarchy perspectiveHierarchy in PerspectiveHierarchies)
		{
			perspectiveHierarchy.CollectObjects(objectMap);
		}
		foreach (PerspectiveSet perspectiveSet in PerspectiveSets)
		{
			perspectiveSet.CollectObjects(objectMap);
		}
		foreach (Annotation annotation in Annotations)
		{
			annotation.CollectObjects(objectMap);
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			extendedMetadata.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(PerspectiveTable other)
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
		PerspectiveColumns.ShallowClear();
		PerspectiveMeasures.ShallowClear();
		PerspectiveHierarchies.ShallowClear();
		PerspectiveSets.ShallowClear();
		Annotations.ShallowClear();
		ExtendedMetadatas.ShallowClear();
	}

	internal override void Update(MetadataObject otherBase, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		PerspectiveTable perspectiveTable = (PerspectiveTable)otherBase;
		base.ID = perspectiveTable.ID;
		base.IsNew = false;
		_data.CopyData(perspectiveTable._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		PerspectiveColumns.Update(perspectiveTable.PerspectiveColumns, objectMap);
		PerspectiveMeasures.Update(perspectiveTable.PerspectiveMeasures, objectMap);
		PerspectiveHierarchies.Update(perspectiveTable.PerspectiveHierarchies, objectMap);
		PerspectiveSets.Update(perspectiveTable.PerspectiveSets, objectMap);
		Annotations.Update(perspectiveTable.Annotations, objectMap);
		ExtendedMetadatas.Update(perspectiveTable.ExtendedMetadatas, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		PerspectiveColumns.UpdateNew(objectMap);
		PerspectiveMeasures.UpdateNew(objectMap);
		PerspectiveHierarchies.UpdateNew(objectMap);
		PerspectiveSets.UpdateNew(objectMap);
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
		_data.PerspectiveID.Load(row, columnMapping);
		_data.TableID.Load(row, columnMapping);
		int num2 = columnMapping[3];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.IncludeAll = PropertyHelper.ConvertDataToBoolean(obj);
			}
		}
		int num3 = columnMapping[4];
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
		if (_data.TableID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.TableID;
		}
		int num2 = columnMapping[3];
		if (num2 != -1)
		{
			object obj = row[num2];
			bool flag = !(obj is DBNull) && PropertyHelper.ConvertDataToBoolean(obj);
			if (!PropertyHelper.AreValuesIdentical(_data.IncludeAll, flag))
			{
				_data.IncludeAll = flag;
				attributeMask |= AttributeMask.IncludeAll;
			}
		}
		int num3 = columnMapping[4];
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
		_data.TableID.FixReferences(objectMap);
		if (postLoad)
		{
			_data.PerspectiveID.FixReferences(objectMap);
			Parent = _data.PerspectiveID.Object;
			if (Parent != null)
			{
				((Perspective)Parent).PerspectiveTables.Add(this);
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
		if (_data.TableID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.TableID.AddToXml(xElement, mode);
		}
		if ((_data.IncludeAll_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 3, mode))
		{
			DDLUtil.AddProperty(xElement, "IncludeAll", PropertyHelper.ConvertBooleanToXml(_data.IncludeAll));
		}
		return xElement;
	}

	private XElement FormatAlterRequest()
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Alter);
		if (_data.TableID_Changed)
		{
			_data.TableID.AddToXml(xElement);
		}
		if (_data.IncludeAll_Changed)
		{
			DDLUtil.AddProperty(xElement, "IncludeAll", PropertyHelper.ConvertBooleanToXml(_data.IncludeAll));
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.PerspectiveTable, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			requests.Add(new DDLRequest(DDLType.Alter, ObjectType.PerspectiveTable, FormatAlterRequest()));
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.PerspectiveTable, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		PerspectiveColumns.CollectRequests(mode, requests);
		PerspectiveMeasures.CollectRequests(mode, requests);
		PerspectiveHierarchies.CollectRequests(mode, requests);
		PerspectiveSets.CollectRequests(mode, requests);
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		PerspectiveTable perspectiveTable = (PerspectiveTable)otherBase;
		if (Parent == null != (perspectiveTable.Parent == null))
		{
			throw new CompareSchemaException(this, perspectiveTable, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != perspectiveTable.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, perspectiveTable, "Different parent types: expected {0}, got {1}", Parent.ClassName, perspectiveTable.Parent.ClassName);
			}
			Parent.ComparePath(perspectiveTable.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)perspectiveTable).Name)
		{
			throw new CompareSchemaException(this, perspectiveTable, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)perspectiveTable).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		PerspectiveTable perspectiveTable = (PerspectiveTable)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != perspectiveTable.ID)
		{
			throw new CompareSchemaException(this, perspectiveTable, "Different object IDs: expected {0}, got {1}", base.ID, perspectiveTable.ID);
		}
		_data.CompareData(perspectiveTable._data, opts, this, perspectiveTable);
		PerspectiveColumns.Compare(perspectiveTable.PerspectiveColumns, opts);
		PerspectiveMeasures.Compare(perspectiveTable.PerspectiveMeasures, opts);
		PerspectiveHierarchies.Compare(perspectiveTable.PerspectiveHierarchies, opts);
		PerspectiveSets.Compare(perspectiveTable.PerspectiveSets, opts);
		Annotations.Compare(perspectiveTable.Annotations, opts);
		ExtendedMetadatas.Compare(perspectiveTable.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<PerspectiveTable ID={base.ID} \"{Name}\">";
	}
}
