using System;

namespace Microsoft.Office.Project.SvrDataEdit;

internal interface ILinkData
{
	Guid linkGuid { get; set; }

	Guid predecessorTaskGuid { get; set; }

	Guid successorTaskGuid { get; set; }

	short linkType { get; set; }

	short linkLagFormat { get; set; }

	int linkLag { get; set; }
}
