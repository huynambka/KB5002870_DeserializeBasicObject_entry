using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MemberGroupExistsException : MembershipException
{
	public MemberGroupExistsException()
	{
	}

	public MemberGroupExistsException(string msg)
	{
	}

	public MemberGroupExistsException(string msg, Exception e)
	{
	}
}
