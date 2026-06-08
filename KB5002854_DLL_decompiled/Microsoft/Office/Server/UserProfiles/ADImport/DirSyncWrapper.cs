using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.DirectoryServices.Protocols;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal static class DirSyncWrapper
{
	internal static class DirSyncAttributeNames
	{
		internal const string ADSPath = "adspath";

		internal static string[] BookKeepingActiveDirectoryAttributes;

		internal const string InstanceType = "instancetype";

		internal const string IsDeleted = "isDeleted";

		internal const string LastKnownParent = "lastknownparent";

		internal const string USNChanged = "uSNChanged";

		internal const string WhenChanged = "whenChanged";

		internal const string WhenCreated = "whenCreated";
	}

	internal const int DefaultMaximumFailuresPerDirSyncScan = 5000000;

	internal const int DefaultMaximumTermsPerLdapFilter = 100;

	internal static string[] DirSyncUserAndGroupAttributes;

	internal static string ExtendedDNGuidPrefix;

	internal static int GuidStringLength;

	internal static Guid incrementRetryCountInFailedItemsKSId;

	internal static void RecordSourceFailure(SearchResultEntry entry, string message, Dictionary<Guid, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportFailedItems.Failure> itemIdSourceFailures, bool isProfileMultiTenant)
	{
	}

	internal static void CreateDirSyncRequestControlAndRequest(string rootDn, string filter, byte[] cookie, out DirSyncRequestControl dirSyncRC, out SearchRequest request)
	{
	}

	internal static void AddExtendedControls(SearchRequest request)
	{
	}

	internal static bool ExtendedDnHasObjectGuid(string extendedDn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string ObjectGuidStringFromExtendedDN(string extendedDn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string DNFromExtendedDN(string extendedDn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void ScanDirSyncChanges(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration profileConfig, LdapConnection ldapConnection, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportMapping adMapping, string rootDn, string filter, Stopwatch externalTimeSpentInProfile, Stopwatch externalTimeSpentInDirectory, SPUserProfileADImportUsageEntry usage, int loopCount, ref bool fEventLogged)
	{
	}

	internal static void RunFullImport(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration profileConfig, LdapConnection ldapConnection, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportOU importOU, string filter, Stopwatch externalTimeSpentInProfile, Stopwatch externalTimeSpentInDirectory, SPUserProfileADImportUsageEntry usage, ref bool fEventLogged)
	{
	}

	internal static string FindOUPath(LdapConnection ldapConnection, string rootDn, string ou)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string BuildLdapFilterOctetString(byte[] bytes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void ScanFailedItemChanges(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration profileConfig, LdapConnection ldapConnection, string rootDn, Dictionary<Guid, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportFailedItems.Failure> itemIds, Stopwatch externalTimeSpentInProfile, Stopwatch externalTimeSpentInDirectory, out long totalSuccesses, out long totalFailures, out long totalIgnored, out string redirectDC, out bool bailOut, SPUserProfileADImportUsageEntry usage, int loopCount)
	{
	}

	internal static DateTime? GetItemLastModificationDate(LdapConnection ldapConnection, string rootDn, Guid objectGuid)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
