using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

internal class UserSynchronizer
{
	internal const int k_SystemAccountID = 1073741823;

	internal const string profileSchemaVersionKey = "profileSchemaVersion";

	internal UserProfileManager UserProfileManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal UserSynchronizer(SPSite site, Microsoft.Office.Server.UserProfiles.LogObj logObj, Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy, WSSSyncUsageEntry usage, Microsoft.Office.Server.UserProfiles.SyncType syncType)
	{
	}

	internal void SynchFull()
	{
	}

	internal static IList<UserProfile> GetChangedProfiles(bool useChangeLog, DateTime lastSyncTime, long lastRecordId, Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy, Guid partitionID, out DateTime currentSyncTime, out long currentRecordId, Microsoft.Office.Server.UserProfiles.SyncType syncType, List<Regex> excludedAccountsRegex, Microsoft.Office.Server.UserProfiles.LogObj logObj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPField GetFieldFromUserInfoList(SPList userList, string strProfilePropName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SortedList<int, UserProfile> ProfilesFromDataReader(SqlDataReader dr, Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy, Guid partitionID, List<Regex> excludedAccountsRegex, Microsoft.Office.Server.UserProfiles.LogObj logObj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetProfileFromDataReader(UserProfileManager upm, SqlDataReader dr, bool isGroup)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPUser GetRealUser(SPUserCollection uc, int nID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPUser GetRealUser(SPUser user)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
