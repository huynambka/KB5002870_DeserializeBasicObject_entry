using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Project.Server.Database;

internal class ViewIndexDefinition : IViewIndexDefinition
{
	public string Name { get; private set; }

	public string ViewName { get; private set; }

	public string CreateScript { get; private set; }

	public IEnumerable<string> Callers { get; private set; }

	public IEnumerable<string> Callees { get; private set; }

	public bool IsClustered { get; private set; }

	public bool IsPrimaryKey { get; private set; }

	public bool IsUnique { get; private set; }

	public string FilterDefinition { get; private set; }

	public IEnumerable<IColumnWithSortOrder> IndexedColumns { get; private set; }

	public IEnumerable<string> IncludeColumns { get; private set; }

	public ViewIndexDefinition(string name, string viewName, string createScript, IEnumerable<string> callers, IEnumerable<string> callees, bool isClustered, bool isPrimaryKey, bool isUnique, string filterDefinition, string[] indexedColumnNames, bool[] indexedColumnDescendingFlags, IEnumerable<string> includeColumns)
	{
		Name = name;
		ViewName = viewName;
		CreateScript = createScript;
		Callers = callers;
		Callees = callees;
		IsClustered = isClustered;
		IsPrimaryKey = isPrimaryKey;
		IsUnique = isUnique;
		FilterDefinition = filterDefinition ?? string.Empty;
		IncludeColumns = includeColumns;
		IndexedColumns = indexedColumnNames.Select((string nm, int idx) => new ColumnWithSortOrder(nm, !indexedColumnDescendingFlags[idx])).ToArray();
	}
}
