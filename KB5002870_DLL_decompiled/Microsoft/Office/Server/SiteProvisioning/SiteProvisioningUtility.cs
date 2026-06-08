using System;
using System.Globalization;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.SiteProvisioning;

internal class SiteProvisioningUtility
{
	public static bool DeletedSiteExists(SPSite contextSite, string siteUrl, out SPDeletedSite outDeletedSite)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool DoesSiteMasterExist(SPSite rootSite, string siteUrl, string webTemplate, out SPContentDatabase contentDatabase)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string EnsureLeadingSlash(string url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string EnsureTrailingAndLeadingSlash(string url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetServerRelativeUrl(Uri siteUri)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string StripVersionFromWebTemplateId(string webTemplateWithVersion)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void RunWithCorrelationId(Guid correlationId, Microsoft.Office.Server.UserProfiles.Helpers.CodeToRunWithCorrelation delegateToRunWithCorrelation)
	{
	}

	internal static bool CompareSids(string username, string userSid, bool userSidIsWindowsAccount, SPUser objOwner, SPSite site)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static long GetExecutionTime(SPMonitoredScope scope)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsExistingSiteException(Exception ex)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetTenantAdminLoginName(SPSite rootSite)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetClaimsEnabledOwnerLogin(string owner, SPSite rootSite)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPCompatibilityRange GetCompatibilityRange(SPSite rootSite)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void SetLocaleToRootSiteLocale(CultureInfo rootSiteLocale, ref string strError, SPWeb newRootWeb)
	{
	}

	internal static void SetOwnerAsSiteCollectionAdmin(string owner, ref string strError, SPWeb newRootWeb)
	{
	}

	internal static string ClaimsEncodeCreatorLoginIfPossible(string creatorUpn, SPSite rootSite)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
