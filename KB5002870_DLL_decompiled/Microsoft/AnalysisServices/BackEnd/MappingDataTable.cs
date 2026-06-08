using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class MappingDataTable
{
	private string tableID;

	private string displayName;

	private string dbTableName;

	private string dbSchemaName;

	private List<IDataModelingColumn> columns;

	private ReadOnlyCollection<IDataModelingColumn> readOnlyColumns;

	private ColumnFilterCollection columnFilterCollection;

	private string sqlQuery;

	private string tableType;

	private string tableWidgetSerialization;

	private bool isQueryEditorUsed;

	private bool isImportedAsQuery;

	private bool importMeasuresAsText;

	private string queryEditorSerialization;

	private DataModelingSandbox sandbox;

	private IDataStorage dataStorage;

	public string TableID => tableID;

	public string DisplayName
	{
		get
		{
			return displayName;
		}
		set
		{
			displayName = value;
		}
	}

	public string SchemaName
	{
		get
		{
			return dbSchemaName;
		}
		set
		{
			dbSchemaName = value;
		}
	}

	public string TableType
	{
		get
		{
			return tableType;
		}
		set
		{
			tableType = value;
		}
	}

	public string DbTableName
	{
		get
		{
			return dbTableName;
		}
		set
		{
			dbTableName = value;
		}
	}

	public ColumnFilterCollection ColumnFilters
	{
		get
		{
			return columnFilterCollection;
		}
		set
		{
			columnFilterCollection = value;
		}
	}

	public IDataStorage DataStorage
	{
		get
		{
			return dataStorage;
		}
		set
		{
			dataStorage = value;
		}
	}

	public ReadOnlyCollection<IDataModelingColumn> Columns
	{
		get
		{
			if (readOnlyColumns == null)
			{
				readOnlyColumns = new ReadOnlyCollection<IDataModelingColumn>(columns);
			}
			return readOnlyColumns;
		}
	}

	public string SqlQuery
	{
		get
		{
			return sqlQuery;
		}
		set
		{
			sqlQuery = value;
		}
	}

	internal IDataModelingColumn this[string columnName]
	{
		get
		{
			foreach (IDataModelingColumn column in Columns)
			{
				if (string.Compare(columnName, column.Name, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return column;
				}
			}
			return null;
		}
	}

	public string TableWidgetSerialization
	{
		get
		{
			return tableWidgetSerialization;
		}
		set
		{
			tableWidgetSerialization = value;
		}
	}

	public bool IsQueryEditorUsed
	{
		get
		{
			return isQueryEditorUsed;
		}
		set
		{
			isQueryEditorUsed = value;
		}
	}

	public bool IsImportedAsQuery
	{
		get
		{
			return isImportedAsQuery;
		}
		set
		{
			isImportedAsQuery = value;
		}
	}

	public bool ImportMeasuresAsText
	{
		get
		{
			return importMeasuresAsText;
		}
		set
		{
			importMeasuresAsText = value;
		}
	}

	public string QueryEditorSerialization
	{
		get
		{
			return queryEditorSerialization;
		}
		set
		{
			queryEditorSerialization = value;
		}
	}

	internal MappingDataTable(string tableIDInput, DataModelingSandbox sandboxInput)
	{
		tableID = tableIDInput;
		sandbox = sandboxInput;
		columns = new List<IDataModelingColumn>();
	}

	public void SetColumnFilters(ColumnFilterCollection columnFilters)
	{
		if (columnFilterCollection == null)
		{
			columnFilterCollection = columnFilters;
			return;
		}
		columnFilterCollection.Clear();
		columnFilterCollection.AddRange(columnFilters);
	}

	public void AddColumn(IDataModelingColumn column)
	{
		columns.Add(column);
		readOnlyColumns = null;
	}

	internal bool ContainsColumn(string columnName)
	{
		foreach (IDataModelingColumn column in Columns)
		{
			if (!column.IsCalculated && string.Compare(columnName, column.Name, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	internal bool ContainsColumnByID(string columnId)
	{
		foreach (IDataModelingColumn column in Columns)
		{
			if (!column.IsCalculated && string.Compare(columnId, column.Id, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	internal bool ContainsColumnByFriendlyName(string columnName)
	{
		foreach (IDataModelingColumn column in Columns)
		{
			if (!column.IsCalculated && string.Compare(columnName, column.FriendlyName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool ContainsCalcColumn(string columnName)
	{
		foreach (IDataModelingColumn column in Columns)
		{
			if (column.IsCalculated && string.Compare(columnName, column.Name, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public void ClearColumns()
	{
		columns.Clear();
	}

	public void PrepareMappingDataTable()
	{
		DataModelingTable tableByID = sandbox.Tables.GetTableByID(tableID);
		PrepareDBInfo(tableByID);
		PrepareTableInfo();
		PrepareColumnInfo(tableByID);
	}

	public MappingDataTable CloneMappingTable()
	{
		MappingDataTable mappingDataTable = new MappingDataTable(tableID, sandbox);
		mappingDataTable.SchemaName = dbSchemaName;
		mappingDataTable.DbTableName = dbTableName;
		mappingDataTable.SqlQuery = sqlQuery;
		mappingDataTable.TableType = tableType;
		mappingDataTable.TableWidgetSerialization = tableWidgetSerialization;
		mappingDataTable.IsQueryEditorUsed = isQueryEditorUsed;
		mappingDataTable.IsImportedAsQuery = isImportedAsQuery;
		mappingDataTable.QueryEditorSerialization = queryEditorSerialization;
		mappingDataTable.DisplayName = displayName;
		foreach (IDataModelingColumn column in columns)
		{
			RelationalDataColumn relationalDataColumn = new RelationalDataColumn();
			relationalDataColumn.Id = column.Id;
			relationalDataColumn.Name = column.Name;
			relationalDataColumn.IsPrimaryKey = column.IsPrimaryKey;
			relationalDataColumn.IsCalculated = column.IsCalculated;
			relationalDataColumn.IsIncluded = true;
			relationalDataColumn.IsColumnSupported = column.IsColumnSupported;
			relationalDataColumn.DataType = column.DataType;
			mappingDataTable.AddColumn(relationalDataColumn);
		}
		return mappingDataTable;
	}

	public IDataModelingColumn GetColumnByID(string columnID)
	{
		foreach (IDataModelingColumn column in Columns)
		{
			if (string.Compare(columnID, column.Id, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return column;
			}
		}
		return null;
	}

	private void PrepareDBInfo(DataModelingTable table)
	{
		string text;
		if (!sandbox.IsTabularMetadata)
		{
			DataTable dSVDataTable = ((DataModelingSandboxAmo)sandbox.Impl).GetDSVDataTable(table);
			dbTableName = DataWarehouseUtilities.GetProperty(dSVDataTable, DataWarehouseUtilities.ExtendedProperty.DbTableName);
			dbSchemaName = DataWarehouseUtilities.GetProperty(dSVDataTable, DataWarehouseUtilities.ExtendedProperty.DbSchemaName);
			sqlQuery = DataWarehouseUtilities.GetProperty(dSVDataTable, DataWarehouseUtilities.ExtendedProperty.QueryDefinition);
			tableType = DataWarehouseUtilities.GetProperty(dSVDataTable, DataWarehouseUtilities.ExtendedProperty.TableType);
			text = DataWarehouseUtilities.GetProperty(dSVDataTable, DataWarehouseUtilities.ExtendedProperty.ImportMeasuresAsText);
		}
		else
		{
			dbTableName = ((DataModelingTableTabular)table).GetExtendedProperty(DataWarehouseUtilities.ExtendedProperty.DbTableName);
			if (string.IsNullOrEmpty(dbTableName))
			{
				dbTableName = table.Name;
			}
			sqlQuery = ((DataModelingTableTabular)table).GetExtendedProperty(DataWarehouseUtilities.ExtendedProperty.QueryDefinition);
			if (string.IsNullOrEmpty(sqlQuery) && table.Partitions.Any())
			{
				sqlQuery = table.Partitions[0].Query;
			}
			dbSchemaName = ((DataModelingTableTabular)table).GetExtendedProperty(DataWarehouseUtilities.ExtendedProperty.DbSchemaName);
			tableType = ((DataModelingTableTabular)table).GetExtendedProperty(DataWarehouseUtilities.ExtendedProperty.TableType);
			text = ((DataModelingTableTabular)table).GetExtendedProperty(DataWarehouseUtilities.ExtendedProperty.ImportMeasuresAsText);
		}
		string dataSourceID = sandbox.GetDataSourceID(table.Id);
		if (StorageUtility.GetDataSourceType(sandbox.GetAnnotationFromDataSource(dataSourceID)) == DataSourceType.AnalysisServices)
		{
			if (string.IsNullOrEmpty(text) || string.Equals(text, "True", StringComparison.OrdinalIgnoreCase))
			{
				importMeasuresAsText = true;
			}
			else
			{
				importMeasuresAsText = false;
			}
		}
	}

	private void PrepareTableInfo()
	{
		DataModelingTable tableByID = sandbox.Tables.GetTableByID(tableID);
		displayName = tableByID.Name;
		tableWidgetSerialization = tableByID.GetDimAnnotation("TableWidgetSerialization");
		tableWidgetSerialization = StorageUtility.GetAnnotationContent(tableWidgetSerialization);
		queryEditorSerialization = tableByID.GetDimAnnotation("QueryEditorSerialization");
		queryEditorSerialization = StorageUtility.GetAnnotationContent(queryEditorSerialization);
		isQueryEditorUsed = UseQueryEditor(tableByID);
		isImportedAsQuery = IsQueryEditorUsed;
	}

	private bool UseQueryEditor(DataModelingTable table)
	{
		if (!string.IsNullOrEmpty(queryEditorSerialization))
		{
			return true;
		}
		if (CheckTableTypeBackwardsCompatibilityBasedOnDataType(sandbox.GetDataSource(table).DataSourceType) && tableType == "View" && string.IsNullOrEmpty(queryEditorSerialization))
		{
			bool result = false;
			bool.TryParse(table.GetDimAnnotation("IsQueryEditorUsed"), out result);
			return result;
		}
		if (tableType != "Table" && StorageUtility.DoesDataSourceSupportQueries(sandbox.GetDataSource(table).DataSourceType))
		{
			return true;
		}
		if (string.IsNullOrEmpty(queryEditorSerialization) && string.IsNullOrEmpty(tableWidgetSerialization) && string.IsNullOrEmpty(sandbox.GetSourceQueryDefinition(table.Id)))
		{
			return true;
		}
		return false;
	}

	private bool CheckTableTypeBackwardsCompatibilityBasedOnDataType(DataSourceType dataSource)
	{
		return dataSource switch
		{
			DataSourceType.SqlServer => sandbox.SandboxConnection.IsChangeGateEnabled("Microsoft.Office.Excel.ChangeGate.SupportSqlServerConnectionsCreatedOnO16", new DateTime(2020, 6, 3)), 
			DataSourceType.Oracle => sandbox.SandboxConnection.IsChangeGateEnabled("Microsoft.Office.Excel.ChangeGate.SupportOracleConnectionsCreatedOnO16", new DateTime(2020, 9, 16)), 
			_ => false, 
		};
	}

	private string GetAnnotationValue(Dimension dim, string key)
	{
		if (((ModelComponent)dim).Annotations.Contains(key) && ((ModelComponent)dim).Annotations[key].Value != null)
		{
			return Convert.ToString(((ModelComponent)dim).Annotations[key].Value.InnerText, CultureInfo.InvariantCulture);
		}
		return string.Empty;
	}

	private void PrepareColumnInfo(DataModelingTable table)
	{
		columns.Clear();
		foreach (DataModelingColumn column in table.Columns)
		{
			if (!column.IsRowNumber)
			{
				RelationalDataColumn relationalDataColumn = new RelationalDataColumn();
				relationalDataColumn.Id = column.DBColumnName;
				relationalDataColumn.Name = column.Name;
				relationalDataColumn.IsPrimaryKey = column.IsPrimaryKey;
				relationalDataColumn.IsCalculated = column.IsCalculated;
				relationalDataColumn.DataType = column.DataType;
				relationalDataColumn.IsColumnSupported = true;
				AddColumn(relationalDataColumn);
			}
		}
	}
}
