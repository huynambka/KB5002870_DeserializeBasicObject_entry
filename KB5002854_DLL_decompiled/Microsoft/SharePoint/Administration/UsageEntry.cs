using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration;

[ClientCallableType(Name = "UsageEntry", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{6DFA6EB7-93AF-4625-95EA-508B84BE1751}")]
internal sealed class UsageEntry
{
	[ClientCallable]
	public int EventTypeId { get; set; }

	[ClientCallable]
	public string ItemId { get; set; }

	[ClientCallable]
	public Guid Site { get; set; }

	[ClientCallable]
	public Guid ScopeId { get; set; }

	[ClientCallable]
	public string User { get; set; }

	[ClientCallable]
	public UsageEntry()
	{
		EventTypeId = -1;
		ItemId = null;
		Site = Guid.Empty;
		ScopeId = Guid.Empty;
		User = null;
	}
}
