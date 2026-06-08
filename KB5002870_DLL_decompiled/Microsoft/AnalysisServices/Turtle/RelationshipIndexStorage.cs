using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class RelationshipIndexStorage : MetadataObject
{
	private class Data
	{
		internal RelationshipIndexType IndexType;

		internal ulong Flags;

		internal ulong RecordCount;

		internal ulong SecondaryRecordCount;

		internal ParentLink<RelationshipIndexStorage, RelationshipStorage> RelationshipStorageID;

		internal ChildLink<RelationshipIndexStorage, StorageFolder> StorageFolderID;

		internal ChildLink<RelationshipIndexStorage, StorageFile> StorageFileID;

		internal GenericObjectLink<RelationshipIndexStorage, Table> SystemTableID;

		internal GenericObjectLink<RelationshipIndexStorage, Table> SecondarySystemTableID;

		internal Data(RelationshipIndexStorage owner)
		{
			RelationshipStorageID = new ParentLink<RelationshipIndexStorage, RelationshipStorage>(owner, "RelationshipStorageID", 1);
			StorageFolderID = new ChildLink<RelationshipIndexStorage, StorageFolder>(owner, "StorageFolderID", 6);
			StorageFileID = new ChildLink<RelationshipIndexStorage, StorageFile>(owner, "StorageFileID", 7);
			SystemTableID = new GenericObjectLink<RelationshipIndexStorage, Table>(owner, "SystemTableID", 8);
			SecondarySystemTableID = new GenericObjectLink<RelationshipIndexStorage, Table>(owner, "SecondarySystemTableID", 9);
		}

		internal void ClearChangedFlags()
		{
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical(IndexType, other.IndexType))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IndexType: expected {0}, got {1}", IndexType, other.IndexType);
			}
			if (!PropertyHelper.AreValuesIdentical(Flags, other.Flags))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Flags: expected {0}, got {1}", Flags, other.Flags);
			}
			if (!PropertyHelper.AreValuesIdentical(RecordCount, other.RecordCount))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong RecordCount: expected {0}, got {1}", RecordCount, other.RecordCount);
			}
			if (!PropertyHelper.AreValuesIdentical(SecondaryRecordCount, other.SecondaryRecordCount))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong SecondaryRecordCount: expected {0}, got {1}", SecondaryRecordCount, other.SecondaryRecordCount);
			}
			StorageFolderID.Compare(other.StorageFolderID, opts, thisObj, otherObj);
			StorageFileID.Compare(other.StorageFileID, opts, thisObj, otherObj);
			SystemTableID.Compare(other.SystemTableID, opts, thisObj, otherObj);
			SecondarySystemTableID.Compare(other.SecondarySystemTableID, opts, thisObj, otherObj);
		}

		internal void CopyData(Data other, bool copyIds)
		{
			IndexType = other.IndexType;
			Flags = other.Flags;
			RecordCount = other.RecordCount;
			SecondaryRecordCount = other.SecondaryRecordCount;
			if (copyIds)
			{
				RelationshipStorageID.CopyID(other.RelationshipStorageID);
				StorageFolderID.CopyID(other.StorageFolderID);
				StorageFileID.CopyID(other.StorageFileID);
				SystemTableID.CopyID(other.SystemTableID);
				SecondarySystemTableID.CopyID(other.SecondarySystemTableID);
			}
		}

		internal void MarkAllChanged()
		{
		}
	}

	internal enum Attribute
	{
		ID,
		RelationshipStorageID,
		IndexType,
		Flags,
		RecordCount,
		SecondaryRecordCount,
		StorageFolderID,
		StorageFileID,
		SystemTableID,
		SecondarySystemTableID
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		RelationshipStorageID = 2,
		IndexType = 4,
		Flags = 8,
		RecordCount = 0x10,
		SecondaryRecordCount = 0x20,
		StorageFolderID = 0x40,
		StorageFileID = 0x80,
		SystemTableID = 0x100,
		SecondarySystemTableID = 0x200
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
			mapping = new int[10];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("RelationshipStorageID");
			mapping[2] = tbl.Columns.IndexOf("IndexType");
			mapping[3] = tbl.Columns.IndexOf("Flags");
			mapping[4] = tbl.Columns.IndexOf("RecordCount");
			mapping[5] = tbl.Columns.IndexOf("SecondaryRecordCount");
			mapping[6] = tbl.Columns.IndexOf("StorageFolderID");
			mapping[7] = tbl.Columns.IndexOf("StorageFileID");
			mapping[8] = tbl.Columns.IndexOf("SystemTableID");
			mapping[9] = tbl.Columns.IndexOf("SecondarySystemTableID");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("RelationshipStorageID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.RelationshipStorageID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is RelationshipStorage);
			_data.RelationshipStorageID.Object = (RelationshipStorage)value;
		}
	}

	public RelationshipStorage RelationshipStorage => (RelationshipStorage)Parent;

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

	public RelationshipIndexType IndexType => _data.IndexType;

	public ulong Flags => _data.Flags;

	public ulong RecordCount => _data.RecordCount;

	public ulong SecondaryRecordCount => _data.SecondaryRecordCount;

	public Table SystemTable => _data.SystemTableID.Object;

	public Table SecondarySystemTable => _data.SecondarySystemTableID.Object;

	public override ObjectType ObjectType => ObjectType.RelationshipIndexStorage;

	internal override string ClassName => "RelationshipIndexStorage";

	internal override bool IsModified => false;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => true;

	public RelationshipIndexStorage()
	{
		_data = new Data(this);
		_data.IndexType = PropertyHelper.RelationshipIndexTypeDefaultFromXsd(-1);
	}

	public RelationshipIndexStorage CloneSubTreeNoReferences()
	{
		RelationshipIndexStorage relationshipIndexStorage = new RelationshipIndexStorage();
		relationshipIndexStorage.CopyFrom(this);
		relationshipIndexStorage.StorageFolder = ((StorageFolder != null) ? StorageFolder.CloneSubTreeNoReferences() : null);
		relationshipIndexStorage.StorageFile = ((StorageFile != null) ? StorageFile.CloneSubTreeNoReferences() : null);
		return relationshipIndexStorage;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		if (StorageFolder != null)
		{
			StorageFolder.WalkTree(action);
		}
		if (StorageFile != null)
		{
			StorageFile.WalkTree(action);
		}
	}

	internal override MetadataObject CloneData()
	{
		RelationshipIndexStorage relationshipIndexStorage = new RelationshipIndexStorage();
		relationshipIndexStorage.ID = base.ID;
		relationshipIndexStorage._data.CopyData(_data, copyIds: true);
		return relationshipIndexStorage;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		if (StorageFolder != null)
		{
			StorageFolder.CollectObjects(objectMap);
		}
		if (StorageFile != null)
		{
			StorageFile.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(RelationshipIndexStorage other)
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
		RelationshipIndexStorage relationshipIndexStorage = (RelationshipIndexStorage)otherBase;
		base.ID = relationshipIndexStorage.ID;
		base.IsNew = false;
		_data.CopyData(relationshipIndexStorage._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		_data.StorageFolderID.Update(relationshipIndexStorage._data.StorageFolderID, objectMap);
		_data.StorageFileID.Update(relationshipIndexStorage._data.StorageFileID, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		_data.StorageFolderID.UpdateNew(objectMap);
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
		_data.RelationshipStorageID.Load(row, columnMapping);
		int num2 = columnMapping[2];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.IndexType = PropertyHelper.ConvertDataToRelationshipIndexType(obj);
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			if (!(obj2 is DBNull))
			{
				_data.Flags = PropertyHelper.ConvertDataToUInt64(obj2);
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.RecordCount = PropertyHelper.ConvertDataToUInt64(obj3);
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.SecondaryRecordCount = PropertyHelper.ConvertDataToUInt64(obj4);
			}
		}
		_data.StorageFolderID.Load(row, columnMapping);
		_data.StorageFileID.Load(row, columnMapping);
		_data.SystemTableID.Load(row, columnMapping);
		_data.SecondarySystemTableID.Load(row, columnMapping);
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
			RelationshipIndexType relationshipIndexType = ((!(obj is DBNull)) ? PropertyHelper.ConvertDataToRelationshipIndexType(obj) : RelationshipIndexType.Sentinel);
			if (!PropertyHelper.AreValuesIdentical(_data.IndexType, relationshipIndexType))
			{
				_data.IndexType = relationshipIndexType;
				attributeMask |= AttributeMask.IndexType;
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			ulong num4 = ((obj2 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj2));
			if (!PropertyHelper.AreValuesIdentical(_data.Flags, num4))
			{
				_data.Flags = num4;
				attributeMask |= AttributeMask.Flags;
			}
		}
		int num5 = columnMapping[4];
		if (num5 != -1)
		{
			object obj3 = row[num5];
			ulong num6 = ((obj3 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj3));
			if (!PropertyHelper.AreValuesIdentical(_data.RecordCount, num6))
			{
				_data.RecordCount = num6;
				attributeMask |= AttributeMask.RecordCount;
			}
		}
		int num7 = columnMapping[5];
		if (num7 != -1)
		{
			object obj4 = row[num7];
			ulong num8 = ((obj4 is DBNull) ? 0 : PropertyHelper.ConvertDataToUInt64(obj4));
			if (!PropertyHelper.AreValuesIdentical(_data.SecondaryRecordCount, num8))
			{
				_data.SecondaryRecordCount = num8;
				attributeMask |= AttributeMask.SecondaryRecordCount;
			}
		}
		if (_data.StorageFolderID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.StorageFolderID;
		}
		if (_data.StorageFileID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.StorageFileID;
		}
		if (_data.SystemTableID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.SystemTableID;
		}
		if (_data.SecondarySystemTableID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.SecondarySystemTableID;
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if (postLoad)
		{
			_data.RelationshipStorageID.FixReferences(objectMap);
			Parent = _data.RelationshipStorageID.Object;
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.StorageFolderID.FixReferences(objectMap);
		_data.StorageFileID.FixReferences(objectMap);
		_data.SystemTableID.FixReferences(objectMap);
		_data.SecondarySystemTableID.FixReferences(objectMap);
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
		RelationshipIndexStorage relationshipIndexStorage = (RelationshipIndexStorage)otherBase;
		if (Parent == null != (relationshipIndexStorage.Parent == null))
		{
			throw new CompareSchemaException(this, relationshipIndexStorage, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != relationshipIndexStorage.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, relationshipIndexStorage, "Different parent types: expected {0}, got {1}", Parent.ClassName, relationshipIndexStorage.Parent.ClassName);
			}
			Parent.ComparePath(relationshipIndexStorage.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		RelationshipIndexStorage relationshipIndexStorage = (RelationshipIndexStorage)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != relationshipIndexStorage.ID)
		{
			throw new CompareSchemaException(this, relationshipIndexStorage, "Different object IDs: expected {0}, got {1}", base.ID, relationshipIndexStorage.ID);
		}
		_data.CompareData(relationshipIndexStorage._data, opts, this, relationshipIndexStorage);
	}

	public override string ToString()
	{
		return $"<RelationshipIndexStorage ID={base.ID}>";
	}
}
