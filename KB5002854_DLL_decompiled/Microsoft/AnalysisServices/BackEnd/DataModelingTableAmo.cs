using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataModelingTableAmo : DataModelingTable
{
	private Dimension dimension;

	private CubeDimension cubeDimension;

	private MeasureGroup measureGroup;

	private DataModelingTablePermissionCollectionAmo permissionCollection;

	internal DataModelingSandboxAmo SandboxImpl => (DataModelingSandboxAmo)base.Sandbox.Impl;

	public override string DBTableName
	{
		get
		{
			foreach (DataModelingColumnAmo column in base.Columns)
			{
				if (column.Attribute != null && column.Attribute.KeyColumns != null)
				{
					Binding source = column.Attribute.KeyColumns[0].Source;
					ColumnBinding val = (ColumnBinding)(object)((source is ColumnBinding) ? source : null);
					if (val != null)
					{
						return val.TableID;
					}
				}
			}
			return null;
		}
	}

	public override string Id => ((NamedComponent)dimension).ID;

	public override string Description
	{
		get
		{
			return ((NamedComponent)dimension).Description;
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
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected I4, but got Unknown
			DimensionType type = Dimension.Type;
			return (int)type switch
			{
				1 => DataModelingTableType.Date, 
				0 => DataModelingTableType.Regular, 
				_ => DataModelingTableType.Regular, 
			};
		}
	}

	public override bool IsLinkedTable
	{
		get
		{
			Annotation val = ((ModelComponent)Dimension).Annotations.Find("IsLinkedTable");
			if (val != null)
			{
				return true;
			}
			return false;
		}
	}

	public override DataModelingTablePermissionCollection Permissions => permissionCollection;

	public override DataModelingColumn PrimaryKeyColumn => columnCollection[((NamedComponent)dimension.KeyAttribute).Name];

	public override DataModelingColumn RowNumberColumn
	{
		get
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Invalid comparison between Unknown and I4
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Invalid comparison between Unknown and I4
			if (columnCollection.ContainsName(DataModelingColumn.RowNumberColumn) && (int)((DataModelingColumnAmo)columnCollection[DataModelingColumn.RowNumberColumn]).Attribute.Type == 237)
			{
				return columnCollection[DataModelingColumn.RowNumberColumn];
			}
			if (columnCollection.ContainsName("__XL_RowNumber") && (int)((DataModelingColumnAmo)columnCollection["__XL_RowNumber"]).Attribute.Type == 237)
			{
				return columnCollection["__XL_RowNumber"];
			}
			foreach (DataModelingColumn item in columnCollection)
			{
				if (item.IsRowNumber)
				{
					return item;
				}
			}
			return null;
		}
	}

	public override bool IsCalculated
	{
		get
		{
			Binding source = Dimension.Source;
			QueryBinding val = (QueryBinding)(object)((source is QueryBinding) ? source : null);
			if (val == null)
			{
				return false;
			}
			if (string.CompareOrdinal(val.DataSourceID, ".") == 0)
			{
				return string.IsNullOrEmpty(val.QueryDefinition);
			}
			return false;
		}
	}

	public override string QueryForCalculatedTable
	{
		get
		{
			if (!IsCalculated)
			{
				return null;
			}
			Partition val = MeasureGroup.Partitions[Id];
			TabularBinding source = val.Source;
			QueryBinding val2 = (QueryBinding)(object)((source is QueryBinding) ? source : null);
			return val2.QueryDefinition;
		}
	}

	internal Dimension Dimension => dimension;

	internal CubeDimension CubeDimension => GetCubeDimension(measureGroup);

	internal MeasureGroup MeasureGroup => measureGroup;

	internal override bool IsExternalDataSource
	{
		get
		{
			if (Dimension.Source != null)
			{
				return Dimension.Source is DataSourceViewBinding;
			}
			return false;
		}
	}

	internal override bool IsInternalDataSource
	{
		get
		{
			if (Dimension.Source != null)
			{
				return Dimension.Source is DsvTableBinding;
			}
			return false;
		}
	}

	public override bool IsPushedData
	{
		get
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected O, but got Unknown
			if (StorageUtility.IsODataFeedConnection(GetStorage()))
			{
				return false;
			}
			if (Dimension.Source is DsvTableBinding)
			{
				return true;
			}
			foreach (DimensionAttribute item in (ModelComponentCollection)Dimension.Attributes)
			{
				DimensionAttribute val = item;
				if (!PushedDataTableImplAmo.IsSpecialColumn(val) && val.KeyColumns[0].Source == null)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool HasPushedDataInDsv
	{
		get
		{
			if (!IsPushedData)
			{
				return false;
			}
			DataSourceViewCollection dataSourceViews = SandboxImpl.Database.DataSourceViews;
			if (dataSourceViews != null && ((ModelComponentCollection)dataSourceViews).Count > 0)
			{
				return dataSourceViews[0].Schema.Tables.Contains(DBTableName);
			}
			return false;
		}
	}

	public override string SourceTableName
	{
		get
		{
			DataTable dSVDataTable = SandboxImpl.GetDSVDataTable(this);
			string property = DataWarehouseUtilities.GetProperty(dSVDataTable, DataWarehouseUtilities.ExtendedProperty.DbTableName);
			string property2 = DataWarehouseUtilities.GetProperty(dSVDataTable, DataWarehouseUtilities.ExtendedProperty.DbSchemaName);
			if (string.IsNullOrEmpty(property2))
			{
				return property;
			}
			return property2 + "." + property;
		}
	}

	public DataModelingTableAmo(DataModelingSandboxAmo impl, MeasureGroup measureGroupInput)
		: base(impl.Sandbox)
	{
		measureGroup = measureGroupInput;
		dimension = CubeDimension.Dimension;
		permissionCollection = new DataModelingTablePermissionCollectionAmo(this);
		Annotation val = ((ModelComponent)measureGroupInput).Annotations.Find("IsTablePrivate");
		if (val != null)
		{
			isPrivate = true;
		}
		Initialize();
	}

	protected override string GetName()
	{
		return ((NamedComponent)measureGroup).Name;
	}

	protected override IDataModelingColumnCollection InstantiateColumnCollection()
	{
		return new DataModelingFilteredColumnCollection(base.Sandbox.Filter, new DataModelingColumnCollectionAmo(this));
	}

	protected override void RenameWithoutFixup(string newName)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected O, but got Unknown
		//IL_015f: Expected O, but got Unknown
		string name = ((NamedComponent)measureGroup).Name;
		((NamedComponent)measureGroup).Name = newName;
		((NamedComponent)cubeDimension).Name = newName;
		int num = base.Sandbox.Measures.UpdateTableName(name, newName);
		base.Hierarchies.UpdateTableName(name, newName);
		if (num > 0)
		{
			SandboxImpl.UpdateServerObject((MajorObject)(object)SandboxImpl.Cube, (UpdateOptions)1);
		}
		SandboxImpl.UpdateServerObject((MajorObject)(object)measureGroup);
		SandboxImpl.UpdateServerObject((MajorObject)(object)SandboxImpl.Cube);
		((NamedComponent)dimension).Name = newName;
		SandboxImpl.UpdateServerObject((MajorObject)(object)dimension);
		if (((ModelComponentCollection)measureGroup.Measures).Count != 0)
		{
			DataModelingCube.CreateDefaultMeasureNameAndID(measureGroup, ((NamedComponent)measureGroup).Name, out var measureName, out var _);
			((NamedComponent)measureGroup.Measures[0]).Name = measureName;
			SandboxImpl.UpdateServerObject((MajorObject)(object)measureGroup);
		}
		UpdateDataSourceViewTableFriendlyName(SandboxImpl, ((NamedComponent)measureGroup).ID, newName);
		base.Sandbox.RequireProcessRecalc();
		base.Sandbox.RegisterImpactMove(new ObjectPath(new string[2] { "Tables", name }), new ObjectPath(new string[2] { "Tables", newName }));
		base.Sandbox.Perspectives.SuspendUpdate();
		foreach (DataModelingColumn column in base.Columns)
		{
			ColumnRef reference = new ColumnRef(name, column.Name);
			ColumnRef reference2 = new ColumnRef(((NamedComponent)cubeDimension).Name, column.Name);
			foreach (DataModelingPerspective perspective in base.Sandbox.Perspectives)
			{
				if (perspective.Contains(reference))
				{
					try
					{
						base.Sandbox.SuspendImpact();
						perspective.Remove(reference);
						perspective.Add(reference2);
					}
					finally
					{
						base.Sandbox.ResumeImpact();
					}
				}
			}
		}
		foreach (DataModelingMeasure measure in base.Measures)
		{
			if (measure is DataModelingImplicitMeasure dataModelingImplicitMeasure && dataModelingImplicitMeasure.AggregatedColumn != null)
			{
				dataModelingImplicitMeasure.AggregatedColumn = new ColumnRef(((NamedComponent)cubeDimension).Name, dataModelingImplicitMeasure.AggregatedColumn.ColumnName);
			}
			MeasureRef reference3 = new MeasureRef(name, measure.Name);
			MeasureRef reference4 = new MeasureRef(((NamedComponent)cubeDimension).Name, measure.Name);
			foreach (DataModelingPerspective perspective2 in base.Sandbox.Perspectives)
			{
				if (perspective2.Contains(reference3))
				{
					try
					{
						base.Sandbox.SuspendImpact();
						perspective2.Remove(reference3);
						perspective2.Add(reference4);
					}
					finally
					{
						base.Sandbox.ResumeImpact();
					}
				}
			}
		}
		foreach (DataModelingHierarchy hierarchy in base.Hierarchies)
		{
			HierarchyRef reference5 = new HierarchyRef(name, hierarchy.Name);
			HierarchyRef reference6 = new HierarchyRef(((NamedComponent)cubeDimension).Name, hierarchy.Name);
			foreach (DataModelingPerspective perspective3 in base.Sandbox.Perspectives)
			{
				if (perspective3.Contains(reference5))
				{
					try
					{
						base.Sandbox.SuspendImpact();
						perspective3.Remove(reference5);
						perspective3.Add(reference6);
					}
					finally
					{
						base.Sandbox.ResumeImpact();
					}
				}
			}
		}
		base.Sandbox.Perspectives.ResumeUpdate();
	}

	protected override void RenameWithFixup(string newName)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_0077: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected O, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected O, but got Unknown
		//IL_01fb: Expected O, but got Unknown
		string name = ((NamedComponent)measureGroup).Name;
		UpdateDataSourceViewTableFriendlyName(SandboxImpl, ((NamedComponent)measureGroup).ID, newName);
		DMMeasureCollectionO15Writer.UpdateMeasureAnnotationsTableName(SandboxImpl, base.Measures, newName);
		base.Sandbox.RegisterImpactMove(new ObjectPath(new string[2] { "Tables", name }), new ObjectPath(new string[2] { "Tables", newName }));
		SandboxImpl.RenameServerObjectTable(dimension, newName);
		base.Sandbox.RequireSandboxRefresh(measuresRefreshRequired: true);
		base.Sandbox.RequireProcessRecalc();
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

	private static void UpdateDataSourceViewTableFriendlyName(DataModelingSandboxAmo sandbox, string tableID, string newTableName)
	{
		if (sandbox.Database != null && sandbox.Database.DataSourceViews != null && ((ModelComponentCollection)sandbox.Database.DataSourceViews).Count > 0)
		{
			DataSourceView val = sandbox.Database.DataSourceViews[0];
			if (val != null && val.Schema.Tables.Contains(tableID))
			{
				DataTable table = val.Schema.Tables[tableID];
				DataWarehouseUtilities.SetProperty(table, DataWarehouseUtilities.ExtendedProperty.FriendlyName, newTableName);
				sandbox.UpdateServerObject((MajorObject)(object)val);
			}
		}
	}

	public override void SetDescription(string value, SandboxUpdateOptions updateOptions)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		((NamedComponent)dimension).Description = value;
		if (updateOptions == SandboxUpdateOptions.Default)
		{
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[3] { "Tables", base.Name, "Description" }));
			SandboxImpl.UpdateServerObject((MajorObject)(object)Dimension);
		}
	}

	public override void SetIsPrivate(bool value, SandboxUpdateOptions updateOptions)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		if (base.IsPrivate == value)
		{
			return;
		}
		isPrivate = value;
		Annotation val = ((ModelComponent)measureGroup).Annotations.Find("IsTablePrivate");
		if (isPrivate && val == null)
		{
			((ModelComponent)measureGroup).Annotations.Add(new Annotation("IsTablePrivate"));
		}
		else if (!isPrivate && val != null)
		{
			((ModelComponent)measureGroup).Annotations.Remove(val);
		}
		try
		{
			CubeDimension.Visible = !value;
			if (updateOptions == SandboxUpdateOptions.Default)
			{
				SandboxImpl.UpdateServerObject((MajorObject)(object)measureGroup);
				SandboxImpl.UpdateServerObject((MajorObject)(object)SandboxImpl.Cube);
				base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[3] { "Tables", base.Name, "PrivateState" }));
				base.Sandbox.RequireMetadataDirty();
			}
		}
		catch (Exception innerException)
		{
			throw new StorageException(StorageSR.FailedToHideTable, innerException);
		}
	}

	protected override DataModelingTranslationCollection LoadTranslations()
	{
		return new DataModelingTranslationCollection(base.Sandbox, this, Dimension.Translations);
	}

	internal override void ResetPrimaryKeyFromColumnToRowNumber(DataModelingColumn oldPrimaryKey, bool resetUniqueness)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		DimensionAttribute val = null;
		foreach (DimensionAttribute item in (ModelComponentCollection)dimension.Attributes)
		{
			DimensionAttribute val2 = item;
			if ((int)val2.Type == 237)
			{
				val = val2;
				break;
			}
		}
		dimension.Type = (DimensionType)0;
		val.KeyColumns[0].NullProcessing = (NullProcessing)1;
		val.OrderBy = (OrderBy)0;
		val.Usage = (AttributeUsage)1;
		AttributeRelationship val3 = new AttributeRelationship(oldPrimaryKey.Id);
		val3.Cardinality = (Cardinality)1;
		val3.Name = Utils.GetSyntacticallyValidName(val.AttributeRelationships.GetNewName(oldPrimaryKey.Name), typeof(AttributeRelationship), (ModelType)1, base.Sandbox.DatabaseCompatibilityLevel);
		val3.OverrideBehavior = (OverrideBehavior)0;
		val.AttributeRelationships.Add(val3);
		DimensionAttribute attribute = ((DataModelingColumnAmo)oldPrimaryKey).Attribute;
		base.Columns[oldPrimaryKey.Name].Table.ScheduleUpdate();
		if (resetUniqueness)
		{
			((DataModelingColumnAmo)base.Columns[oldPrimaryKey.Name]).SetUniqueness(IsUnique: false);
		}
		((ModelComponentCollection)attribute.AttributeRelationships).Clear();
		SandboxImpl.UpdateServerObject((MajorObject)(object)Dimension, (UpdateOptions)1);
		SandboxImpl.UpdateServerObject((MajorObject)(object)SandboxImpl.Cube, (UpdateOptions)1);
	}

	public override void SetDateTableMark(DataModelingColumn column)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		dimension.Type = (DimensionType)1;
		SandboxImpl.UpdateServerObject((MajorObject)(object)dimension);
		if (!column.TableIdentifier)
		{
			MarkColumnAsPrimaryKey(column);
		}
		base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[3] { "Tables", base.Name, "DateMark" }));
	}

	public override IDataModelingColumn AddCalculatedColumn(string columnName)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		string newName = ((NamedComponentCollection)Dimension.Attributes).GetNewName(columnName);
		DimensionAttribute val = Dimension.Attributes.Add(newName);
		AttributeRelationship val2 = new AttributeRelationship();
		val2.Attribute = val;
		DimensionAttribute attribute = ((DataModelingColumnAmo)RowNumberColumn).Attribute;
		val2.Name = attribute.AttributeRelationships.GetNewName(((NamedComponent)val).Name);
		val2.OverrideBehavior = (OverrideBehavior)0;
		attribute.AttributeRelationships.Add(val2);
		DataModelingColumn dataModelingColumn = new DataModelingColumnAmo(this, ((NamedComponent)val).ID, isCalculated: true, isNewCalculated: true);
		base.Columns.Add(dataModelingColumn);
		base.Sandbox.RegisterImpactCreate(new ObjectPath(new string[4] { "Tables", base.Name, "Columns", newName }));
		return dataModelingColumn;
	}

	internal override void MarkColumnAsPrimaryKey(DataModelingColumn column)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		DimensionAttribute val = dimension.Attributes[column.Id];
		val.KeyColumns[0].NullProcessing = (NullProcessing)1;
		val.Usage = (AttributeUsage)1;
		DimensionAttribute val2 = null;
		foreach (DimensionAttribute item in (ModelComponentCollection)dimension.Attributes)
		{
			DimensionAttribute val3 = item;
			if ((int)val3.Type == 237)
			{
				val2 = val3;
				break;
			}
		}
		val2.AttributeRelationships.Remove(((NamedComponent)val).ID);
		AttributeRelationship val4 = new AttributeRelationship(((NamedComponent)val2).ID);
		val4.Cardinality = (Cardinality)1;
		val4.Name = Utils.GetSyntacticallyValidName(val.AttributeRelationships.GetNewName(((NamedComponent)val2).Name), typeof(AttributeRelationship), (ModelType)1, base.Sandbox.DatabaseCompatibilityLevel);
		val4.OverrideBehavior = (OverrideBehavior)0;
		val.AttributeRelationships.Add(val4);
		SandboxImpl.UpdateServerObject((MajorObject)(object)Dimension, (UpdateOptions)1);
		SandboxImpl.UpdateServerObject((MajorObject)(object)SandboxImpl.Cube, (UpdateOptions)1);
		base.Sandbox.RequireProcessRecalc();
	}

	internal override void AddLinkedTableAnnotation()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		Annotation val = ((ModelComponent)Dimension).Annotations.Find("IsLinkedTable");
		if (val == null)
		{
			((ModelComponent)Dimension).Annotations.Add(new Annotation("IsLinkedTable"));
		}
	}

	internal override void RemoveLinkedTableAnnotation()
	{
		Annotation val = ((ModelComponent)Dimension).Annotations.Find("IsLinkedTable");
		if (val != null)
		{
			((ModelComponent)Dimension).Annotations.Remove(val);
		}
	}

	internal override void ScheduleUpdate()
	{
		SandboxImpl.UpdateServerObject((MajorObject)(object)dimension, (UpdateOptions)1);
		SandboxImpl.UpdateServerObject((MajorObject)(object)SandboxImpl.Cube, (UpdateOptions)1);
		base.Sandbox.RequireProcessRecalc();
	}

	internal override void Refresh()
	{
		base.Sandbox.ExecuteUnderAMOServerLock(delegate
		{
			((MajorObject)dimension).Refresh();
			((MajorObject)measureGroup).Refresh();
			base.Refresh();
		});
	}

	internal void Refresh(MeasureGroup measureGroup)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		this.measureGroup = measureGroup;
		cubeDimension = GetCubeDimension(measureGroup);
		dimension = CubeDimension.Dimension;
		List<DataModelingColumn> source = new List<DataModelingColumn>(columnCollection);
		columnCollection.Clear();
		foreach (DimensionAttribute item in (ModelComponentCollection)dimension.Attributes)
		{
			DimensionAttribute dimAttr = item;
			Func<DataModelingColumn, bool> predicate = (DataModelingColumn col) => col.Id == ((NamedComponent)dimAttr).ID;
			DataModelingColumn dataModelingColumn = source.FirstOrDefault(predicate);
			if (dataModelingColumn != null)
			{
				dataModelingColumn.Refresh();
				base.Columns.Add(dataModelingColumn);
			}
			else
			{
				base.Columns.Add(DataModelingColumnCollectionAmo.CreateColumn(dimAttr, this));
			}
		}
		hierarchyCollection = new DataModelingHierarchyCollection(base.Sandbox, this);
		base.Translations.CopyFrom(Dimension.Translations);
	}

	internal static CubeDimension GetCubeDimension(MeasureGroup measureGroup)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		CubeDimension val = null;
		foreach (MeasureGroupDimension item in (ModelComponentCollection)measureGroup.Dimensions)
		{
			MeasureGroupDimension val2 = item;
			if (val2 is DegenerateMeasureGroupDimension)
			{
				if (val == null)
				{
					val = val2.CubeDimension;
					break;
				}
				throw new StorageException(StorageSR.NotIMBISandbox);
			}
		}
		if (val == null)
		{
			throw new StorageException(StorageSR.NotIMBISandbox);
		}
		return val;
	}

	public static Dimension GetDegenerateMeasureGroupDimension(MeasureGroup measureGroup)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		Dimension result = null;
		foreach (MeasureGroupDimension item in (ModelComponentCollection)measureGroup.Dimensions)
		{
			MeasureGroupDimension val = item;
			if (val is DegenerateMeasureGroupDimension)
			{
				result = val.Dimension;
				break;
			}
		}
		return result;
	}

	public static MeasureGroup GetMeasureGroupForDimension(Cube cube, string dimensionID)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		MeasureGroup result = null;
		foreach (MeasureGroup item in (ModelComponentCollection)cube.MeasureGroups)
		{
			MeasureGroup val = item;
			if (string.CompareOrdinal(((NamedComponent)GetDegenerateMeasureGroupDimension(val)).ID, dimensionID) == 0)
			{
				result = val;
				break;
			}
		}
		return result;
	}

	public override void ApplyColumnsFormatting(Dictionary<string, FormatInformation> columnsFormatting)
	{
		ApplyColumnsFormattingInternal(columnsFormatting);
		SandboxImpl.UpdateServerObject((MajorObject)(object)Dimension);
	}

	public override void SetMgAnnotationAndUpdate(string key, string value)
	{
		((ModelComponent)measureGroup).Annotations.SetText(key, value, true);
		((MajorObject)measureGroup).Update((UpdateOptions)0);
	}

	public override string GetAnnotation(string key)
	{
		return ((ModelComponent)measureGroup).Annotations.GetText(key);
	}

	public override string GetDimAnnotation(string key)
	{
		return ((ModelComponent)dimension).Annotations.GetText(key);
	}
}
