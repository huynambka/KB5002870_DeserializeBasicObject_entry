using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "94B03B0E-E73F-42F2-907E-BFA010BEB957", ValueObject = true)]
public class LookupEntryCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public Guid ParentId { get; set; }

	[ClientCallableProperty]
	public decimal SortIndex { get; set; }

	[ClientCallableProperty]
	public string Description { get; set; }

	[ClientCallableProperty]
	public LookupEntryValue Value { get; set; }

	internal Guid AppAlternateId { get; set; }
}
