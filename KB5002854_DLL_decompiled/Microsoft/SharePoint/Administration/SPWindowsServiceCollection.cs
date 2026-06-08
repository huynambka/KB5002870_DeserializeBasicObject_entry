using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("9D73F8B1-3198-4f86-BCC9-22C1DE8D05B7")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWindowsServiceCollection : SPPersistedChildCollection<SPWindowsService>
{
	internal SPWindowsServiceCollection(SPFarm farm)
		: base((SPPersistedObject)farm)
	{
	}
}
