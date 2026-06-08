using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class StoredProcedureDefinition : IStoredProcedureDefinition
{
	public string Name { get; private set; }

	public string FullText { get; private set; }

	public IEnumerable<ISqlParameter> Parameters { get; private set; }

	public IEnumerable<string> Callers { get; private set; }

	public IEnumerable<string> Callees { get; private set; }

	public IEnumerable<string> ReferencedTypes { get; private set; }

	public StoredProcedureDefinition(string name, string fullText, IEnumerable<ISqlParameter> parameters, IEnumerable<string> callers, IEnumerable<string> callees, IEnumerable<string> referencedTypes)
	{
		Name = name;
		FullText = fullText;
		Parameters = parameters;
		Callers = callers;
		Callees = callees;
		ReferencedTypes = referencedTypes;
	}
}
