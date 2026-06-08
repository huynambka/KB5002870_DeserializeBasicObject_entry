using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class UserNotFoundException : UserProfileException
{
	public UserNotFoundException(string msg)
	{
	}

	public UserNotFoundException(string msg, Exception e)
	{
	}

	internal UserNotFoundException(Microsoft.Office.Server.UserProfiles.UserProfileError error)
	{
	}

	internal UserNotFoundException(Microsoft.Office.Server.UserProfiles.UserProfileError error, Exception innerException)
	{
	}
}
