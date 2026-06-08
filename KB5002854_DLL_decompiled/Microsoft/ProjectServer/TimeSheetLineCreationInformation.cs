using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "DBBD87AF-F81D-413F-9899-957DE504618A", ValueObject = true)]
public class TimeSheetLineCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public Guid ProjectId { get; set; }

	[ClientCallableProperty]
	public Guid AssignmentId { get; set; }

	[ClientCallableProperty]
	public string TaskName { get; set; }

	[ClientCallableProperty]
	public TimeSheetLineClass LineClass { get; set; }

	[ClientCallableProperty]
	public string Comment { get; set; }
}
