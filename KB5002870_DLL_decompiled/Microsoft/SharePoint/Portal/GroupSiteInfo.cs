using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(ServerTypeId = "{C09C0277-E627-420C-B0EF-B3443E6DBE07}", ValueObject = true)]
public class GroupSiteInfo
{
	[ClientCallable]
	public GroupSiteStatus SiteStatus { get; set; }

	[ClientCallable]
	public Guid GroupId { get; set; }

	[ClientCallable]
	public string SiteUrl { get; set; }

	[ClientCallable]
	public string DocumentsUrl { get; set; }

	[ClientCallable]
	public string ErrorMessage { get; set; }
}
