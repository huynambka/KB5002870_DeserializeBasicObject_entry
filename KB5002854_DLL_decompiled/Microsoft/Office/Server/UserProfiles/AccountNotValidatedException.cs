using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AccountNotValidatedException : UserProfileException
{
	public AccountNotValidatedException(string msg)
	{
	}

	public AccountNotValidatedException(string msg, Exception e)
	{
	}
}
