using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.Core;
using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class EditMappingUtilityImplAmo : EditMappingUtilityImpl
{
	private DataModelingSandbox sandbox;

	private DataModelingSandboxAmo sandboxImpl;

	internal EditMappingUtilityImplAmo(DataModelingSandboxAmo sandboxImpl, EditMappingUtility parent)
		: base(parent)
	{
		this.sandboxImpl = sandboxImpl;
		sandbox = sandboxImpl.Sandbox;
	}

	internal override void UpdateMappings(MappingDataTable originalDataTable, MappingDataTable newDataTable, bool refreshData)
	{
		DataTable dSVDataTable = GetDSVDataTable(originalDataTable, newDataTable);
		try
		{
			((Server)sandbox.AMOServer).CaptureXml = true;
			((Server)sandbox.AMOServer).CaptureLog.Clear();
			UpdateTableSchemaInformation(originalDataTable, newDataTable, dSVDataTable);
			UpdateDataTable(newDataTable, dSVDataTable);
			UpdateDimensionInformation(newDataTable, dSVDataTable);
			UpdatePartitionInformation(newDataTable);
			UpdateAndRefreshDimension(newDataTable, refreshData);
		}
		finally
		{
			((Server)sandbox.AMOServer).CaptureXml = false;
		}
		if (refreshData)
		{
			sandbox.CommitUpdates();
			sandbox.HandleProcessRecalc(skipImpactToTablesAnalyser: true);
		}
	}

	internal override void UpdateTextMetaData(string dataSourceID, string dbTableName, string sqlQuery, SandboxUpdateOptions updateOptions)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		DataTable dataTableForDataSource = sandboxImpl.GetDataTableForDataSource(dataSourceID);
		if (dataTableForDataSource == null)
		{
			return;
		}
		if (updateOptions == SandboxUpdateOptions.DeferredUpdate)
		{
			sandbox.DeferredUpdates.RegisterDataSource(sandboxImpl.Database.DataSources.Find(dataSourceID));
		}
		string property = DataWarehouseUtilities.GetProperty(dataTableForDataSource, DataWarehouseUtilities.ExtendedProperty.DbTableName);
		string property2 = DataWarehouseUtilities.GetProperty(dataTableForDataSource, DataWarehouseUtilities.ExtendedProperty.QueryDefinition);
		string property3 = DataWarehouseUtilities.GetProperty(dataTableForDataSource, DataWarehouseUtilities.ExtendedProperty.FriendlyName);
		if (!string.Equals(property, dbTableName, StringComparison.OrdinalIgnoreCase))
		{
			DataWarehouseUtilities.SetProperty(dataTableForDataSource, DataWarehouseUtilities.ExtendedProperty.DbTableName, dbTableName);
		}
		if (string.Equals(property2, sqlQuery, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		DataWarehouseUtilities.SetProperty(dataTableForDataSource, DataWarehouseUtilities.ExtendedProperty.QueryDefinition, sqlQuery);
		string tableIDFromName = sandbox.GetTableIDFromName(property3);
		MeasureGroup val = sandboxImpl.Cube.MeasureGroups[tableIDFromName];
		if (val != null)
		{
			Partition val2 = val.Partitions[tableIDFromName];
			val2.Source = (TabularBinding)new QueryBinding(dataSourceID, sqlQuery);
			if (updateOptions == SandboxUpdateOptions.DeferredUpdate)
			{
				sandbox.DeferredUpdates.RegisterMeasureGroup(val);
			}
			else
			{
				((MajorObject)val2).Update();
			}
		}
	}

	private DataTable GetDSVDataTable(MappingDataTable originalDataTable, MappingDataTable newDataTable)
	{
		string tableID = originalDataTable.TableID;
		DataModelingTable tableByID = sandbox.Tables.GetTableByID(tableID);
		return sandboxImpl.GetDSVDataTable(tableByID);
	}

	private void UpdateTableSchemaInformation(MappingDataTable originalDataTable, MappingDataTable newDataTable, DataTable dsvDataTable)
	{
		if (!string.Equals(originalDataTable.SchemaName, newDataTable.SchemaName, StringComparison.OrdinalIgnoreCase))
		{
			DataWarehouseUtilities.SetProperty(dsvDataTable, DataWarehouseUtilities.ExtendedProperty.DbSchemaName, newDataTable.SchemaName);
		}
		if (!string.Equals(originalDataTable.DbTableName, newDataTable.DbTableName, StringComparison.OrdinalIgnoreCase))
		{
			DataWarehouseUtilities.SetProperty(dsvDataTable, DataWarehouseUtilities.ExtendedProperty.DbTableName, newDataTable.DbTableName);
		}
		if (!string.Equals(originalDataTable.SqlQuery, newDataTable.SqlQuery, StringComparison.OrdinalIgnoreCase))
		{
			DataWarehouseUtilities.SetProperty(dsvDataTable, DataWarehouseUtilities.ExtendedProperty.QueryDefinition, newDataTable.SqlQuery);
		}
		string dataSourceID = base.Parent.GetDataSourceID(originalDataTable.TableID);
		if (StorageUtility.GetDataSourceType(sandbox.GetAnnotationFromDataSource(dataSourceID)) == DataSourceType.AnalysisServices)
		{
			string value = (newDataTable.ImportMeasuresAsText ? "True" : "False");
			DataWarehouseUtilities.SetProperty(dsvDataTable, DataWarehouseUtilities.ExtendedProperty.ImportMeasuresAsText, value);
		}
	}

	private void UpdateDataTable(MappingDataTable newDataTable, DataTable dataTable)
	{
		List<string> list = new List<string>();
		foreach (DataColumn column in dataTable.Columns)
		{
			if (!newDataTable.ContainsColumnByID(column.ColumnName))
			{
				list.Add(column.ColumnName);
			}
		}
		foreach (string item in list)
		{
			HandlePrimaryKey(dataTable, item);
			dataTable.Columns.Remove(item);
		}
		foreach (IDataModelingColumn column2 in newDataTable.Columns)
		{
			column2.IsColumnSupported = StorageUtility.IsDataTypeSupported(StorageUtility.ConvertColumnType(column2.DataType));
			if (column2.IsColumnSupported && !dataTable.Columns.Contains(column2.Id))
			{
				DataColumn dataColumn2 = new DataColumn(column2.Id);
				dataColumn2.DataType = StorageUtility.ConvertColumnType(column2.DataType);
				dataColumn2.Unique = column2.IsUnique;
				dataColumn2.Caption = column2.FriendlyName;
				DataWarehouseUtilities.SetProperty(dataColumn2, DataWarehouseUtilities.ExtendedProperty.DbColumnName, column2.Id);
				dataTable.Columns.Add(dataColumn2);
			}
		}
	}

	private void HandlePrimaryKey(DataTable dataTable, string columnName)
	{
		DataColumn[] primaryKey = dataTable.PrimaryKey;
		if (primaryKey == null)
		{
			return;
		}
		DataColumn[] array = primaryKey;
		foreach (DataColumn dataColumn in array)
		{
			if (string.Equals(dataColumn.ColumnName, columnName, StringComparison.OrdinalIgnoreCase))
			{
				dataTable.PrimaryKey = null;
			}
		}
	}

	private void UpdateDimensionInformation(MappingDataTable newDataTable, DataTable dsvDataTable)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected O, but got Unknown
		string tableID = newDataTable.TableID;
		Dimension val = sandboxImpl.Database.Dimensions[tableID];
		List<DataModelingColumn> list = new List<DataModelingColumn>();
		DataModelingTable tableByID = sandbox.Tables.GetTableByID(tableID);
		foreach (DimensionAttribute item in (ModelComponentCollection)val.Attributes)
		{
			DimensionAttribute val2 = item;
			if ((int)val2.Type != 237 && !IsCalculatedColumn(val2) && !newDataTable.ContainsColumnByID(GetDbColumnName(val2)))
			{
				list.Add(tableByID.Columns[((NamedComponent)val2).Name]);
			}
		}
		if (list.Count != 0)
		{
			tableByID.Columns.Remove(list);
		}
		foreach (DataColumn column in dsvDataTable.Columns)
		{
			DimensionAttribute val3 = null;
			string property = DataWarehouseUtilities.GetProperty(column, DataWarehouseUtilities.ExtendedProperty.FriendlyName);
			if (!string.IsNullOrEmpty(property) && val.Attributes.Contains(property))
			{
				val3 = val.Attributes[property];
			}
			if (val3 == null || IsCalculatedColumn(val3))
			{
				string newName = ((NamedComponentCollection)val.Attributes).GetNewName(StorageUtility.RemoveInvalidCharacters(column.Caption));
				string newID = ((NamedComponentCollection)val.Attributes).GetNewID(StorageUtility.RemoveInvalidCharacters(column.ColumnName));
				DataWarehouseUtilities.SetProperty(column, DataWarehouseUtilities.ExtendedProperty.FriendlyName, newID);
				DimensionAttribute val4 = val.Attributes.Add(newName, newID);
				IDataModelingColumn columnByID = newDataTable.GetColumnByID(column.ColumnName);
				if (columnByID != null)
				{
					val4.KeyColumns.Add(DataModelingUtility.CreateBinding(column, columnByID, sandbox.ClientCompatLevel, isEdit: true));
					DimensionAttribute keyAttribute = val.KeyAttribute;
					AttributeRelationship val5 = new AttributeRelationship(((NamedComponent)val4).ID);
					val5.Cardinality = (Cardinality)0;
					val5.Name = Utils.GetSyntacticallyValidName(keyAttribute.AttributeRelationships.GetNewName(((NamedComponent)val4).Name), typeof(AttributeRelationship), (ModelType)1, sandbox.DatabaseCompatibilityLevel);
					val5.OverrideBehavior = (OverrideBehavior)0;
					keyAttribute.AttributeRelationships.Add(val5);
					val4.OrderBy = (OrderBy)0;
				}
			}
		}
		((ModelComponent)val).Annotations.Remove("TableWidgetSerialization");
		((ModelComponent)val).Annotations.Add("TableWidgetSerialization", StorageUtility.PrepareAnnotationContent(newDataTable.TableWidgetSerialization, "TableWidgetSerialization"));
		((ModelComponent)val).Annotations.Remove("QueryEditorSerialization");
		((ModelComponent)val).Annotations.Add("QueryEditorSerialization", StorageUtility.PrepareAnnotationContent(newDataTable.QueryEditorSerialization, "QueryEditorSerialization"));
		((ModelComponent)val).Annotations.Remove("IsQueryEditorUsed");
		((ModelComponent)val).Annotations.Add("IsQueryEditorUsed", Convert.ToString(newDataTable.IsQueryEditorUsed, CultureInfo.InvariantCulture));
		sandboxImpl.UpdateServerObject((MajorObject)(object)val, (UpdateOptions)1);
	}

	private static bool IsCalculatedColumn(DimensionAttribute attr)
	{
		if (attr != null && attr.KeyColumns.Count == 1)
		{
			return attr.KeyColumns[0].Source is ExpressionBinding;
		}
		return false;
	}

	private static string GetDbColumnName(DimensionAttribute attr)
	{
		if (attr != null && attr.KeyColumns.Count == 1 && attr.KeyColumns[0].Source is ColumnBinding)
		{
			Binding source = attr.KeyColumns[0].Source;
			ColumnBinding val = (ColumnBinding)(object)((source is ColumnBinding) ? source : null);
			return val.ColumnID;
		}
		return string.Empty;
	}

	private void UpdatePartitionInformation(MappingDataTable newDataTable)
	{
		string tableID = newDataTable.TableID;
		DataModelingTable tableByID = sandbox.Tables.GetTableByID(tableID);
		if (tableByID.Partitions.Count <= 1)
		{
			DataModelingPartition dataModelingPartition = tableByID.Partitions[0];
			if (newDataTable.IsQueryEditorUsed)
			{
				dataModelingPartition.PartitionMetadata.SetQueryEditorSerialization(newDataTable.QueryEditorSerialization);
			}
			else
			{
				dataModelingPartition.PartitionMetadata.SetTableWidgetSerialization(dataModelingPartition.PartitionMetadata.TableWidgetSourceTableName, newDataTable.TableWidgetSerialization);
			}
			dataModelingPartition.Query = newDataTable.SqlQuery;
		}
	}

	private void UpdateAndRefreshDimension(MappingDataTable newDataTable, bool refreshData = true)
	{
		sandboxImpl.UpdateServerObject((MajorObject)(object)sandboxImpl.Cube, (UpdateOptions)1);
		sandboxImpl.UpdateServerObject((MajorObject)(object)sandboxImpl.Database.DataSourceViews[0], (UpdateOptions)1);
		if (refreshData)
		{
			sandbox.CommitUpdates();
			MeasureGroup val = sandboxImpl.Cube.MeasureGroups[newDataTable.TableID];
			((ProcessableMajorObject)val).Process((ProcessType)0);
		}
		string dataSourceID = base.Parent.GetDataSourceID(newDataTable.TableID);
		SqlSecureString outOfLineBinding = sandboxImpl.GetOutOfLineBinding(dataSourceID, newDataTable.DisplayName, withPartition: true);
		DataRefreshUtility dataRefreshUtility = new DataRefreshUtility(sandbox);
		dataRefreshUtility.AmoImpl.ProcessCapturedLog(outOfLineBinding);
	}
}
