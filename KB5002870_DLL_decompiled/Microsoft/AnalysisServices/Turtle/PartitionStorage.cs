using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class PartitionStorage : MetadataObject
{
	private class Data
	{
		internal string Name;

		internal long StoragePosition;

		internal int DataObjectId;

		internal ParentLink<PartitionStorage, Partition> PartitionID;

		internal ChildLink<PartitionStorage, SegmentMapStorage> SegmentMapStorageID;

		internal ChildLink<PartitionStorage, StorageFolder> StorageFolderID;

		internal Data(PartitionStorage owner)
		{
			PartitionID = new ParentLink<PartitionStorage, Partition>(owner, "PartitionID", 1);
			SegmentMapStorageID = new ChildLink<PartitionStorage, SegmentMapStorage>(owner, "SegmentMapStorageID", 4);
			StorageFolderID = new ChildLink<PartitionStorage, StorageFolder>(owner, "StorageFolderID", 6);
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
			if (!PropertyHelper.AreValuesIdentical(StoragePosition, other.StoragePosition))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong StoragePosition: expected {0}, got {1}", StoragePosition, other.StoragePosition);
			}
			SegmentMapStorageID.Compare(other.SegmentMapStorageID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical(DataObjectId, other.DataObjectId))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DataObjectId: expected {0}, got {1}", DataObjectId, other.DataObjectId);
			}
			StorageFolderID.Compare(other.StorageFolderID, opts, thisObj, otherObj);
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			StoragePosition = other.StoragePosition;
			DataObjectId = other.DataObjectId;
			if (copyIds)
			{
				PartitionID.CopyID(other.PartitionID);
				SegmentMapStorageID.CopyID(other.SegmentMapStorageID);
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
		PartitionID,
		Name,
		StoragePosition,
		SegmentMapStorageID,
		DataObjectId,
		StorageFolderID
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		PartitionID = 2,
		Name = 4,
		StoragePosition = 8,
		SegmentMapStorageID = 0x10,
		DataObjectId = 0x20,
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
			mapping[1] = tbl.Columns.IndexOf("PartitionID");
			mapping[2] = tbl.Columns.IndexOf("Name");
			mapping[3] = tbl.Columns.IndexOf("StoragePosition");
			mapping[4] = tbl.Columns.IndexOf("SegmentMapStorageID");
			mapping[5] = tbl.Columns.IndexOf("DataObjectId");
			mapping[6] = tbl.Columns.IndexOf("StorageFolderID");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("PartitionID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.PartitionID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is Partition);
			_data.PartitionID.Object = (Partition)value;
		}
	}

	public SegmentMapStorage SegmentMapStorage
	{
		get
		{
			return _data.SegmentMapStorageID.Object;
		}
		internal set
		{
			EnsureDatabaseModelOperation();
			_data.SegmentMapStorageID.Object = value;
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

	public Partition Partition => _data.PartitionID.Object;

	public string Name => _data.Name;

	public long StoragePosition => _data.StoragePosition;

	public int DataObjectId => _data.DataObjectId;

	public override ObjectType ObjectType => ObjectType.PartitionStorage;

	internal override string ClassName => "PartitionStorage";

	internal override bool IsModified => false;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => true;

	public PartitionStorage()
	{
		_data = new Data(this);
		_data.Name = "";
	}

	public PartitionStorage CloneSubTreeNoReferences()
	{
		PartitionStorage partitionStorage = new PartitionStorage();
		partitionStorage.CopyFrom(this);
		partitionStorage.SegmentMapStorage = ((SegmentMapStorage != null) ? SegmentMapStorage.CloneSubTreeNoReferences() : null);
		partitionStorage.StorageFolder = ((StorageFolder != null) ? StorageFolder.CloneSubTreeNoReferences() : null);
		return partitionStorage;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		if (SegmentMapStorage != null)
		{
			SegmentMapStorage.WalkTree(action);
		}
		if (StorageFolder != null)
		{
			StorageFolder.WalkTree(action);
		}
	}

	internal override MetadataObject CloneData()
	{
		PartitionStorage partitionStorage = new PartitionStorage();
		partitionStorage.ID = base.ID;
		partitionStorage._data.CopyData(_data, copyIds: true);
		return partitionStorage;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		if (SegmentMapStorage != null)
		{
			SegmentMapStorage.CollectObjects(objectMap);
		}
		if (StorageFolder != null)
		{
			StorageFolder.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(PartitionStorage other)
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
		PartitionStorage partitionStorage = (PartitionStorage)otherBase;
		base.ID = partitionStorage.ID;
		base.IsNew = false;
		_data.CopyData(partitionStorage._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		_data.SegmentMapStorageID.Update(partitionStorage._data.SegmentMapStorageID, objectMap);
		_data.StorageFolderID.Update(partitionStorage._data.StorageFolderID, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		_data.SegmentMapStorageID.UpdateNew(objectMap);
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
		_data.PartitionID.Load(row, columnMapping);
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
				_data.StoragePosition = PropertyHelper.ConvertDataToInt64(obj2);
			}
		}
		_data.SegmentMapStorageID.Load(row, columnMapping);
		int num4 = columnMapping[5];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.DataObjectId = PropertyHelper.ConvertDataToInt32(obj3);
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
		if (_data.PartitionID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.PartitionID;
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
			long num4 = ((obj2 is DBNull) ? 0 : PropertyHelper.ConvertDataToInt64(obj2));
			if (!PropertyHelper.AreValuesIdentical(_data.StoragePosition, num4))
			{
				_data.StoragePosition = num4;
				attributeMask |= AttributeMask.StoragePosition;
			}
		}
		if (_data.SegmentMapStorageID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.SegmentMapStorageID;
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj3 = row[num5];
			int num6 = ((!(obj3 is DBNull)) ? PropertyHelper.ConvertDataToInt32(obj3) : 0);
			if (!PropertyHelper.AreValuesIdentical(_data.DataObjectId, num6))
			{
				_data.DataObjectId = num6;
				attributeMask |= AttributeMask.DataObjectId;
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
			_data.PartitionID.FixReferences(objectMap);
			Parent = _data.PartitionID.Object;
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.SegmentMapStorageID.FixReferences(objectMap);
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
		PartitionStorage partitionStorage = (PartitionStorage)otherBase;
		if (Parent == null != (partitionStorage.Parent == null))
		{
			throw new CompareSchemaException(this, partitionStorage, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != partitionStorage.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, partitionStorage, "Different parent types: expected {0}, got {1}", Parent.ClassName, partitionStorage.Parent.ClassName);
			}
			Parent.ComparePath(partitionStorage.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		PartitionStorage partitionStorage = (PartitionStorage)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != partitionStorage.ID)
		{
			throw new CompareSchemaException(this, partitionStorage, "Different object IDs: expected {0}, got {1}", base.ID, partitionStorage.ID);
		}
		_data.CompareData(partitionStorage._data, opts, this, partitionStorage);
	}

	public override string ToString()
	{
		return $"<PartitionStorage ID={base.ID}>";
	}
}
