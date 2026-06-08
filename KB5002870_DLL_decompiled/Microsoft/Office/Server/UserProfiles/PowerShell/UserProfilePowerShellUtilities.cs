using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.UserProfiles.PowerShell;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal static class UserProfilePowerShellUtilities
{
	[Flags]
	internal enum AclRights : ulong
	{
		None = 0uL,
		Read = 1uL
	}

	internal const string MySiteReaderACL = "MySiteReaderACL";

	internal const string SiteNameFormatBlock = "Block";

	internal const string SiteNameFormatNone = "None";

	internal const string SiteNameFormatResolve = "Resolve";

	internal const string UserACL = "UserACL";

	internal static Exception ValidateMySiteHostLocation(SPSitePipeBind sitePipeBind)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Exception ValidateMySiteHostLocation(SPSitePipeBind sitePipeBind, SPServiceApplicationProxy serviceAppProxy, SPSiteSubscription siteSubscription)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void TagsAndNotesDeprecationStub(string operationName)
	{
	}

	internal static Exception ValidateMySiteManagedPath(SPPrefixPipeBind prefixPipeBind, SPSitePipeBind sitePipeBind)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPPrefix GetMySiteManagedPath(SPPrefixPipeBind prefixPipeBind, SPSite siteMySiteHost)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Exception ValidateSiteNamingConflictResolution(string siteNamingConflictResolution, SPSitePipeBind sitePipeBind)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SiteNameFormat GetSiteNamingConflictResolution(string siteNamingConflictResolution)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Exception ValidateSiteSubscription(SPServiceApplicationProxy serviceApplicationProxy, SPSiteSubscriptionPipeBind siteSubscriptionPipeBind, out Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetPSCredentialUserName(PSCredential credential)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
