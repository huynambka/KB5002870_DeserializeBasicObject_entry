using System.Collections.Generic;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class WorkflowPhasesGridFields : DataTableBasedGridFields
{
	public WorkflowPhasesGridFields()
		: base(new string[1] { "UID" }, new Dictionary<string, int>
		{
			{ "NAME", 125 },
			{ "DESCRIPTION", 500 }
		})
	{
	}
}
