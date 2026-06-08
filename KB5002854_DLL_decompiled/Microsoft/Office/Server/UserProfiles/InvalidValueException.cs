using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InvalidValueException : UserProfileException
{
	public InvalidValueException(string msg)
	{
	}

	public InvalidValueException(string msg, Exception e)
	{
	}
}
