using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PersonalSitePartialCreateException : UserProfileException
{
	public PersonalSitePartialCreateException(string msg)
	{
	}

	public PersonalSitePartialCreateException(string msg, Exception e)
	{
	}
}
