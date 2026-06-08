using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class DictionaryStorage : MetadataObject
{
	private class Data
	{
		internal DictionaryType Type;

		internal DataType DataType;

		internal int DataVersion;

		internal ulong BaseId;

		internal double Magnitude;

		internal uint LastId;

		internal bool IsNullable;

		internal bool IsUnique;

		internal bool IsOperatingOn32;

		internal ulong DictionaryFlags;

		internal ParentLink<DictionaryStorage, ColumnStorage> ColumnStorageID;

		internal ChildLink<DictionaryStorage, StorageFile> StorageFileID;

		internal Data(DictionaryStorage owner)
		{
			ColumnStorageID = new ParentLink<DictionaryStorage, ColumnStorage>(owner, "ColumnStorageID", 1);
			StorageFileID = new ChildLink<DictionaryStorage, StorageFile>(owner, "StorageFileID", 12);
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
			if (!PropertyHelper.AreValuesIdentical(DataType, other.DataType))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DataType: expected {0}, got {1}", DataType, other.DataType);
			}
			if (!PropertyHelper.AreValuesIdentical(DataVersion, other.DataVersion))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DataVersion: expected {0}, got {1}", DataVersion, other.DataVersion);
			}
			if (!PropertyHelper.AreValuesIdentical(BaseId, other.BaseId))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong BaseId: expected {0}, got {1}", BaseId, other.BaseId);
			}
			if (!PropertyHelper.AreValuesIdentical(Magnitude, other.Magnitude))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Magnitude: expected {0}, got {1}", Magnitude, other.Magnitude);
			}
			if (!PropertyHelper.AreValuesIdentical(LastId, other.LastId))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong LastId: expected {0}, got {1}", LastId, other.LastId);
			}
			if (!PropertyHelper.AreValuesIdentical(IsNullable, other.IsNullable))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsNullable: expected {0}, got {1}", IsNullable, other.IsNullable);
			}
			if (!PropertyHelper.AreValuesIdentical(IsUnique, other.IsUnique))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsUnique: expected {0}, got {1}", IsUnique, other.IsUnique);
			}
			if (!PropertyHelper.AreValuesIdentical(IsOperatingOn32, other.IsOperatingOn32))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsOperatingOn32: expected {0}, got {1}", IsOperatingOn32, other.IsOperatingOn32);
			}
			if (!PropertyHelper.AreValuesIdentical(DictionaryFlags, other.DictionaryFlags))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DictionaryFlags: expected {0}, got {1}", DictionaryFlags, other.DictionaryFlags);
			}
			StorageFileID.Compare(other.StorageFileID, opts, thisObj, otherObj);
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Type = other.Type;
			DataType = other.DataType;
			DataVersion = other.DataVersion;
			BaseId = other.BaseId;
			Magnitude = other.Magnitude;
			LastId = other.LastId;
			IsNullable = other.IsNullable;
			IsUnique = other.IsUnique;
			IsOperatingOn32 = other.IsOperatingOn32;
			DictionaryFlags = other.DictionaryFlags;
			if (copyIds)
			{
				ColumnStorageID.CopyID(other.ColumnStorageID);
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
		Type,
		DataType,
		DataVersion,
		BaseId,
		Magnitude,
		LastId,
		IsNullable,
		IsUnique,
		IsOperatingOn32,
		DictionaryFlags,
		StorageFileID
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		ColumnStorageID = 2,
		Type = 4,
		DataType = 8,
		DataVersion = 0x10,
		BaseId = 0x20,
		Magnitude = 0x40,
		LastId = 0x80,
		IsNullable = 0x100,
		IsUnique = 0x200,
		IsOperatingOn32 = 0x400,
		DictionaryFlags = 0x800,
		StorageFileID = 0x1000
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
			mapping = new int[13];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("ColumnStorageID");
			mapping[2] = tbl.Columns.IndexOf("Type");
			mapping[3] = tbl.Columns.IndexOf("DataType");
			mapping[4] = tbl.Columns.IndexOf("DataVersion");
			mapping[5] = tbl.Columns.IndexOf("BaseId");
			mapping[6] = tbl.Columns.IndexOf("Magnitude");
			mapping[7] = tbl.Columns.IndexOf("LastId");
			mapping[8] = tbl.Columns.IndexOf("IsNullable");
			mapping[9] = tbl.Columns.IndexOf("IsUnique");
			mapping[10] = tbl.Columns.IndexOf("IsOperatingOn32");
			mapping[11] = tbl.Columns.IndexOf("DictionaryFlags");
			mapping[12] = tbl.Columns.IndexOf("StorageFileID");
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

	public DictionaryType Type => _data.Type;

	public DataType DataType => _data.DataType;

	public int DataVersion => _data.DataVersion;

	public ulong BaseId => _data.BaseId;

	public double Magnitude => _data.Magnitude;

	public uint LastId => _data.LastId;

	public bool IsNullable => _data.IsNullable;

	public bool IsUnique => _data.IsUnique;

	public bool IsOperatingOn32 => _data.IsOperatingOn32;

	public ulong DictionaryFlags => _data.DictionaryFlags;

	public override ObjectType ObjectType => ObjectType.DictionaryStorage;

	internal override string ClassName => "DictionaryStorage";

	internal override bool IsModified => false;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => true;

	public DictionaryStorage()
	{
		_data = new Data(this);
		_data.Type = PropertyHelper.DictionaryTypeDefaultFromXsd(-1);
		_data.DataType = PropertyHelper.DataTypeDefaultFromXsd(19);
	}

	public DictionaryStorage CloneSubTreeNoReferences()
	{
		DictionaryStorage dictionaryStorage = new DictionaryStorage();
		dictionaryStorage.CopyFrom(this);
		dictionaryStorage.StorageFile = ((StorageFile != null) ? StorageFile.CloneSubTreeNoReferences() : null);
		return dictionaryStorage;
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
		DictionaryStorage dictionaryStorage = new DictionaryStorage();
		dictionaryStorage.ID = base.ID;
		dictionaryStorage._data.CopyData(_data, copyIds: true);
		return dictionaryStorage;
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

	internal void CopyFrom(DictionaryStorage other)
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
		DictionaryStorage dictionaryStorage = (DictionaryStorage)otherBase;
		base.ID = dictionaryStorage.ID;
		base.IsNew = false;
		_data.CopyData(dictionaryStorage._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		_data.StorageFileID.Update(dictionaryStorage._data.StorageFileID, objectMap);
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
		_data.ColumnStorageID.Load(row, columnMapping);
		int num2 = columnMapping[2];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.Type = PropertyHelper.ConvertDataToDictionaryType(obj);
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			if (!(obj2 is DBNull))
			{
				_data.DataType = PropertyHelper.ConvertDataToDataType(obj2);
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.DataVersion = PropertyHelper.ConvertDataToInt32(obj3);
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.BaseId = PropertyHelper.ConvertDataToUInt64(obj4);
			}
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			if (!(obj5 is DBNull))
			{
				_data.Magnitude = PropertyHelper.ConvertDataToDouble(obj5);
			}
		}
		int num7 = columnMapping[7];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			if (!(obj6 is DBNull))
			{
				_data.LastId = PropertyHelper.ConvertDataToUInt32(obj6);
			}
		}
		int num8 = columnMapping[8];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			if (!(obj7 is DBNull))
			{
				_data.IsNullable = PropertyHelper.ConvertDataToBoolean(obj7);
			}
		}
		int num9 = columnMapping[9];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			if (!(obj8 is DBNull))
			{
				_data.IsUnique = PropertyHelper.ConvertDataToBoolean(obj8);
			}
		}
		int num10 = columnMapping[10];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			if (!(obj9 is DBNull))
			{
				_data.IsOperatingOn32 = PropertyHelper.ConvertDataToBoolean(obj9);
			}
		}
		int num11 = columnMapping[11];
		if (num11 != -1)
		{
			object obj10 = row[num11];
			if (!(obj10 is DBNull))
			{
				_data.DictionaryFlags = PropertyHelper.ConvertDataToUInt64(obj10);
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
			DictionaryType dictionaryType = ((!(obj is DBNull)) ? PropertyHelper.ConvertDataToDictionaryType(obj) : DictionaryType.Empty);
			if (!PropertyHelper.AreValuesIdentical(_data.Type, dictionaryType))
			{
				_data.Type = dictionaryType;
				attributeMask |= AttributeMask.Type;
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			DataType dataType = ((!(obj2 is DBNull)) ? PropertyHelper.ConvertDataToDataType(obj2) : ((DataType)0));
			if (!PropertyHelper.AreValuesIdentical(_data.DataType, dataType))
			{
				_data.DataType = dataType;
				attributeMask |= AttributeMask.DataType;
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			int num5 = ((!(obj3 is DBNull)) ? PropertyHelper.ConvertDataToInt32(obj3) : 0);
			if (!PropertyHelper.AreValuesIdentical(_data.DataVersion, num5))
			{
				_data.DataVersion = num5;
				attributeMask |= AttributeMask.DataVersion;
			}
		}
		int num6 = columnMapping[5];
		if (num6 != -1)
		{
			object obj4 = row[num6];
			ulong num7 = ((obj4 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj4));
			if (!PropertyHelper.AreValuesIdentical(_data.BaseId, num7))
			{
				_data.BaseId = num7;
				attributeMask |= AttributeMask.BaseId;
			}
		}
		int num8 = columnMapping[6];
		if (num8 != -1)
		{
			object obj5 = row[num8];
			double num9 = ((obj5 is DBNull) ? 0.0 : PropertyHelper.ConvertDataToDouble(obj5));
			if (!PropertyHelper.AreValuesIdentical(_data.Magnitude, num9))
			{
				_data.Magnitude = num9;
				attributeMask |= AttributeMask.Magnitude;
			}
		}
		int num10 = columnMapping[7];
		if (num10 != -1)
		{
			object obj6 = row[num10];
			uint num11 = ((!(obj6 is DBNull)) ? PropertyHelper.ConvertDataToUInt32(obj6) : 0u);
			if (!PropertyHelper.AreValuesIdentical(_data.LastId, num11))
			{
				_data.LastId = num11;
				attributeMask |= AttributeMask.LastId;
			}
		}
		int num12 = columnMapping[8];
		if (num12 != -1)
		{
			object obj7 = row[num12];
			bool flag = !(obj7 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj7);
			if (!PropertyHelper.AreValuesIdentical(_data.IsNullable, flag))
			{
				_data.IsNullable = flag;
				attributeMask |= AttributeMask.IsNullable;
			}
		}
		int num13 = columnMapping[9];
		if (num13 != -1)
		{
			object obj8 = row[num13];
			bool flag2 = !(obj8 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj8);
			if (!PropertyHelper.AreValuesIdentical(_data.IsUnique, flag2))
			{
				_data.IsUnique = flag2;
				attributeMask |= AttributeMask.IsUnique;
			}
		}
		int num14 = columnMapping[10];
		if (num14 != -1)
		{
			object obj9 = row[num14];
			bool flag3 = !(obj9 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj9);
			if (!PropertyHelper.AreValuesIdentical(_data.IsOperatingOn32, flag3))
			{
				_data.IsOperatingOn32 = flag3;
				attributeMask |= AttributeMask.IsOperatingOn32;
			}
		}
		int num15 = columnMapping[11];
		if (num15 != -1)
		{
			object obj10 = row[num15];
			ulong num16 = ((obj10 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj10));
			if (!PropertyHelper.AreValuesIdentical(_data.DictionaryFlags, num16))
			{
				_data.DictionaryFlags = num16;
				attributeMask |= AttributeMask.DictionaryFlags;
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
			_data.ColumnStorageID.FixReferences(objectMap);
			Parent = _data.ColumnStorageID.Object;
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
		DictionaryStorage dictionaryStorage = (DictionaryStorage)otherBase;
		if (Parent == null != (dictionaryStorage.Parent == null))
		{
			throw new CompareSchemaException(this, dictionaryStorage, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != dictionaryStorage.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, dictionaryStorage, "Different parent types: expected {0}, got {1}", Parent.ClassName, dictionaryStorage.Parent.ClassName);
			}
			Parent.ComparePath(dictionaryStorage.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		DictionaryStorage dictionaryStorage = (DictionaryStorage)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != dictionaryStorage.ID)
		{
			throw new CompareSchemaException(this, dictionaryStorage, "Different object IDs: expected {0}, got {1}", base.ID, dictionaryStorage.ID);
		}
		_data.CompareData(dictionaryStorage._data, opts, this, dictionaryStorage);
	}

	public override string ToString()
	{
		return $"<DictionaryStorage ID={base.ID}>";
	}
}
