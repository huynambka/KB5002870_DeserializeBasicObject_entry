using System;
using System.Collections.ObjectModel;
using System.Data;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataStorage : IDisposable
{
	bool IsFilterEnabled { get; }

	ReadOnlyCollection<IDataTableLight> Tables { get; }

	ReadOnlyCollection<IDataTableLight> Views { get; }

	IDataSourceConnection DataSourceConnection { get; }

	ITableDataView GetTopRowsFromTable(IDataTableLight dataTableLight, long noOfRows, string queryCommand);

	void RefreshWithTopRowsFromTable(IDataTableLight dataTableLight, long noOfRows, string queryCommand, ITableDataView tableDataView);

	ITableDataView GetTableDataView(IDataTableLight dataTableLight, long noOfRows, string queryCommand);

	IDataTable GetModelingDataTable(IDataTableLight dataTableLight);

	IDataTable GetModelingDataTable(string query, string friendlyName);

	IDataTable GetModelingDataTable(string query, string friendlyName, bool importMeasuresAsText);

	IDataTable GetModelingDataTable(string query, string friendlyName, bool importMeasuresAsText, DataTable dataTable);

	IDataTableLight GetModelingDataTableLight(string tableName, string friendlyName, string schemaName, TableType tableType);

	ReadOnlyCollection<IForeignKey> GetForeignKeysAmongTables(ReadOnlyCollection<IDataTable> tables);

	ReadOnlyCollection<IDataTable> GetRelatedTables(ReadOnlyCollection<IDataTableLight> tables, RelatedTableOption option);

	DataSourceType GetSpecificDataSourceType();

	DataTable GetTableSchema(string schemaName, string tableName, bool isView);
}
