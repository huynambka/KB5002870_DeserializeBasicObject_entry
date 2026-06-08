using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ExternalAppPrincipalCreationParameters", ClientLibraryTargets = ClientLibraryTargets.DotNetFramework, ServerTypeId = "{5d3a2eae-4870-414e-b9ae-8f1904b28408}", ValueObject = true)]
internal sealed class SPExternalAppPrincipalCreationParameters_Client
{
	[ClientCallable]
	internal string AppIdentifier { get; set; }

	[ClientCallable]
	internal string DisplayName { get; set; }

	[ClientCallable]
	internal List<string> ApplicationEndpointAuthorities { get; set; }

	[ClientCallable]
	internal SPAppPrincipalCredential Credential { get; set; }

	[ClientCallable]
	public List<Uri> RedirectAddresses { get; set; }

	[ClientCallable]
	public bool TrustedForDelegation { get; set; }
}
