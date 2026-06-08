using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "UserInfo", ServerTypeId = "{A4A306FE-9F8A-4F2E-834C-03605925B872}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class UserInfo
{
	[ClientCallable(IsBeta = true)]
	public string Name { get; internal set; }

	[ClientCallable(IsBeta = true)]
	public string AccountName { get; internal set; }

	[ClientCallable(IsBeta = true)]
	public string Acronym { get; internal set; }

	[ClientCallable(IsBeta = true)]
	public string Color { get; internal set; }
}
