using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface ICustomFieldContainerRow
{
	Guid Guid { get; set; }

	Guid ProjectGuid { get; set; }
}
