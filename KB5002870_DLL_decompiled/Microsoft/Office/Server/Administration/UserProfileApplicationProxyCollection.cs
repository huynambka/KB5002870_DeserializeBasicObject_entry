using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("30A86604-A264-4a9d-887C-CA1D9F21F22C")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class UserProfileApplicationProxyCollection : SPPersistedChildCollection<Microsoft.Office.Server.Administration.UserProfileApplicationProxy>
{
	internal UserProfileApplicationProxyCollection(Microsoft.Office.Server.Administration.UserProfileServiceProxy serviceProxy)
	{
	}
}
