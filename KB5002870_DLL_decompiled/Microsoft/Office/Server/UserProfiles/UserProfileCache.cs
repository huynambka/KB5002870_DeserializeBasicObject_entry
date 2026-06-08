using System;
using System.Collections.Generic;
using Microsoft.Office.Server.UserProfiles.Cache;

namespace Microsoft.Office.Server.UserProfiles;

internal class UserProfileCache
{
	internal static List<UserProfile> GetBulkUserProfiles(UserProfileManager objManager, List<long> recordIdList, bool includeNullsForUnresolvableUsers, ref long lFailedCount)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<Microsoft.Office.Server.UserProfiles.Cache.UserData> GetBulkUserData(UserProfileManager objManager, List<long> recordIdList)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<UserProfile> GetBulkUserProfilesByAccount(UserProfileManager objManager, List<string> accountList, bool includeNullsForUnresolvableUsers, ref long lFailedCount)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<Microsoft.Office.Server.UserProfiles.Cache.UserData> GetBulkUserDataByAccount(UserProfileManager objManager, List<string> accountList)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<UserProfile> GetBulkUserProfilesByEmail(UserProfileManager objManager, List<string> emailList, bool includeNullsForUnresolvableUsers, ref long lFailedCount)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<Microsoft.Office.Server.UserProfiles.Cache.UserData> GetBulkUserDataByEmail(UserProfileManager objManager, List<string> emailList)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<UserProfile> GetBulkUserProfiles(UserProfileManager objManager, List<Guid> userIdList, bool includeNullsForUnresolvableUsers, ref long lFailedCount)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<Microsoft.Office.Server.UserProfiles.Cache.UserData> GetBulkUserDataBySID(UserProfileManager objManager, List<byte[]> sidList)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<UserProfile> GetBulkUserProfilesBySID(UserProfileManager objManager, List<byte[]> sidList, bool includeNullsForUnresolvableUsers, ref long lFailedCount)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetUserProfile(UserProfileManager objManager, long? recordId, Guid gAcct, string strAcct, byte[] bSid, string strEmail, bool doNotResolveToMasterAccount)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.UserProfiles.Cache.UserData GetUserData(UserProfileManager objManager, long? recordId, Guid gAcct, string strAcct, byte[] bSid, string strEmail, bool doNotResolveToMasterAccount)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetUserProfile(UserProfileManager objManager, Guid userId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetUserProfileByEmail(UserProfileManager objManager, string email)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetUserProfileByAccount(UserProfileManager objManager, string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
