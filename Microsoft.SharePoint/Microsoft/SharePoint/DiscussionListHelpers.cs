using System;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020019EA RID: 6634
	internal static class DiscussionListHelpers
	{
		// Token: 0x06010B82 RID: 68482 RVA: 0x0067710C File Offset: 0x0067530C
		internal static void HandleDiscussionItemAdded(SPWeb web, SPListItem item)
		{
			int? parentFolderId = item.GetValue("ParentFolderId", false) as int?;
			if (parentFolderId != null)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite = new SPSite(web.Site.ID))
					{
						using (SPWeb spweb = spsite.OpenWeb(web.ID))
						{
							SPList listElevated = spweb.Lists[item.ParentList.ID];
							if (listElevated != null)
							{
								SPListItem itemElevated = listElevated.GetItemById(item.ID);
								DiscussionListHelpers.HandleSaveConflict(delegate
								{
									DiscussionListHelpers.UpdateDiscussionRoot(listElevated, itemElevated, parentFolderId.Value);
								});
							}
						}
					}
				});
				return;
			}
			DiscussionListHelpers.HandleSaveConflict(delegate
			{
				DiscussionListHelpers.UpdateDiscussionRootFields(item);
			});
		}

		// Token: 0x06010B83 RID: 68483 RVA: 0x006771A4 File Offset: 0x006753A4
		internal static void HandleDiscussionItemUpdated(SPListItem item)
		{
			if (!(item.GetValue("ParentFolderId", false) is int?))
			{
				DiscussionListHelpers.HandleSaveConflict(delegate
				{
					DiscussionListHelpers.UpdateDiscussionRootFields(item);
				});
			}
		}

		// Token: 0x06010B84 RID: 68484 RVA: 0x0067722C File Offset: 0x0067542C
		internal static void HandleDiscussionItemDeleted(SPWeb web, SPList list, SPListItem item)
		{
			int? parentFolderId = item.GetValue("ParentFolderId", false) as int?;
			if (parentFolderId != null)
			{
				DiscussionListHelpers.HandleSaveConflict(delegate
				{
					DiscussionListHelpers.UpdateDiscussionRootForDelete(web, list, item.ID, parentFolderId.Value);
				});
			}
		}

		// Token: 0x06010B85 RID: 68485 RVA: 0x0067729C File Offset: 0x0067549C
		private static void HandleSaveConflict(Action action)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "HandleSaveConflict for method: {0}", new object[] { action.Method.Name })))
			{
				int i = 0;
				while (i < 5)
				{
					try
					{
						action();
						break;
					}
					catch (SPException ex)
					{
						ULS.SendTraceTag(2228625U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Save conflict in Discussion update: " + ex.Message);
						if (i == 5 || !SPUtility.IsSaveConflictException(ex))
						{
							throw;
						}
						Thread.Sleep(100);
						i++;
					}
				}
			}
		}

		// Token: 0x06010B86 RID: 68486 RVA: 0x0067734C File Offset: 0x0067554C
		private static void UpdateDiscussionRoot(SPList parentList, SPListItem item, int parentFolderId)
		{
			SPQuery spquery = SPQuery.TrivialItemQuery(parentFolderId, null, false);
			spquery.ViewFields = "<FieldRef Name=\"ID\"/>";
			spquery.SingleItemId = parentFolderId;
			SPListItemCollection items = parentList.GetItems(spquery);
			if (items.Count > 0)
			{
				SPContext spcontext = SPContext.Current;
				bool flag = false;
				if (spcontext != null)
				{
					flag = spcontext.ContentTypeSetInQueryString;
					spcontext.ContentTypeSetInQueryString = false;
				}
				SPListItem splistItem = items[0];
				splistItem["DiscussionLastUpdated"] = item[SPBuiltInFieldId.Created];
				if (splistItem.Fields.ContainsField("LastReplyBy"))
				{
					try
					{
						splistItem["LastReplyBy"] = item["Author"];
					}
					catch (ArgumentException)
					{
					}
				}
				splistItem.SystemUpdate(false);
				if (spcontext != null)
				{
					spcontext.ContentTypeSetInQueryString = flag;
				}
			}
		}

		// Token: 0x06010B87 RID: 68487 RVA: 0x0067750C File Offset: 0x0067570C
		private static void UpdateDiscussionRootForDelete(SPWeb web, SPList parentList, int itemId, int parentFolderId)
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(web.Site.ID))
				{
					using (SPWeb spweb = spsite.OpenWeb(web.ServerRelativeUrl))
					{
						spweb.AllowUnsafeUpdates = true;
						SPList splist = spweb.Lists[parentList.ID];
						SPListItem itemById = splist.GetItemById(parentFolderId);
						if (itemById.Fields.Contains(SPBuiltInFieldId.BestAnswerId) && itemById[SPBuiltInFieldId.BestAnswerId] as int? == itemId)
						{
							itemById[SPBuiltInFieldId.BestAnswerId] = null;
							itemById.SystemUpdate();
						}
					}
				}
			});
		}

		// Token: 0x06010B88 RID: 68488 RVA: 0x0067754C File Offset: 0x0067574C
		private static void UpdateDiscussionRootFields(SPListItem item)
		{
			if (item.Fields.Contains(SPBuiltInFieldId.IsAnswered))
			{
				bool? flag = null;
				bool? flag2 = null;
				int? num = null;
				try
				{
					flag = item[SPBuiltInFieldId.IsQuestion] as bool?;
					flag2 = item[SPBuiltInFieldId.IsAnswered] as bool?;
					num = item[SPBuiltInFieldId.BestAnswerId] as int?;
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(2228626U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Discussion root item is missing expected fields, IsQuestion and BestAnswerId.");
				}
				if (flag != null && flag.Value)
				{
					if (num != null && num.Value > 0)
					{
						if (flag2 == null || !flag2.Value)
						{
							item[SPBuiltInFieldId.IsAnswered] = true;
							item.SystemUpdate();
							return;
						}
					}
					else if (flag2 == null || flag2.Value)
					{
						item[SPBuiltInFieldId.IsAnswered] = false;
						item.SystemUpdate();
						return;
					}
				}
				else if (item[SPBuiltInFieldId.IsAnswered] != null)
				{
					item[SPBuiltInFieldId.IsAnswered] = null;
					item.SystemUpdate();
				}
			}
		}
	}
}
