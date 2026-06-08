using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class SegmentMapStorage : MetadataObject
{
	private class Data
	{
		internal ulong Type;

		internal ulong RecordCount;

		internal ulong SegmentCount;

		internal ulong RecordsPerSegment;

		internal ParentLink<SegmentMapStorage, PartitionStorage> PartitionStorageID;

		internal Data(SegmentMapStorage owner)
		{
			PartitionStorageID = new ParentLink<SegmentMapStorage, PartitionStorage>(owner, "PartitionStorageID", 1);
		}

		internal void ClearChangedFlags()
		{
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical(Type, other.Type))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Type: expected {0}, got {1}", Type, other.Type);
			}
			if (!PropertyHelper.AreValuesIdentical(RecordCount, other.RecordCount))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong RecordCount: expected {0}, got {1}", RecordCount, other.RecordCount);
			}
			if (!PropertyHelper.AreValuesIdentical(SegmentCount, other.SegmentCount))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong SegmentCount: expected {0}, got {1}", SegmentCount, other.SegmentCount);
			}
			if (!PropertyHelper.AreValuesIdentical(RecordsPerSegment, other.RecordsPerSegment))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong RecordsPerSegment: expected {0}, got {1}", RecordsPerSegment, other.RecordsPerSegment);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Type = other.Type;
			RecordCount = other.RecordCount;
			SegmentCount = other.SegmentCount;
			RecordsPerSegment = other.RecordsPerSegment;
			if (copyIds)
			{
				PartitionStorageID.CopyID(other.PartitionStorageID);
			}
		}

		internal void MarkAllChanged()
		{
		}
	}

	internal enum Attribute
	{
		ID,
		PartitionStorageID,
		Type,
		RecordCount,
		SegmentCount,
		RecordsPerSegment
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		PartitionStorageID = 2,
		Type = 4,
		RecordCount = 8,
		SegmentCount = 0x10,
		RecordsPerSegment = 0x20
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
			mapping = new int[6];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("PartitionStorageID");
			mapping[2] = tbl.Columns.IndexOf("Type");
			mapping[3] = tbl.Columns.IndexOf("RecordCount");
			mapping[4] = tbl.Columns.IndexOf("SegmentCount");
			mapping[5] = tbl.Columns.IndexOf("RecordsPerSegment");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("PartitionStorageID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.PartitionStorageID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is PartitionStorage);
			_data.PartitionStorageID.Object = (PartitionStorage)value;
		}
	}

	public PartitionStorage PartitionStorage => (PartitionStorage)Parent;

	public ulong Type => _data.Type;

	public ulong RecordCount => _data.RecordCount;

	public ulong SegmentCount => _data.SegmentCount;

	public ulong RecordsPerSegment => _data.RecordsPerSegment;

	public override ObjectType ObjectType => ObjectType.SegmentMapStorage;

	internal override string ClassName => "SegmentMapStorage";

	internal override bool IsModified => false;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => true;

	public SegmentMapStorage()
	{
		_data = new Data(this);
	}

	public SegmentMapStorage CloneSubTreeNoReferences()
	{
		SegmentMapStorage segmentMapStorage = new SegmentMapStorage();
		segmentMapStorage.CopyFrom(this);
		return segmentMapStorage;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
	}

	internal override MetadataObject CloneData()
	{
		SegmentMapStorage segmentMapStorage = new SegmentMapStorage();
		segmentMapStorage.ID = base.ID;
		segmentMapStorage._data.CopyData(_data, copyIds: true);
		return segmentMapStorage;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
	}

	internal void CopyFrom(SegmentMapStorage other)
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
		SegmentMapStorage segmentMapStorage = (SegmentMapStorage)otherBase;
		base.ID = segmentMapStorage.ID;
		base.IsNew = false;
		_data.CopyData(segmentMapStorage._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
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
		_data.PartitionStorageID.Load(row, columnMapping);
		int num2 = columnMapping[2];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.Type = PropertyHelper.ConvertDataToUInt64(obj);
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			if (!(obj2 is DBNull))
			{
				_data.RecordCount = PropertyHelper.ConvertDataToUInt64(obj2);
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.SegmentCount = PropertyHelper.ConvertDataToUInt64(obj3);
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.RecordsPerSegment = PropertyHelper.ConvertDataToUInt64(obj4);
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
			ulong num3 = ((obj is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj));
			if (!PropertyHelper.AreValuesIdentical(_data.Type, num3))
			{
				_data.Type = num3;
				attributeMask |= AttributeMask.Type;
			}
		}
		int num4 = columnMapping[3];
		if (num4 != -1)
		{
			object obj2 = row[num4];
			ulong num5 = ((obj2 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj2));
			if (!PropertyHelper.AreValuesIdentical(_data.RecordCount, num5))
			{
				_data.RecordCount = num5;
				attributeMask |= AttributeMask.RecordCount;
			}
		}
		int num6 = columnMapping[4];
		if (num6 != -1)
		{
			object obj3 = row[num6];
			ulong num7 = ((obj3 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj3));
			if (!PropertyHelper.AreValuesIdentical(_data.SegmentCount, num7))
			{
				_data.SegmentCount = num7;
				attributeMask |= AttributeMask.SegmentCount;
			}
		}
		int num8 = columnMapping[5];
		if (num8 != -1)
		{
			object obj4 = row[num8];
			ulong num9 = ((obj4 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj4));
			if (!PropertyHelper.AreValuesIdentical(_data.RecordsPerSegment, num9))
			{
				_data.RecordsPerSegment = num9;
				attributeMask |= AttributeMask.RecordsPerSegment;
			}
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if (postLoad)
		{
			_data.PartitionStorageID.FixReferences(objectMap);
			Parent = _data.PartitionStorageID.Object;
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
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
		SegmentMapStorage segmentMapStorage = (SegmentMapStorage)otherBase;
		if (Parent == null != (segmentMapStorage.Parent == null))
		{
			throw new CompareSchemaException(this, segmentMapStorage, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != segmentMapStorage.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, segmentMapStorage, "Different parent types: expected {0}, got {1}", Parent.ClassName, segmentMapStorage.Parent.ClassName);
			}
			Parent.ComparePath(segmentMapStorage.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		SegmentMapStorage segmentMapStorage = (SegmentMapStorage)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != segmentMapStorage.ID)
		{
			throw new CompareSchemaException(this, segmentMapStorage, "Different object IDs: expected {0}, got {1}", base.ID, segmentMapStorage.ID);
		}
		_data.CompareData(segmentMapStorage._data, opts, this, segmentMapStorage);
	}

	public override string ToString()
	{
		return $"<SegmentMapStorage ID={base.ID}>";
	}
}
