using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities;

internal static class ItemEditorsHelper
{
	private const int FetchLimit = 2000;

	internal static IList<SPUser> GetEditors(SPListItem item, DateTime startTime, bool checkPermissions)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		IList<SPUser> result = new List<SPUser>();
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ActivityNotification.GetEditors", TaggingUtilities.ReserveTag(21353372u), TaggingUtilities.ReserveTag(21353373u), TaggingUtilities.ReserveTag(21353374u)))
		{
			try
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
				{
					result = ((!DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.UseActivitiesForEditors)) ? GetEditorsFromChangeCollection(item, startTime, checkPermissions) : GetEditorsFromActivities(item, startTime, checkPermissions));
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
			}
		}
		return result;
	}

	private static IList<SPUser> GetEditorsFromActivities(SPListItem item, DateTime startTime, bool checkPermissions)
	{
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		SPActivityQuery sPActivityQuery = new SPActivityQuery();
		sPActivityQuery.ActivityTypeMaskSQLInternal = SPActivityAccessor.SPActivityTypeSQLInternal.Edit;
		sPActivityQuery.ObjectTypeMaskSQL = SPActivityAccessor.SPActivityObjectTypeSQL.Item | SPActivityAccessor.SPActivityObjectTypeSQL.Folder | SPActivityAccessor.SPActivityObjectTypeSQL.File;
		sPActivityQuery.FetchLimit = 2000;
		SPActivityQuery sPActivityQuery2 = sPActivityQuery;
		SPActivityCollection sPActivityCollection = null;
		SPActivityToken token = null;
		bool flag = false;
		do
		{
			sPActivityQuery2.Token = token;
			sPActivityCollection = new SPActivityCollection(item, sPActivityQuery2);
			foreach (SPActivity item2 in sPActivityCollection)
			{
				if (item2.Time >= startTime)
				{
					token = item2.Token;
					if (item2.SupportsUserInfoFields)
					{
						if (!string.IsNullOrWhiteSpace(item2.Actor.LoginName))
						{
							hashSet2.Add(item2.Actor.LoginName);
							continue;
						}
						ULS.SendTraceTag(22684488u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetEditorsFromActivities: Activity has no login name. Activity Id {0}. Activity user Id = {1}.", item2.Id, item2.Actor.UserId);
					}
					else
					{
						hashSet.Add(item2.Actor.UserId);
					}
					continue;
				}
				flag = true;
				break;
			}
		}
		while (sPActivityCollection.Count == 2000 && !flag);
		int count;
		IList<SPUser> list;
		if (hashSet2.Count > 0)
		{
			count = hashSet2.Count;
			list = GetValidEditors(item, hashSet2, checkPermissions);
		}
		else
		{
			count = hashSet.Count;
			list = new List<SPUser>();
			foreach (int item3 in hashSet)
			{
				SPUser byIDNoThrow = item.Web.SiteUsers.GetByIDNoThrow(item3);
				if (IsValidEditor(byIDNoThrow, item, checkPermissions))
				{
					list.Add(byIDNoThrow);
				}
			}
		}
		ULS.SendTraceTag(21353375u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetEditorsFromActivities: Number of editors found in activities table = {0}. Number of editors with access = {1}", count, list.Count);
		return list;
	}

	private static IList<SPUser> GetEditorsFromChangeCollection(SPListItem item, DateTime startTime, bool checkPermissions)
	{
		SPChangeQuery sPChangeQuery = new SPChangeQuery();
		sPChangeQuery.Update = true;
		sPChangeQuery.Item = true;
		sPChangeQuery.ChangeTokenStart = new SPChangeToken(SPChangeCollection.CollectionScope.List, item.ParentList.ID, startTime);
		sPChangeQuery.IgnoreStartTokenNotFoundError = true;
		sPChangeQuery.RequireSecurityTrim = true;
		sPChangeQuery.FetchLimit = 2000L;
		sPChangeQuery.IncludeUserInfo = true;
		SPChangeQuery sPChangeQuery2 = sPChangeQuery;
		SPChangeCollection sPChangeCollection = null;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		do
		{
			if (sPChangeCollection != null)
			{
				sPChangeQuery2.ChangeTokenStart = sPChangeCollection.LastChangeToken;
			}
			sPChangeCollection = item.GetChanges(sPChangeQuery2);
			if (sPChangeCollection == null || sPChangeCollection.Count <= 0)
			{
				continue;
			}
			foreach (SPChangeItem item2 in sPChangeCollection)
			{
				if (!string.IsNullOrWhiteSpace(item2.EditorLoginName))
				{
					hashSet.Add(item2.EditorLoginName);
				}
				else
				{
					ULS.SendTraceTag(21353376u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetEditorsFromChangeCollection: Change has no login name.");
				}
			}
		}
		while (sPChangeCollection != null && sPChangeCollection.Count == 2000);
		IList<SPUser> list = ((hashSet.Count <= 0) ? new List<SPUser>() : GetValidEditors(item, hashSet, checkPermissions));
		ULS.SendTraceTag(21353377u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetEditorsFromChangeCollection: Number of editors found in event cache table = {0}. Number of editors with access = {1}", hashSet.Count, list.Count);
		return list;
	}

	private static IList<SPUser> GetValidEditors(SPListItem item, HashSet<string> editorLoginNames, bool checkPermissions)
	{
		List<SPUser> list = new List<SPUser>();
		SPUserCollection collectionCore = item.Web.SiteUsers.GetCollectionCore(editorLoginNames.ToArray(), SPUserCollectionFlags.UCF_FetchExtToken | SPUserCollectionFlags.UCF_FetchSTSToken | SPUserCollectionFlags.UCF_IgnoreNonNormalizedUser);
		foreach (SPUser item2 in collectionCore)
		{
			if (IsValidEditor(item2, item, checkPermissions))
			{
				list.Add(item2);
			}
		}
		return list;
	}

	private static bool IsValidEditor(SPUser user, SPListItem item, bool checkPermissions)
	{
		if (!IsValidUser(user))
		{
			ULS.SendTraceTag(21353378u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "IsValidEditor: User is null, hidden or share by link guest user.");
			return false;
		}
		if (checkPermissions)
		{
			ULS.SendTraceTag(21353379u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "IsValidEditor: Validating user permissions. User = {0}.", user.LoginName);
			if (SPSharingPermissionsHelper.DoesUserHavePermissions(user, item, SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems))
			{
				return true;
			}
			ULS.SendTraceTag(21353408u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "IsValidEditor: User doesn't have read permissions. User = {0}.", user.LoginName);
			return false;
		}
		ULS.SendTraceTag(35726548u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "IsValidEditor: checkPermissions is false. No Acl check for User = {0}.", user.LoginName);
		return true;
	}

	private static bool IsValidUser(SPUser user)
	{
		if (user != null && !user.IsHidden && !user.IsHiddenInUI)
		{
			return !user.IsShareByLinkGuestUser;
		}
		return false;
	}
}
