using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class Table : MetadataObject, INamedObject, IRenameObject
{
	private class Data
	{
		internal string Name;

		internal string DataCategory;

		internal string Description;

		internal bool IsHidden;

		internal DateTime ModifiedTime;

		internal DateTime StructureModifiedTime;

		internal SystemFlags SystemFlags;

		internal bool ShowAsVariationsOnly;

		internal bool IsPrivate;

		internal ParentLink<Table, Model> ModelID;

		internal ChildLink<Table, TableStorage> TableStorageID;

		internal bool Name_Changed;

		internal bool DataCategory_Changed;

		internal bool Description_Changed;

		internal bool IsHidden_Changed;

		internal bool ShowAsVariationsOnly_Changed;

		internal bool IsPrivate_Changed;

		internal bool Name_ChangedThroughRenameAPI;

		internal Data(Table owner)
		{
			ModelID = new ParentLink<Table, Model>(owner, "ModelID", 1);
			TableStorageID = new ChildLink<Table, TableStorage>(owner, "TableStorageID", 6);
		}

		internal void ClearChangedFlags()
		{
			Name_Changed = false;
			DataCategory_Changed = false;
			Description_Changed = false;
			IsHidden_Changed = false;
			ShowAsVariationsOnly_Changed = false;
			IsPrivate_Changed = false;
			Name_ChangedThroughRenameAPI = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical_2262436(Name, other.Name))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Name: expected {0}, got {1}", Name, other.Name);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(DataCategory, other.DataCategory))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DataCategory: expected {0}, got {1}", DataCategory, other.DataCategory);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(Description, other.Description))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Description: expected {0}, got {1}", Description, other.Description);
			}
			if (!PropertyHelper.AreValuesIdentical(IsHidden, other.IsHidden))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsHidden: expected {0}, got {1}", IsHidden, other.IsHidden);
			}
			TableStorageID.Compare(other.TableStorageID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical(SystemFlags, other.SystemFlags))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong SystemFlags: expected {0}, got {1}", SystemFlags, other.SystemFlags);
			}
			if (!PropertyHelper.AreValuesIdentical(ShowAsVariationsOnly, other.ShowAsVariationsOnly))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong ShowAsVariationsOnly: expected {0}, got {1}", ShowAsVariationsOnly, other.ShowAsVariationsOnly);
			}
			if (!PropertyHelper.AreValuesIdentical(IsPrivate, other.IsPrivate))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsPrivate: expected {0}, got {1}", IsPrivate, other.IsPrivate);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			DataCategory = other.DataCategory;
			Description = other.Description;
			IsHidden = other.IsHidden;
			ModifiedTime = other.ModifiedTime;
			StructureModifiedTime = other.StructureModifiedTime;
			SystemFlags = other.SystemFlags;
			ShowAsVariationsOnly = other.ShowAsVariationsOnly;
			IsPrivate = other.IsPrivate;
			if (copyIds)
			{
				ModelID.CopyID(other.ModelID);
				TableStorageID.CopyID(other.TableStorageID);
			}
			Name_Changed = other.Name_Changed;
			DataCategory_Changed = other.DataCategory_Changed;
			Description_Changed = other.Description_Changed;
			IsHidden_Changed = other.IsHidden_Changed;
			ShowAsVariationsOnly_Changed = other.ShowAsVariationsOnly_Changed;
			IsPrivate_Changed = other.IsPrivate_Changed;
			Name_ChangedThroughRenameAPI = other.Name_ChangedThroughRenameAPI;
		}

		internal void MarkAllChanged()
		{
			Name_Changed = true;
			DataCategory_Changed = true;
			Description_Changed = true;
			IsHidden_Changed = true;
			ShowAsVariationsOnly_Changed = true;
			IsPrivate_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		ModelID,
		Name,
		DataCategory,
		Description,
		IsHidden,
		TableStorageID,
		ModifiedTime,
		StructureModifiedTime,
		SystemFlags,
		ShowAsVariationsOnly,
		IsPrivate
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		ModelID = 2,
		Name = 4,
		DataCategory = 8,
		Description = 0x10,
		IsHidden = 0x20,
		TableStorageID = 0x40,
		ModifiedTime = 0x80,
		StructureModifiedTime = 0x100,
		SystemFlags = 0x200,
		ShowAsVariationsOnly = 0x400,
		IsPrivate = 0x800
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
			mapping = new int[12];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("ModelID");
			mapping[2] = tbl.Columns.IndexOf("Name");
			mapping[3] = tbl.Columns.IndexOf("DataCategory");
			mapping[4] = tbl.Columns.IndexOf("Description");
			mapping[5] = tbl.Columns.IndexOf("IsHidden");
			mapping[6] = tbl.Columns.IndexOf("TableStorageID");
			mapping[7] = tbl.Columns.IndexOf("ModifiedTime");
			mapping[8] = tbl.Columns.IndexOf("StructureModifiedTime");
			mapping[9] = tbl.Columns.IndexOf("SystemFlags");
			mapping[10] = tbl.Columns.IndexOf("ShowAsVariationsOnly");
			mapping[11] = tbl.Columns.IndexOf("IsPrivate");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("ModelID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.ModelID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is Model);
			_data.ModelID.Object = (Model)value;
		}
	}

	public Model Model => (Model)Parent;

	public TableColumnCollection Columns { get; private set; }

	public TablePartitionCollection Partitions { get; private set; }

	public TableMeasureCollection Measures { get; private set; }

	public TableHierarchyCollection Hierarchies { get; private set; }

	public TableSetCollection Sets { get; private set; }

	public TableAnnotationCollection Annotations { get; private set; }

	public TableExtendedMetadataCollection ExtendedMetadatas { get; private set; }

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
				((Model)Parent).Tables.OnRename(this, value);
			}
			if (!PropertyHelper.AreValuesIdentical(_data.Name, value))
			{
				EnsureDatabaseModelOperation();
				_data.Name = value;
				_data.Name_Changed = true;
			}
		}
	}

	public string DataCategory
	{
		get
		{
			return _data.DataCategory;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.DataCategory, value))
			{
				EnsureDatabaseModelOperation();
				_data.DataCategory = value;
				_data.DataCategory_Changed = true;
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

	public TableStorage TableStorage => _data.TableStorageID.Object;

	public DateTime ModifiedTime => _data.ModifiedTime;

	public DateTime StructureModifiedTime => _data.StructureModifiedTime;

	public SystemFlags SystemFlags => _data.SystemFlags;

	public bool ShowAsVariationsOnly
	{
		get
		{
			return _data.ShowAsVariationsOnly;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.ShowAsVariationsOnly, value))
			{
				EnsureDatabaseModelOperation();
				_data.ShowAsVariationsOnly = value;
				_data.ShowAsVariationsOnly_Changed = true;
			}
		}
	}

	public bool IsPrivate
	{
		get
		{
			return _data.IsPrivate;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.IsPrivate, value))
			{
				EnsureDatabaseModelOperation();
				_data.IsPrivate = value;
				_data.IsPrivate_Changed = true;
			}
		}
	}

	bool INamedObject.HasNameChanged => _data.Name_Changed;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.Table;

	internal override string ClassName => "Table";

	internal override bool IsModified
	{
		get
		{
			if (!_data.Name_Changed && !_data.DataCategory_Changed && !_data.Description_Changed && !_data.IsHidden_Changed && !_data.ShowAsVariationsOnly_Changed)
			{
				return _data.IsPrivate_Changed;
			}
			return true;
		}
	}

	private bool IsOnlyRenamed
	{
		get
		{
			if (_data.Name_Changed && _data.Name_ChangedThroughRenameAPI && !_data.DataCategory_Changed && !_data.Description_Changed && !_data.IsHidden_Changed && !_data.ShowAsVariationsOnly_Changed)
			{
				return !_data.IsPrivate_Changed;
			}
			return false;
		}
	}

	public override bool IsSystemObject => (SystemFlags & SystemFlags.SystemObject) != 0;

	public override bool IsStorageObject => false;

	public Table()
	{
		_data = new Data(this);
		_data.Name = "";
		_data.DataCategory = "";
		_data.Description = "";
		_data.SystemFlags = PropertyHelper.SystemFlagsDefaultFromXsd(0);
		_data.ShowAsVariationsOnly = PropertyHelper.BooleanDefaultFromXsd(value: false);
		_data.IsPrivate = PropertyHelper.BooleanDefaultFromXsd(value: false);
		Columns = new TableColumnCollection(this);
		Partitions = new TablePartitionCollection(this);
		Measures = new TableMeasureCollection(this);
		Hierarchies = new TableHierarchyCollection(this);
		Sets = new TableSetCollection(this);
		Annotations = new TableAnnotationCollection(this);
		ExtendedMetadatas = new TableExtendedMetadataCollection(this);
	}

	public Table CloneSubTreeNoReferences()
	{
		Table table = new Table();
		table.CopyFrom(this);
		foreach (Column column in Columns)
		{
			table.Columns.Add(column.CloneSubTreeNoReferences());
		}
		foreach (Partition partition in Partitions)
		{
			table.Partitions.Add(partition.CloneSubTreeNoReferences());
		}
		foreach (Measure measure in Measures)
		{
			table.Measures.Add(measure.CloneSubTreeNoReferences());
		}
		foreach (Hierarchy hierarchy in Hierarchies)
		{
			table.Hierarchies.Add(hierarchy.CloneSubTreeNoReferences());
		}
		foreach (Set set in Sets)
		{
			table.Sets.Add(set.CloneSubTreeNoReferences());
		}
		foreach (Annotation annotation in Annotations)
		{
			table.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			table.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return table;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		foreach (Column column in Columns)
		{
			column.WalkTree(action);
		}
		foreach (Partition partition in Partitions)
		{
			partition.WalkTree(action);
		}
		foreach (Measure measure in Measures)
		{
			measure.WalkTree(action);
		}
		foreach (Hierarchy hierarchy in Hierarchies)
		{
			hierarchy.WalkTree(action);
		}
		foreach (Set set in Sets)
		{
			set.WalkTree(action);
		}
		foreach (Annotation annotation in Annotations)
		{
			annotation.WalkTree(action);
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			extendedMetadata.WalkTree(action);
		}
		if (TableStorage != null)
		{
			TableStorage.WalkTree(action);
		}
	}

	internal override MetadataObject CloneData()
	{
		Table table = new Table();
		table.ID = base.ID;
		table._data.CopyData(_data, copyIds: true);
		return table;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		foreach (Column column in Columns)
		{
			column.CollectObjects(objectMap);
		}
		foreach (Partition partition in Partitions)
		{
			partition.CollectObjects(objectMap);
		}
		foreach (Measure measure in Measures)
		{
			measure.CollectObjects(objectMap);
		}
		foreach (Hierarchy hierarchy in Hierarchies)
		{
			hierarchy.CollectObjects(objectMap);
		}
		foreach (Set set in Sets)
		{
			set.CollectObjects(objectMap);
		}
		foreach (Annotation annotation in Annotations)
		{
			annotation.CollectObjects(objectMap);
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			extendedMetadata.CollectObjects(objectMap);
		}
		if (TableStorage != null)
		{
			TableStorage.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(Table other)
	{
		_data.CopyData(other._data, copyIds: false);
		_data.MarkAllChanged();
	}

	public void Refresh(RefreshType type)
	{
		AddRefreshRequest(type);
	}

	internal override void ClearChangedFlags()
	{
		_data.ClearChangedFlags();
		ClearRefreshRequests();
	}

	internal override void ShallowClearCollections()
	{
		Columns.ShallowClear();
		Partitions.ShallowClear();
		Measures.ShallowClear();
		Hierarchies.ShallowClear();
		Sets.ShallowClear();
		Annotations.ShallowClear();
		ExtendedMetadatas.ShallowClear();
	}

	internal override void Update(MetadataObject otherBase, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Table table = (Table)otherBase;
		base.ID = table.ID;
		base.IsNew = false;
		_data.CopyData(table._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Columns.Update(table.Columns, objectMap);
		Partitions.Update(table.Partitions, objectMap);
		Measures.Update(table.Measures, objectMap);
		Hierarchies.Update(table.Hierarchies, objectMap);
		Sets.Update(table.Sets, objectMap);
		Annotations.Update(table.Annotations, objectMap);
		ExtendedMetadatas.Update(table.ExtendedMetadatas, objectMap);
		_data.TableStorageID.Update(table._data.TableStorageID, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		Columns.UpdateNew(objectMap);
		Partitions.UpdateNew(objectMap);
		Measures.UpdateNew(objectMap);
		Hierarchies.UpdateNew(objectMap);
		Sets.UpdateNew(objectMap);
		Annotations.UpdateNew(objectMap);
		ExtendedMetadatas.UpdateNew(objectMap);
		_data.TableStorageID.UpdateNew(objectMap);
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
		_data.ModelID.Load(row, columnMapping);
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
				_data.DataCategory = PropertyHelper.ConvertDataToString(obj2);
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.Description = PropertyHelper.ConvertDataToString(obj3);
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.IsHidden = PropertyHelper.ConvertDataToBoolean(obj4);
			}
		}
		_data.TableStorageID.Load(row, columnMapping);
		int num6 = columnMapping[7];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			if (!(obj5 is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj5);
			}
		}
		int num7 = columnMapping[8];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			if (!(obj6 is DBNull))
			{
				_data.StructureModifiedTime = PropertyHelper.ConvertDataToDateTime(obj6);
			}
		}
		int num8 = columnMapping[9];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			if (!(obj7 is DBNull))
			{
				_data.SystemFlags = PropertyHelper.ConvertDataToSystemFlags(obj7);
			}
		}
		if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
		{
			return;
		}
		int num9 = columnMapping[10];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			if (!(obj8 is DBNull))
			{
				_data.ShowAsVariationsOnly = PropertyHelper.ConvertDataToBoolean(obj8);
			}
		}
		int num10 = columnMapping[11];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			if (!(obj9 is DBNull))
			{
				_data.IsPrivate = PropertyHelper.ConvertDataToBoolean(obj9);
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
			if (!PropertyHelper.AreValuesIdentical(_data.DataCategory, text2))
			{
				_data.DataCategory = text2;
				attributeMask |= AttributeMask.DataCategory;
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			string text3 = ((obj3 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj3));
			if (!PropertyHelper.AreValuesIdentical(_data.Description, text3))
			{
				_data.Description = text3;
				attributeMask |= AttributeMask.Description;
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			bool flag = !(obj4 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj4);
			if (!PropertyHelper.AreValuesIdentical(_data.IsHidden, flag))
			{
				_data.IsHidden = flag;
				attributeMask |= AttributeMask.IsHidden;
			}
		}
		if (_data.TableStorageID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.TableStorageID;
		}
		int num6 = columnMapping[7];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			DateTime dateTime = ((obj5 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj5));
			if (!PropertyHelper.AreValuesIdentical(_data.ModifiedTime, dateTime))
			{
				_data.ModifiedTime = dateTime;
				attributeMask |= AttributeMask.ModifiedTime;
			}
		}
		int num7 = columnMapping[8];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			DateTime dateTime2 = ((obj6 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj6));
			if (!PropertyHelper.AreValuesIdentical(_data.StructureModifiedTime, dateTime2))
			{
				_data.StructureModifiedTime = dateTime2;
				attributeMask |= AttributeMask.StructureModifiedTime;
			}
		}
		int num8 = columnMapping[9];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			SystemFlags systemFlags = ((!(obj7 is DBNull)) ? PropertyHelper.ConvertDataToSystemFlags(obj7) : SystemFlags.None);
			if (!PropertyHelper.AreValuesIdentical(_data.SystemFlags, systemFlags))
			{
				_data.SystemFlags = systemFlags;
				attributeMask |= AttributeMask.SystemFlags;
			}
		}
		if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
		{
			int num9 = columnMapping[10];
			if (num9 != -1)
			{
				object obj8 = row[num9];
				bool flag2 = !(obj8 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj8);
				if (!PropertyHelper.AreValuesIdentical(_data.ShowAsVariationsOnly, flag2))
				{
					_data.ShowAsVariationsOnly = flag2;
					attributeMask |= AttributeMask.ShowAsVariationsOnly;
				}
			}
			int num10 = columnMapping[11];
			if (num10 != -1)
			{
				object obj9 = row[num10];
				bool flag3 = !(obj9 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj9);
				if (!PropertyHelper.AreValuesIdentical(_data.IsPrivate, flag3))
				{
					_data.IsPrivate = flag3;
					attributeMask |= AttributeMask.IsPrivate;
				}
			}
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if (postLoad)
		{
			_data.ModelID.FixReferences(objectMap);
			Parent = _data.ModelID.Object;
			if (Parent != null)
			{
				((Model)Parent).Tables.Add(this);
			}
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.TableStorageID.FixReferences(objectMap);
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
		if ((_data.DataCategory_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 3, mode))
		{
			DDLUtil.AddProperty(xElement, "DataCategory", PropertyHelper.ConvertStringToXml(_data.DataCategory));
		}
		if ((_data.Description_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 4, mode))
		{
			DDLUtil.AddProperty(xElement, "Description", PropertyHelper.ConvertStringToXml(_data.Description));
		}
		if ((_data.IsHidden_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 5, mode))
		{
			DDLUtil.AddProperty(xElement, "IsHidden", PropertyHelper.ConvertBooleanToXml(_data.IsHidden));
		}
		if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
		{
			if ((_data.ShowAsVariationsOnly_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 10, mode))
			{
				DDLUtil.AddProperty(xElement, "ShowAsVariationsOnly", PropertyHelper.ConvertBooleanToXml(_data.ShowAsVariationsOnly));
			}
			if ((_data.IsPrivate_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 11, mode))
			{
				DDLUtil.AddProperty(xElement, "IsPrivate", PropertyHelper.ConvertBooleanToXml(_data.IsPrivate));
			}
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
		if (_data.DataCategory_Changed)
		{
			DDLUtil.AddProperty(xElement, "DataCategory", PropertyHelper.ConvertStringToXml(_data.DataCategory));
		}
		if (_data.Description_Changed)
		{
			DDLUtil.AddProperty(xElement, "Description", PropertyHelper.ConvertStringToXml(_data.Description));
		}
		if (_data.IsHidden_Changed)
		{
			DDLUtil.AddProperty(xElement, "IsHidden", PropertyHelper.ConvertBooleanToXml(_data.IsHidden));
		}
		if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
		{
			if (_data.ShowAsVariationsOnly_Changed)
			{
				DDLUtil.AddProperty(xElement, "ShowAsVariationsOnly", PropertyHelper.ConvertBooleanToXml(_data.ShowAsVariationsOnly));
			}
			if (_data.IsPrivate_Changed)
			{
				DDLUtil.AddProperty(xElement, "IsPrivate", PropertyHelper.ConvertBooleanToXml(_data.IsPrivate));
			}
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.Table, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			if (_data.Name_ChangedThroughRenameAPI)
			{
				requests.Add(new DDLRequest(DDLType.Rename, ObjectType.Table, FormatRenameRequest()));
			}
			if (!IsOnlyRenamed)
			{
				if (!Server.DisableValidation && _data.Name_ChangedThroughRenameAPI)
				{
					throw new OopsException("Can't combine Rename request with other changes. Need to call Update before and after calling Rename.");
				}
				if (mode != ScriptGenerationMode.Upgrade)
				{
					requests.Add(new DDLRequest(DDLType.Alter, ObjectType.Table, FormatAlterRequest()));
				}
				else
				{
					requests.Add(new DDLRequest(DDLType.Create, ObjectType.Table, FormatAlterRequest()));
				}
			}
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.Table, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Columns.CollectRequests(mode, requests);
		Partitions.CollectRequests(mode, requests);
		Measures.CollectRequests(mode, requests);
		Hierarchies.CollectRequests(mode, requests);
		Sets.CollectRequests(mode, requests);
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		Table table = (Table)otherBase;
		if (Parent == null != (table.Parent == null))
		{
			throw new CompareSchemaException(this, table, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != table.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, table, "Different parent types: expected {0}, got {1}", Parent.ClassName, table.Parent.ClassName);
			}
			Parent.ComparePath(table.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)table).Name)
		{
			throw new CompareSchemaException(this, table, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)table).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		Table table = (Table)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != table.ID)
		{
			throw new CompareSchemaException(this, table, "Different object IDs: expected {0}, got {1}", base.ID, table.ID);
		}
		_data.CompareData(table._data, opts, this, table);
		Columns.Compare(table.Columns, opts);
		Partitions.Compare(table.Partitions, opts);
		Measures.Compare(table.Measures, opts);
		Hierarchies.Compare(table.Hierarchies, opts);
		Sets.Compare(table.Sets, opts);
		Annotations.Compare(table.Annotations, opts);
		ExtendedMetadatas.Compare(table.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<Table ID={base.ID} \"{Name}\">";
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
