using System;

namespace Microsoft.Office.Project.SvrDataEdit;

internal interface IResourcePlanHeaderData
{
	Guid projGuid { get; set; }

	short utilizationType { get; set; }

	DateTime utilizationDate { get; set; }

	DateTime startDate { get; set; }

	DateTime finishDate { get; set; }
}
