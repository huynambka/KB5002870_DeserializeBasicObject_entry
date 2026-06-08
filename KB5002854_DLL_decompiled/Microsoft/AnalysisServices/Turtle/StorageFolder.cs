using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class StorageFolder : MetadataObject
{
	private class Data
	{
		internal string Path;

		internal UntypedParentLink<StorageFolder> OwnerID;

		internal Data(StorageFolder owner)
		{
			OwnerID = new UntypedParentLink<StorageFolder>(owner, "OwnerID", "OwnerType", 1, 2);
		}

		internal void ClearChangedFlags()
		{
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical_2262436(Path, other.Path))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Path: expected {0}, got {1}", Path, other.Path);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Path = other.Path;
			if (copyIds)
			{
				OwnerID.CopyID(other.OwnerID);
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
		Path
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		OwnerID = 2,
		OwnerType = 4,
		Path = 8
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
			mapping[1] = tbl.Columns.IndexOf("OwnerID");
			mapping[2] = tbl.Columns.IndexOf("OwnerType");
			mapping[3] = tbl.Columns.IndexOf("Path");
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

	public string Path => _data.Path;

	public override ObjectType ObjectType => ObjectType.StorageFolder;

	internal override string ClassName => "StorageFolder";

	internal override bool IsModified => false;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => true;

	public StorageFolder()
	{
		_data = new Data(this);
		_data.Path = "";
	}

	public StorageFolder CloneSubTreeNoReferences()
	{
		StorageFolder storageFolder = new StorageFolder();
		storageFolder.CopyFrom(this);
		return storageFolder;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
	}

	internal override MetadataObject CloneData()
	{
		StorageFolder storageFolder = new StorageFolder();
		storageFolder.ID = base.ID;
		storageFolder._data.CopyData(_data, copyIds: true);
		return storageFolder;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
	}

	internal void CopyFrom(StorageFolder other)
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
		StorageFolder storageFolder = (StorageFolder)otherBase;
		base.ID = storageFolder.ID;
		base.IsNew = false;
		_data.CopyData(storageFolder._data, copyIds: true);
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
		int num2 = columnMapping[3];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.Path = PropertyHelper.ConvertDataToString(obj);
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
		int num2 = columnMapping[3];
		if (num2 != -1)
		{
			object obj = row[num2];
			string text = ((obj is DBNull) ? null : PropertyHelper.ConvertDataToString(obj));
			if (!PropertyHelper.AreValuesIdentical(_data.Path, text))
			{
				_data.Path = text;
				attributeMask |= AttributeMask.Path;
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
		StorageFolder storageFolder = (StorageFolder)otherBase;
		if (Parent == null != (storageFolder.Parent == null))
		{
			throw new CompareSchemaException(this, storageFolder, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != storageFolder.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, storageFolder, "Different parent types: expected {0}, got {1}", Parent.ClassName, storageFolder.Parent.ClassName);
			}
			Parent.ComparePath(storageFolder.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		StorageFolder storageFolder = (StorageFolder)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != storageFolder.ID)
		{
			throw new CompareSchemaException(this, storageFolder, "Different object IDs: expected {0}, got {1}", base.ID, storageFolder.ID);
		}
		_data.CompareData(storageFolder._data, opts, this, storageFolder);
	}

	public override string ToString()
	{
		return $"<StorageFolder ID={base.ID}>";
	}
}
