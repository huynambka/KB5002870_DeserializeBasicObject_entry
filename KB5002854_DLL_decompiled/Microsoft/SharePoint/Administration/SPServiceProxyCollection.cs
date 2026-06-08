using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServiceProxyCollection : SPPersistedChildCollection<SPServiceProxy>
{
	internal SPServiceProxyCollection(SPFarm farm)
		: base((SPPersistedObject)farm)
	{
	}
}
