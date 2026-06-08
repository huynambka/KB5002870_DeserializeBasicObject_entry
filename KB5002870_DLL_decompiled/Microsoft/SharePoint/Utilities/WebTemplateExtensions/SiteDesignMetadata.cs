using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ClientCallableType(Name = "SiteDesignMetadata", ServerTypeId = "ed4b73e5-ae18-4d8f-a564-1dcdc57f82ad", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class SiteDesignMetadata : SiteDesignCreationInfo
{
	[ClientCallable]
	public Guid Id { get; set; }

	[ClientCallable]
	public int Version { get; set; }
}
