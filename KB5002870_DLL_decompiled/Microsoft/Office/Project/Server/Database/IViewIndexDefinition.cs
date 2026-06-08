using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

public interface IViewIndexDefinition
{
	string Name { get; }

	string ViewName { get; }

	string CreateScript { get; }

	IEnumerable<string> Callers { get; }

	IEnumerable<string> Callees { get; }

	bool IsClustered { get; }

	bool IsPrimaryKey { get; }

	bool IsUnique { get; }

	string FilterDefinition { get; }

	IEnumerable<IColumnWithSortOrder> IndexedColumns { get; }

	IEnumerable<string> IncludeColumns { get; }
}
