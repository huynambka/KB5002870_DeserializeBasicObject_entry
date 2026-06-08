using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "{62bbd220-22fd-4b9c-bfce-f59e6f5988b8}", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
internal class CommunicationSiteCreationRequest
{
	[ClientCallable]
	internal string Title { get; set; }

	[ClientCallable]
	internal string Url { get; set; }

	[ClientCallable]
	internal string Description { get; set; }

	[ClientCallable]
	internal string Classification { get; set; }

	[ClientCallable]
	internal Guid SiteDesignId { get; set; }

	[ClientCallable]
	internal int lcid { get; set; }

	[ClientCallable]
	internal bool AllowFileSharingForGuestUsers { get; set; }

	[ClientCallable(IsBeta = true)]
	internal Guid WebTemplateExtensionId { get; set; }
}
