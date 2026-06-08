using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class DuplicateEntryException : UserProfileException
{
	public DuplicateEntryException(string msg)
	{
	}

	public DuplicateEntryException(string msg, Exception e)
	{
	}
}
