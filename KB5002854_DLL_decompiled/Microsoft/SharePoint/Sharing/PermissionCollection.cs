using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "77B744E6-3826-444B-AD34-59B8905A44BE", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class PermissionCollection
{
	[ClientCallableProperty(Name = "principals")]
	public List<PrincipalInfo> Principals { get; set; }

	[ClientCallableProperty(Name = "links")]
	public List<LinkInfo> Links { get; set; }

	[ClientCallableProperty(Name = "siteAdmins")]
	public List<PrincipalInfo> SiteAdmins { get; set; }
}
