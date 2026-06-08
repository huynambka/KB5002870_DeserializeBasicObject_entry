using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.OleDb;

namespace Microsoft.AnalysisServices.BackEnd;

public interface ITableDataView
{
	long RowCount { get; }

	int ColumnCount { get; }

	bool IsCalculated { get; }

	string QueryForCalculatedTable { get; }

	ReadOnlyCollection<IDataModelingColumn> ColumnList { get; }

	ColumnFilterCollection ColumnFilters { get; }

	bool IsFilterEnabled { get; set; }

	string TableName { get; set; }

	string TableId { get; }

	bool IsSortDescending { get; set; }

	IDataModelingColumn SortColumn { get; set; }

	bool SupportAsyncLoadingFilterData { get; }

	ReadOnlyCollection<object> TopDistinctValues { get; }

	event EventHandler FinishedLoadingDistinctValues;

	void SetNeedCancelCommandSupport(bool needCancelCommandSupport);

	object GetCellValue(long rowIndex, int columnIndex, bool cacheOnly);

	ReadOnlyCollection<object> GetTopDistinctValues(IDataModelingColumn columnInterface, int topRows);

	void Refresh();

	void Resync();

	void CancelCommand();

	bool ContainsColumn(IDataModelingColumn columnInterface);

	string GetSqlClause(ReadOnlyCollection<string> columnListInput, int topRows);

	bool BeginLoadTopDistinctValues(IDataModelingColumn columnInterface, int topRows);

	void CancelLoadTopDistinctValues();

	IDataModelingColumn AddCalculatedColumn(string columnName);

	int IndexOf(string columnName);

	XmlaWarningCollection Recalc();

	IList<string> ChangeFormulas(IList<int> colIndices, IList<string> names, IList<string> expressions);

	void ChangeColumnsDataType(IList<IDataModelingColumn> columns, OleDbType dataType);

	string GetAvailableCalculatedColumnName();
}
