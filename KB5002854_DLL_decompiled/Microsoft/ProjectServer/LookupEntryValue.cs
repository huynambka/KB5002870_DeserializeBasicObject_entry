using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "25DBC933-6B0B-4EFE-8E18-A64DE9149266", ValueObject = true)]
public class LookupEntryValue
{
	[ClientCallableProperty]
	public decimal NumberValue { get; set; }

	[ClientCallableProperty]
	public DateTime DateValue { get; set; }

	[ClientCallableProperty]
	public string DurationValue { get; set; }

	[ClientCallableProperty]
	public string TextValue { get; set; }
}
