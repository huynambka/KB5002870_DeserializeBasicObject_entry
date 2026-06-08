using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MembershipRequiredValueException : MembershipException
{
	public MembershipRequiredValueException()
	{
	}

	public MembershipRequiredValueException(string msg)
	{
	}

	public MembershipRequiredValueException(string msg, Exception e)
	{
	}
}
