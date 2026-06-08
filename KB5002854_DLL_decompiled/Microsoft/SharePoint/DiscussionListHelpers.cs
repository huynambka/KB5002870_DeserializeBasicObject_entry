using System;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class DiscussionListHelpers
{
	internal static void HandleDiscussionItemAdded(SPWeb web, SPListItem item)
	{
		int? parentFolderId = item.GetValue("ParentFolderId", bThrowException: false) as int?;
		if (parentFolderId.HasValue)
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using SPSite sPSite = new SPSite(web.Site.ID);
				using SPWeb sPWeb = sPSite.OpenWeb(web.ID);
				SPList listElevated = sPWeb.Lists[item.ParentList.ID];
				if (listElevated != null)
				{
					SPListItem itemElevated = listElevated.GetItemById(item.ID);
					HandleSaveConflict(delegate
					{
						UpdateDiscussionRoot(listElevated, itemElevated, parentFolderId.Value);
					});
				}
			});
		}
		else
		{
			HandleSaveConflict(delegate
			{
				UpdateDiscussionRootFields(item);
			});
		}
	}

	internal static void HandleDiscussionItemUpdated(SPListItem item)
	{
		if (!(item.GetValue("ParentFolderId", bThrowException: false) as int?).HasValue)
		{
			HandleSaveConflict(delegate
			{
				UpdateDiscussionRootFields(item);
			});
		}
	}

	internal static void HandleDiscussionItemDeleted(SPWeb web, SPList list, SPListItem item)
	{
		int? parentFolderId = item.GetValue("ParentFolderId", bThrowException: false) as int?;
		if (parentFolderId.HasValue)
		{
			HandleSaveConflict(delegate
			{
				UpdateDiscussionRootForDelete(web, list, item.ID, parentFolderId.Value);
			});
		}
	}

	private static void HandleSaveConflict(Action action)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "HandleSaveConflict for method: {0}", new object[1] { action.Method.Name })))
		{
			int num = 0;
			while (num < 5)
			{
				try
				{
					action();
					break;
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(2228625u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Save conflict in Discussion update: " + ex.Message);
					if (num == 5 || !SPUtility.IsSaveConflictException(ex))
					{
						throw;
					}
					Thread.Sleep(100);
					num++;
				}
			}
		}
	}

	private static void UpdateDiscussionRoot(SPList parentList, SPListItem item, int parentFolderId)
	{
		SPQuery sPQuery = SPQuery.TrivialItemQuery(parentFolderId, null);
		sPQuery.ViewFields = "<FieldRef Name=\"ID\"/>";
		sPQuery.SingleItemId = parentFolderId;
		SPListItemCollection items = parentList.GetItems(sPQuery);
		if (items.Count <= 0)
		{
			return;
		}
		SPContext current = SPContext.Current;
		bool contentTypeSetInQueryString = false;
		if (current != null)
		{
			contentTypeSetInQueryString = current.ContentTypeSetInQueryString;
			current.ContentTypeSetInQueryString = false;
		}
		SPListItem sPListItem = items[0];
		sPListItem["DiscussionLastUpdated"] = item[SPBuiltInFieldId.Created];
		if (sPListItem.Fields.ContainsField("LastReplyBy"))
		{
			try
			{
				sPListItem["LastReplyBy"] = item["Author"];
			}
			catch (ArgumentException)
			{
			}
		}
		sPListItem.SystemUpdate(incrementListItemVersion: false);
		if (current != null)
		{
			current.ContentTypeSetInQueryString = contentTypeSetInQueryString;
		}
	}

	private static void UpdateDiscussionRootForDelete(SPWeb web, SPList parentList, int itemId, int parentFolderId)
	{
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(web.Site.ID);
			using SPWeb sPWeb = sPSite.OpenWeb(web.ServerRelativeUrl);
			sPWeb.AllowUnsafeUpdates = true;
			SPList sPList = sPWeb.Lists[parentList.ID];
			SPListItem itemById = sPList.GetItemById(parentFolderId);
			if (itemById.Fields.Contains(SPBuiltInFieldId.BestAnswerId) && itemById[SPBuiltInFieldId.BestAnswerId] as int? == itemId)
			{
				itemById[SPBuiltInFieldId.BestAnswerId] = null;
				itemById.SystemUpdate();
			}
		});
	}

	private static void UpdateDiscussionRootFields(SPListItem item)
	{
		if (!item.Fields.Contains(SPBuiltInFieldId.IsAnswered))
		{
			return;
		}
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
			ULS.SendTraceTag(2228626u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Discussion root item is missing expected fields, IsQuestion and BestAnswerId.");
		}
		if (flag.HasValue && flag.Value)
		{
			if (num.HasValue && num.Value > 0)
			{
				if (!flag2.HasValue || !flag2.Value)
				{
					item[SPBuiltInFieldId.IsAnswered] = true;
					item.SystemUpdate();
				}
			}
			else if (!flag2.HasValue || flag2.Value)
			{
				item[SPBuiltInFieldId.IsAnswered] = false;
				item.SystemUpdate();
			}
		}
		else if (item[SPBuiltInFieldId.IsAnswered] != null)
		{
			item[SPBuiltInFieldId.IsAnswered] = null;
			item.SystemUpdate();
		}
	}
}
