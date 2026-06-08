using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PropertyInvalidFormatException : UserProfileException
{
	public PropertyInvalidFormatException(string msg)
	{
	}

	public PropertyInvalidFormatException(string msg, Exception e)
	{
	}
}
