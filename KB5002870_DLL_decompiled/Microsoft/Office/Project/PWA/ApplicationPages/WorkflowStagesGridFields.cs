using System.Collections.Generic;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class WorkflowStagesGridFields : DataTableBasedGridFields
{
	public WorkflowStagesGridFields()
		: base(new string[1] { "UID" }, new string[2] { "UID", "PHASE_NAME" }, new Dictionary<string, int>
		{
			{ "NAME", 200 },
			{ "DESCRIPTION", 250 },
			{ "PDPS", 175 },
			{ "REQUIRED_CFS", 170 },
			{ "READONLY_CFS", 170 },
			{ "STRATEGIC", 170 },
			{ "CHECKIN_REQUIRED", 150 }
		})
	{
	}
}
