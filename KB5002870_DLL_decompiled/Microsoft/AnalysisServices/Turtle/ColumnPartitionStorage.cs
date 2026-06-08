using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class ColumnPartitionStorage : MetadataObject
{
	private class Data
	{
		internal int DataVersion;

		internal ObjectState State;

		internal ParentLink<ColumnPartitionStorage, ColumnStorage> ColumnStorageID;

		internal GenericObjectLink<ColumnPartitionStorage, PartitionStorage> PartitionStorageID;

		internal ChildLink<ColumnPartitionStorage, SegmentStorage> SegmentStorageID;

		internal ChildLink<ColumnPartitionStorage, StorageFile> StorageFileID;

		internal Data(ColumnPartitionStorage owner)
		{
			ColumnStorageID = new ParentLink<ColumnPartitionStorage, ColumnStorage>(owner, "ColumnStorageID", 1);
			PartitionStorageID = new GenericObjectLink<ColumnPartitionStorage, PartitionStorage>(owner, "PartitionStorageID", 2);
			SegmentStorageID = new ChildLink<ColumnPartitionStorage, SegmentStorage>(owner, "SegmentStorageID", 5);
			StorageFileID = new ChildLink<ColumnPartitionStorage, StorageFile>(owner, "StorageFileID", 6);
		}

		internal void ClearChangedFlags()
		{
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			PartitionStorageID.Compare(other.PartitionStorageID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical(DataVersion, other.DataVersion))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DataVersion: expected {0}, got {1}", DataVersion, other.DataVersion);
			}
			if (!PropertyHelper.AreValuesIdentical(State, other.State))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong State: expected {0}, got {1}", State, other.State);
			}
			SegmentStorageID.Compare(other.SegmentStorageID, opts, thisObj, otherObj);
			StorageFileID.Compare(other.StorageFileID, opts, thisObj, otherObj);
		}

		internal void CopyData(Data other, bool copyIds)
		{
			DataVersion = other.DataVersion;
			State = other.State;
			if (copyIds)
			{
				ColumnStorageID.CopyID(other.ColumnStorageID);
				PartitionStorageID.CopyID(other.PartitionStorageID);
				SegmentStorageID.CopyID(other.SegmentStorageID);
				StorageFileID.CopyID(other.StorageFileID);
			}
		}

		internal void MarkAllChanged()
		{
		}
	}

	internal enum Attribute
	{
		ID,
		ColumnStorageID,
		PartitionStorageID,
		DataVersion,
		State,
		SegmentStorageID,
		StorageFileID
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		ColumnStorageID = 2,
		PartitionStorageID = 4,
		DataVersion = 8,
		State = 0x10,
		SegmentStorageID = 0x20,
		StorageFileID = 0x40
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
			mapping[1] = tbl.Columns.IndexOf("ColumnStorageID");
			mapping[2] = tbl.Columns.IndexOf("PartitionStorageID");
			mapping[3] = tbl.Columns.IndexOf("DataVersion");
			mapping[4] = tbl.Columns.IndexOf("State");
			mapping[5] = tbl.Columns.IndexOf("SegmentStorageID");
			mapping[6] = tbl.Columns.IndexOf("StorageFileID");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("ColumnStorageID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.ColumnStorageID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is ColumnStorage);
			_data.ColumnStorageID.Object = (ColumnStorage)value;
		}
	}

	public ColumnStorage ColumnStorage => (ColumnStorage)Parent;

	public SegmentStorage SegmentStorage
	{
		get
		{
			return _data.SegmentStorageID.Object;
		}
		internal set
		{
			EnsureDatabaseModelOperation();
			_data.SegmentStorageID.Object = value;
		}
	}

	public StorageFile StorageFile
	{
		get
		{
			return _data.StorageFileID.Object;
		}
		internal set
		{
			EnsureDatabaseModelOperation();
			_data.StorageFileID.Object = value;
		}
	}

	public PartitionStorage PartitionStorage => _data.PartitionStorageID.Object;

	public int DataVersion => _data.DataVersion;

	public ObjectState State => _data.State;

	public override ObjectType ObjectType => ObjectType.ColumnPartitionStorage;

	internal override string ClassName => "ColumnPartitionStorage";

	internal override bool IsModified => false;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => true;

	public ColumnPartitionStorage()
	{
		_data = new Data(this);
		_data.State = PropertyHelper.ObjectStateDefaultFromXsd(3);
	}

	public ColumnPartitionStorage CloneSubTreeNoReferences()
	{
		ColumnPartitionStorage columnPartitionStorage = new ColumnPartitionStorage();
		columnPartitionStorage.CopyFrom(this);
		columnPartitionStorage.SegmentStorage = ((SegmentStorage != null) ? SegmentStorage.CloneSubTreeNoReferences() : null);
		columnPartitionStorage.StorageFile = ((StorageFile != null) ? StorageFile.CloneSubTreeNoReferences() : null);
		return columnPartitionStorage;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		if (SegmentStorage != null)
		{
			SegmentStorage.WalkTree(action);
		}
		if (StorageFile != null)
		{
			StorageFile.WalkTree(action);
		}
	}

	internal override MetadataObject CloneData()
	{
		ColumnPartitionStorage columnPartitionStorage = new ColumnPartitionStorage();
		columnPartitionStorage.ID = base.ID;
		columnPartitionStorage._data.CopyData(_data, copyIds: true);
		return columnPartitionStorage;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		if (SegmentStorage != null)
		{
			SegmentStorage.CollectObjects(objectMap);
		}
		if (StorageFile != null)
		{
			StorageFile.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(ColumnPartitionStorage other)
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
		ColumnPartitionStorage columnPartitionStorage = (ColumnPartitionStorage)otherBase;
		base.ID = columnPartitionStorage.ID;
		base.IsNew = false;
		_data.CopyData(columnPartitionStorage._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		_data.SegmentStorageID.Update(columnPartitionStorage._data.SegmentStorageID, objectMap);
		_data.StorageFileID.Update(columnPartitionStorage._data.StorageFileID, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		_data.SegmentStorageID.UpdateNew(objectMap);
		_data.StorageFileID.UpdateNew(objectMap);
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
		_data.ColumnStorageID.Load(row, columnMapping);
		_data.PartitionStorageID.Load(row, columnMapping);
		int num2 = columnMapping[3];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.DataVersion = PropertyHelper.ConvertDataToInt32(obj);
			}
		}
		int num3 = columnMapping[4];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			if (!(obj2 is DBNull))
			{
				_data.State = PropertyHelper.ConvertDataToObjectState(obj2);
			}
		}
		_data.SegmentStorageID.Load(row, columnMapping);
		_data.StorageFileID.Load(row, columnMapping);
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
		if (_data.PartitionStorageID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.PartitionStorageID;
		}
		int num2 = columnMapping[3];
		if (num2 != -1)
		{
			object obj = row[num2];
			int num3 = ((!(obj is DBNull)) ? PropertyHelper.ConvertDataToInt32(obj) : 0);
			if (!PropertyHelper.AreValuesIdentical(_data.DataVersion, num3))
			{
				_data.DataVersion = num3;
				attributeMask |= AttributeMask.DataVersion;
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj2 = row[num4];
			ObjectState objectState = ((!(obj2 is DBNull)) ? PropertyHelper.ConvertDataToObjectState(obj2) : ((ObjectState)0));
			if (!PropertyHelper.AreValuesIdentical(_data.State, objectState))
			{
				_data.State = objectState;
				attributeMask |= AttributeMask.State;
			}
		}
		if (_data.SegmentStorageID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.SegmentStorageID;
		}
		if (_data.StorageFileID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.StorageFileID;
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if (postLoad)
		{
			_data.ColumnStorageID.FixReferences(objectMap);
			Parent = _data.ColumnStorageID.Object;
			if (Parent != null)
			{
				((ColumnStorage)Parent).ColumnPartitionStorages.Add(this);
			}
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.PartitionStorageID.FixReferences(objectMap);
		_data.SegmentStorageID.FixReferences(objectMap);
		_data.StorageFileID.FixReferences(objectMap);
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
		ColumnPartitionStorage columnPartitionStorage = (ColumnPartitionStorage)otherBase;
		if (Parent == null != (columnPartitionStorage.Parent == null))
		{
			throw new CompareSchemaException(this, columnPartitionStorage, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != columnPartitionStorage.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, columnPartitionStorage, "Different parent types: expected {0}, got {1}", Parent.ClassName, columnPartitionStorage.Parent.ClassName);
			}
			Parent.ComparePath(columnPartitionStorage.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		ColumnPartitionStorage columnPartitionStorage = (ColumnPartitionStorage)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != columnPartitionStorage.ID)
		{
			throw new CompareSchemaException(this, columnPartitionStorage, "Different object IDs: expected {0}, got {1}", base.ID, columnPartitionStorage.ID);
		}
		_data.CompareData(columnPartitionStorage._data, opts, this, columnPartitionStorage);
	}

	public override string ToString()
	{
		return $"<ColumnPartitionStorage ID={base.ID}>";
	}
}
