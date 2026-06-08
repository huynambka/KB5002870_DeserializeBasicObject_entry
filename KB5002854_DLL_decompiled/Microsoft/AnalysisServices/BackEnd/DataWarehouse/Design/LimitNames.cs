namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

internal static class LimitNames
{
	public const string RecursiveSelects = "supports-recursive-select";

	public const string DatabaseIdentifierLength = "limit-database-identifier-length";

	public const string TableIdentifierLength = "limit-table-identifier-length";

	public const string ColumnIdentifierLength = "limit-column-identifier-length";

	public const string MatViewSupportLevel = "supports-materialized-view";

	public const string MatViewColumnLimit = "limit-materialized-view-column-count";

	public const string MaxConnectionsCount = "limit-max-connections-count";
}
