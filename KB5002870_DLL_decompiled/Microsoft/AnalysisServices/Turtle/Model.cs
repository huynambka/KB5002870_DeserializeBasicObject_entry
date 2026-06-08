using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class Model : MetadataObject, INamedObject, IRenameObject
{
	private class Data
	{
		internal string Name;

		internal string Description;

		internal string StorageLocation;

		internal ModeType DefaultMode;

		internal DataViewType DefaultDataView;

		internal string Culture;

		internal string Collation;

		internal DateTime ModifiedTime;

		internal DateTime StructureModifiedTime;

		internal bool Name_Changed;

		internal bool Description_Changed;

		internal bool StorageLocation_Changed;

		internal bool DefaultMode_Changed;

		internal bool DefaultDataView_Changed;

		internal bool Culture_Changed;

		internal bool Collation_Changed;

		internal bool Name_ChangedThroughRenameAPI;

		internal Data(Model owner)
		{
		}

		internal void ClearChangedFlags()
		{
			Name_Changed = false;
			Description_Changed = false;
			StorageLocation_Changed = false;
			DefaultMode_Changed = false;
			DefaultDataView_Changed = false;
			Culture_Changed = false;
			Collation_Changed = false;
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
			if (!PropertyHelper.AreValuesIdentical_2262436(StorageLocation, other.StorageLocation))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong StorageLocation: expected {0}, got {1}", StorageLocation, other.StorageLocation);
			}
			if (!PropertyHelper.AreValuesIdentical(DefaultMode, other.DefaultMode))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DefaultMode: expected {0}, got {1}", DefaultMode, other.DefaultMode);
			}
			if (!PropertyHelper.AreValuesIdentical(DefaultDataView, other.DefaultDataView))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DefaultDataView: expected {0}, got {1}", DefaultDataView, other.DefaultDataView);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(Culture, other.Culture))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Culture: expected {0}, got {1}", Culture, other.Culture);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(Collation, other.Collation))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Collation: expected {0}, got {1}", Collation, other.Collation);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			Name = other.Name;
			Description = other.Description;
			StorageLocation = other.StorageLocation;
			DefaultMode = other.DefaultMode;
			DefaultDataView = other.DefaultDataView;
			Culture = other.Culture;
			Collation = other.Collation;
			ModifiedTime = other.ModifiedTime;
			StructureModifiedTime = other.StructureModifiedTime;
			Name_Changed = other.Name_Changed;
			Description_Changed = other.Description_Changed;
			StorageLocation_Changed = other.StorageLocation_Changed;
			DefaultMode_Changed = other.DefaultMode_Changed;
			DefaultDataView_Changed = other.DefaultDataView_Changed;
			Culture_Changed = other.Culture_Changed;
			Collation_Changed = other.Collation_Changed;
			Name_ChangedThroughRenameAPI = other.Name_ChangedThroughRenameAPI;
		}

		internal void MarkAllChanged()
		{
			Name_Changed = true;
			Description_Changed = true;
			StorageLocation_Changed = true;
			DefaultMode_Changed = true;
			DefaultDataView_Changed = true;
			Culture_Changed = true;
			Collation_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		Name,
		Description,
		StorageLocation,
		DefaultMode,
		DefaultDataView,
		Culture,
		Collation,
		ModifiedTime,
		StructureModifiedTime
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		Name = 2,
		Description = 4,
		StorageLocation = 8,
		DefaultMode = 0x10,
		DefaultDataView = 0x20,
		Culture = 0x40,
		Collation = 0x80,
		ModifiedTime = 0x100,
		StructureModifiedTime = 0x200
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
			mapping[1] = tbl.Columns.IndexOf("Name");
			mapping[2] = tbl.Columns.IndexOf("Description");
			mapping[3] = tbl.Columns.IndexOf("StorageLocation");
			mapping[4] = tbl.Columns.IndexOf("DefaultMode");
			mapping[5] = tbl.Columns.IndexOf("DefaultDataView");
			mapping[6] = tbl.Columns.IndexOf("Culture");
			mapping[7] = tbl.Columns.IndexOf("Collation");
			mapping[8] = tbl.Columns.IndexOf("ModifiedTime");
			mapping[9] = tbl.Columns.IndexOf("StructureModifiedTime");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = -1;
		}
	}

	private Data _data;

	public new Database Database { get; internal set; }

	public override MetadataObject Parent
	{
		get
		{
			return null;
		}
		internal set
		{
			throw new OopsException("Attempt to set Model's parent");
		}
	}

	public ModelTableCollection Tables { get; private set; }

	public ModelRelationshipCollection Relationships { get; private set; }

	public ModelDataSourceCollection DataSources { get; private set; }

	public ModelPerspectiveCollection Perspectives { get; private set; }

	public ModelCultureCollection Cultures { get; private set; }

	public ModelRoleCollection Roles { get; private set; }

	public ModelAnnotationCollection Annotations { get; private set; }

	public ModelExtendedMetadataCollection ExtendedMetadatas { get; private set; }

	public string Name
	{
		get
		{
			return _data.Name;
		}
		set
		{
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

	public string StorageLocation
	{
		get
		{
			return _data.StorageLocation;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.StorageLocation, value))
			{
				EnsureDatabaseModelOperation();
				_data.StorageLocation = value;
				_data.StorageLocation_Changed = true;
			}
		}
	}

	public ModeType DefaultMode
	{
		get
		{
			return _data.DefaultMode;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.DefaultMode, value))
			{
				EnsureDatabaseModelOperation();
				_data.DefaultMode = value;
				_data.DefaultMode_Changed = true;
			}
		}
	}

	public DataViewType DefaultDataView
	{
		get
		{
			return _data.DefaultDataView;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.DefaultDataView, value))
			{
				EnsureDatabaseModelOperation();
				_data.DefaultDataView = value;
				_data.DefaultDataView_Changed = true;
			}
		}
	}

	public string Culture
	{
		get
		{
			return _data.Culture;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Culture, value))
			{
				EnsureDatabaseModelOperation();
				_data.Culture = value;
				_data.Culture_Changed = true;
			}
		}
	}

	public string Collation
	{
		get
		{
			return _data.Collation;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Collation, value))
			{
				EnsureDatabaseModelOperation();
				_data.Collation = value;
				_data.Collation_Changed = true;
			}
		}
	}

	public DateTime ModifiedTime => _data.ModifiedTime;

	public DateTime StructureModifiedTime => _data.StructureModifiedTime;

	bool INamedObject.HasNameChanged => _data.Name_Changed;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.Model;

	internal override string ClassName => "Model";

	internal override bool IsModified
	{
		get
		{
			if (!_data.Name_Changed && !_data.Description_Changed && !_data.StorageLocation_Changed && !_data.DefaultMode_Changed && !_data.DefaultDataView_Changed && !_data.Culture_Changed)
			{
				return _data.Collation_Changed;
			}
			return true;
		}
	}

	private bool IsOnlyRenamed
	{
		get
		{
			if (_data.Name_Changed && _data.Name_ChangedThroughRenameAPI && !_data.Description_Changed && !_data.StorageLocation_Changed && !_data.DefaultMode_Changed && !_data.DefaultDataView_Changed && !_data.Culture_Changed)
			{
				return !_data.Collation_Changed;
			}
			return false;
		}
	}

	public override bool IsSystemObject => false;

	public override bool IsStorageObject => false;

	public Model()
	{
		base.ID = ObjectId.Model;
		_data = new Data(this);
		_data.Name = "Model";
		_data.Description = "";
		_data.StorageLocation = "";
		_data.DefaultMode = PropertyHelper.ModeTypeDefaultFromXsd(0);
		_data.DefaultDataView = PropertyHelper.DataViewTypeDefaultFromXsd(0);
		_data.Culture = "";
		_data.Collation = "";
		Tables = new ModelTableCollection(this);
		Relationships = new ModelRelationshipCollection(this);
		DataSources = new ModelDataSourceCollection(this);
		Perspectives = new ModelPerspectiveCollection(this);
		Cultures = new ModelCultureCollection(this);
		Roles = new ModelRoleCollection(this);
		Annotations = new ModelAnnotationCollection(this);
		ExtendedMetadatas = new ModelExtendedMetadataCollection(this);
	}

	public void CopyTreeFrom(Model srcModel)
	{
		CopyDeltaFrom(srcModel);
		Tables.Clear();
		foreach (Table table in srcModel.Tables)
		{
			Tables.Add(table.CloneSubTreeNoReferences());
		}
		Relationships.Clear();
		foreach (Relationship relationship in srcModel.Relationships)
		{
			Relationships.Add(relationship.CloneSubTreeNoReferences());
		}
		DataSources.Clear();
		foreach (DataSource dataSource in srcModel.DataSources)
		{
			DataSources.Add(dataSource.CloneSubTreeNoReferences());
		}
		Perspectives.Clear();
		foreach (Perspective perspective in srcModel.Perspectives)
		{
			Perspectives.Add(perspective.CloneSubTreeNoReferences());
		}
		Cultures.Clear();
		foreach (Culture culture in srcModel.Cultures)
		{
			Cultures.Add(culture.CloneSubTreeNoReferences());
		}
		Roles.Clear();
		foreach (Role role in srcModel.Roles)
		{
			Roles.Add(role.CloneSubTreeNoReferences());
		}
		Annotations.Clear();
		foreach (Annotation annotation in srcModel.Annotations)
		{
			Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		ExtendedMetadatas.Clear();
		foreach (ExtendedMetadata extendedMetadata in srcModel.ExtendedMetadatas)
		{
			ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		foreach (Table table in Tables)
		{
			table.WalkTree(action);
		}
		foreach (Relationship relationship in Relationships)
		{
			relationship.WalkTree(action);
		}
		foreach (DataSource dataSource in DataSources)
		{
			dataSource.WalkTree(action);
		}
		foreach (Perspective perspective in Perspectives)
		{
			perspective.WalkTree(action);
		}
		foreach (Culture culture in Cultures)
		{
			culture.WalkTree(action);
		}
		foreach (Role role in Roles)
		{
			role.WalkTree(action);
		}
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
		Model model = new Model();
		model.ID = base.ID;
		model._data.CopyData(_data, copyIds: true);
		return model;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		foreach (Table table in Tables)
		{
			table.CollectObjects(objectMap);
		}
		foreach (Relationship relationship in Relationships)
		{
			relationship.CollectObjects(objectMap);
		}
		foreach (DataSource dataSource in DataSources)
		{
			dataSource.CollectObjects(objectMap);
		}
		foreach (Perspective perspective in Perspectives)
		{
			perspective.CollectObjects(objectMap);
		}
		foreach (Culture culture in Cultures)
		{
			culture.CollectObjects(objectMap);
		}
		foreach (Role role in Roles)
		{
			role.CollectObjects(objectMap);
		}
		foreach (Annotation annotation in Annotations)
		{
			annotation.CollectObjects(objectMap);
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			extendedMetadata.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(Model other)
	{
		_data.CopyData(other._data, copyIds: false);
		_data.MarkAllChanged();
	}

	internal void CopyDeltaFrom(Model other)
	{
		Name = other.Name;
		Description = other.Description;
		StorageLocation = other.StorageLocation;
		DefaultMode = other.DefaultMode;
		DefaultDataView = other.DefaultDataView;
		Culture = other.Culture;
		Collation = other.Collation;
	}

	public void Refresh(RefreshType type)
	{
		AddRefreshRequest(type);
	}

	internal override void ClearChangedFlags()
	{
		_data.ClearChangedFlags();
		ClearRefreshRequests();
	}

	internal override void ShallowClearCollections()
	{
		Tables.ShallowClear();
		Relationships.ShallowClear();
		DataSources.ShallowClear();
		Perspectives.ShallowClear();
		Cultures.ShallowClear();
		Roles.ShallowClear();
		Annotations.ShallowClear();
		ExtendedMetadatas.ShallowClear();
	}

	internal override void Update(MetadataObject otherBase, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Model model = (Model)otherBase;
		base.ID = model.ID;
		base.IsNew = false;
		_data.CopyData(model._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Tables.Update(model.Tables, objectMap);
		Relationships.Update(model.Relationships, objectMap);
		DataSources.Update(model.DataSources, objectMap);
		Perspectives.Update(model.Perspectives, objectMap);
		Cultures.Update(model.Cultures, objectMap);
		Roles.Update(model.Roles, objectMap);
		Annotations.Update(model.Annotations, objectMap);
		ExtendedMetadatas.Update(model.ExtendedMetadatas, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		Tables.UpdateNew(objectMap);
		Relationships.UpdateNew(objectMap);
		DataSources.UpdateNew(objectMap);
		Perspectives.UpdateNew(objectMap);
		Cultures.UpdateNew(objectMap);
		Roles.UpdateNew(objectMap);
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
		int num2 = columnMapping[1];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.Name = PropertyHelper.ConvertDataToString(obj);
			}
		}
		int num3 = columnMapping[2];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			if (!(obj2 is DBNull))
			{
				_data.Description = PropertyHelper.ConvertDataToString(obj2);
			}
		}
		int num4 = columnMapping[3];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.StorageLocation = PropertyHelper.ConvertDataToString(obj3);
			}
		}
		int num5 = columnMapping[4];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.DefaultMode = PropertyHelper.ConvertDataToModeType(obj4);
			}
		}
		int num6 = columnMapping[5];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			if (!(obj5 is DBNull))
			{
				_data.DefaultDataView = PropertyHelper.ConvertDataToDataViewType(obj5);
			}
		}
		int num7 = columnMapping[6];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			if (!(obj6 is DBNull))
			{
				_data.Culture = PropertyHelper.ConvertDataToString(obj6);
			}
		}
		int num8 = columnMapping[7];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			if (!(obj7 is DBNull))
			{
				_data.Collation = PropertyHelper.ConvertDataToString(obj7);
			}
		}
		int num9 = columnMapping[8];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			if (!(obj8 is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj8);
			}
		}
		int num10 = columnMapping[9];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			if (!(obj9 is DBNull))
			{
				_data.StructureModifiedTime = PropertyHelper.ConvertDataToDateTime(obj9);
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
		int num2 = columnMapping[1];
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
		int num3 = columnMapping[2];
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
		int num4 = columnMapping[3];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			string text3 = ((obj3 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj3));
			if (!PropertyHelper.AreValuesIdentical(_data.StorageLocation, text3))
			{
				_data.StorageLocation = text3;
				attributeMask |= AttributeMask.StorageLocation;
			}
		}
		int num5 = columnMapping[4];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			ModeType modeType = ((!(obj4 is DBNull)) ? PropertyHelper.ConvertDataToModeType(obj4) : ModeType.Import);
			if (!PropertyHelper.AreValuesIdentical(_data.DefaultMode, modeType))
			{
				_data.DefaultMode = modeType;
				attributeMask |= AttributeMask.DefaultMode;
			}
		}
		int num6 = columnMapping[5];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			DataViewType dataViewType = ((!(obj5 is DBNull)) ? PropertyHelper.ConvertDataToDataViewType(obj5) : DataViewType.Full);
			if (!PropertyHelper.AreValuesIdentical(_data.DefaultDataView, dataViewType))
			{
				_data.DefaultDataView = dataViewType;
				attributeMask |= AttributeMask.DefaultDataView;
			}
		}
		int num7 = columnMapping[6];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			string text4 = ((obj6 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj6));
			if (!PropertyHelper.AreValuesIdentical(_data.Culture, text4))
			{
				_data.Culture = text4;
				attributeMask |= AttributeMask.Culture;
			}
		}
		int num8 = columnMapping[7];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			string text5 = ((obj7 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj7));
			if (!PropertyHelper.AreValuesIdentical(_data.Collation, text5))
			{
				_data.Collation = text5;
				attributeMask |= AttributeMask.Collation;
			}
		}
		int num9 = columnMapping[8];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			DateTime dateTime = ((obj8 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj8));
			if (!PropertyHelper.AreValuesIdentical(_data.ModifiedTime, dateTime))
			{
				_data.ModifiedTime = dateTime;
				attributeMask |= AttributeMask.ModifiedTime;
			}
		}
		int num10 = columnMapping[9];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			DateTime dateTime2 = ((obj9 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj9));
			if (!PropertyHelper.AreValuesIdentical(_data.StructureModifiedTime, dateTime2))
			{
				_data.StructureModifiedTime = dateTime2;
				attributeMask |= AttributeMask.StructureModifiedTime;
			}
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if (postLoad && Parent == null)
		{
			rootObjects.Add(this);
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
		if ((_data.Name_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 1, mode))
		{
			DDLUtil.AddProperty(xElement, "Name", PropertyHelper.ConvertStringToXml(_data.Name));
		}
		if ((_data.Description_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 2, mode))
		{
			DDLUtil.AddProperty(xElement, "Description", PropertyHelper.ConvertStringToXml(_data.Description));
		}
		if ((_data.StorageLocation_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 3, mode))
		{
			DDLUtil.AddProperty(xElement, "StorageLocation", PropertyHelper.ConvertStringToXml(_data.StorageLocation));
		}
		if ((_data.DefaultMode_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 4, mode))
		{
			DDLUtil.AddProperty(xElement, "DefaultMode", PropertyHelper.ConvertModeTypeToXml(_data.DefaultMode));
		}
		if ((_data.DefaultDataView_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 5, mode))
		{
			DDLUtil.AddProperty(xElement, "DefaultDataView", PropertyHelper.ConvertDataViewTypeToXml(_data.DefaultDataView));
		}
		if ((_data.Culture_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 6, mode))
		{
			DDLUtil.AddProperty(xElement, "Culture", PropertyHelper.ConvertStringToXml(_data.Culture));
		}
		if ((_data.Collation_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 7, mode))
		{
			DDLUtil.AddProperty(xElement, "Collation", PropertyHelper.ConvertStringToXml(_data.Collation));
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
		if (_data.StorageLocation_Changed)
		{
			DDLUtil.AddProperty(xElement, "StorageLocation", PropertyHelper.ConvertStringToXml(_data.StorageLocation));
		}
		if (_data.DefaultMode_Changed)
		{
			DDLUtil.AddProperty(xElement, "DefaultMode", PropertyHelper.ConvertModeTypeToXml(_data.DefaultMode));
		}
		if (_data.DefaultDataView_Changed)
		{
			DDLUtil.AddProperty(xElement, "DefaultDataView", PropertyHelper.ConvertDataViewTypeToXml(_data.DefaultDataView));
		}
		if (_data.Culture_Changed)
		{
			DDLUtil.AddProperty(xElement, "Culture", PropertyHelper.ConvertStringToXml(_data.Culture));
		}
		if (_data.Collation_Changed)
		{
			DDLUtil.AddProperty(xElement, "Collation", PropertyHelper.ConvertStringToXml(_data.Collation));
		}
		return xElement;
	}

	internal override void CollectRequests(ScriptGenerationMode mode, RequestCollection requests)
	{
		if (mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Regular && mode != ScriptGenerationMode.Upgrade)
		{
			Util.Oops("Unknown script generation mode {0}", mode);
		}
		if (IsModified)
		{
			if (_data.Name_ChangedThroughRenameAPI)
			{
				requests.Add(new DDLRequest(DDLType.Rename, ObjectType.Model, FormatRenameRequest()));
			}
			if (!IsOnlyRenamed)
			{
				if (!Server.DisableValidation && _data.Name_ChangedThroughRenameAPI)
				{
					throw new OopsException("Can't combine Rename request with other changes. Need to call Update before and after calling Rename.");
				}
				if (mode != ScriptGenerationMode.Upgrade)
				{
					requests.Add(new DDLRequest(DDLType.Alter, ObjectType.Model, FormatAlterRequest()));
				}
				else
				{
					requests.Add(new DDLRequest(DDLType.Create, ObjectType.Model, FormatAlterRequest()));
				}
			}
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.Model, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		Tables.CollectRequests(mode, requests);
		Relationships.CollectRequests(mode, requests);
		DataSources.CollectRequests(mode, requests);
		Perspectives.CollectRequests(mode, requests);
		Cultures.CollectRequests(mode, requests);
		Roles.CollectRequests(mode, requests);
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		Model model = (Model)otherBase;
		if (Parent == null != (model.Parent == null))
		{
			throw new CompareSchemaException(this, model, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != model.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, model, "Different parent types: expected {0}, got {1}", Parent.ClassName, model.Parent.ClassName);
			}
			Parent.ComparePath(model.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)model).Name)
		{
			throw new CompareSchemaException(this, model, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)model).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		Model model = (Model)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != model.ID)
		{
			throw new CompareSchemaException(this, model, "Different object IDs: expected {0}, got {1}", base.ID, model.ID);
		}
		_data.CompareData(model._data, opts, this, model);
		Tables.Compare(model.Tables, opts);
		Relationships.Compare(model.Relationships, opts);
		DataSources.Compare(model.DataSources, opts);
		Perspectives.Compare(model.Perspectives, opts);
		Cultures.Compare(model.Cultures, opts);
		Roles.Compare(model.Roles, opts);
		Annotations.Compare(model.Annotations, opts);
		ExtendedMetadatas.Compare(model.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<Model ID={base.ID} \"{Name}\">";
	}

	public void Rename(string newName)
	{
		if (!Server.DisableValidation && Database.HasRequestsPending)
		{
			throw new OopsException("There should be no pending changes before calling Rename. Please call Server.Update to send any pending changes to server before calling Rename");
		}
		Name = newName;
		_data.Name_ChangedThroughRenameAPI = true;
	}
}
