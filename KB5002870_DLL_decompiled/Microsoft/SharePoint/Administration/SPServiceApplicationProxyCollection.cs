using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("8C3D3223-B175-403A-ADFB-5A65F48BDCFE")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServiceApplicationProxyCollection : SPPersistedChildCollection<SPServiceApplicationProxy>
{
	internal SPServiceApplicationProxyCollection(SPServiceProxy serviceProxy)
		: base((SPPersistedObject)serviceProxy)
	{
	}
}
