using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "871AABF6-6AD2-481A-8F7A-0EC5AE4613D3", ValueObject = true)]
public class CalendarCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public Guid OriginalId { get; set; }

	[ClientCallableProperty]
	public string Name { get; set; }
}
