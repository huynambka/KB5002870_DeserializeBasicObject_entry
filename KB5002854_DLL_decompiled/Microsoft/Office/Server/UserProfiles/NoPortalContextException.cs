using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class NoPortalContextException : UserProfileException
{
	public NoPortalContextException()
	{
	}

	public NoPortalContextException(string msg)
	{
	}
}
