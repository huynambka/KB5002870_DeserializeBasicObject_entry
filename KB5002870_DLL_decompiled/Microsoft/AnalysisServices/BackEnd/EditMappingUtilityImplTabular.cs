using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.BackEnd.Helpers;
using Microsoft.AnalysisServices.Tabular;
using Microsoft.AnalysisServices.Tabular.DataRefresh;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class EditMappingUtilityImplTabular : EditMappingUtilityImpl
{
	private readonly DataModelingSandbox sandbox;

	private readonly DataModelingSandboxTabular sandboxImpl;

	internal EditMappingUtilityImplTabular(DataModelingSandboxTabular sandboxImpl, EditMappingUtility parent)
		: base(parent)
	{
		this.sandboxImpl = sandboxImpl;
		sandbox = sandboxImpl.Sandbox;
	}

	internal override void UpdateMappings(MappingDataTable originalDataTable, MappingDataTable newDataTable, bool refreshData)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		DataModelingTableTabular dataModelingTableTabular = (DataModelingTableTabular)sandbox.Tables.GetTableByID(originalDataTable.TableID);
		Util.DebugVerify(dataModelingTableTabular != null);
		UpdateTableProperties(dataModelingTableTabular, originalDataTable, newDataTable);
		UpdateTableColumns(dataModelingTableTabular, newDataTable);
		UpdatePartitionProperties(dataModelingTableTabular, newDataTable);
		if (refreshData)
		{
			OverrideCollection[] array = (OverrideCollection[])(object)new OverrideCollection[1];
			OverrideCollection val = new OverrideCollection();
			val.Scope = (MetadataObject)(object)sandboxImpl.Database.Model;
			array[0] = val;
			OverrideCollection[] array2 = array;
			if (sandbox.GetDataSource(dataModelingTableTabular) is DataModelingDataSourceTabular dataModelingDataSourceTabular && sandbox.IsOutOfLineBindingNeeded(dataModelingDataSourceTabular.ID))
			{
				ICollection<DataSourceOverride> dataSources = array2[0].DataSources;
				ProviderDataSourceOverride val2 = new ProviderDataSourceOverride();
				_003F val3 = val2;
				DataSource tabularDataSource = dataModelingDataSourceTabular.TabularDataSource;
				((ProviderDataSourceOverride)val3).OriginalObject = (ProviderDataSource)(object)((tabularDataSource is ProviderDataSource) ? tabularDataSource : null);
				val2.ConnectionString = ((object)sandbox.GenerateSecureConnectionString(dataModelingDataSourceTabular)).ToString();
				dataSources.Add((DataSourceOverride)(object)val2);
			}
			dataModelingTableTabular.Table.Refresh((RefreshType)4, (ICollection<OverrideCollection>)array2);
			sandboxImpl.Model.Refresh((RefreshType)3);
		}
	}

	internal override void UpdateTextMetaData(string dataSourceID, string dbTableName, string sqlQuery, SandboxUpdateOptions updateOptions)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		DataModelingDataSourceTabular dataModelingDataSourceTabular = (DataModelingDataSourceTabular)sandbox.DataSources.GetDataSourceByID(dataSourceID);
		Util.DebugVerify(dataModelingDataSourceTabular != null);
		DataModelingTableTabular tableForDataSource = GetTableForDataSource(dataModelingDataSourceTabular);
		string extendedProperty = tableForDataSource.GetExtendedProperty(DataWarehouseUtilities.ExtendedProperty.DbTableName);
		string extendedProperty2 = tableForDataSource.GetExtendedProperty(DataWarehouseUtilities.ExtendedProperty.QueryDefinition);
		if (!string.Equals(extendedProperty, dbTableName, StringComparison.Ordinal))
		{
			tableForDataSource.SetExtendedProperty(DataWarehouseUtilities.ExtendedProperty.DbTableName, dbTableName);
		}
		if (!string.Equals(extendedProperty2, sqlQuery, StringComparison.Ordinal))
		{
			tableForDataSource.SetExtendedProperty(DataWarehouseUtilities.ExtendedProperty.QueryDefinition, sqlQuery);
			if ((int)((MetadataObjectCollection<Partition, Table>)(object)tableForDataSource.Table.Partitions)[0].SourceType != 1)
			{
				throw new InvalidOperationException("Partition Source type is not of right type to set query definition.");
			}
			PartitionSource source = ((MetadataObjectCollection<Partition, Table>)(object)tableForDataSource.Table.Partitions)[0].Source;
			QueryPartitionSource val = (QueryPartitionSource)(object)((source is QueryPartitionSource) ? source : null);
			val.Query = sqlQuery;
		}
		if (updateOptions != SandboxUpdateOptions.DeferredUpdate)
		{
			sandboxImpl.UpdateDatabase();
		}
	}

	private DataModelingDataSourceTabular GetDataSourceForTable(DataModelingTableTabular table)
	{
		DataSource queryPartitionDataSource = ((MetadataObjectCollection<Partition, Table>)(object)table.Table.Partitions)[0].GetQueryPartitionDataSource();
		Util.DebugVerify(queryPartitionDataSource != null);
		DataModelingDataSourceTabular dataModelingDataSourceTabular = (DataModelingDataSourceTabular)sandbox.DataSources[((NamedMetadataObject)queryPartitionDataSource).Name];
		Util.DebugVerify(dataModelingDataSourceTabular != null);
		return dataModelingDataSourceTabular;
	}

	private DataModelingTableTabular GetTableForDataSource(DataModelingDataSourceTabular dataSource)
	{
		Table val = ((IEnumerable<Table>)sandboxImpl.Model.Tables).FirstOrDefault((Table tbl) => ((MetadataObjectCollection<Partition, Table>)(object)tbl.Partitions)[0].GetQueryPartitionDataSource() == dataSource.TabularDataSource);
		Util.DebugVerify(val != null);
		DataModelingTableTabular dataModelingTableTabular = (DataModelingTableTabular)sandbox.Tables[((NamedMetadataObject)val).Name];
		Util.DebugVerify(dataModelingTableTabular != null && dataModelingTableTabular.Table == val);
		return dataModelingTableTabular;
	}

	private void UpdateTableProperties(DataModelingTableTabular table, MappingDataTable originalDataTable, MappingDataTable newDataTable)
	{
		if (!string.Equals(originalDataTable.SchemaName, newDataTable.SchemaName, StringComparison.Ordinal))
		{
			table.SetExtendedProperty(DataWarehouseUtilities.ExtendedProperty.DbSchemaName, newDataTable.SchemaName);
		}
		if (!string.Equals(originalDataTable.DbTableName, newDataTable.DbTableName, StringComparison.Ordinal))
		{
			table.SetExtendedProperty(DataWarehouseUtilities.ExtendedProperty.DbTableName, newDataTable.DbTableName);
		}
		if (!string.Equals(originalDataTable.SqlQuery, newDataTable.SqlQuery, StringComparison.Ordinal))
		{
			table.SetExtendedProperty(DataWarehouseUtilities.ExtendedProperty.QueryDefinition, newDataTable.SqlQuery);
		}
		DataModelingDataSource dataSourceForTable = GetDataSourceForTable(table);
		if (StorageUtility.GetDataSourceType(DataModelingSandbox.GetAnnotationFromDataSource(dataSourceForTable)) == DataSourceType.AnalysisServices)
		{
			string value = (newDataTable.ImportMeasuresAsText ? "True" : "False");
			table.SetExtendedProperty(DataWarehouseUtilities.ExtendedProperty.ImportMeasuresAsText, value);
		}
		if (!string.IsNullOrEmpty(newDataTable.TableWidgetSerialization))
		{
			((NamedMetadataObjectCollection<Annotation, Table>)(object)table.Table.Annotations).SetAnnotationValue<Table>("TableWidgetSerialization", StorageUtility.PrepareAnnotationContent(newDataTable.TableWidgetSerialization, "TableWidgetSerialization"));
		}
		else if (((NamedMetadataObjectCollection<Annotation, Table>)(object)table.Table.Annotations).ContainsName("TableWidgetSerialization"))
		{
			((NamedMetadataObjectCollection<Annotation, Table>)(object)table.Table.Annotations).Remove("TableWidgetSerialization");
		}
		if (!string.IsNullOrEmpty(newDataTable.QueryEditorSerialization))
		{
			((NamedMetadataObjectCollection<Annotation, Table>)(object)table.Table.Annotations).SetAnnotationValue<Table>("QueryEditorSerialization", StorageUtility.PrepareAnnotationContent(newDataTable.QueryEditorSerialization, "QueryEditorSerialization"));
		}
		else if (((NamedMetadataObjectCollection<Annotation, Table>)(object)table.Table.Annotations).ContainsName("QueryEditorSerialization"))
		{
			((NamedMetadataObjectCollection<Annotation, Table>)(object)table.Table.Annotations).Remove("QueryEditorSerialization");
		}
		if (newDataTable.IsQueryEditorUsed && ((NamedMetadataObjectCollection<Annotation, Table>)(object)table.Table.Annotations).ContainsName("TableWidgetSerialization"))
		{
			((NamedMetadataObjectCollection<Annotation, Table>)(object)table.Table.Annotations).Remove("TableWidgetSerialization");
		}
		if (!newDataTable.IsQueryEditorUsed && ((NamedMetadataObjectCollection<Annotation, Table>)(object)table.Table.Annotations).ContainsName("QueryEditorSerialization"))
		{
			((NamedMetadataObjectCollection<Annotation, Table>)(object)table.Table.Annotations).Remove("QueryEditorSerialization");
		}
		if (((NamedMetadataObjectCollection<Annotation, Table>)(object)table.Table.Annotations).ContainsName("IsQueryEditorUsed"))
		{
			((NamedMetadataObjectCollection<Annotation, Table>)(object)table.Table.Annotations).Remove("IsQueryEditorUsed");
		}
	}

	private void UpdateTableColumns(DataModelingTableTabular table, MappingDataTable newDataTable)
	{
		Dictionary<string, DataColumn> dictionary = new Dictionary<string, DataColumn>(StringComparer.OrdinalIgnoreCase);
		foreach (DataColumn item in ((IEnumerable<Column>)table.Table.Columns).Where((Column c) => (int)c.Type == 1).Cast<DataColumn>())
		{
			dictionary.Add(item.SourceColumn, item);
		}
		Dictionary<string, IDataModelingColumn> dictionary2 = new Dictionary<string, IDataModelingColumn>(StringComparer.OrdinalIgnoreCase);
		foreach (IDataModelingColumn column in newDataTable.Columns)
		{
			if (column.IsColumnSupported)
			{
				dictionary2.Add(column.Id, column);
			}
		}
		List<Column> list = new List<Column>();
		foreach (DataColumn value in dictionary.Values)
		{
			if (!dictionary2.ContainsKey(value.SourceColumn))
			{
				list.Add((Column)(object)value);
			}
		}
		DeleteColumns(table, list);
		foreach (KeyValuePair<string, IDataModelingColumn> item2 in dictionary2)
		{
			if (!dictionary.ContainsKey(item2.Key))
			{
				CreateColumn(table, item2.Value);
			}
		}
	}

	private void CreateColumn(DataModelingTableTabular table, IDataModelingColumn dbColumn)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DataColumn val = new DataColumn();
		((NamedMetadataObject)val).Name = table.Columns.GetNewName(dbColumn.FriendlyName);
		val.SourceColumn = dbColumn.Id;
		Column val2 = (Column)(object)val;
		DataColumn dataColumn = new DataColumn(dbColumn.Id);
		dataColumn.DataType = StorageUtility.ConvertColumnType(dbColumn.DataType);
		dataColumn.Unique = dbColumn.IsUnique;
		dataColumn.Caption = dbColumn.FriendlyName;
		DataModelingUtility.SetColumnBinding(val2, dataColumn, dbColumn, 400, isEdit: true);
		((MetadataObjectCollection<Column, Table>)(object)table.Table.Columns).Add(val2);
		table.Columns.Add(new DataModelingColumnTabular(table, val2));
	}

	private void DeleteColumns(DataModelingTable table, IEnumerable<Column> columns)
	{
		List<DataModelingColumn> items = columns.Select((Column c) => table.Columns[((NamedMetadataObject)c).Name]).ToList();
		table.Columns.Remove(items);
	}

	private void UpdatePartitionProperties(DataModelingTableTabular table, MappingDataTable newDataTable)
	{
		if (table.Partitions.Count <= 1)
		{
			DataModelingPartition dataModelingPartition = table.Partitions[0];
			if (newDataTable.IsQueryEditorUsed)
			{
				dataModelingPartition.PartitionMetadata.SetQueryEditorSerialization(newDataTable.QueryEditorSerialization);
			}
			else
			{
				dataModelingPartition.PartitionMetadata.SetTableWidgetSerialization(dataModelingPartition.PartitionMetadata.TableWidgetSourceTableName, newDataTable.TableWidgetSerialization);
			}
			dataModelingPartition.Query = newDataTable.SqlQuery;
			DataModelingQueryPropertiesAnnotation.WriteToAnnotation(((DataModelingPartitionTabular)dataModelingPartition).TabularPartition.Annotations, dataModelingPartition.PartitionMetadata);
		}
	}
}
