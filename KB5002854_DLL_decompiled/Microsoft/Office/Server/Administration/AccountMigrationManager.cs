using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class AccountMigrationManager
{
	internal static bool MigrateAccount(Guid partitionID, Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, string strOldAccountName, string strNewAccountName, IEnumerable<byte[]> allowedOldBinaryIds, byte[] newBinaryId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void MigrateOneAccount(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionID, string strOldAccountName, byte[] oldUserSid, string strNewAccountName, byte[] newUserSid, string personalSiteReaders)
	{
	}

	internal static string GetMigratedPersonalSiteReaders(string existingReaders, string strOldAccountName, string strNewAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool MigrateGroupAccount(Guid partitionID, Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, string strOldAccountName, string strNewAccountName, IEnumerable<byte[]> allowedOldBinaryIds, byte[] newBinaryId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
