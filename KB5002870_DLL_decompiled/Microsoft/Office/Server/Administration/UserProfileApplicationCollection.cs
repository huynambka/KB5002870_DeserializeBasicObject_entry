using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("406281E2-4A23-4bfe-837B-47C1AB846F96")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class UserProfileApplicationCollection : SPPersistedChildCollection<Microsoft.Office.Server.Administration.UserProfileApplication>
{
	internal UserProfileApplicationCollection(Microsoft.Office.Server.Administration.UserProfileService service)
	{
	}
}
