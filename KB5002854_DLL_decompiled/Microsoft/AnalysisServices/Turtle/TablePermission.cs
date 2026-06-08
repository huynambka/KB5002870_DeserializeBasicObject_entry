using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class TablePermission : MetadataObject, INamedObject
{
	private class Data
	{
		internal string FilterExpression;

		internal DateTime ModifiedTime;

		internal ObjectState State;

		internal string ErrorMessage;

		internal ParentLink<TablePermission, Role> RoleID;

		internal GenericObjectLink<TablePermission, Table> TableID;

		internal bool TableID_Changed;

		internal bool FilterExpression_Changed;

		internal Data(TablePermission owner)
		{
			RoleID = new ParentLink<TablePermission, Role>(owner, "RoleID", 1);
			TableID = new GenericObjectLink<TablePermission, Table>(owner, "TableID", 2);
		}

		internal void ClearChangedFlags()
		{
			TableID_Changed = false;
			FilterExpression_Changed = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			TableID.Compare(other.TableID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical_2262436(FilterExpression, other.FilterExpression))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong FilterExpression: expected {0}, got {1}", FilterExpression, other.FilterExpression);
			}
			if (!PropertyHelper.AreValuesIdentical(State, other.State))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong State: expected {0}, got {1}", State, other.State);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(ErrorMessage, other.ErrorMessage))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong ErrorMessage: expected {0}, got {1}", ErrorMessage, other.ErrorMessage);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			FilterExpression = other.FilterExpression;
			ModifiedTime = other.ModifiedTime;
			State = other.State;
			ErrorMessage = other.ErrorMessage;
			if (copyIds)
			{
				RoleID.CopyID(other.RoleID);
				TableID.CopyID(other.TableID);
			}
			TableID_Changed = other.TableID_Changed;
			FilterExpression_Changed = other.FilterExpression_Changed;
		}

		internal void MarkAllChanged()
		{
			TableID_Changed = true;
			FilterExpression_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		RoleID,
		TableID,
		FilterExpression,
		ModifiedTime,
		State,
		ErrorMessage
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		RoleID = 2,
		TableID = 4,
		FilterExpression = 8,
		ModifiedTime = 0x10,
		State = 0x20,
		ErrorMessage = 0x40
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
			mapping[1] = tbl.Columns.IndexOf("RoleID");
			mapping[2] = tbl.Columns.IndexOf("TableID");
			mapping[3] = tbl.Columns.IndexOf("FilterExpression");
			mapping[4] = tbl.Columns.IndexOf("ModifiedTime");
			mapping[5] = tbl.Columns.IndexOf("State");
			mapping[6] = tbl.Columns.IndexOf("ErrorMessage");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("RoleID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.RoleID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is Role);
			_data.RoleID.Object = (Role)value;
		}
	}

	public Role Role => (Role)Parent;

	public TablePermissionAnnotationCollection Annotations { get; private set; }

	public TablePermissionExtendedMetadataCollection ExtendedMetadatas { get; private set; }

	public string Name
	{
		get
		{
			if (Table == null)
			{
				return null;
			}
			return Table.Name;
		}
	}

	public Table Table
	{
		get
		{
			return _data.TableID.Object;
		}
		set
		{
			if (!_data.TableID.IsEqual(value))
			{
				EnsureDatabaseModelOperation();
				_data.TableID.Object = value;
				_data.TableID_Changed = true;
			}
		}
	}

	public string FilterExpression
	{
		get
		{
			return _data.FilterExpression;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.FilterExpression, value))
			{
				EnsureDatabaseModelOperation();
				_data.FilterExpression = value;
				_data.FilterExpression_Changed = true;
			}
		}
	}

	public DateTime ModifiedTime => _data.ModifiedTime;

	public ObjectState State => _data.State;

	public string ErrorMessage => _data.ErrorMessage;

	bool INamedObject.HasNameChanged => false;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.TablePermission;

	internal override string ClassName => "TablePermission";

	internal override bool IsModified
	{
		get
		{
			if (!_data.TableID_Changed)
			{
				return _data.FilterExpression_Changed;
			}
			return true;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public TablePermission()
	{
		_data = new Data(this);
		_data.FilterExpression = "";
		_data.State = PropertyHelper.ObjectStateDefaultFromXsd(1);
		_data.ErrorMessage = "";
		Annotations = new TablePermissionAnnotationCollection(this);
		ExtendedMetadatas = new TablePermissionExtendedMetadataCollection(this);
	}

	public TablePermission CloneSubTreeNoReferences()
	{
		TablePermission tablePermission = new TablePermission();
		tablePermission.CopyFrom(this);
		foreach (Annotation annotation in Annotations)
		{
			tablePermission.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			tablePermission.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return tablePermission;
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
	}

	internal override MetadataObject CloneData()
	{
		TablePermission tablePermission = new TablePermission();
		tablePermission.ID = base.ID;
		tablePermission._data.CopyData(_data, copyIds: true);
		return tablePermission;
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
	}

	internal void CopyFrom(TablePermission other)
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
		TablePermission tablePermission = (TablePermission)otherBase;
		base.ID = tablePermission.ID;
		base.IsNew = false;
		_data.CopyData(tablePermission._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Annotations.Update(tablePermission.Annotations, objectMap);
		ExtendedMetadatas.Update(tablePermission.ExtendedMetadatas, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		Annotations.UpdateNew(objectMap);
		ExtendedMetadatas.UpdateNew(objectMap);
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
		_data.RoleID.Load(row, columnMapping);
		_data.TableID.Load(row, columnMapping);
		int num2 = columnMapping[3];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.FilterExpression = PropertyHelper.ConvertDataToString(obj);
			}
		}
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
				_data.State = PropertyHelper.ConvertDataToObjectState(obj3);
			}
		}
		int num5 = columnMapping[6];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.ErrorMessage = PropertyHelper.ConvertDataToString(obj4);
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
		if (_data.TableID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.TableID;
		}
		int num2 = columnMapping[3];
		if (num2 != -1)
		{
			object obj = row[num2];
			string text = ((obj is DBNull) ? null : PropertyHelper.ConvertDataToString(obj));
			if (!PropertyHelper.AreValuesIdentical(_data.FilterExpression, text))
			{
				_data.FilterExpression = text;
				attributeMask |= AttributeMask.FilterExpression;
			}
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
			ObjectState objectState = ((!(obj3 is DBNull)) ? PropertyHelper.ConvertDataToObjectState(obj3) : ((ObjectState)0));
			if (!PropertyHelper.AreValuesIdentical(_data.State, objectState))
			{
				_data.State = objectState;
				attributeMask |= AttributeMask.State;
			}
		}
		int num5 = columnMapping[6];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			string text2 = ((obj4 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj4));
			if (!PropertyHelper.AreValuesIdentical(_data.ErrorMessage, text2))
			{
				_data.ErrorMessage = text2;
				attributeMask |= AttributeMask.ErrorMessage;
			}
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		_data.TableID.FixReferences(objectMap);
		if (postLoad)
		{
			_data.RoleID.FixReferences(objectMap);
			Parent = _data.RoleID.Object;
			if (Parent != null)
			{
				((Role)Parent).TablePermissions.Add(this);
			}
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
	}

	private XElement FormatCreateRequest(ScriptGenerationMode mode)
	{
		if (mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Regular && mode != ScriptGenerationMode.Upgrade)
		{
			Util.Oops("Unknown script generation mode {0}", mode);
		}
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Create, mode);
		if (_data.TableID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.TableID.AddToXml(xElement, mode);
		}
		if ((_data.FilterExpression_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 3, mode))
		{
			DDLUtil.AddProperty(xElement, "FilterExpression", PropertyHelper.ConvertStringToXml(_data.FilterExpression));
		}
		return xElement;
	}

	private XElement FormatAlterRequest()
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Alter);
		if (_data.TableID_Changed)
		{
			_data.TableID.AddToXml(xElement);
		}
		if (_data.FilterExpression_Changed)
		{
			DDLUtil.AddProperty(xElement, "FilterExpression", PropertyHelper.ConvertStringToXml(_data.FilterExpression));
		}
		return xElement;
	}

	internal override void CollectRequests(ScriptGenerationMode mode, RequestCollection requests)
	{
		if (mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Regular && mode != ScriptGenerationMode.Upgrade)
		{
			Util.Oops("Unknown script generation mode {0}", mode);
		}
		if (base.IsNew || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.TablePermission, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			requests.Add(new DDLRequest(DDLType.Alter, ObjectType.TablePermission, FormatAlterRequest()));
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.TablePermission, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		TablePermission tablePermission = (TablePermission)otherBase;
		if (Parent == null != (tablePermission.Parent == null))
		{
			throw new CompareSchemaException(this, tablePermission, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != tablePermission.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, tablePermission, "Different parent types: expected {0}, got {1}", Parent.ClassName, tablePermission.Parent.ClassName);
			}
			Parent.ComparePath(tablePermission.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)tablePermission).Name)
		{
			throw new CompareSchemaException(this, tablePermission, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)tablePermission).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		TablePermission tablePermission = (TablePermission)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != tablePermission.ID)
		{
			throw new CompareSchemaException(this, tablePermission, "Different object IDs: expected {0}, got {1}", base.ID, tablePermission.ID);
		}
		_data.CompareData(tablePermission._data, opts, this, tablePermission);
		Annotations.Compare(tablePermission.Annotations, opts);
		ExtendedMetadatas.Compare(tablePermission.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<TablePermission ID={base.ID} \"{Name}\">";
	}
}
