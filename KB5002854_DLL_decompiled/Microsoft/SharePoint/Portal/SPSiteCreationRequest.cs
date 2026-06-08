using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(ServerTypeId = "{81FB1302-F2EE-4AB6-8526-7EC487DF5D25}", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
public class SPSiteCreationRequest
{
	[ClientCallable]
	internal string WebTemplate { get; set; }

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
	internal int Lcid { get; set; }

	[ClientCallable]
	internal bool ShareByEmailEnabled { get; set; }

	[ClientCallable(IsBeta = true)]
	internal Guid WebTemplateExtensionId { get; set; }
}
