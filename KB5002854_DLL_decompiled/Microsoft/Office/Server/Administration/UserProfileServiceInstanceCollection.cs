using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class UserProfileServiceInstanceCollection : SPPersistedChildCollection<Microsoft.Office.Server.Administration.UserProfileServiceInstance>
{
	public UserProfileServiceInstanceCollection(SPServer server)
	{
	}
}
