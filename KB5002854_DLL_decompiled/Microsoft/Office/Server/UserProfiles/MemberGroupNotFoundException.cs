using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MemberGroupNotFoundException : MembershipException
{
	public MemberGroupNotFoundException()
	{
	}

	public MemberGroupNotFoundException(string msg)
	{
	}

	public MemberGroupNotFoundException(string msg, Exception e)
	{
	}
}
