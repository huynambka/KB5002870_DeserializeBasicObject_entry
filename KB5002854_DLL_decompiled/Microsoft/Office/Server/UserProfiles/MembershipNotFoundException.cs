using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MembershipNotFoundException : MembershipException
{
	public MembershipNotFoundException()
	{
	}

	public MembershipNotFoundException(string msg)
	{
	}

	public MembershipNotFoundException(string msg, Exception e)
	{
	}
}
