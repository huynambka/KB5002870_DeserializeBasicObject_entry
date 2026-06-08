using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class StorageFile : MetadataObject
{
	private class Data
	{
		internal string FileName;

		internal UntypedParentLink<StorageFile> OwnerID;

		internal GenericObjectLink<StorageFile, StorageFolder> StorageFolderID;

		internal Data(StorageFile owner)
		{
			OwnerID = new UntypedParentLink<StorageFile>(owner, "OwnerID", "OwnerType", 1, 2);
			StorageFolderID = new GenericObjectLink<StorageFile, StorageFolder>(owner, "StorageFolderID", 3);
		}

		internal void ClearChangedFlags()
		{
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			StorageFolderID.Compare(other.StorageFolderID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical_2262436(FileName, other.FileName))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong FileName: expected {0}, got {1}", FileName, other.FileName);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			FileName = other.FileName;
			if (copyIds)
			{
				OwnerID.CopyID(other.OwnerID);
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
		OwnerID,
		OwnerType,
		StorageFolderID,
		FileName
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		OwnerID = 2,
		OwnerType = 4,
		StorageFolderID = 8,
		FileName = 0x10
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
			mapping[1] = tbl.Columns.IndexOf("OwnerID");
			mapping[2] = tbl.Columns.IndexOf("OwnerType");
			mapping[3] = tbl.Columns.IndexOf("StorageFolderID");
			mapping[4] = tbl.Columns.IndexOf("FileName");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("OwnerID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.OwnerID.Object;
		}
		internal set
		{
			_data.OwnerID.Object = value;
		}
	}

	public StorageFolder StorageFolder => _data.StorageFolderID.Object;

	public string FileName => _data.FileName;

	public override ObjectType ObjectType => ObjectType.StorageFile;

	internal override string ClassName => "StorageFile";

	internal override bool IsModified => false;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => true;

	public StorageFile()
	{
		_data = new Data(this);
		_data.FileName = "";
	}

	public StorageFile CloneSubTreeNoReferences()
	{
		StorageFile storageFile = new StorageFile();
		storageFile.CopyFrom(this);
		return storageFile;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
	}

	internal override MetadataObject CloneData()
	{
		StorageFile storageFile = new StorageFile();
		storageFile.ID = base.ID;
		storageFile._data.CopyData(_data, copyIds: true);
		return storageFile;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
	}

	internal void CopyFrom(StorageFile other)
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
		StorageFile storageFile = (StorageFile)otherBase;
		base.ID = storageFile.ID;
		base.IsNew = false;
		_data.CopyData(storageFile._data, copyIds: true);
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
		_data.OwnerID.Load(row, columnMapping);
		_data.StorageFolderID.Load(row, columnMapping);
		int num2 = columnMapping[4];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.FileName = PropertyHelper.ConvertDataToString(obj);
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
		if (_data.StorageFolderID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.StorageFolderID;
		}
		int num2 = columnMapping[4];
		if (num2 != -1)
		{
			object obj = row[num2];
			string text = ((obj is DBNull) ? null : PropertyHelper.ConvertDataToString(obj));
			if (!PropertyHelper.AreValuesIdentical(_data.FileName, text))
			{
				_data.FileName = text;
				attributeMask |= AttributeMask.FileName;
			}
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if (postLoad)
		{
			_data.OwnerID.FixReferences(objectMap);
			Parent = _data.OwnerID.Object;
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
		StorageFile storageFile = (StorageFile)otherBase;
		if (Parent == null != (storageFile.Parent == null))
		{
			throw new CompareSchemaException(this, storageFile, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != storageFile.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, storageFile, "Different parent types: expected {0}, got {1}", Parent.ClassName, storageFile.Parent.ClassName);
			}
			Parent.ComparePath(storageFile.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		StorageFile storageFile = (StorageFile)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != storageFile.ID)
		{
			throw new CompareSchemaException(this, storageFile, "Different object IDs: expected {0}, got {1}", base.ID, storageFile.ID);
		}
		_data.CompareData(storageFile._data, opts, this, storageFile);
	}

	public override string ToString()
	{
		return $"<StorageFile ID={base.ID}>";
	}
}
