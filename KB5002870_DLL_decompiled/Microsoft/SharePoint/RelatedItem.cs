using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "627C69F5-12E8-46BC-9052-BD5E46E155D3", ValueObject = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class RelatedItem
{
	[ClientCallable]
	internal string ListId { get; set; }

	[ClientCallable]
	internal int ItemId { get; set; }

	[ClientCallable]
	internal string Url { get; set; }

	[ClientCallable]
	internal string Title { get; set; }

	[ClientCallable]
	internal string WebId { get; set; }

	[ClientCallable]
	internal string IconUrl { get; set; }
}
