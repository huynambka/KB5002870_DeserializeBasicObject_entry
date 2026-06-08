using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ClientCallableType(Name = "SiteScriptUpdateInfo", ServerTypeId = "79576061-73e2-4784-b714-bf5f33274c41", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class SiteScriptUpdateInfo : SiteScriptCreationInfo
{
	[ClientCallable]
	public int Version { get; set; }

	[ClientCallable]
	public Guid Id { get; set; }
}
