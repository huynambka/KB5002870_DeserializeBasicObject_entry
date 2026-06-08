using System.Collections.ObjectModel;
using System.Data;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataTable
{
	string TableName { get; }

	string FriendlyName { get; set; }

	string SchemaName { get; }

	TableType DataTableType { get; set; }

	ColumnFilterCollection ColumnFilters { get; }

	string NamedQuery { get; set; }

	ReadOnlyCollection<IDataModelingColumn> Columns { get; }

	bool IsFilterEnabled { get; }

	bool ImportMeasuresAsText { get; }

	string SqlQuery { get; }

	string WhereClause { get; }

	DataTable ModelingDataTable { get; }

	IDataModelingColumn this[string columnName] { get; }

	string TableWidgetSerialization { get; set; }

	bool IsQueryEditorUsed { get; set; }

	string QueryEditorSerialization { get; set; }

	void SetColumnFilters(ColumnFilterCollection columnFilters);

	void ClearColumnFilters();

	void AddColumn(IDataModelingColumn column);

	bool ContainsColumn(string columnName);

	void RemoveColumn(IDataModelingColumn column);
}
