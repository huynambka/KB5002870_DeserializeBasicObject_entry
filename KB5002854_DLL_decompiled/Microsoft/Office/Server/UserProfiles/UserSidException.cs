using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class UserSidException : UserProfileException
{
	public UserSidException(string msg)
	{
	}

	public UserSidException(string msg, Exception e)
	{
	}
}
