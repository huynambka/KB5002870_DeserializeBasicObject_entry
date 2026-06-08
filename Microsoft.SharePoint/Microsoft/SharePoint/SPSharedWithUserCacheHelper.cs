using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001EB3 RID: 7859
	internal static class SPSharedWithUserCacheHelper
	{
		// Token: 0x06013742 RID: 79682 RVA: 0x0077E144 File Offset: 0x0077C344
		internal static bool AddToSharedWithUserCache(SPWeb web, SPListItem item, SPFieldUserValueCollection sharedWithUsersFieldValue, List<string> newlyAddedLoginNames)
		{
			if (web == null || item == null || ((sharedWithUsersFieldValue == null || sharedWithUsersFieldValue.Count == 0) && (newlyAddedLoginNames == null || newlyAddedLoginNames.Count == 0)))
			{
				ULS.SendTraceTag(7094546U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharedWithUserCacheHelper.AddToSharedWithUserCache: cannot add to SharedWithUserCache, SPWeb, SPListItem and sharedWithUsersFieldValue, newlyAddedLoginNames can not be null.");
				return false;
			}
			List<string> list = new List<string> { "Editor" };
			SPSharedWithUserCacheHelper.GetUserFieldsInfo(item, list);
			Guid guid = Guid.Empty;
			if (web.Site.SiteSubscription != null)
			{
				guid = web.Site.SiteSubscription.Id;
			}
			bool flag;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				using (SPRecentlySharedItemsManager recentlySharedItemsManager = SPRecentlySharedItemsManager.GetRecentlySharedItemsManager(guid, true))
				{
					flag = recentlySharedItemsManager.CacheRecentlySharedItem(item, sharedWithUsersFieldValue, newlyAddedLoginNames);
				}
			}
			return flag;
		}

		// Token: 0x06013743 RID: 79683 RVA: 0x0077E224 File Offset: 0x0077C424
		internal static void LogMonitorMsg(uint tag, string message, params object[] data)
		{
			SPReliabilityMonitorBase.WriteRawTag(tag);
			ULS.SendTraceTag(tag, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, message, data);
		}

		// Token: 0x06013744 RID: 79684 RVA: 0x0077E23B File Offset: 0x0077C43B
		internal static void LogMonitorMsg(uint tag, string message, ULSTraceLevel ulsLevel, params object[] data)
		{
			SPReliabilityMonitorBase.WriteRawTag(tag);
			ULS.SendTraceTag(tag, ULSCat.msoulscat_WSS_DocumentSharing, ulsLevel, message, data);
		}

		// Token: 0x06013745 RID: 79685 RVA: 0x0077E254 File Offset: 0x0077C454
		internal static Dictionary<string, SPUserInfo> GetUserFieldsInfo(SPListItem item, List<string> fieldNames)
		{
			if (item == null)
			{
				throw new ArgumentException("SPSharedWithUserCacheHelper.GetUserFieldsInfo: SPItem passed in is null");
			}
			Dictionary<string, SPUserInfo> dictionary = new Dictionary<string, SPUserInfo>();
			foreach (string text in fieldNames)
			{
				try
				{
					if (!string.IsNullOrWhiteSpace(text))
					{
						SPFieldUser spfieldUser = item.Fields.GetFieldByInternalName(text) as SPFieldUser;
						if (spfieldUser != null && item[text] != null)
						{
							SPFieldUserValue spfieldUserValue = spfieldUser.GetFieldValue(item[text].ToString()) as SPFieldUserValue;
							if (spfieldUserValue != null)
							{
								SPUserInfo spuserInfo = default(SPUserInfo);
								SPUser user = spfieldUserValue.User;
								if (user != null)
								{
									spuserInfo.LoginName = user.LoginName;
									spuserInfo.Name = user.Name;
									spuserInfo.Email = user.Email;
									dictionary.Add(text, spuserInfo);
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7094548U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "SPSharedWithHelper.GetUserFieldsInfo: failed to user information for item {0} and field {1}, exception: {2}", new object[] { item.Url, text, ex });
				}
			}
			return dictionary;
		}

		// Token: 0x0400CAF0 RID: 51952
		internal const string C_Modified_By_FieldName = "Editor";
	}
}
