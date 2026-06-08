using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "2B7ABC77-4AEA-4A63-9EEC-EF34A21C8BA1", ValueObject = true)]
public class StatusAssignmentCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public Guid ProjectId { get; set; }

	[ClientCallableProperty]
	public string Comment { get; set; }

	[ClientCallableProperty]
	public StatusTaskCreationInformation Task { get; set; }

	public bool TryParseWork(WorkConverter converter, out double work)
	{
		work = 0.0;
		if (!string.IsNullOrWhiteSpace(Task.Work))
		{
			return converter.TryParse(Task.Work, out work);
		}
		return false;
	}
}
