using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AppPrincipalCredentialReference", ClientLibraryTargets = ClientLibraryTargets.DotNetFramework, ValueObject = true, ServerTypeId = "{aaf308b2-ebdd-4a5b-be65-01bb0ec8c5be}")]
internal sealed class SPAppPrincipalCredentialReference_Client
{
	[ClientCallable]
	internal string NameIdentifier { get; set; }

	[ClientCallable]
	public Guid Id { get; set; }

	[ClientCallable]
	public DateTime NotBefore { get; set; }

	[ClientCallable]
	public DateTime NotAfter { get; set; }
}
