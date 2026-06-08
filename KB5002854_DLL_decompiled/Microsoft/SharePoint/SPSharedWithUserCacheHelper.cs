using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class SPSharedWithUserCacheHelper
{
	internal const string C_Modified_By_FieldName = "Editor";

	internal static bool AddToSharedWithUserCache(SPWeb web, SPListItem item, SPFieldUserValueCollection sharedWithUsersFieldValue, List<string> newlyAddedLoginNames)
	{
		if (web == null || item == null || ((sharedWithUsersFieldValue == null || sharedWithUsersFieldValue.Count == 0) && (newlyAddedLoginNames == null || newlyAddedLoginNames.Count == 0)))
		{
			ULS.SendTraceTag(7094546u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharedWithUserCacheHelper.AddToSharedWithUserCache: cannot add to SharedWithUserCache, SPWeb, SPListItem and sharedWithUsersFieldValue, newlyAddedLoginNames can not be null.");
			return false;
		}
		List<string> list = new List<string>();
		list.Add("Editor");
		List<string> fieldNames = list;
		GetUserFieldsInfo(item, fieldNames);
		Guid siteSubscriptionId = Guid.Empty;
		if (web.Site.SiteSubscription != null)
		{
			siteSubscriptionId = web.Site.SiteSubscription.Id;
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			using SPRecentlySharedItemsManager sPRecentlySharedItemsManager = SPRecentlySharedItemsManager.GetRecentlySharedItemsManager(siteSubscriptionId, ensureSchema: true);
			return sPRecentlySharedItemsManager.CacheRecentlySharedItem(item, sharedWithUsersFieldValue, newlyAddedLoginNames);
		}
	}

	internal static void LogMonitorMsg(uint tag, string message, params object[] data)
	{
		SPReliabilityMonitorBase.WriteRawTag(tag);
		ULS.SendTraceTag(tag, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, message, data);
	}

	internal static void LogMonitorMsg(uint tag, string message, ULSTraceLevel ulsLevel, params object[] data)
	{
		SPReliabilityMonitorBase.WriteRawTag(tag);
		ULS.SendTraceTag(tag, ULSCat.msoulscat_WSS_DocumentSharing, ulsLevel, message, data);
	}

	internal static Dictionary<string, SPUserInfo> GetUserFieldsInfo(SPListItem item, List<string> fieldNames)
	{
		if (item == null)
		{
			throw new ArgumentException("SPSharedWithUserCacheHelper.GetUserFieldsInfo: SPItem passed in is null");
		}
		Dictionary<string, SPUserInfo> dictionary = new Dictionary<string, SPUserInfo>();
		foreach (string fieldName in fieldNames)
		{
			try
			{
				if (!string.IsNullOrWhiteSpace(fieldName) && item.Fields.GetFieldByInternalName(fieldName) is SPFieldUser sPFieldUser && item[fieldName] != null && sPFieldUser.GetFieldValue(item[fieldName].ToString()) is SPFieldUserValue sPFieldUserValue)
				{
					SPUserInfo value = default(SPUserInfo);
					SPUser user = sPFieldUserValue.User;
					if (user != null)
					{
						value.LoginName = user.LoginName;
						value.Name = user.Name;
						value.Email = user.Email;
						dictionary.Add(fieldName, value);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7094548u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "SPSharedWithHelper.GetUserFieldsInfo: failed to user information for item {0} and field {1}, exception: {2}", item.Url, fieldName, ex);
			}
		}
		return dictionary;
	}
}
