using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

internal class ProfileCopier
{
	internal ProfileCopier(Microsoft.Office.Server.UserProfiles.LogObj log, Microsoft.Office.Server.UserProfiles.SyncType syncType)
	{
	}

	internal void ThrowOnAllFailed()
	{
	}

	internal void Copy(SPSite site, SortedList<int, UserProfile> userProfiles, SPList list, Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, WSSSyncUsageEntry usage, Dictionary<UserProfile, SPRegionalSettings> userRegionalSettingsCache, Dictionary<UserProfile, SPLanguageSettings> userLanguageSettingsCache)
	{
	}

	internal void Copy(SPSite site, SortedList<int, UserProfile> userProfiles, SPList list, Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, WSSSyncUsageEntry usage, Dictionary<UserProfile, SPRegionalSettings> userRegionalSettingsCache, Dictionary<UserProfile, SPLanguageSettings> userLanguageSettingsCache, Guid? contentDatabaseId)
	{
	}

	internal static bool IsActive(SPListItem itm, Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
