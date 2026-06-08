using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class ColumnStorage : MetadataObject
{
	private class Data
	{
		internal string Name;

		internal long StoragePosition;

		internal ulong Settings;

		internal ulong ColumnFlags;

		internal string Collation;

		internal string OrderByColumn;

		internal long Locale;

		internal ulong BinaryCharacters;

		internal ulong Statistics_DistinctStates;

		internal uint Statistics_MinDataID;

		internal uint Statistics_MaxDataID;

		internal uint Statistics_OriginalMinSegmentDataID;

		internal ulong Statistics_RLESortOrder;

		internal ulong Statistics_RowCount;

		internal bool Statistics_HasNulls;

		internal ulong Statistics_RLERuns;

		internal ulong Statistics_OthersRLERuns;

		internal ulong Statistics_Usage;

		internal ulong Statistics_DBType;

		internal ulong Statistics_XMType;

		internal ulong Statistics_CompressionType;

		internal ulong Statistics_CompressionParam;

		internal ulong Statistics_EncodingHint;

		internal ParentLink<ColumnStorage, Column> ColumnID;

		internal ChildLink<ColumnStorage, DictionaryStorage> DictionaryStorageID;

		internal Data(ColumnStorage owner)
		{
			ColumnID = new ParentLink<ColumnStorage, Column>(owner, "ColumnID", 1);
			DictionaryStorageID = new ChildLink<ColumnStorage, DictionaryStorage>(owner, "DictionaryStorageID", 4);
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
			DictionaryStorageID.Compare(other.DictionaryStorageID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical(Settings, other.Settings))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Settings: expected {0}, got {1}", Settings, other.Settings);
			}
			if (!PropertyHelper.AreValuesIdentical(ColumnFlags, other.ColumnFlags))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong ColumnFlags: expected {0}, got {1}", ColumnFlags, other.ColumnFlags);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(Collation, other.Collation))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Collation: expected {0}, got {1}", Collation, other.Collation);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(OrderByColumn, other.OrderByColumn))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong OrderByColumn: expected {0}, got {1}", OrderByColumn, other.OrderByColumn);
			}
			if (!PropertyHelper.AreValuesIdentical(Locale, other.Locale))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Locale: expected {0}, got {1}", Locale, other.Locale);
			}
			if (!PropertyHelper.AreValuesIdentical(BinaryCharacters, other.BinaryCharacters))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong BinaryCharacters: expected {0}, got {1}", BinaryCharacters, other.BinaryCharacters);
			}
			if (!PropertyHelper.AreValuesIdentical(Statistics_DistinctStates, other.Statistics_DistinctStates))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Statistics_DistinctStates: expected {0}, got {1}", Statistics_DistinctStates, other.Statistics_DistinctStates);
			}
			if (!PropertyHelper.AreValuesIdentical(Statistics_MinDataID, other.Statistics_MinDataID))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Statistics_MinDataID: expected {0}, got {1}", Statistics_MinDataID, other.Statistics_MinDataID);
			}
			if (!PropertyHelper.AreValuesIdentical(Statistics_MaxDataID, other.Statistics_MaxDataID))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Statistics_MaxDataID: expected {0}, got {1}", Statistics_MaxDataID, other.Statistics_MaxDataID);
			}
			if (!PropertyHelper.AreValuesIdentical(Statistics_OriginalMinSegmentDataID, other.Statistics_OriginalMinSegmentDataID))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Statistics_OriginalMinSegmentDataID: expected {0}, got {1}", Statistics_OriginalMinSegmentDataID, other.Statistics_OriginalMinSegmentDataID);
			}
			if (!PropertyHelper.AreValuesIdentical(Statistics_RLESortOrder, other.Statistics_RLESortOrder))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Statistics_RLESortOrder: expected {0}, got {1}", Statistics_RLESortOrder, other.Statistics_RLESortOrder);
			}
			if (!PropertyHelper.AreValuesIdentical(Statistics_RowCount, other.Statistics_RowCount))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Statistics_RowCount: expected {0}, got {1}", Statistics_RowCount, other.Statistics_RowCount);
			}
			if (!PropertyHelper.AreValuesIdentical(Statistics_HasNulls, other.Statistics_HasNulls))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Statistics_HasNulls: expected {0}, got {1}", Statistics_HasNulls, other.Statistics_HasNulls);
			}
			if (!PropertyHelper.AreValuesIdentical(Statistics_RLERuns, other.Statistics_RLERuns))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Statistics_RLERuns: expected {0}, got {1}", Statistics_RLERuns, other.Statistics_RLERuns);
			}
			if (!PropertyHelper.AreValuesIdentical(Statistics_OthersRLERuns, other.Statistics_OthersRLERuns))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Statistics_OthersRLERuns: expected {0}, got {1}", Statistics_OthersRLERuns, other.Statistics_OthersRLERuns);
			}
			if (!PropertyHelper.AreValuesIdentical(Statistics_Usage, other.Statistics_Usage))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Statistics_Usage: expected {0}, got {1}", Statistics_Usage, other.Statistics_Usage);
			}
			if (!PropertyHelper.AreValuesIdentical(Statistics_DBType, other.Statistics_DBType))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Statistics_DBType: expected {0}, got {1}", Statistics_DBType, other.Statistics_DBType);
			}
			if (!PropertyHelper.AreValuesIdentical(Statistics_XMType, other.Statistics_XMType))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Statistics_XMType: expected {0}, got {1}", Statistics_XMType, other.Statistics_XMType);
			}
			if (!PropertyHelper.AreValuesIdentical(Statistics_CompressionType, other.Statistics_CompressionType))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Statistics_CompressionType: expected {0}, got {1}", Statistics_CompressionType, other.Statistics_CompressionType);
			}
			if (!PropertyHelper.AreValuesIdentical(Statistics_CompressionParam, other.Statistics_CompressionParam))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Statistics_CompressionParam: expected {0}, got {1}", Statistics_CompressionParam, other.Statistics_CompressionParam);
			}
			if (!PropertyHelper.AreValuesIdentical(Statistics_EncodingHint, other.Statistics_EncodingHint))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Statistics_EncodingHint: expected {0}, got {1}", Statistics_EncodingHint, other.Statistics_EncodingHint);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			StoragePosition = other.StoragePosition;
			Settings = other.Settings;
			ColumnFlags = other.ColumnFlags;
			Collation = other.Collation;
			OrderByColumn = other.OrderByColumn;
			Locale = other.Locale;
			BinaryCharacters = other.BinaryCharacters;
			Statistics_DistinctStates = other.Statistics_DistinctStates;
			Statistics_MinDataID = other.Statistics_MinDataID;
			Statistics_MaxDataID = other.Statistics_MaxDataID;
			Statistics_OriginalMinSegmentDataID = other.Statistics_OriginalMinSegmentDataID;
			Statistics_RLESortOrder = other.Statistics_RLESortOrder;
			Statistics_RowCount = other.Statistics_RowCount;
			Statistics_HasNulls = other.Statistics_HasNulls;
			Statistics_RLERuns = other.Statistics_RLERuns;
			Statistics_OthersRLERuns = other.Statistics_OthersRLERuns;
			Statistics_Usage = other.Statistics_Usage;
			Statistics_DBType = other.Statistics_DBType;
			Statistics_XMType = other.Statistics_XMType;
			Statistics_CompressionType = other.Statistics_CompressionType;
			Statistics_CompressionParam = other.Statistics_CompressionParam;
			Statistics_EncodingHint = other.Statistics_EncodingHint;
			if (copyIds)
			{
				ColumnID.CopyID(other.ColumnID);
				DictionaryStorageID.CopyID(other.DictionaryStorageID);
			}
		}

		internal void MarkAllChanged()
		{
		}
	}

	internal enum Attribute
	{
		ID,
		ColumnID,
		Name,
		StoragePosition,
		DictionaryStorageID,
		Settings,
		ColumnFlags,
		Collation,
		OrderByColumn,
		Locale,
		BinaryCharacters,
		Statistics_DistinctStates,
		Statistics_MinDataID,
		Statistics_MaxDataID,
		Statistics_OriginalMinSegmentDataID,
		Statistics_RLESortOrder,
		Statistics_RowCount,
		Statistics_HasNulls,
		Statistics_RLERuns,
		Statistics_OthersRLERuns,
		Statistics_Usage,
		Statistics_DBType,
		Statistics_XMType,
		Statistics_CompressionType,
		Statistics_CompressionParam,
		Statistics_EncodingHint
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		ColumnID = 2,
		Name = 4,
		StoragePosition = 8,
		DictionaryStorageID = 0x10,
		Settings = 0x20,
		ColumnFlags = 0x40,
		Collation = 0x80,
		OrderByColumn = 0x100,
		Locale = 0x200,
		BinaryCharacters = 0x400,
		Statistics_DistinctStates = 0x800,
		Statistics_MinDataID = 0x1000,
		Statistics_MaxDataID = 0x2000,
		Statistics_OriginalMinSegmentDataID = 0x4000,
		Statistics_RLESortOrder = 0x8000,
		Statistics_RowCount = 0x10000,
		Statistics_HasNulls = 0x20000,
		Statistics_RLERuns = 0x40000,
		Statistics_OthersRLERuns = 0x80000,
		Statistics_Usage = 0x100000,
		Statistics_DBType = 0x200000,
		Statistics_XMType = 0x400000,
		Statistics_CompressionType = 0x800000,
		Statistics_CompressionParam = 0x1000000,
		Statistics_EncodingHint = 0x2000000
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
			mapping = new int[26];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("ColumnID");
			mapping[2] = tbl.Columns.IndexOf("Name");
			mapping[3] = tbl.Columns.IndexOf("StoragePosition");
			mapping[4] = tbl.Columns.IndexOf("DictionaryStorageID");
			mapping[5] = tbl.Columns.IndexOf("Settings");
			mapping[6] = tbl.Columns.IndexOf("ColumnFlags");
			mapping[7] = tbl.Columns.IndexOf("Collation");
			mapping[8] = tbl.Columns.IndexOf("OrderByColumn");
			mapping[9] = tbl.Columns.IndexOf("Locale");
			mapping[10] = tbl.Columns.IndexOf("BinaryCharacters");
			mapping[11] = tbl.Columns.IndexOf("Statistics_DistinctStates");
			mapping[12] = tbl.Columns.IndexOf("Statistics_MinDataID");
			mapping[13] = tbl.Columns.IndexOf("Statistics_MaxDataID");
			mapping[14] = tbl.Columns.IndexOf("Statistics_OriginalMinSegmentDataID");
			mapping[15] = tbl.Columns.IndexOf("Statistics_RLESortOrder");
			mapping[16] = tbl.Columns.IndexOf("Statistics_RowCount");
			mapping[17] = tbl.Columns.IndexOf("Statistics_HasNulls");
			mapping[18] = tbl.Columns.IndexOf("Statistics_RLERuns");
			mapping[19] = tbl.Columns.IndexOf("Statistics_OthersRLERuns");
			mapping[20] = tbl.Columns.IndexOf("Statistics_Usage");
			mapping[21] = tbl.Columns.IndexOf("Statistics_DBType");
			mapping[22] = tbl.Columns.IndexOf("Statistics_XMType");
			mapping[23] = tbl.Columns.IndexOf("Statistics_CompressionType");
			mapping[24] = tbl.Columns.IndexOf("Statistics_CompressionParam");
			mapping[25] = tbl.Columns.IndexOf("Statistics_EncodingHint");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("ColumnID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.ColumnID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is Column);
			_data.ColumnID.Object = (Column)value;
		}
	}

	public ColumnStorageColumnPartitionStorageCollection ColumnPartitionStorages { get; private set; }

	public DictionaryStorage DictionaryStorage
	{
		get
		{
			return _data.DictionaryStorageID.Object;
		}
		internal set
		{
			EnsureDatabaseModelOperation();
			_data.DictionaryStorageID.Object = value;
		}
	}

	public Column Column => _data.ColumnID.Object;

	public string Name => _data.Name;

	public long StoragePosition => _data.StoragePosition;

	public ulong Settings => _data.Settings;

	public ulong ColumnFlags => _data.ColumnFlags;

	public string Collation => _data.Collation;

	public string OrderByColumn => _data.OrderByColumn;

	public long Locale => _data.Locale;

	public ulong BinaryCharacters => _data.BinaryCharacters;

	public ulong Statistics_DistinctStates => _data.Statistics_DistinctStates;

	public uint Statistics_MinData => _data.Statistics_MinDataID;

	public uint Statistics_MaxData => _data.Statistics_MaxDataID;

	public uint Statistics_OriginalMinSegmentData => _data.Statistics_OriginalMinSegmentDataID;

	public ulong Statistics_RLESortOrder => _data.Statistics_RLESortOrder;

	public ulong Statistics_RowCount => _data.Statistics_RowCount;

	public bool Statistics_HasNulls => _data.Statistics_HasNulls;

	public ulong Statistics_RLERuns => _data.Statistics_RLERuns;

	public ulong Statistics_OthersRLERuns => _data.Statistics_OthersRLERuns;

	public ulong Statistics_Usage => _data.Statistics_Usage;

	public ulong Statistics_DBType => _data.Statistics_DBType;

	public ulong Statistics_XMType => _data.Statistics_XMType;

	public ulong Statistics_CompressionType => _data.Statistics_CompressionType;

	public ulong Statistics_CompressionParam => _data.Statistics_CompressionParam;

	public ulong Statistics_EncodingHint => _data.Statistics_EncodingHint;

	public override ObjectType ObjectType => ObjectType.ColumnStorage;

	internal override string ClassName => "ColumnStorage";

	internal override bool IsModified => false;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => true;

	public ColumnStorage()
	{
		_data = new Data(this);
		_data.Name = "";
		_data.Collation = "";
		_data.OrderByColumn = "";
		ColumnPartitionStorages = new ColumnStorageColumnPartitionStorageCollection(this);
	}

	public ColumnStorage CloneSubTreeNoReferences()
	{
		ColumnStorage columnStorage = new ColumnStorage();
		columnStorage.CopyFrom(this);
		foreach (ColumnPartitionStorage columnPartitionStorage in ColumnPartitionStorages)
		{
			columnStorage.ColumnPartitionStorages.Add(columnPartitionStorage.CloneSubTreeNoReferences());
		}
		columnStorage.DictionaryStorage = ((DictionaryStorage != null) ? DictionaryStorage.CloneSubTreeNoReferences() : null);
		return columnStorage;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		foreach (ColumnPartitionStorage columnPartitionStorage in ColumnPartitionStorages)
		{
			columnPartitionStorage.WalkTree(action);
		}
		if (DictionaryStorage != null)
		{
			DictionaryStorage.WalkTree(action);
		}
	}

	internal override MetadataObject CloneData()
	{
		ColumnStorage columnStorage = new ColumnStorage();
		columnStorage.ID = base.ID;
		columnStorage._data.CopyData(_data, copyIds: true);
		return columnStorage;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		foreach (ColumnPartitionStorage columnPartitionStorage in ColumnPartitionStorages)
		{
			columnPartitionStorage.CollectObjects(objectMap);
		}
		if (DictionaryStorage != null)
		{
			DictionaryStorage.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(ColumnStorage other)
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
		ColumnPartitionStorages.ShallowClear();
	}

	internal override void Update(MetadataObject otherBase, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		ColumnStorage columnStorage = (ColumnStorage)otherBase;
		base.ID = columnStorage.ID;
		base.IsNew = false;
		_data.CopyData(columnStorage._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		ColumnPartitionStorages.Update(columnStorage.ColumnPartitionStorages, objectMap);
		_data.DictionaryStorageID.Update(columnStorage._data.DictionaryStorageID, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		ColumnPartitionStorages.UpdateNew(objectMap);
		_data.DictionaryStorageID.UpdateNew(objectMap);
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
		_data.ColumnID.Load(row, columnMapping);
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
		_data.DictionaryStorageID.Load(row, columnMapping);
		int num4 = columnMapping[5];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.Settings = PropertyHelper.ConvertDataToUInt64(obj3);
			}
		}
		int num5 = columnMapping[6];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.ColumnFlags = PropertyHelper.ConvertDataToUInt64(obj4);
			}
		}
		int num6 = columnMapping[7];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			if (!(obj5 is DBNull))
			{
				_data.Collation = PropertyHelper.ConvertDataToString(obj5);
			}
		}
		int num7 = columnMapping[8];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			if (!(obj6 is DBNull))
			{
				_data.OrderByColumn = PropertyHelper.ConvertDataToString(obj6);
			}
		}
		int num8 = columnMapping[9];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			if (!(obj7 is DBNull))
			{
				_data.Locale = PropertyHelper.ConvertDataToInt64(obj7);
			}
		}
		int num9 = columnMapping[10];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			if (!(obj8 is DBNull))
			{
				_data.BinaryCharacters = PropertyHelper.ConvertDataToUInt64(obj8);
			}
		}
		int num10 = columnMapping[11];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			if (!(obj9 is DBNull))
			{
				_data.Statistics_DistinctStates = PropertyHelper.ConvertDataToUInt64(obj9);
			}
		}
		int num11 = columnMapping[12];
		if (num11 != -1)
		{
			object obj10 = row[num11];
			if (!(obj10 is DBNull))
			{
				_data.Statistics_MinDataID = PropertyHelper.ConvertDataToUInt32(obj10);
			}
		}
		int num12 = columnMapping[13];
		if (num12 != -1)
		{
			object obj11 = row[num12];
			if (!(obj11 is DBNull))
			{
				_data.Statistics_MaxDataID = PropertyHelper.ConvertDataToUInt32(obj11);
			}
		}
		int num13 = columnMapping[14];
		if (num13 != -1)
		{
			object obj12 = row[num13];
			if (!(obj12 is DBNull))
			{
				_data.Statistics_OriginalMinSegmentDataID = PropertyHelper.ConvertDataToUInt32(obj12);
			}
		}
		int num14 = columnMapping[15];
		if (num14 != -1)
		{
			object obj13 = row[num14];
			if (!(obj13 is DBNull))
			{
				_data.Statistics_RLESortOrder = PropertyHelper.ConvertDataToUInt64(obj13);
			}
		}
		int num15 = columnMapping[16];
		if (num15 != -1)
		{
			object obj14 = row[num15];
			if (!(obj14 is DBNull))
			{
				_data.Statistics_RowCount = PropertyHelper.ConvertDataToUInt64(obj14);
			}
		}
		int num16 = columnMapping[17];
		if (num16 != -1)
		{
			object obj15 = row[num16];
			if (!(obj15 is DBNull))
			{
				_data.Statistics_HasNulls = PropertyHelper.ConvertDataToBoolean(obj15);
			}
		}
		int num17 = columnMapping[18];
		if (num17 != -1)
		{
			object obj16 = row[num17];
			if (!(obj16 is DBNull))
			{
				_data.Statistics_RLERuns = PropertyHelper.ConvertDataToUInt64(obj16);
			}
		}
		int num18 = columnMapping[19];
		if (num18 != -1)
		{
			object obj17 = row[num18];
			if (!(obj17 is DBNull))
			{
				_data.Statistics_OthersRLERuns = PropertyHelper.ConvertDataToUInt64(obj17);
			}
		}
		int num19 = columnMapping[20];
		if (num19 != -1)
		{
			object obj18 = row[num19];
			if (!(obj18 is DBNull))
			{
				_data.Statistics_Usage = PropertyHelper.ConvertDataToUInt64(obj18);
			}
		}
		int num20 = columnMapping[21];
		if (num20 != -1)
		{
			object obj19 = row[num20];
			if (!(obj19 is DBNull))
			{
				_data.Statistics_DBType = PropertyHelper.ConvertDataToUInt64(obj19);
			}
		}
		int num21 = columnMapping[22];
		if (num21 != -1)
		{
			object obj20 = row[num21];
			if (!(obj20 is DBNull))
			{
				_data.Statistics_XMType = PropertyHelper.ConvertDataToUInt64(obj20);
			}
		}
		int num22 = columnMapping[23];
		if (num22 != -1)
		{
			object obj21 = row[num22];
			if (!(obj21 is DBNull))
			{
				_data.Statistics_CompressionType = PropertyHelper.ConvertDataToUInt64(obj21);
			}
		}
		int num23 = columnMapping[24];
		if (num23 != -1)
		{
			object obj22 = row[num23];
			if (!(obj22 is DBNull))
			{
				_data.Statistics_CompressionParam = PropertyHelper.ConvertDataToUInt64(obj22);
			}
		}
		int num24 = columnMapping[25];
		if (num24 != -1)
		{
			object obj23 = row[num24];
			if (!(obj23 is DBNull))
			{
				_data.Statistics_EncodingHint = PropertyHelper.ConvertDataToUInt64(obj23);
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
		if (_data.ColumnID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.ColumnID;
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
		if (_data.DictionaryStorageID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.DictionaryStorageID;
		}
		int num5 = columnMapping[5];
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
		int num7 = columnMapping[6];
		if (num7 != -1)
		{
			object obj4 = row[num7];
			ulong num8 = ((obj4 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj4));
			if (!PropertyHelper.AreValuesIdentical(_data.ColumnFlags, num8))
			{
				_data.ColumnFlags = num8;
				attributeMask |= AttributeMask.ColumnFlags;
			}
		}
		int num9 = columnMapping[7];
		if (num9 != -1)
		{
			object obj5 = row[num9];
			string text2 = ((obj5 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj5));
			if (!PropertyHelper.AreValuesIdentical(_data.Collation, text2))
			{
				_data.Collation = text2;
				attributeMask |= AttributeMask.Collation;
			}
		}
		int num10 = columnMapping[8];
		if (num10 != -1)
		{
			object obj6 = row[num10];
			string text3 = ((obj6 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj6));
			if (!PropertyHelper.AreValuesIdentical(_data.OrderByColumn, text3))
			{
				_data.OrderByColumn = text3;
				attributeMask |= AttributeMask.OrderByColumn;
			}
		}
		int num11 = columnMapping[9];
		if (num11 != -1)
		{
			object obj7 = row[num11];
			long num12 = ((obj7 is DBNull) ? 0 : PropertyHelper.ConvertDataToInt64(obj7));
			if (!PropertyHelper.AreValuesIdentical(_data.Locale, num12))
			{
				_data.Locale = num12;
				attributeMask |= AttributeMask.Locale;
			}
		}
		int num13 = columnMapping[10];
		if (num13 != -1)
		{
			object obj8 = row[num13];
			ulong num14 = ((obj8 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj8));
			if (!PropertyHelper.AreValuesIdentical(_data.BinaryCharacters, num14))
			{
				_data.BinaryCharacters = num14;
				attributeMask |= AttributeMask.BinaryCharacters;
			}
		}
		int num15 = columnMapping[11];
		if (num15 != -1)
		{
			object obj9 = row[num15];
			ulong num16 = ((obj9 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj9));
			if (!PropertyHelper.AreValuesIdentical(_data.Statistics_DistinctStates, num16))
			{
				_data.Statistics_DistinctStates = num16;
				attributeMask |= AttributeMask.Statistics_DistinctStates;
			}
		}
		int num17 = columnMapping[12];
		if (num17 != -1)
		{
			object obj10 = row[num17];
			uint num18 = ((!(obj10 is DBNull)) ? PropertyHelper.ConvertDataToUInt32(obj10) : 0u);
			if (!PropertyHelper.AreValuesIdentical(_data.Statistics_MinDataID, num18))
			{
				_data.Statistics_MinDataID = num18;
				attributeMask |= AttributeMask.Statistics_MinDataID;
			}
		}
		int num19 = columnMapping[13];
		if (num19 != -1)
		{
			object obj11 = row[num19];
			uint num20 = ((!(obj11 is DBNull)) ? PropertyHelper.ConvertDataToUInt32(obj11) : 0u);
			if (!PropertyHelper.AreValuesIdentical(_data.Statistics_MaxDataID, num20))
			{
				_data.Statistics_MaxDataID = num20;
				attributeMask |= AttributeMask.Statistics_MaxDataID;
			}
		}
		int num21 = columnMapping[14];
		if (num21 != -1)
		{
			object obj12 = row[num21];
			uint num22 = ((!(obj12 is DBNull)) ? PropertyHelper.ConvertDataToUInt32(obj12) : 0u);
			if (!PropertyHelper.AreValuesIdentical(_data.Statistics_OriginalMinSegmentDataID, num22))
			{
				_data.Statistics_OriginalMinSegmentDataID = num22;
				attributeMask |= AttributeMask.Statistics_OriginalMinSegmentDataID;
			}
		}
		int num23 = columnMapping[15];
		if (num23 != -1)
		{
			object obj13 = row[num23];
			ulong num24 = ((obj13 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj13));
			if (!PropertyHelper.AreValuesIdentical(_data.Statistics_RLESortOrder, num24))
			{
				_data.Statistics_RLESortOrder = num24;
				attributeMask |= AttributeMask.Statistics_RLESortOrder;
			}
		}
		int num25 = columnMapping[16];
		if (num25 != -1)
		{
			object obj14 = row[num25];
			ulong num26 = ((obj14 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj14));
			if (!PropertyHelper.AreValuesIdentical(_data.Statistics_RowCount, num26))
			{
				_data.Statistics_RowCount = num26;
				attributeMask |= AttributeMask.Statistics_RowCount;
			}
		}
		int num27 = columnMapping[17];
		if (num27 != -1)
		{
			object obj15 = row[num27];
			bool flag = !(obj15 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj15);
			if (!PropertyHelper.AreValuesIdentical(_data.Statistics_HasNulls, flag))
			{
				_data.Statistics_HasNulls = flag;
				attributeMask |= AttributeMask.Statistics_HasNulls;
			}
		}
		int num28 = columnMapping[18];
		if (num28 != -1)
		{
			object obj16 = row[num28];
			ulong num29 = ((obj16 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj16));
			if (!PropertyHelper.AreValuesIdentical(_data.Statistics_RLERuns, num29))
			{
				_data.Statistics_RLERuns = num29;
				attributeMask |= AttributeMask.Statistics_RLERuns;
			}
		}
		int num30 = columnMapping[19];
		if (num30 != -1)
		{
			object obj17 = row[num30];
			ulong num31 = ((obj17 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj17));
			if (!PropertyHelper.AreValuesIdentical(_data.Statistics_OthersRLERuns, num31))
			{
				_data.Statistics_OthersRLERuns = num31;
				attributeMask |= AttributeMask.Statistics_OthersRLERuns;
			}
		}
		int num32 = columnMapping[20];
		if (num32 != -1)
		{
			object obj18 = row[num32];
			ulong num33 = ((obj18 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj18));
			if (!PropertyHelper.AreValuesIdentical(_data.Statistics_Usage, num33))
			{
				_data.Statistics_Usage = num33;
				attributeMask |= AttributeMask.Statistics_Usage;
			}
		}
		int num34 = columnMapping[21];
		if (num34 != -1)
		{
			object obj19 = row[num34];
			ulong num35 = ((obj19 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj19));
			if (!PropertyHelper.AreValuesIdentical(_data.Statistics_DBType, num35))
			{
				_data.Statistics_DBType = num35;
				attributeMask |= AttributeMask.Statistics_DBType;
			}
		}
		int num36 = columnMapping[22];
		if (num36 != -1)
		{
			object obj20 = row[num36];
			ulong num37 = ((obj20 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj20));
			if (!PropertyHelper.AreValuesIdentical(_data.Statistics_XMType, num37))
			{
				_data.Statistics_XMType = num37;
				attributeMask |= AttributeMask.Statistics_XMType;
			}
		}
		int num38 = columnMapping[23];
		if (num38 != -1)
		{
			object obj21 = row[num38];
			ulong num39 = ((obj21 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj21));
			if (!PropertyHelper.AreValuesIdentical(_data.Statistics_CompressionType, num39))
			{
				_data.Statistics_CompressionType = num39;
				attributeMask |= AttributeMask.Statistics_CompressionType;
			}
		}
		int num40 = columnMapping[24];
		if (num40 != -1)
		{
			object obj22 = row[num40];
			ulong num41 = ((obj22 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj22));
			if (!PropertyHelper.AreValuesIdentical(_data.Statistics_CompressionParam, num41))
			{
				_data.Statistics_CompressionParam = num41;
				attributeMask |= AttributeMask.Statistics_CompressionParam;
			}
		}
		int num42 = columnMapping[25];
		if (num42 != -1)
		{
			object obj23 = row[num42];
			ulong num43 = ((obj23 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj23));
			if (!PropertyHelper.AreValuesIdentical(_data.Statistics_EncodingHint, num43))
			{
				_data.Statistics_EncodingHint = num43;
				attributeMask |= AttributeMask.Statistics_EncodingHint;
			}
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if (postLoad)
		{
			_data.ColumnID.FixReferences(objectMap);
			Parent = _data.ColumnID.Object;
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.DictionaryStorageID.FixReferences(objectMap);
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
		ColumnStorage columnStorage = (ColumnStorage)otherBase;
		if (Parent == null != (columnStorage.Parent == null))
		{
			throw new CompareSchemaException(this, columnStorage, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != columnStorage.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, columnStorage, "Different parent types: expected {0}, got {1}", Parent.ClassName, columnStorage.Parent.ClassName);
			}
			Parent.ComparePath(columnStorage.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		ColumnStorage columnStorage = (ColumnStorage)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != columnStorage.ID)
		{
			throw new CompareSchemaException(this, columnStorage, "Different object IDs: expected {0}, got {1}", base.ID, columnStorage.ID);
		}
		_data.CompareData(columnStorage._data, opts, this, columnStorage);
		ColumnPartitionStorages.Compare(columnStorage.ColumnPartitionStorages, opts);
	}

	public override string ToString()
	{
		return $"<ColumnStorage ID={base.ID}>";
	}
}
