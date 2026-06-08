using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

public interface IViewDefinition
{
	string Name { get; }

	string FullText { get; }

	IEnumerable<string> Callers { get; }

	IEnumerable<string> Callees { get; }
}
