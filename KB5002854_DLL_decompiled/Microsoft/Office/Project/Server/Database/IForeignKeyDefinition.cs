using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

public interface IForeignKeyDefinition
{
	string Schema { get; }

	string PrimaryTable { get; }

	string ReferencedTable { get; }

	IEnumerable<string> PrimaryColumns { get; }

	IEnumerable<string> ReferencedColumns { get; }

	string Name { get; }
}
