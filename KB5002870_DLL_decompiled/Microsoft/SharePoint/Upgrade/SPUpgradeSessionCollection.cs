using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[Guid("FF3E22F8-1523-4943-8759-60F35178BDAE")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUpgradeSessionCollection : SPPersistedChildCollection<SPUpgradeSession>
{
	internal SPUpgradeSessionCollection(SPFarm farm)
		: base((SPPersistedObject)farm)
	{
	}
}
