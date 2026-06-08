using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000223 RID: 547
	internal static class ItemEditorsHelper
	{
		// Token: 0x06001D0D RID: 7437 RVA: 0x001C6C6C File Offset: 0x001C4E6C
		internal static IList<SPUser> GetEditors(SPListItem item, DateTime startTime, bool checkPermissions)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			IList<SPUser> list = new List<SPUser>();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ActivityNotification.GetEditors", TaggingUtilities.ReserveTag(21353372U), TaggingUtilities.ReserveTag(21353373U), TaggingUtilities.ReserveTag(21353374U), SPLogType.Engagement, null))
			{
				try
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
					{
						if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.UseActivitiesForEditors, null))
						{
							list = ItemEditorsHelper.GetEditorsFromActivities(item, startTime, checkPermissions);
						}
						else
						{
							list = ItemEditorsHelper.GetEditorsFromChangeCollection(item, startTime, checkPermissions);
						}
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
				}
			}
			return list;
		}

		// Token: 0x06001D0E RID: 7438 RVA: 0x001C6D40 File Offset: 0x001C4F40
		private static IList<SPUser> GetEditorsFromActivities(SPListItem item, DateTime startTime, bool checkPermissions)
		{
			HashSet<int> hashSet = new HashSet<int>();
			HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			SPActivityQuery spactivityQuery = new SPActivityQuery
			{
				ActivityTypeMaskSQLInternal = SPActivityAccessor.SPActivityTypeSQLInternal.Edit,
				ObjectTypeMaskSQL = (SPActivityAccessor.SPActivityObjectTypeSQL.Item | SPActivityAccessor.SPActivityObjectTypeSQL.Folder | SPActivityAccessor.SPActivityObjectTypeSQL.File),
				FetchLimit = 2000
			};
			SPActivityCollection spactivityCollection = null;
			SPActivityToken spactivityToken = null;
			bool flag = false;
			do
			{
				spactivityQuery.Token = spactivityToken;
				spactivityCollection = new SPActivityCollection(item, spactivityQuery, null);
				foreach (object obj in spactivityCollection)
				{
					SPActivity spactivity = (SPActivity)obj;
					if (!(spactivity.Time >= startTime))
					{
						flag = true;
						break;
					}
					spactivityToken = spactivity.Token;
					if (spactivity.SupportsUserInfoFields)
					{
						if (!string.IsNullOrWhiteSpace(spactivity.Actor.LoginName))
						{
							hashSet2.Add(spactivity.Actor.LoginName);
						}
						else
						{
							ULS.SendTraceTag(22684488U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetEditorsFromActivities: Activity has no login name. Activity Id {0}. Activity user Id = {1}.", new object[]
							{
								spactivity.Id,
								spactivity.Actor.UserId
							});
						}
					}
					else
					{
						hashSet.Add(spactivity.Actor.UserId);
					}
				}
			}
			while (spactivityCollection.Count == 2000 && !flag);
			int num;
			IList<SPUser> list;
			if (hashSet2.Count > 0)
			{
				num = hashSet2.Count;
				list = ItemEditorsHelper.GetValidEditors(item, hashSet2, checkPermissions);
			}
			else
			{
				num = hashSet.Count;
				list = new List<SPUser>();
				foreach (int num2 in hashSet)
				{
					SPUser byIDNoThrow = item.Web.SiteUsers.GetByIDNoThrow(num2);
					if (ItemEditorsHelper.IsValidEditor(byIDNoThrow, item, checkPermissions))
					{
						list.Add(byIDNoThrow);
					}
				}
			}
			ULS.SendTraceTag(21353375U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetEditorsFromActivities: Number of editors found in activities table = {0}. Number of editors with access = {1}", new object[] { num, list.Count });
			return list;
		}

		// Token: 0x06001D0F RID: 7439 RVA: 0x001C6F78 File Offset: 0x001C5178
		private static IList<SPUser> GetEditorsFromChangeCollection(SPListItem item, DateTime startTime, bool checkPermissions)
		{
			SPChangeQuery spchangeQuery = new SPChangeQuery
			{
				Update = true,
				Item = true,
				ChangeTokenStart = new SPChangeToken(SPChangeCollection.CollectionScope.List, item.ParentList.ID, startTime),
				IgnoreStartTokenNotFoundError = true,
				RequireSecurityTrim = true,
				FetchLimit = 2000L,
				IncludeUserInfo = true
			};
			SPChangeCollection spchangeCollection = null;
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			do
			{
				if (spchangeCollection != null)
				{
					spchangeQuery.ChangeTokenStart = spchangeCollection.LastChangeToken;
				}
				spchangeCollection = item.GetChanges(spchangeQuery);
				if (spchangeCollection != null && spchangeCollection.Count > 0)
				{
					foreach (object obj in spchangeCollection)
					{
						SPChangeItem spchangeItem = (SPChangeItem)obj;
						if (!string.IsNullOrWhiteSpace(spchangeItem.EditorLoginName))
						{
							hashSet.Add(spchangeItem.EditorLoginName);
						}
						else
						{
							ULS.SendTraceTag(21353376U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetEditorsFromChangeCollection: Change has no login name.");
						}
					}
				}
			}
			while (spchangeCollection != null && spchangeCollection.Count == 2000);
			IList<SPUser> list;
			if (hashSet.Count > 0)
			{
				list = ItemEditorsHelper.GetValidEditors(item, hashSet, checkPermissions);
			}
			else
			{
				list = new List<SPUser>();
			}
			ULS.SendTraceTag(21353377U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetEditorsFromChangeCollection: Number of editors found in event cache table = {0}. Number of editors with access = {1}", new object[] { hashSet.Count, list.Count });
			return list;
		}

		// Token: 0x06001D10 RID: 7440 RVA: 0x001C70F8 File Offset: 0x001C52F8
		private static IList<SPUser> GetValidEditors(SPListItem item, HashSet<string> editorLoginNames, bool checkPermissions)
		{
			List<SPUser> list = new List<SPUser>();
			SPUserCollection collectionCore = item.Web.SiteUsers.GetCollectionCore(editorLoginNames.ToArray<string>(), SPUserCollectionFlags.UCF_FetchExtToken | SPUserCollectionFlags.UCF_FetchSTSToken | SPUserCollectionFlags.UCF_IgnoreNonNormalizedUser);
			foreach (object obj in collectionCore)
			{
				SPUser spuser = (SPUser)obj;
				if (ItemEditorsHelper.IsValidEditor(spuser, item, checkPermissions))
				{
					list.Add(spuser);
				}
			}
			return list;
		}

		// Token: 0x06001D11 RID: 7441 RVA: 0x001C7178 File Offset: 0x001C5378
		private static bool IsValidEditor(SPUser user, SPListItem item, bool checkPermissions)
		{
			if (!ItemEditorsHelper.IsValidUser(user))
			{
				ULS.SendTraceTag(21353378U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "IsValidEditor: User is null, hidden or share by link guest user.");
				return false;
			}
			if (!checkPermissions)
			{
				ULS.SendTraceTag(35726548U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "IsValidEditor: checkPermissions is false. No Acl check for User = {0}.", new object[] { user.LoginName });
				return true;
			}
			ULS.SendTraceTag(21353379U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "IsValidEditor: Validating user permissions. User = {0}.", new object[] { user.LoginName });
			if (SPSharingPermissionsHelper.DoesUserHavePermissions(user, item, SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems))
			{
				return true;
			}
			ULS.SendTraceTag(21353408U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "IsValidEditor: User doesn't have read permissions. User = {0}.", new object[] { user.LoginName });
			return false;
		}

		// Token: 0x06001D12 RID: 7442 RVA: 0x001C722E File Offset: 0x001C542E
		private static bool IsValidUser(SPUser user)
		{
			return user != null && !user.IsHidden && !user.IsHiddenInUI && !user.IsShareByLinkGuestUser;
		}

		// Token: 0x040013D4 RID: 5076
		private const int FetchLimit = 2000;
	}
}
