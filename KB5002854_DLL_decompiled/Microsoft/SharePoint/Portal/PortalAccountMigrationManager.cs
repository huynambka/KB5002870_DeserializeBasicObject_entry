using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[Obsolete("This class is obsolete.")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PortalAccountMigrationManager : ISPUserMigrator, ISPGroupMigrator
{
	public bool MigrateUserAccount(string oldLogin, string newLogin, bool enforceSidHistory)
	{
		return false;
	}

	public bool MigrateGroup(string oldName, string newName)
	{
		return false;
	}

	public static bool MigrateAccount(string strOldAccountName, string strNewAccountName)
	{
		throw new NotImplementedException();
	}

	public static bool MigrateAccount(string strOldAccountName, string strNewAccountName, bool bEnforceSidHistory)
	{
		throw new NotImplementedException();
	}
}
