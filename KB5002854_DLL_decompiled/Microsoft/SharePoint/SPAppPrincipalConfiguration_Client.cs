using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AppPrincipalConfiguration", ClientLibraryTargets = ClientLibraryTargets.DotNetFramework, ValueObject = true, ServerTypeId = "{358f59ee-7e98-4cc0-9f40-a160ccf3879f}")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPAppPrincipalConfiguration_Client
{
	[ClientCallable]
	public string NameIdentifier { get; set; }

	[ClientCallable]
	public List<string> ApplicationEndpointAuthorities { get; set; }

	[ClientCallable]
	internal List<string> ApplicationPrincipalNames { get; set; }

	[ClientCallable]
	public List<Uri> RedirectAddresses { get; set; }
}
