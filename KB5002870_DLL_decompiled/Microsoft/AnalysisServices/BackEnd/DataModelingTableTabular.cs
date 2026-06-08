using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.BackEnd.Helpers;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataModelingTableTabular : DataModelingTable, ITabularDataModelingObject<Table>
{
	private const string extendedPropertyPrefix = "_TM_ExtProp_";

	private DataModelingTablePermissionCollectionTabular permissionCollection;

	internal Table Table { get; private set; }

	internal DataModelingSandboxTabular SandboxImpl => (DataModelingSandboxTabular)base.Sandbox.Impl;

	internal new IDataModelingColumnCollection Columns => columnCollection;

	public override string DBTableName => GetExtendedProperty(Table, DataWarehouseUtilities.ExtendedProperty.DbTableName);

	public override string Id => ((NamedMetadataObject)Table).Name;

	public override string Description
	{
		get
		{
			return Table.Description;
		}
		set
		{
			SetDescription(value, SandboxUpdateOptions.Default);
		}
	}

	public override DataModelingTableType Type
	{
		get
		{
			if (string.IsNullOrEmpty(Table.DataCategory))
			{
				return DataModelingTableType.Regular;
			}
			if (Table.DataCategory == ((object)(DimensionType)1).ToString())
			{
				return DataModelingTableType.Date;
			}
			return DataModelingTableType.Regular;
		}
	}

	public override bool IsLinkedTable => ((NamedMetadataObjectCollection<Annotation, Table>)(object)Table.Annotations).Contains("IsLinkedTable");

	public override DataModelingTablePermissionCollection Permissions => permissionCollection;

	public override DataModelingColumn PrimaryKeyColumn => columnCollection.First((DataModelingColumn c) => c.IsPrimaryKey);

	public override DataModelingColumn RowNumberColumn => columnCollection.First((DataModelingColumn c) => c.IsRowNumber);

	public override bool IsCalculated => (int)((MetadataObjectCollection<Partition, Table>)(object)Table.Partitions)[0].SourceType == 2;

	public override string QueryForCalculatedTable
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Invalid comparison between Unknown and I4
			Partition val = ((MetadataObjectCollection<Partition, Table>)(object)Table.Partitions)[0];
			if ((int)val.SourceType == 2)
			{
				return val.GetCalculatedPartitionSource().Expression;
			}
			return null;
		}
	}

	internal override bool IsExternalDataSource
	{
		get
		{
			Partition val = ((MetadataObjectCollection<Partition, Table>)(object)Table.Partitions)[0];
			return val.Source is QueryPartitionSource;
		}
	}

	internal override bool IsInternalDataSource => false;

	public override bool IsPushedData
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Invalid comparison between Unknown and I4
			Partition val = ((IEnumerable<Partition>)Table.Partitions).FirstOrDefault();
			if (val != null)
			{
				return (int)val.SourceType == 3;
			}
			return false;
		}
	}

	public override string SourceTableName
	{
		get
		{
			string extendedProperty = GetExtendedProperty(DataWarehouseUtilities.ExtendedProperty.DbTableName);
			string extendedProperty2 = GetExtendedProperty(DataWarehouseUtilities.ExtendedProperty.DbSchemaName);
			if (string.IsNullOrEmpty(extendedProperty2))
			{
				if (extendedProperty == null)
				{
					return string.Empty;
				}
				return extendedProperty;
			}
			return extendedProperty2 + "." + extendedProperty;
		}
	}

	Table ITabularDataModelingObject<Table>.Object => Table;

	public DataModelingTableTabular(DataModelingSandboxTabular sandboxInput, Table table)
		: base(sandboxInput.Sandbox)
	{
		if (table == null)
		{
			throw new InvalidOperationException("Invalid table!");
		}
		isPrivate = table.IsHidden;
		Table = table;
		permissionCollection = new DataModelingTablePermissionCollectionTabular(this);
		Initialize();
	}

	protected override string GetName()
	{
		return ((NamedMetadataObject)Table).Name;
	}

	protected override void RenameWithFixup(string newName)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0070: Expected O, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected O, but got Unknown
		//IL_01e2: Expected O, but got Unknown
		string name = ((NamedMetadataObject)Table).Name;
		base.Sandbox.UpdateDatabase();
		Table.Rename(newName);
		base.Sandbox.UpdateDatabase();
		base.Sandbox.RegisterImpactMove(new ObjectPath(new string[2] { "Tables", name }), new ObjectPath(new string[2] { "Tables", newName }));
		base.Sandbox.RequireProcessRecalc();
		base.Sandbox.RequireSandboxRefresh(measuresRefreshRequired: true);
		foreach (DataModelingMeasure measure in base.Sandbox.Measures)
		{
			if (base.Measures.Contains(measure))
			{
				base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", newName, "Measures", measure.Name, "Formula" }));
			}
			else
			{
				base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", measure.Table, "Measures", measure.Name, "Formula" }));
			}
		}
		foreach (DataModelingHierarchy hierarchy in base.Hierarchies)
		{
			base.Sandbox.RegisterImpactMove(new ObjectPath(new string[4] { "Tables", name, "Hierarchies", hierarchy.Name }), new ObjectPath(new string[4] { "Tables", newName, "Hierarchies", hierarchy.Name }));
		}
	}

	protected override IDataModelingColumnCollection InstantiateColumnCollection()
	{
		return new DataModelingFilteredColumnCollection(base.Sandbox.Filter, new DataModelingColumnCollectionTabular(this));
	}

	protected override void RenameWithoutFixup(string newName)
	{
		throw new TabularNotSupportedException("Formula fixup is always enabled in TM, this method must never be called");
	}

	public override void SetDescription(string value, SandboxUpdateOptions updateOptions)
	{
		Table.Description = value;
		if (updateOptions == SandboxUpdateOptions.Default)
		{
			base.Sandbox.RequireMetadataDirty();
		}
	}

	public override void SetIsPrivate(bool value, SandboxUpdateOptions updateOptions)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		if (isPrivate != value)
		{
			isPrivate = value;
			Table.IsHidden = value;
			if (updateOptions == SandboxUpdateOptions.Default)
			{
				base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[3] { "Tables", base.Name, "PrivateState" }));
				base.Sandbox.RequireMetadataDirty();
			}
		}
	}

	protected override DataModelingTranslationCollection LoadTranslations()
	{
		return null;
	}

	internal override void ResetPrimaryKeyFromColumnToRowNumber(DataModelingColumn oldPrimaryKey, bool resetUniqueness)
	{
		Table.DataCategory = null;
		((DataModelingColumnTabular)oldPrimaryKey).TabularColumn.IsKey = false;
	}

	public override void SetDateTableMark(DataModelingColumn column)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		Util.DebugVerify(DataModelingColumn.OleDbTypeToBasicDataType(column.DataType) == BasicDataType.DateTime, "Column data type should be DateTime");
		Util.DebugVerify(column.IsUnique, "Column should be unique");
		Table.DataCategory = ((object)(DimensionType)1).ToString();
		if (!column.TableIdentifier)
		{
			MarkColumnAsPrimaryKey(column);
		}
		base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[3] { "Tables", base.Name, "DateMark" }));
	}

	public override IDataModelingColumn AddCalculatedColumn(string columnName)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		string newName = Columns.GetNewName(columnName);
		CalculatedColumn val = new CalculatedColumn();
		((NamedMetadataObject)val).Name = newName;
		Column val2 = (Column)(object)val;
		((MetadataObjectCollection<Column, Table>)(object)Table.Columns).Add(val2);
		DataModelingColumn dataModelingColumn = new DataModelingColumnTabular(this, val2);
		Columns.Add(dataModelingColumn);
		base.Sandbox.RegisterImpactCreate(new ObjectPath(new string[4] { "Tables", base.Name, "Columns", newName }));
		return dataModelingColumn;
	}

	internal override void MarkColumnAsPrimaryKey(DataModelingColumn column)
	{
		((DataModelingColumnTabular)column).TabularColumn.IsKey = true;
		base.Sandbox.RequireProcessRecalc();
	}

	internal override void AddLinkedTableAnnotation()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		if (!((NamedMetadataObjectCollection<Annotation, Table>)(object)Table.Annotations).Contains("IsLinkedTable"))
		{
			TableAnnotationCollection annotations = Table.Annotations;
			Annotation val = new Annotation();
			((NamedMetadataObject)val).Name = "IsLinkedTable";
			((MetadataObjectCollection<Annotation, Table>)(object)annotations).Add(val);
		}
	}

	internal override void RemoveLinkedTableAnnotation()
	{
		if (((NamedMetadataObjectCollection<Annotation, Table>)(object)Table.Annotations).Contains("IsLinkedTable"))
		{
			((NamedMetadataObjectCollection<Annotation, Table>)(object)Table.Annotations).Remove("IsLinkedTable");
		}
	}

	internal static bool IsIgnoredExtendedProperty(DataWarehouseUtilities.ExtendedProperty property)
	{
		switch (property)
		{
		case DataWarehouseUtilities.ExtendedProperty.DbTableName:
		case DataWarehouseUtilities.ExtendedProperty.DbSchemaName:
		case DataWarehouseUtilities.ExtendedProperty.QueryDefinition:
		case DataWarehouseUtilities.ExtendedProperty.ImportMeasuresAsText:
			return false;
		case DataWarehouseUtilities.ExtendedProperty.DbColumnName:
		case DataWarehouseUtilities.ExtendedProperty.FriendlyName:
		case DataWarehouseUtilities.ExtendedProperty.Description:
		case DataWarehouseUtilities.ExtendedProperty.IsLogical:
		case DataWarehouseUtilities.ExtendedProperty.TableType:
			return true;
		default:
			return true;
		}
	}

	internal static string AnnotationForExtendedProperty(DataWarehouseUtilities.ExtendedProperty property)
	{
		return "_TM_ExtProp_" + property;
	}

	internal static string AnnotationForExtendedProperty(string property)
	{
		return "_TM_ExtProp_" + property;
	}

	internal static void SetExtendedProperty(Table table, DataWarehouseUtilities.ExtendedProperty property, string value)
	{
		((NamedMetadataObjectCollection<Annotation, Table>)(object)table.Annotations).SetAnnotationValue<Table>(AnnotationForExtendedProperty(property), value);
	}

	internal void SetExtendedProperty(DataWarehouseUtilities.ExtendedProperty property, string value)
	{
		SetExtendedProperty(Table, property, value);
	}

	internal static string GetExtendedProperty(Table table, DataWarehouseUtilities.ExtendedProperty property)
	{
		return ((NamedMetadataObjectCollection<Annotation, Table>)(object)table.Annotations).GetAnnotationValue<Table>(AnnotationForExtendedProperty(property));
	}

	internal string GetExtendedProperty(DataWarehouseUtilities.ExtendedProperty property)
	{
		return GetExtendedProperty(Table, property);
	}

	internal void FixUpRoleNamesInTablePermissionsCollection(string previousRoleName, string newRoleName)
	{
		DataModelingTablePermissionTabular dataModelingTablePermissionTabular = (DataModelingTablePermissionTabular)Permissions.Where((DataModelingTablePermission x) => ((DataModelingTablePermissionTabular)x).RoleId == previousRoleName).FirstOrDefault();
		if (dataModelingTablePermissionTabular != null)
		{
			Permissions.Remove(dataModelingTablePermissionTabular);
			dataModelingTablePermissionTabular.RoleId = newRoleName;
			Permissions.Add(dataModelingTablePermissionTabular);
		}
	}

	internal override void ScheduleUpdate()
	{
		base.Sandbox.RequireProcessRecalc();
	}

	public void RefreshFromMetadata()
	{
		columnCollection.RefreshFromMetadata();
		hierarchyCollection = new DataModelingHierarchyCollection(base.Sandbox, this);
	}

	public override void ApplyColumnsFormatting(Dictionary<string, FormatInformation> columnsFormatting)
	{
		ApplyColumnsFormattingInternal(columnsFormatting);
	}

	public override void SetMgAnnotationAndUpdate(string key, string value)
	{
		((NamedMetadataObjectCollection<Annotation, Table>)(object)Table.Annotations).SetAnnotationValue<Table>(key, value);
		((MetadataObject)Table).Model.SaveChanges();
	}

	public override string GetAnnotation(string key)
	{
		return ((NamedMetadataObjectCollection<Annotation, Table>)(object)Table.Annotations).GetAnnotationValue<Table>(key);
	}

	public override string GetDimAnnotation(string key)
	{
		return GetAnnotation(key);
	}
}
