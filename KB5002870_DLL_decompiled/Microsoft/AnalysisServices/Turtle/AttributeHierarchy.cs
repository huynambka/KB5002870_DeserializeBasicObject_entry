using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class AttributeHierarchy : MetadataObject
{
	private class Data
	{
		internal ObjectState State;

		internal DateTime ModifiedTime;

		internal DateTime RefreshedTime;

		internal ParentLink<AttributeHierarchy, Column> ColumnID;

		internal ChildLink<AttributeHierarchy, AttributeHierarchyStorage> AttributeHierarchyStorageID;

		internal Data(AttributeHierarchy owner)
		{
			ColumnID = new ParentLink<AttributeHierarchy, Column>(owner, "ColumnID", 1);
			AttributeHierarchyStorageID = new ChildLink<AttributeHierarchy, AttributeHierarchyStorage>(owner, "AttributeHierarchyStorageID", 3);
		}

		internal void ClearChangedFlags()
		{
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical(State, other.State))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong State: expected {0}, got {1}", State, other.State);
			}
			AttributeHierarchyStorageID.Compare(other.AttributeHierarchyStorageID, opts, thisObj, otherObj);
		}

		internal void CopyData(Data other, bool copyIds)
		{
			State = other.State;
			ModifiedTime = other.ModifiedTime;
			RefreshedTime = other.RefreshedTime;
			if (copyIds)
			{
				ColumnID.CopyID(other.ColumnID);
				AttributeHierarchyStorageID.CopyID(other.AttributeHierarchyStorageID);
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
		State,
		AttributeHierarchyStorageID,
		ModifiedTime,
		RefreshedTime
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		ColumnID = 2,
		State = 4,
		AttributeHierarchyStorageID = 8,
		ModifiedTime = 0x10,
		RefreshedTime = 0x20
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
			mapping[1] = tbl.Columns.IndexOf("ColumnID");
			mapping[2] = tbl.Columns.IndexOf("State");
			mapping[3] = tbl.Columns.IndexOf("AttributeHierarchyStorageID");
			mapping[4] = tbl.Columns.IndexOf("ModifiedTime");
			mapping[5] = tbl.Columns.IndexOf("RefreshedTime");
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

	public Column Column => (Column)Parent;

	public AttributeHierarchyAnnotationCollection Annotations { get; private set; }

	public AttributeHierarchyExtendedMetadataCollection ExtendedMetadatas { get; private set; }

	public ObjectState State => _data.State;

	public AttributeHierarchyStorage AttributeHierarchyStorage => _data.AttributeHierarchyStorageID.Object;

	public DateTime ModifiedTime => _data.ModifiedTime;

	public DateTime RefreshedTime => _data.RefreshedTime;

	public override ObjectType ObjectType => ObjectType.AttributeHierarchy;

	internal override string ClassName => "AttributeHierarchy";

	internal override bool IsModified => false;

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public AttributeHierarchy()
	{
		_data = new Data(this);
		_data.State = PropertyHelper.ObjectStateDefaultFromXsd(4);
		Annotations = new AttributeHierarchyAnnotationCollection(this);
		ExtendedMetadatas = new AttributeHierarchyExtendedMetadataCollection(this);
	}

	public AttributeHierarchy CloneSubTreeNoReferences()
	{
		AttributeHierarchy attributeHierarchy = new AttributeHierarchy();
		attributeHierarchy.CopyFrom(this);
		foreach (Annotation annotation in Annotations)
		{
			attributeHierarchy.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			attributeHierarchy.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return attributeHierarchy;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		foreach (Annotation annotation in Annotations)
		{
			annotation.WalkTree(action);
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			extendedMetadata.WalkTree(action);
		}
		if (AttributeHierarchyStorage != null)
		{
			AttributeHierarchyStorage.WalkTree(action);
		}
	}

	internal override MetadataObject CloneData()
	{
		AttributeHierarchy attributeHierarchy = new AttributeHierarchy();
		attributeHierarchy.ID = base.ID;
		attributeHierarchy._data.CopyData(_data, copyIds: true);
		return attributeHierarchy;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		foreach (Annotation annotation in Annotations)
		{
			annotation.CollectObjects(objectMap);
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			extendedMetadata.CollectObjects(objectMap);
		}
		if (AttributeHierarchyStorage != null)
		{
			AttributeHierarchyStorage.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(AttributeHierarchy other)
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
		Annotations.ShallowClear();
		ExtendedMetadatas.ShallowClear();
	}

	internal override void Update(MetadataObject otherBase, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		AttributeHierarchy attributeHierarchy = (AttributeHierarchy)otherBase;
		base.ID = attributeHierarchy.ID;
		base.IsNew = false;
		_data.CopyData(attributeHierarchy._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Annotations.Update(attributeHierarchy.Annotations, objectMap);
		ExtendedMetadatas.Update(attributeHierarchy.ExtendedMetadatas, objectMap);
		_data.AttributeHierarchyStorageID.Update(attributeHierarchy._data.AttributeHierarchyStorageID, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		Annotations.UpdateNew(objectMap);
		ExtendedMetadatas.UpdateNew(objectMap);
		_data.AttributeHierarchyStorageID.UpdateNew(objectMap);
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
				_data.State = PropertyHelper.ConvertDataToObjectState(obj);
			}
		}
		_data.AttributeHierarchyStorageID.Load(row, columnMapping);
		int num3 = columnMapping[4];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			if (!(obj2 is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj2);
			}
		}
		int num4 = columnMapping[5];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.RefreshedTime = PropertyHelper.ConvertDataToDateTime(obj3);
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
			ObjectState objectState = ((!(obj is DBNull)) ? PropertyHelper.ConvertDataToObjectState(obj) : ((ObjectState)0));
			if (!PropertyHelper.AreValuesIdentical(_data.State, objectState))
			{
				_data.State = objectState;
				attributeMask |= AttributeMask.State;
			}
		}
		if (_data.AttributeHierarchyStorageID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.AttributeHierarchyStorageID;
		}
		int num3 = columnMapping[4];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			DateTime dateTime = ((obj2 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj2));
			if (!PropertyHelper.AreValuesIdentical(_data.ModifiedTime, dateTime))
			{
				_data.ModifiedTime = dateTime;
				attributeMask |= AttributeMask.ModifiedTime;
			}
		}
		int num4 = columnMapping[5];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			DateTime dateTime2 = ((obj3 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj3));
			if (!PropertyHelper.AreValuesIdentical(_data.RefreshedTime, dateTime2))
			{
				_data.RefreshedTime = dateTime2;
				attributeMask |= AttributeMask.RefreshedTime;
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
		_data.AttributeHierarchyStorageID.FixReferences(objectMap);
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
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		AttributeHierarchy attributeHierarchy = (AttributeHierarchy)otherBase;
		if (Parent == null != (attributeHierarchy.Parent == null))
		{
			throw new CompareSchemaException(this, attributeHierarchy, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != attributeHierarchy.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, attributeHierarchy, "Different parent types: expected {0}, got {1}", Parent.ClassName, attributeHierarchy.Parent.ClassName);
			}
			Parent.ComparePath(attributeHierarchy.Parent);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		AttributeHierarchy attributeHierarchy = (AttributeHierarchy)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != attributeHierarchy.ID)
		{
			throw new CompareSchemaException(this, attributeHierarchy, "Different object IDs: expected {0}, got {1}", base.ID, attributeHierarchy.ID);
		}
		_data.CompareData(attributeHierarchy._data, opts, this, attributeHierarchy);
		Annotations.Compare(attributeHierarchy.Annotations, opts);
		ExtendedMetadatas.Compare(attributeHierarchy.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<AttributeHierarchy ID={base.ID}>";
	}
}
