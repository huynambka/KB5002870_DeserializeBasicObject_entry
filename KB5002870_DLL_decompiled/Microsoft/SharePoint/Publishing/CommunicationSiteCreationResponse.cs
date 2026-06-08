using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "{5943daac-f1f4-4952-86ab-b99988465db0}", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
internal class CommunicationSiteCreationResponse
{
	[ClientCallable]
	internal SiteStatus SiteStatus { get; set; }

	[ClientCallable]
	internal string SiteUrl { get; set; }
}
