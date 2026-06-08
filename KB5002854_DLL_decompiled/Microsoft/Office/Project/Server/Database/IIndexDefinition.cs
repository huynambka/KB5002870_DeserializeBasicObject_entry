using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

public interface IIndexDefinition
{
	string Name { get; }

	IEnumerable<string> Columns { get; }

	IEnumerable<string> IncludedColumns { get; }

	bool IsPrimaryKey { get; }

	bool IsClustered { get; }

	bool IsUnique { get; }
}
