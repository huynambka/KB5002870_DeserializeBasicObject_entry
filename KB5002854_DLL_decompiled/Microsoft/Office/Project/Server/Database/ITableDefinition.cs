using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

public interface ITableDefinition
{
	string Name { get; }

	string Schema { get; }

	IEnumerable<IColumnDefinition> Columns { get; }

	IEnumerable<IIndexDefinition> Indices { get; }

	bool IsPartitioned { get; }
}
