using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class RoleMembership : MetadataObject, INamedObject
{
	private class Data
	{
		internal string MemberName;

		internal string MemberID;

		internal string IdentityProvider;

		internal RoleMemberType MemberType;

		internal DateTime ModifiedTime;

		internal ParentLink<RoleMembership, Role> RoleID;

		internal bool MemberName_Changed;

		internal bool MemberID_Changed;

		internal bool IdentityProvider_Changed;

		internal bool MemberType_Changed;

		internal Data(RoleMembership owner)
		{
			RoleID = new ParentLink<RoleMembership, Role>(owner, "RoleID", 1);
		}

		internal void ClearChangedFlags()
		{
			MemberName_Changed = false;
			MemberID_Changed = false;
			IdentityProvider_Changed = false;
			MemberType_Changed = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical_2262436(MemberName, other.MemberName))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong MemberName: expected {0}, got {1}", MemberName, other.MemberName);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(MemberID, other.MemberID))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong MemberID: expected {0}, got {1}", MemberID, other.MemberID);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(IdentityProvider, other.IdentityProvider))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IdentityProvider: expected {0}, got {1}", IdentityProvider, other.IdentityProvider);
			}
			if (!PropertyHelper.AreValuesIdentical(MemberType, other.MemberType))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong MemberType: expected {0}, got {1}", MemberType, other.MemberType);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			MemberName = other.MemberName;
			MemberID = other.MemberID;
			IdentityProvider = other.IdentityProvider;
			MemberType = other.MemberType;
			ModifiedTime = other.ModifiedTime;
			if (copyIds)
			{
				RoleID.CopyID(other.RoleID);
			}
			MemberName_Changed = other.MemberName_Changed;
			MemberID_Changed = other.MemberID_Changed;
			IdentityProvider_Changed = other.IdentityProvider_Changed;
			MemberType_Changed = other.MemberType_Changed;
		}

		internal void MarkAllChanged()
		{
			MemberName_Changed = true;
			MemberID_Changed = true;
			IdentityProvider_Changed = true;
			MemberType_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		RoleID,
		MemberName,
		MemberID,
		IdentityProvider,
		MemberType,
		ModifiedTime
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		RoleID = 2,
		MemberName = 4,
		MemberID = 8,
		IdentityProvider = 0x10,
		MemberType = 0x20,
		ModifiedTime = 0x40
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
			mapping[2] = tbl.Columns.IndexOf("MemberName");
			mapping[3] = tbl.Columns.IndexOf("MemberID");
			mapping[4] = tbl.Columns.IndexOf("IdentityProvider");
			mapping[5] = tbl.Columns.IndexOf("MemberType");
			mapping[6] = tbl.Columns.IndexOf("ModifiedTime");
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

	public RoleMembershipAnnotationCollection Annotations { get; private set; }

	public RoleMembershipExtendedMetadataCollection ExtendedMetadatas { get; private set; }

	public string Name
	{
		get
		{
			string arg = (string.IsNullOrEmpty(MemberName) ? MemberID : MemberName);
			string arg2 = string.Empty;
			if (!string.IsNullOrEmpty(IdentityProvider))
			{
				arg2 = ((!IdentityProvider.Contains('#')) ? $"#{IdentityProvider}" : string.Format("#'{0}'", IdentityProvider.Replace("'", "''")));
			}
			return $"{arg}{arg2}";
		}
	}

	public string MemberName
	{
		get
		{
			return _data.MemberName;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.MemberName, value))
			{
				if (!base.IsNew)
				{
					throw new InvalidOperationException("Cannot modify read-only property 'MemberName' of object RoleMembership");
				}
				EnsureDatabaseModelOperation();
				_data.MemberName = value;
				_data.MemberName_Changed = true;
			}
		}
	}

	public string MemberID
	{
		get
		{
			return _data.MemberID;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.MemberID, value))
			{
				if (!base.IsNew)
				{
					throw new InvalidOperationException("Cannot modify read-only property 'MemberID' of object RoleMembership");
				}
				EnsureDatabaseModelOperation();
				_data.MemberID = value;
				_data.MemberID_Changed = true;
			}
		}
	}

	public string IdentityProvider
	{
		get
		{
			return _data.IdentityProvider;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.IdentityProvider, value))
			{
				if (!base.IsNew)
				{
					throw new InvalidOperationException("Cannot modify read-only property 'IdentityProvider' of object RoleMembership");
				}
				EnsureDatabaseModelOperation();
				_data.IdentityProvider = value;
				_data.IdentityProvider_Changed = true;
			}
		}
	}

	public RoleMemberType MemberType
	{
		get
		{
			return _data.MemberType;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.MemberType, value))
			{
				if (!base.IsNew)
				{
					throw new InvalidOperationException("Cannot modify read-only property 'MemberType' of object RoleMembership");
				}
				EnsureDatabaseModelOperation();
				_data.MemberType = value;
				_data.MemberType_Changed = true;
			}
		}
	}

	public DateTime ModifiedTime => _data.ModifiedTime;

	bool INamedObject.HasNameChanged => false;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.RoleMembership;

	internal override string ClassName => "RoleMembership";

	internal override bool IsModified
	{
		get
		{
			if (!_data.MemberName_Changed && !_data.MemberID_Changed && !_data.IdentityProvider_Changed)
			{
				return _data.MemberType_Changed;
			}
			return true;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public RoleMembership()
	{
		_data = new Data(this);
		_data.MemberName = "";
		_data.MemberID = "";
		_data.IdentityProvider = "";
		_data.MemberType = PropertyHelper.RoleMemberTypeDefaultFromXsd(1);
		Annotations = new RoleMembershipAnnotationCollection(this);
		ExtendedMetadatas = new RoleMembershipExtendedMetadataCollection(this);
	}

	public RoleMembership CloneSubTreeNoReferences()
	{
		RoleMembership roleMembership = new RoleMembership();
		roleMembership.CopyFrom(this);
		foreach (Annotation annotation in Annotations)
		{
			roleMembership.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			roleMembership.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return roleMembership;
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
		RoleMembership roleMembership = new RoleMembership();
		roleMembership.ID = base.ID;
		roleMembership._data.CopyData(_data, copyIds: true);
		return roleMembership;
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

	internal void CopyFrom(RoleMembership other)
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
		RoleMembership roleMembership = (RoleMembership)otherBase;
		base.ID = roleMembership.ID;
		base.IsNew = false;
		_data.CopyData(roleMembership._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Annotations.Update(roleMembership.Annotations, objectMap);
		ExtendedMetadatas.Update(roleMembership.ExtendedMetadatas, objectMap);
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
		int num2 = columnMapping[2];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.MemberName = PropertyHelper.ConvertDataToString(obj);
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			if (!(obj2 is DBNull))
			{
				_data.MemberID = PropertyHelper.ConvertDataToString(obj2);
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.IdentityProvider = PropertyHelper.ConvertDataToString(obj3);
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.MemberType = PropertyHelper.ConvertDataToRoleMemberType(obj4);
			}
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			if (!(obj5 is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj5);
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
			string text = ((obj is DBNull) ? null : PropertyHelper.ConvertDataToString(obj));
			if (!PropertyHelper.AreValuesIdentical(_data.MemberName, text))
			{
				_data.MemberName = text;
				attributeMask |= AttributeMask.MemberName;
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			string text2 = ((obj2 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj2));
			if (!PropertyHelper.AreValuesIdentical(_data.MemberID, text2))
			{
				_data.MemberID = text2;
				attributeMask |= AttributeMask.MemberID;
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			string text3 = ((obj3 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj3));
			if (!PropertyHelper.AreValuesIdentical(_data.IdentityProvider, text3))
			{
				_data.IdentityProvider = text3;
				attributeMask |= AttributeMask.IdentityProvider;
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			RoleMemberType roleMemberType = ((!(obj4 is DBNull)) ? PropertyHelper.ConvertDataToRoleMemberType(obj4) : ((RoleMemberType)0));
			if (!PropertyHelper.AreValuesIdentical(_data.MemberType, roleMemberType))
			{
				_data.MemberType = roleMemberType;
				attributeMask |= AttributeMask.MemberType;
			}
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			DateTime dateTime = ((obj5 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj5));
			if (!PropertyHelper.AreValuesIdentical(_data.ModifiedTime, dateTime))
			{
				_data.ModifiedTime = dateTime;
				attributeMask |= AttributeMask.ModifiedTime;
			}
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if (postLoad)
		{
			_data.RoleID.FixReferences(objectMap);
			Parent = _data.RoleID.Object;
			if (Parent != null)
			{
				((Role)Parent).RoleMemberships.Add(this);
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
		if ((_data.MemberName_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 2, mode))
		{
			DDLUtil.AddProperty(xElement, "MemberName", PropertyHelper.ConvertStringToXml(_data.MemberName));
		}
		if ((_data.MemberID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 3, mode))
		{
			DDLUtil.AddProperty(xElement, "MemberID", PropertyHelper.ConvertStringToXml(_data.MemberID));
		}
		if ((_data.IdentityProvider_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 4, mode))
		{
			DDLUtil.AddProperty(xElement, "IdentityProvider", PropertyHelper.ConvertStringToXml(_data.IdentityProvider));
		}
		if ((_data.MemberType_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 5, mode))
		{
			DDLUtil.AddProperty(xElement, "MemberType", PropertyHelper.ConvertRoleMemberTypeToXml(_data.MemberType));
		}
		return xElement;
	}

	private XElement FormatAlterRequest()
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Alter);
		if (_data.MemberName_Changed)
		{
			Util.Oops("read-only attribute was modified");
		}
		if (_data.MemberID_Changed)
		{
			Util.Oops("read-only attribute was modified");
		}
		if (_data.IdentityProvider_Changed)
		{
			Util.Oops("read-only attribute was modified");
		}
		if (_data.MemberType_Changed)
		{
			Util.Oops("read-only attribute was modified");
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.RoleMembership, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			requests.Add(new DDLRequest(DDLType.Alter, ObjectType.RoleMembership, FormatAlterRequest()));
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.RoleMembership, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		RoleMembership roleMembership = (RoleMembership)otherBase;
		if (Parent == null != (roleMembership.Parent == null))
		{
			throw new CompareSchemaException(this, roleMembership, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != roleMembership.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, roleMembership, "Different parent types: expected {0}, got {1}", Parent.ClassName, roleMembership.Parent.ClassName);
			}
			Parent.ComparePath(roleMembership.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)roleMembership).Name)
		{
			throw new CompareSchemaException(this, roleMembership, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)roleMembership).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		RoleMembership roleMembership = (RoleMembership)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != roleMembership.ID)
		{
			throw new CompareSchemaException(this, roleMembership, "Different object IDs: expected {0}, got {1}", base.ID, roleMembership.ID);
		}
		_data.CompareData(roleMembership._data, opts, this, roleMembership);
		Annotations.Compare(roleMembership.Annotations, opts);
		ExtendedMetadatas.Compare(roleMembership.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<RoleMembership ID={base.ID} \"{Name}\">";
	}
}
