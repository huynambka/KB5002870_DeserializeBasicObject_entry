using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class DataSource : MetadataObject, INamedObject, IRenameObject
{
	private class Data
	{
		internal string Name;

		internal string Description;

		internal DataSourceType Type;

		internal string ConnectionString;

		internal ImpersonationMode ImpersonationMode;

		internal string Account;

		internal string Password;

		internal int MaxConnections;

		internal DatasourceIsolation Isolation;

		internal int Timeout;

		internal string Provider;

		internal DateTime ModifiedTime;

		internal ParentLink<DataSource, Model> ModelID;

		internal bool Name_Changed;

		internal bool Description_Changed;

		internal bool Type_Changed;

		internal bool ConnectionString_Changed;

		internal bool ImpersonationMode_Changed;

		internal bool Account_Changed;

		internal bool Password_Changed;

		internal bool MaxConnections_Changed;

		internal bool Isolation_Changed;

		internal bool Timeout_Changed;

		internal bool Provider_Changed;

		internal bool Name_ChangedThroughRenameAPI;

		internal Data(DataSource owner)
		{
			ModelID = new ParentLink<DataSource, Model>(owner, "ModelID", 1);
		}

		internal void ClearChangedFlags()
		{
			Name_Changed = false;
			Description_Changed = false;
			Type_Changed = false;
			ConnectionString_Changed = false;
			ImpersonationMode_Changed = false;
			Account_Changed = false;
			Password_Changed = false;
			MaxConnections_Changed = false;
			Isolation_Changed = false;
			Timeout_Changed = false;
			Provider_Changed = false;
			Name_ChangedThroughRenameAPI = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical_2262436(Name, other.Name))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Name: expected {0}, got {1}", Name, other.Name);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(Description, other.Description))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Description: expected {0}, got {1}", Description, other.Description);
			}
			if (!PropertyHelper.AreValuesIdentical(Type, other.Type))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Type: expected {0}, got {1}", Type, other.Type);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(ConnectionString, other.ConnectionString))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong ConnectionString: expected {0}, got {1}", ConnectionString, other.ConnectionString);
			}
			if (!PropertyHelper.AreValuesIdentical(ImpersonationMode, other.ImpersonationMode))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong ImpersonationMode: expected {0}, got {1}", ImpersonationMode, other.ImpersonationMode);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(Account, other.Account))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Account: expected {0}, got {1}", Account, other.Account);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(Password, other.Password))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Password: expected {0}, got {1}", Password, other.Password);
			}
			if (!PropertyHelper.AreValuesIdentical(MaxConnections, other.MaxConnections))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong MaxConnections: expected {0}, got {1}", MaxConnections, other.MaxConnections);
			}
			if (!PropertyHelper.AreValuesIdentical(Isolation, other.Isolation))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Isolation: expected {0}, got {1}", Isolation, other.Isolation);
			}
			if (!PropertyHelper.AreValuesIdentical(Timeout, other.Timeout))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Timeout: expected {0}, got {1}", Timeout, other.Timeout);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(Provider, other.Provider))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Provider: expected {0}, got {1}", Provider, other.Provider);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			Description = other.Description;
			Type = other.Type;
			ConnectionString = other.ConnectionString;
			ImpersonationMode = other.ImpersonationMode;
			Account = other.Account;
			Password = other.Password;
			MaxConnections = other.MaxConnections;
			Isolation = other.Isolation;
			Timeout = other.Timeout;
			Provider = other.Provider;
			ModifiedTime = other.ModifiedTime;
			if (copyIds)
			{
				ModelID.CopyID(other.ModelID);
			}
			Name_Changed = other.Name_Changed;
			Description_Changed = other.Description_Changed;
			Type_Changed = other.Type_Changed;
			ConnectionString_Changed = other.ConnectionString_Changed;
			ImpersonationMode_Changed = other.ImpersonationMode_Changed;
			Account_Changed = other.Account_Changed;
			Password_Changed = other.Password_Changed;
			MaxConnections_Changed = other.MaxConnections_Changed;
			Isolation_Changed = other.Isolation_Changed;
			Timeout_Changed = other.Timeout_Changed;
			Provider_Changed = other.Provider_Changed;
			Name_ChangedThroughRenameAPI = other.Name_ChangedThroughRenameAPI;
		}

		internal void MarkAllChanged()
		{
			Name_Changed = true;
			Description_Changed = true;
			Type_Changed = true;
			ConnectionString_Changed = true;
			ImpersonationMode_Changed = true;
			Account_Changed = true;
			Password_Changed = true;
			MaxConnections_Changed = true;
			Isolation_Changed = true;
			Timeout_Changed = true;
			Provider_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		ModelID,
		Name,
		Description,
		Type,
		ConnectionString,
		ImpersonationMode,
		Account,
		Password,
		MaxConnections,
		Isolation,
		Timeout,
		Provider,
		ModifiedTime
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		ModelID = 2,
		Name = 4,
		Description = 8,
		Type = 0x10,
		ConnectionString = 0x20,
		ImpersonationMode = 0x40,
		Account = 0x80,
		Password = 0x100,
		MaxConnections = 0x200,
		Isolation = 0x400,
		Timeout = 0x800,
		Provider = 0x1000,
		ModifiedTime = 0x2000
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
			mapping = new int[14];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("ModelID");
			mapping[2] = tbl.Columns.IndexOf("Name");
			mapping[3] = tbl.Columns.IndexOf("Description");
			mapping[4] = tbl.Columns.IndexOf("Type");
			mapping[5] = tbl.Columns.IndexOf("ConnectionString");
			mapping[6] = tbl.Columns.IndexOf("ImpersonationMode");
			mapping[7] = tbl.Columns.IndexOf("Account");
			mapping[8] = tbl.Columns.IndexOf("Password");
			mapping[9] = tbl.Columns.IndexOf("MaxConnections");
			mapping[10] = tbl.Columns.IndexOf("Isolation");
			mapping[11] = tbl.Columns.IndexOf("Timeout");
			mapping[12] = tbl.Columns.IndexOf("Provider");
			mapping[13] = tbl.Columns.IndexOf("ModifiedTime");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("ModelID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.ModelID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is Model);
			_data.ModelID.Object = (Model)value;
		}
	}

	public Model Model => (Model)Parent;

	public DataSourceAnnotationCollection Annotations { get; private set; }

	public DataSourceExtendedMetadataCollection ExtendedMetadatas { get; private set; }

	public string Name
	{
		get
		{
			return _data.Name;
		}
		set
		{
			if (Parent != null)
			{
				((Model)Parent).DataSources.OnRename(this, value);
			}
			if (!PropertyHelper.AreValuesIdentical(_data.Name, value))
			{
				EnsureDatabaseModelOperation();
				_data.Name = value;
				_data.Name_Changed = true;
			}
		}
	}

	public string Description
	{
		get
		{
			return _data.Description;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Description, value))
			{
				EnsureDatabaseModelOperation();
				_data.Description = value;
				_data.Description_Changed = true;
			}
		}
	}

	public DataSourceType Type
	{
		get
		{
			return _data.Type;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Type, value))
			{
				if (!base.IsNew)
				{
					throw new InvalidOperationException("Cannot modify read-only property 'Type' of object DataSource");
				}
				EnsureDatabaseModelOperation();
				_data.Type = value;
				_data.Type_Changed = true;
			}
		}
	}

	public string ConnectionString
	{
		get
		{
			return _data.ConnectionString;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.ConnectionString, value))
			{
				EnsureDatabaseModelOperation();
				_data.ConnectionString = value;
				_data.ConnectionString_Changed = true;
			}
		}
	}

	public ImpersonationMode ImpersonationMode
	{
		get
		{
			return _data.ImpersonationMode;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.ImpersonationMode, value))
			{
				EnsureDatabaseModelOperation();
				_data.ImpersonationMode = value;
				_data.ImpersonationMode_Changed = true;
			}
		}
	}

	public string Account
	{
		get
		{
			return _data.Account;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Account, value))
			{
				EnsureDatabaseModelOperation();
				_data.Account = value;
				_data.Account_Changed = true;
			}
		}
	}

	public string Password
	{
		get
		{
			return _data.Password;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Password, value))
			{
				EnsureDatabaseModelOperation();
				_data.Password = value;
				_data.Password_Changed = true;
			}
		}
	}

	public int MaxConnections
	{
		get
		{
			return _data.MaxConnections;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.MaxConnections, value))
			{
				EnsureDatabaseModelOperation();
				_data.MaxConnections = value;
				_data.MaxConnections_Changed = true;
			}
		}
	}

	public DatasourceIsolation Isolation
	{
		get
		{
			return _data.Isolation;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Isolation, value))
			{
				EnsureDatabaseModelOperation();
				_data.Isolation = value;
				_data.Isolation_Changed = true;
			}
		}
	}

	public int Timeout
	{
		get
		{
			return _data.Timeout;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Timeout, value))
			{
				EnsureDatabaseModelOperation();
				_data.Timeout = value;
				_data.Timeout_Changed = true;
			}
		}
	}

	public string Provider
	{
		get
		{
			return _data.Provider;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Provider, value))
			{
				EnsureDatabaseModelOperation();
				_data.Provider = value;
				_data.Provider_Changed = true;
			}
		}
	}

	public DateTime ModifiedTime => _data.ModifiedTime;

	bool INamedObject.HasNameChanged => _data.Name_Changed;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.DataSource;

	internal override string ClassName => "DataSource";

	internal override bool IsModified
	{
		get
		{
			if (!_data.Name_Changed && !_data.Description_Changed && !_data.Type_Changed && !_data.ConnectionString_Changed && !_data.ImpersonationMode_Changed && !_data.Account_Changed && !_data.Password_Changed && !_data.MaxConnections_Changed && !_data.Isolation_Changed && !_data.Timeout_Changed)
			{
				return _data.Provider_Changed;
			}
			return true;
		}
	}

	private bool IsOnlyRenamed
	{
		get
		{
			if (_data.Name_Changed && _data.Name_ChangedThroughRenameAPI && !_data.Description_Changed && !_data.Type_Changed && !_data.ConnectionString_Changed && !_data.ImpersonationMode_Changed && !_data.Account_Changed && !_data.Password_Changed && !_data.MaxConnections_Changed && !_data.Isolation_Changed && !_data.Timeout_Changed)
			{
				return !_data.Provider_Changed;
			}
			return false;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public DataSource()
	{
		_data = new Data(this);
		_data.Name = "";
		_data.Description = "";
		_data.Type = PropertyHelper.DataSourceTypeDefaultFromXsd(1);
		_data.ConnectionString = "";
		_data.ImpersonationMode = PropertyHelper.ImpersonationModeDefaultFromXsd(1);
		_data.Account = "";
		_data.Password = "";
		_data.MaxConnections = PropertyHelper.Int32DefaultFromXsd(10);
		_data.Isolation = PropertyHelper.DatasourceIsolationDefaultFromXsd(1);
		_data.Provider = "";
		Annotations = new DataSourceAnnotationCollection(this);
		ExtendedMetadatas = new DataSourceExtendedMetadataCollection(this);
	}

	public DataSource CloneSubTreeNoReferences()
	{
		DataSource dataSource = new DataSource();
		dataSource.CopyFrom(this);
		foreach (Annotation annotation in Annotations)
		{
			dataSource.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			dataSource.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		return dataSource;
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
		DataSource dataSource = new DataSource();
		dataSource.ID = base.ID;
		dataSource._data.CopyData(_data, copyIds: true);
		return dataSource;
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

	internal void CopyFrom(DataSource other)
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
		DataSource dataSource = (DataSource)otherBase;
		base.ID = dataSource.ID;
		base.IsNew = false;
		_data.CopyData(dataSource._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Annotations.Update(dataSource.Annotations, objectMap);
		ExtendedMetadatas.Update(dataSource.ExtendedMetadatas, objectMap);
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
		_data.ModelID.Load(row, columnMapping);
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
				_data.Description = PropertyHelper.ConvertDataToString(obj2);
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.Type = PropertyHelper.ConvertDataToDataSourceType(obj3);
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.ConnectionString = PropertyHelper.ConvertDataToString(obj4);
			}
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			if (!(obj5 is DBNull))
			{
				_data.ImpersonationMode = PropertyHelper.ConvertDataToImpersonationMode(obj5);
			}
		}
		int num7 = columnMapping[7];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			if (!(obj6 is DBNull))
			{
				_data.Account = PropertyHelper.ConvertDataToString(obj6);
			}
		}
		int num8 = columnMapping[8];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			if (!(obj7 is DBNull))
			{
				_data.Password = PropertyHelper.ConvertDataToString(obj7);
			}
		}
		int num9 = columnMapping[9];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			if (!(obj8 is DBNull))
			{
				_data.MaxConnections = PropertyHelper.ConvertDataToInt32(obj8);
			}
		}
		int num10 = columnMapping[10];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			if (!(obj9 is DBNull))
			{
				_data.Isolation = PropertyHelper.ConvertDataToDatasourceIsolation(obj9);
			}
		}
		int num11 = columnMapping[11];
		if (num11 != -1)
		{
			object obj10 = row[num11];
			if (!(obj10 is DBNull))
			{
				_data.Timeout = PropertyHelper.ConvertDataToInt32(obj10);
			}
		}
		int num12 = columnMapping[12];
		if (num12 != -1)
		{
			object obj11 = row[num12];
			if (!(obj11 is DBNull))
			{
				_data.Provider = PropertyHelper.ConvertDataToString(obj11);
			}
		}
		int num13 = columnMapping[13];
		if (num13 != -1)
		{
			object obj12 = row[num13];
			if (!(obj12 is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj12);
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
			string text2 = ((obj2 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj2));
			if (!PropertyHelper.AreValuesIdentical(_data.Description, text2))
			{
				_data.Description = text2;
				attributeMask |= AttributeMask.Description;
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			DataSourceType dataSourceType = ((!(obj3 is DBNull)) ? PropertyHelper.ConvertDataToDataSourceType(obj3) : ((DataSourceType)0));
			if (!PropertyHelper.AreValuesIdentical(_data.Type, dataSourceType))
			{
				_data.Type = dataSourceType;
				attributeMask |= AttributeMask.Type;
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			string text3 = ((obj4 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj4));
			if (!PropertyHelper.AreValuesIdentical(_data.ConnectionString, text3))
			{
				_data.ConnectionString = text3;
				attributeMask |= AttributeMask.ConnectionString;
			}
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			ImpersonationMode impersonationMode = ((!(obj5 is DBNull)) ? PropertyHelper.ConvertDataToImpersonationMode(obj5) : ((ImpersonationMode)0));
			if (!PropertyHelper.AreValuesIdentical(_data.ImpersonationMode, impersonationMode))
			{
				_data.ImpersonationMode = impersonationMode;
				attributeMask |= AttributeMask.ImpersonationMode;
			}
		}
		int num7 = columnMapping[7];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			string text4 = ((obj6 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj6));
			if (!PropertyHelper.AreValuesIdentical(_data.Account, text4))
			{
				_data.Account = text4;
				attributeMask |= AttributeMask.Account;
			}
		}
		int num8 = columnMapping[8];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			string text5 = ((obj7 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj7));
			if (!PropertyHelper.AreValuesIdentical(_data.Password, text5))
			{
				_data.Password = text5;
				attributeMask |= AttributeMask.Password;
			}
		}
		int num9 = columnMapping[9];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			int num10 = ((!(obj8 is DBNull)) ? PropertyHelper.ConvertDataToInt32(obj8) : 0);
			if (!PropertyHelper.AreValuesIdentical(_data.MaxConnections, num10))
			{
				_data.MaxConnections = num10;
				attributeMask |= AttributeMask.MaxConnections;
			}
		}
		int num11 = columnMapping[10];
		if (num11 != -1)
		{
			object obj9 = row[num11];
			DatasourceIsolation datasourceIsolation = ((!(obj9 is DBNull)) ? PropertyHelper.ConvertDataToDatasourceIsolation(obj9) : ((DatasourceIsolation)0));
			if (!PropertyHelper.AreValuesIdentical(_data.Isolation, datasourceIsolation))
			{
				_data.Isolation = datasourceIsolation;
				attributeMask |= AttributeMask.Isolation;
			}
		}
		int num12 = columnMapping[11];
		if (num12 != -1)
		{
			object obj10 = row[num12];
			int num13 = ((!(obj10 is DBNull)) ? PropertyHelper.ConvertDataToInt32(obj10) : 0);
			if (!PropertyHelper.AreValuesIdentical(_data.Timeout, num13))
			{
				_data.Timeout = num13;
				attributeMask |= AttributeMask.Timeout;
			}
		}
		int num14 = columnMapping[12];
		if (num14 != -1)
		{
			object obj11 = row[num14];
			string text6 = ((obj11 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj11));
			if (!PropertyHelper.AreValuesIdentical(_data.Provider, text6))
			{
				_data.Provider = text6;
				attributeMask |= AttributeMask.Provider;
			}
		}
		int num15 = columnMapping[13];
		if (num15 != -1)
		{
			object obj12 = row[num15];
			DateTime dateTime = ((obj12 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj12));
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
			_data.ModelID.FixReferences(objectMap);
			Parent = _data.ModelID.Object;
			if (Parent != null)
			{
				((Model)Parent).DataSources.Add(this);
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
		if ((_data.Name_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 2, mode))
		{
			DDLUtil.AddProperty(xElement, "Name", PropertyHelper.ConvertStringToXml(_data.Name));
		}
		if ((_data.Description_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 3, mode))
		{
			DDLUtil.AddProperty(xElement, "Description", PropertyHelper.ConvertStringToXml(_data.Description));
		}
		if ((_data.Type_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 4, mode))
		{
			DDLUtil.AddProperty(xElement, "Type", PropertyHelper.ConvertDataSourceTypeToXml(_data.Type));
		}
		if ((_data.ConnectionString_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 5, mode))
		{
			DDLUtil.AddProperty(xElement, "ConnectionString", PropertyHelper.ConvertStringToXml(_data.ConnectionString));
		}
		if ((_data.ImpersonationMode_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 6, mode))
		{
			DDLUtil.AddProperty(xElement, "ImpersonationMode", PropertyHelper.ConvertImpersonationModeToXml(_data.ImpersonationMode));
		}
		if ((_data.Account_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 7, mode))
		{
			DDLUtil.AddProperty(xElement, "Account", PropertyHelper.ConvertStringToXml(_data.Account));
		}
		if ((_data.Password_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 8, mode))
		{
			DDLUtil.AddProperty(xElement, "Password", PropertyHelper.ConvertStringToXml(_data.Password));
		}
		if ((_data.MaxConnections_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 9, mode))
		{
			DDLUtil.AddProperty(xElement, "MaxConnections", PropertyHelper.ConvertInt32ToXml(_data.MaxConnections));
		}
		if ((_data.Isolation_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 10, mode))
		{
			DDLUtil.AddProperty(xElement, "Isolation", PropertyHelper.ConvertDatasourceIsolationToXml(_data.Isolation));
		}
		if ((_data.Timeout_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 11, mode))
		{
			DDLUtil.AddProperty(xElement, "Timeout", PropertyHelper.ConvertInt32ToXml(_data.Timeout));
		}
		if ((_data.Provider_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 12, mode))
		{
			DDLUtil.AddProperty(xElement, "Provider", PropertyHelper.ConvertStringToXml(_data.Provider));
		}
		return xElement;
	}

	private XElement FormatRenameRequest()
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Rename);
		DDLUtil.AddProperty(xElement, "Name", PropertyHelper.ConvertStringToXml(_data.Name));
		return xElement;
	}

	private XElement FormatAlterRequest()
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Alter);
		if (_data.Name_Changed && !_data.Name_ChangedThroughRenameAPI)
		{
			DDLUtil.AddProperty(xElement, "Name", PropertyHelper.ConvertStringToXml(_data.Name));
		}
		if (_data.Description_Changed)
		{
			DDLUtil.AddProperty(xElement, "Description", PropertyHelper.ConvertStringToXml(_data.Description));
		}
		if (_data.Type_Changed)
		{
			Util.Oops("read-only attribute was modified");
		}
		if (_data.ConnectionString_Changed)
		{
			DDLUtil.AddProperty(xElement, "ConnectionString", PropertyHelper.ConvertStringToXml(_data.ConnectionString));
		}
		if (_data.ImpersonationMode_Changed)
		{
			DDLUtil.AddProperty(xElement, "ImpersonationMode", PropertyHelper.ConvertImpersonationModeToXml(_data.ImpersonationMode));
		}
		if (_data.Account_Changed)
		{
			DDLUtil.AddProperty(xElement, "Account", PropertyHelper.ConvertStringToXml(_data.Account));
		}
		if (_data.Password_Changed)
		{
			DDLUtil.AddProperty(xElement, "Password", PropertyHelper.ConvertStringToXml(_data.Password));
		}
		if (_data.MaxConnections_Changed)
		{
			DDLUtil.AddProperty(xElement, "MaxConnections", PropertyHelper.ConvertInt32ToXml(_data.MaxConnections));
		}
		if (_data.Isolation_Changed)
		{
			DDLUtil.AddProperty(xElement, "Isolation", PropertyHelper.ConvertDatasourceIsolationToXml(_data.Isolation));
		}
		if (_data.Timeout_Changed)
		{
			DDLUtil.AddProperty(xElement, "Timeout", PropertyHelper.ConvertInt32ToXml(_data.Timeout));
		}
		if (_data.Provider_Changed)
		{
			DDLUtil.AddProperty(xElement, "Provider", PropertyHelper.ConvertStringToXml(_data.Provider));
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
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.DataSource, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			if (_data.Name_ChangedThroughRenameAPI)
			{
				requests.Add(new DDLRequest(DDLType.Rename, ObjectType.DataSource, FormatRenameRequest()));
			}
			if (!IsOnlyRenamed)
			{
				if (!Server.DisableValidation && _data.Name_ChangedThroughRenameAPI)
				{
					throw new OopsException("Can't combine Rename request with other changes. Need to call Update before and after calling Rename.");
				}
				if (mode != ScriptGenerationMode.Upgrade)
				{
					requests.Add(new DDLRequest(DDLType.Alter, ObjectType.DataSource, FormatAlterRequest()));
				}
				else
				{
					requests.Add(new DDLRequest(DDLType.Create, ObjectType.DataSource, FormatAlterRequest()));
				}
			}
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.DataSource, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	protected override void AddOOLBindingProperties(XElement row, Dictionary<string, object> propValues)
	{
		int num = 0;
		if (propValues.TryGetValue("ConnectionString", out var value))
		{
			DDLUtil.AddProperty(row, "ConnectionString", PropertyHelper.ConvertStringToXml((string)value));
			num++;
		}
		if (propValues.TryGetValue("ImpersonationMode", out var value2))
		{
			DDLUtil.AddProperty(row, "ImpersonationMode", PropertyHelper.ConvertImpersonationModeToXml((ImpersonationMode)value2));
			num++;
		}
		if (propValues.TryGetValue("Account", out var value3))
		{
			DDLUtil.AddProperty(row, "Account", PropertyHelper.ConvertStringToXml((string)value3));
			num++;
		}
		if (propValues.TryGetValue("Password", out var value4))
		{
			DDLUtil.AddProperty(row, "Password", PropertyHelper.ConvertStringToXml((string)value4));
			num++;
		}
		if (propValues.TryGetValue("MaxConnections", out var value5))
		{
			DDLUtil.AddProperty(row, "MaxConnections", PropertyHelper.ConvertInt32ToXml((int)value5));
			num++;
		}
		if (propValues.TryGetValue("Isolation", out var value6))
		{
			DDLUtil.AddProperty(row, "Isolation", PropertyHelper.ConvertDatasourceIsolationToXml((DatasourceIsolation)value6));
			num++;
		}
		if (propValues.TryGetValue("Timeout", out var value7))
		{
			DDLUtil.AddProperty(row, "Timeout", PropertyHelper.ConvertInt32ToXml((int)value7));
			num++;
		}
		if (propValues.TryGetValue("Provider", out var value8))
		{
			DDLUtil.AddProperty(row, "Provider", PropertyHelper.ConvertStringToXml((string)value8));
			num++;
		}
		if (num != propValues.Count)
		{
			throw new Exception("Not all specified out-of-line properties were used, it means you tried to override a property which can't be overridden.");
		}
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		DataSource dataSource = (DataSource)otherBase;
		if (Parent == null != (dataSource.Parent == null))
		{
			throw new CompareSchemaException(this, dataSource, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != dataSource.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, dataSource, "Different parent types: expected {0}, got {1}", Parent.ClassName, dataSource.Parent.ClassName);
			}
			Parent.ComparePath(dataSource.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)dataSource).Name)
		{
			throw new CompareSchemaException(this, dataSource, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)dataSource).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		DataSource dataSource = (DataSource)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != dataSource.ID)
		{
			throw new CompareSchemaException(this, dataSource, "Different object IDs: expected {0}, got {1}", base.ID, dataSource.ID);
		}
		_data.CompareData(dataSource._data, opts, this, dataSource);
		Annotations.Compare(dataSource.Annotations, opts);
		ExtendedMetadatas.Compare(dataSource.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<DataSource ID={base.ID} \"{Name}\">";
	}

	public void Rename(string newName)
	{
		if (!Server.DisableValidation && base.Database.HasRequestsPending)
		{
			throw new OopsException("There should be no pending changes before calling Rename. Please call Server.Update to send any pending changes to server before calling Rename");
		}
		Name = newName;
		_data.Name_ChangedThroughRenameAPI = true;
	}
}
