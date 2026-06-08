using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MembershipInvalidValueException : MembershipException
{
	public MembershipInvalidValueException()
	{
	}

	public MembershipInvalidValueException(string msg)
	{
	}

	public MembershipInvalidValueException(string msg, Exception e)
	{
	}
}
