using System.Security.Permissions;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "698097B9-BBE7-4C07-A37B-23E2F07BC9A4", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class AddinPlugin
{
	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Title { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Description { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Markup { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public AddinPlugin()
	{
		Title = string.Empty;
		Description = string.Empty;
		Markup = string.Empty;
	}
}
