using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

public interface IStoredProcedureDefinition
{
	string Name { get; }

	string FullText { get; }

	IEnumerable<ISqlParameter> Parameters { get; }

	IEnumerable<string> Callers { get; }

	IEnumerable<string> Callees { get; }

	IEnumerable<string> ReferencedTypes { get; }
}
