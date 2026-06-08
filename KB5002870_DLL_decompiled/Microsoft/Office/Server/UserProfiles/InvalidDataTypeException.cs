using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InvalidDataTypeException : UserProfileException
{
	public InvalidDataTypeException(string msg, Exception e)
	{
	}

	public InvalidDataTypeException(string msg)
	{
	}
}
