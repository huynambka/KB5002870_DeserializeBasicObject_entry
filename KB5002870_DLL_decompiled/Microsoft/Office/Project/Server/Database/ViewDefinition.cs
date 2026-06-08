using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class ViewDefinition : IViewDefinition
{
	public string Name { get; private set; }

	public string FullText { get; private set; }

	public IEnumerable<string> Callers { get; private set; }

	public IEnumerable<string> Callees { get; private set; }

	public ViewDefinition(string name, string fullText, IEnumerable<string> callers, IEnumerable<string> callees)
	{
		Name = name;
		FullText = fullText;
		Callers = callers;
		Callees = callees;
	}
}
