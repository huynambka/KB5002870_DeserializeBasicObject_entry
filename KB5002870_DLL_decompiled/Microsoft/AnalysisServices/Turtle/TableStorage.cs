using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class TableStorage : MetadataObject
{
	private class Data
	{
		internal string Name;

		internal int Version;

		internal ulong Settings;

		internal long RIViolationCount;

		internal ParentLink<TableStorage, Table> TableID;

		internal ChildLink<TableStorage, StorageFolder> StorageFolderID;

		internal Data(TableStorage owner)
		{
			TableID = new ParentLink<TableStorage, Table>(owner, "TableID", 1);
			StorageFolderID = new ChildLink<TableStorage, StorageFolder>(owner, "StorageFolderID", 6);
		}

		internal void ClearChangedFlags()
		{
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical_2262436(Name, other.Name))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Name: expected {0}, got {1}", Name, other.Name);
			}
			if (!PropertyHelper.AreValuesIdentical(Version, other.Version))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Version: expected {0}, got {1}", Version, other.Version);
			}
			if (!PropertyHelper.AreValuesIdentical(Settings, other.Settings))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Settings: expected {0}, got {1}", Settings, other.Settings);
			}
			if (!PropertyHelper.AreValuesIdentical(RIViolationCount, other.RIViolationCount))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong RIViolationCount: expected {0}, got {1}", RIViolationCount, other.RIViolationCount);
			}
			StorageFolderID.Compare(other.StorageFolderID, opts, thisObj, otherObj);
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			Version = other.Version;
			Settings = other.Settings;
			RIViolationCount = other.RIViolationCount;
			if (copyIds)
			{
				TableID.CopyID(other.TableID);
				StorageFolderID.CopyID(other.StorageFolderID);
			}
		}

		internal void MarkAllChanged()
		{
		}
	}

	internal enum Attribute
	{
		ID,
		TableID,
		Name,
		Version,
		Settings,
		RIViolationCount,
		StorageFolderID
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		TableID = 2,
		Name = 4,
		Version = 8,
		Settings = 0x10,
		RIViolationCount = 0x20,
		StorageFolderID = 0x40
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
			mapping[1] = tbl.Columns.IndexOf("TableID");
			mapping[2] = tbl.Columns.IndexOf("Name");
			mapping[3] = tbl.Columns.IndexOf("Version");
			mapping[4] = tbl.Columns.IndexOf("Settings");
			mapping[5] = tbl.Columns.IndexOf("RIViolationCount");
			mapping[6] = tbl.Columns.IndexOf("StorageFolderID");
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

	public StorageFolder StorageFolder
	{
		get
		{
			return _data.StorageFolderID.Object;
		}
		internal set
		{
			EnsureDatabaseModelOperation();
			_data.StorageFolderID.Object = value;
		}
	}

	public Table Table => _data.TableID.Object;

	public string Name => _data.Name;

	public int Version => _data.Version;

	public ulong Settings => _data.Settings;

	public long RIViolationCount => _data.RIViolationCount;

	public override ObjectType ObjectType => ObjectType.TableStorage;

	internal override string ClassName => "TableStorage";

	internal override bool IsModified => false;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => true;

	public TableStorage()
	{
		_data = new Data(this);
		_data.Name = "";
	}

	public TableStorage CloneSubTreeNoReferences()
	{
		TableStorage tableStorage = new TableStorage();
		tableStorage.CopyFrom(this);
		tableStorage.StorageFolder = ((StorageFolder != null) ? StorageFolder.CloneSubTreeNoReferences() : null);
		return tableStorage;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		if (StorageFolder != null)
		{
			StorageFolder.WalkTree(action);
		}
	}

	internal override MetadataObject CloneData()
	{
		TableStorage tableStorage = new TableStorage();
		tableStorage.ID = base.ID;
		tableStorage._data.CopyData(_data, copyIds: true);
		return tableStorage;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		if (StorageFolder != null)
		{
			StorageFolder.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(TableStorage other)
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
		TableStorage tableStorage = (TableStorage)otherBase;
		base.ID = tableStorage.ID;
		base.IsNew = false;
		_data.CopyData(tableStorage._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		_data.StorageFolderID.Update(tableStorage._data.StorageFolderID, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		_data.StorageFolderID.UpdateNew(objectMap);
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
				_data.Version = PropertyHelper.ConvertDataToInt32(obj2);
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.Settings = PropertyHelper.ConvertDataToUInt64(obj3);
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.RIViolationCount = PropertyHelper.ConvertDataToInt64(obj4);
			}
		}
		_data.StorageFolderID.Load(row, columnMapping);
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
			int num4 = ((!(obj2 is DBNull)) ? PropertyHelper.ConvertDataToInt32(obj2) : 0);
			if (!PropertyHelper.AreValuesIdentical(_data.Version, num4))
			{
				_data.Version = num4;
				attributeMask |= AttributeMask.Version;
			}
		}
		int num5 = columnMapping[4];
		if (num5 != -1)
		{
			object obj3 = row[num5];
			ulong num6 = ((obj3 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj3));
			if (!PropertyHelper.AreValuesIdentical(_data.Settings, num6))
			{
				_data.Settings = num6;
				attributeMask |= AttributeMask.Settings;
			}
		}
		int num7 = columnMapping[5];
		if (num7 != -1)
		{
			object obj4 = row[num7];
			long num8 = ((obj4 is DBNull) ? 0 : PropertyHelper.ConvertDataToInt64(obj4));
			if (!PropertyHelper.AreValuesIdentical(_data.RIViolationCount, num8))
			{
				_data.RIViolationCount = num8;
				attributeMask |= AttributeMask.RIViolationCount;
			}
		}
		if (_data.StorageFolderID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.StorageFolderID;
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if (postLoad)
		{
			_data.TableID.FixReferences(objectMap);
			Parent = _data.TableID.Object;
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.StorageFolderID.FixReferences(objectMap);
	}

	private XElement FormatCreateRequest(ScriptGenerationMode mode)
	{
		throw new InvalidOperationException("This function should not be called for storage objects");
	}

	private XElement FormatAlterRequest()
	{
		throw new InvalidOperationException("This function should not be called for storage objects");
	}

	internal override void CollectRequests(ScriptGenerationMode mode, RequestCollection requests)
	{
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		TableStorage tableStorage = (TableStorage)otherBase;
		if (Parent == null != (tableStorage.Parent == null))
		{
			throw new CompareSchemaException(this, tableStorage, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != tableStorage.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, tableStorage, "Different parent types: expected {0}, got {1}", Parent.ClassName, tableStorage.Parent.ClassName);
			}
			Parent.ComparePath(tableStorage.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		TableStorage tableStorage = (TableStorage)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != tableStorage.ID)
		{
			throw new CompareSchemaException(this, tableStorage, "Different object IDs: expected {0}, got {1}", base.ID, tableStorage.ID);
		}
		_data.CompareData(tableStorage._data, opts, this, tableStorage);
	}

	public override string ToString()
	{
		return $"<TableStorage ID={base.ID}>";
	}
}
