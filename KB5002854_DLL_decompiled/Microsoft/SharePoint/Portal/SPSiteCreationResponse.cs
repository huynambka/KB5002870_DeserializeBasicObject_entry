using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(ServerTypeId = "{D37ACF09-D317-4343-84F6-0E9B2551F20F}", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
public class SPSiteCreationResponse
{
	[ClientCallable]
	internal SiteStatus SiteStatus { get; set; }

	[ClientCallable]
	internal string SiteUrl { get; set; }
}
