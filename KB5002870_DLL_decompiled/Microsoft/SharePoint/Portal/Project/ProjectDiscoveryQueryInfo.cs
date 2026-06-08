using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Project;

[ClientCallableType(Name = "MyRecsQueryInfo", ServerTypeId = "{51ED498A-B66B-490d-BD39-2C9413261D4A}", ValueObject = true)]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProjectDiscoveryQueryInfo
{
	[ClientCallable]
	public bool QueryInfoExists { get; set; }

	[ClientCallable]
	public ProjectDiscoveryCategory Category { get; set; }

	[ClientCallable]
	public string[] ExpertiseTags { get; set; }

	[ClientCallable]
	public string[] InterestTags { get; set; }

	[ClientCallable]
	public string[] SuggestedTags { get; set; }

	[ClientCallable]
	public string[] FollowedUrls { get; set; }
}
