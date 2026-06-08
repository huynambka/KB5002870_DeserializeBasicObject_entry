using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "D9571758-4216-4B89-815F-68540FAFD74A", ValueObject = true)]
public class TaskCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public Guid AddAfterId { get; set; }

	[ClientCallableProperty]
	public Guid ParentId { get; set; }

	[ClientCallableProperty]
	public string Name { get; set; }

	[ClientCallableProperty]
	public string Notes { get; set; }

	[ClientCallableProperty]
	public DateTime Start { get; set; }

	[ClientCallableProperty]
	public DateTime Finish { get; set; }

	[ClientCallableProperty]
	public string Duration { get; set; }

	[ClientCallableProperty]
	public bool IsManual { get; set; }

	[ClientCallableProperty]
	public SPUser StatusManager { get; set; }
}
