using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class SegmentStorage : MetadataObject
{
	private class Data
	{
		internal ulong SegmentCount;

		internal ParentLink<SegmentStorage, ColumnPartitionStorage> ColumnPartitionStorageID;

		internal ChildLink<SegmentStorage, StorageFile> StorageFileID;

		internal Data(SegmentStorage owner)
		{
			ColumnPartitionStorageID = new ParentLink<SegmentStorage, ColumnPartitionStorage>(owner, "ColumnPartitionStorageID", 1);
			StorageFileID = new ChildLink<SegmentStorage, StorageFile>(owner, "StorageFileID", 3);
		}

		internal void ClearChangedFlags()
		{
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical(SegmentCount, other.SegmentCount))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong SegmentCount: expected {0}, got {1}", SegmentCount, other.SegmentCount);
			}
			StorageFileID.Compare(other.StorageFileID, opts, thisObj, otherObj);
		}

		internal void CopyData(Data other, bool copyIds)
		{
			SegmentCount = other.SegmentCount;
			if (copyIds)
			{
				ColumnPartitionStorageID.CopyID(other.ColumnPartitionStorageID);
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
		ColumnPartitionStorageID,
		SegmentCount,
		StorageFileID
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		ColumnPartitionStorageID = 2,
		SegmentCount = 4,
		StorageFileID = 8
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
			mapping[1] = tbl.Columns.IndexOf("ColumnPartitionStorageID");
			mapping[2] = tbl.Columns.IndexOf("SegmentCount");
			mapping[3] = tbl.Columns.IndexOf("StorageFileID");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("ColumnPartitionStorageID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.ColumnPartitionStorageID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is ColumnPartitionStorage);
			_data.ColumnPartitionStorageID.Object = (ColumnPartitionStorage)value;
		}
	}

	public ColumnPartitionStorage ColumnPartitionStorage => (ColumnPartitionStorage)Parent;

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

	public ulong SegmentCount => _data.SegmentCount;

	public override ObjectType ObjectType => ObjectType.SegmentStorage;

	internal override string ClassName => "SegmentStorage";

	internal override bool IsModified => false;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => true;

	public SegmentStorage()
	{
		_data = new Data(this);
	}

	public SegmentStorage CloneSubTreeNoReferences()
	{
		SegmentStorage segmentStorage = new SegmentStorage();
		segmentStorage.CopyFrom(this);
		segmentStorage.StorageFile = ((StorageFile != null) ? StorageFile.CloneSubTreeNoReferences() : null);
		return segmentStorage;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		if (StorageFile != null)
		{
			StorageFile.WalkTree(action);
		}
	}

	internal override MetadataObject CloneData()
	{
		SegmentStorage segmentStorage = new SegmentStorage();
		segmentStorage.ID = base.ID;
		segmentStorage._data.CopyData(_data, copyIds: true);
		return segmentStorage;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		if (StorageFile != null)
		{
			StorageFile.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(SegmentStorage other)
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
		SegmentStorage segmentStorage = (SegmentStorage)otherBase;
		base.ID = segmentStorage.ID;
		base.IsNew = false;
		_data.CopyData(segmentStorage._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		_data.StorageFileID.Update(segmentStorage._data.StorageFileID, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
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
		_data.ColumnPartitionStorageID.Load(row, columnMapping);
		int num2 = columnMapping[2];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.SegmentCount = PropertyHelper.ConvertDataToUInt64(obj);
			}
		}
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
		int num2 = columnMapping[2];
		if (num2 != -1)
		{
			object obj = row[num2];
			ulong num3 = ((obj is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj));
			if (!PropertyHelper.AreValuesIdentical(_data.SegmentCount, num3))
			{
				_data.SegmentCount = num3;
				attributeMask |= AttributeMask.SegmentCount;
			}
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
			_data.ColumnPartitionStorageID.FixReferences(objectMap);
			Parent = _data.ColumnPartitionStorageID.Object;
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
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
		SegmentStorage segmentStorage = (SegmentStorage)otherBase;
		if (Parent == null != (segmentStorage.Parent == null))
		{
			throw new CompareSchemaException(this, segmentStorage, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != segmentStorage.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, segmentStorage, "Different parent types: expected {0}, got {1}", Parent.ClassName, segmentStorage.Parent.ClassName);
			}
			Parent.ComparePath(segmentStorage.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		SegmentStorage segmentStorage = (SegmentStorage)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != segmentStorage.ID)
		{
			throw new CompareSchemaException(this, segmentStorage, "Different object IDs: expected {0}, got {1}", base.ID, segmentStorage.ID);
		}
		_data.CompareData(segmentStorage._data, opts, this, segmentStorage);
	}

	public override string ToString()
	{
		return $"<SegmentStorage ID={base.ID}>";
	}
}
