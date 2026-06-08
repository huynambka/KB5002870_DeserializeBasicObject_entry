using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class EditMappingUtility
{
	private DataModelingSandbox sandbox;

	private EditMappingUtilityImpl impl;

	public EditMappingUtility(DataModelingSandbox sandboxInput)
	{
		sandbox = sandboxInput;
		if (!sandboxInput.IsTabularMetadata)
		{
			impl = new EditMappingUtilityImplAmo((DataModelingSandboxAmo)sandboxInput.Impl, this);
		}
		else
		{
			impl = new EditMappingUtilityImplTabular((DataModelingSandboxTabular)sandboxInput.Impl, this);
		}
	}

	public MappingDataTable GetMappingDataTable(string tableID)
	{
		MappingDataTable mappingDataTable = new MappingDataTable(tableID, sandbox);
		mappingDataTable.PrepareMappingDataTable();
		return mappingDataTable;
	}

	public DataSourceType GetTableDataSourceType(string tableID)
	{
		string dataSourceID = GetDataSourceID(tableID);
		string annotationFromDataSource = sandbox.GetAnnotationFromDataSource(dataSourceID);
		return StorageUtility.GetDataSourceType(annotationFromDataSource);
	}

	public IDataStorage GetDataSourceConnection(string dataSourceID, DataModelingSandbox sandbox)
	{
		string annotationFromDataSource = this.sandbox.GetAnnotationFromDataSource(dataSourceID);
		DataSourceType dataSourceType = StorageUtility.GetDataSourceType(annotationFromDataSource);
		IDataStorage storageObject = DataModelingSandbox.GetStorageObject(dataSourceType, sandbox);
		storageObject.DataSourceConnection.ConnectionString = SqlSecureString.op_Implicit(this.sandbox.GetConnectionString(dataSourceID));
		storageObject.DataSourceConnection.SourceType = storageObject.GetSpecificDataSourceType();
		string managedProviderName = this.sandbox.GetManagedProviderName(dataSourceID);
		if (!string.IsNullOrEmpty(managedProviderName))
		{
			storageObject.DataSourceConnection.IsProviderManaged = true;
			storageObject.DataSourceConnection.DataProvider = managedProviderName;
		}
		if (this.sandbox.ClientCompatLevel <= 200)
		{
			storageObject.DataSourceConnection.IsODataV1CompatibilityMode = true;
		}
		return storageObject;
	}

	public string GetDataSourceID(string tableID)
	{
		DataModelingTable tableByID = sandbox.Tables.GetTableByID(tableID);
		return sandbox.GetDataSourceID(tableByID);
	}

	public ReadOnlyCollection<IDataModelingColumn> GetMissingColumns(IDataStorage dataStorage, string sqlQuery, MappingDataTable mappingdataTable)
	{
		IDataTable modelingDataTable = dataStorage.GetModelingDataTable(sqlQuery, string.Empty);
		return new ReadOnlyCollection<IDataModelingColumn>(GetMissingColumns(modelingDataTable, mappingdataTable));
	}

	public ReadOnlyCollection<IDataModelingColumn> GetMissingColumns(IDataStorage dataStorage, string tableName, string schemaName, MappingDataTable mappingdataTable)
	{
		IDataTableLight modelingDataTableLight = dataStorage.GetModelingDataTableLight(tableName, string.Empty, schemaName, TableType.Table);
		IDataTable modelingDataTable = dataStorage.GetModelingDataTable(modelingDataTableLight);
		return new ReadOnlyCollection<IDataModelingColumn>(GetMissingColumns(modelingDataTable, mappingdataTable));
	}

	public List<IDataModelingColumn> GetMissingColumns(IDataTable sourceTable, MappingDataTable mappingDataTable)
	{
		List<IDataModelingColumn> list = new List<IDataModelingColumn>();
		foreach (IDataModelingColumn column in mappingDataTable.Columns)
		{
			if (!column.IsCalculated && !sourceTable.ContainsColumn(column.Id))
			{
				list.Add(column);
			}
		}
		return list;
	}

	public void UpdateMappings(MappingDataTable originalDataTable, MappingDataTable newDataTable, bool refreshData = true)
	{
		try
		{
			impl.UpdateMappings(originalDataTable, newDataTable, refreshData);
		}
		catch (StorageException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			throw new StorageException(ex2.Message);
		}
	}

	public void UpdateTextMetaData(string dataSourceID, string dbTableName, string sqlQuery)
	{
		UpdateTextMetaData(dataSourceID, dbTableName, sqlQuery, SandboxUpdateOptions.Default);
	}

	public void UpdateTextMetaData(string dataSourceID, string dbTableName, string sqlQuery, SandboxUpdateOptions updateOptions)
	{
		impl.UpdateTextMetaData(dataSourceID, dbTableName, sqlQuery, updateOptions);
	}

	public static bool RepresentStructureChange(ReadOnlyCollection<IDataModelingColumn> originalColumns, ReadOnlyCollection<IDataModelingColumn> newColumns, out IEnumerable<string> addedColumnNames)
	{
		addedColumnNames = new List<string>();
		if (originalColumns == null || newColumns == null)
		{
			return false;
		}
		addedColumnNames = (from newCol in newColumns
			where originalColumns.All((IDataModelingColumn oldCol) => string.CompareOrdinal(oldCol.Id, newCol.Id) != 0)
			select newCol.Name).ToList();
		if (addedColumnNames.Count() > 0)
		{
			return true;
		}
		if (originalColumns.Count != newColumns.Count)
		{
			return true;
		}
		if (originalColumns.Any((IDataModelingColumn originalCol) => newColumns.All((IDataModelingColumn newCol) => string.CompareOrdinal(newCol.Id, originalCol.Id) != 0)))
		{
			return true;
		}
		return false;
	}
}
