using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PropagateListItemWorkItem
{
	private List<Guid> listItemIds;

	public Guid siteId { get; set; }

	public Guid webId { get; set; }

	public Guid listId { get; set; }

	public List<Guid> itemIds
	{
		get
		{
			return listItemIds;
		}
		set
		{
			listItemIds = value;
		}
	}

	private void Enque()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(siteId);
			try
			{
				ULS.SendTraceTag(1406733u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Propagate List Item work item enqueing");
				val.AddWorkItem(default(Guid), DateTime.UtcNow, PropagateListItemJob.PropagateListItemWorkItemGuid, webId, listId, 1, false, Guid.Empty, Guid.Empty, 0, (byte[])null, Serialize(this), Guid.Empty);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	public PropagateListItemWorkItem()
	{
	}

	public static void CreateAndEnqueueWorkItem(Guid site, Guid web, Guid list, List<Guid> items)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPSite val = new SPSite(site);
		try
		{
			SPWeb val2 = val.OpenWeb(web);
			try
			{
				SPList val3 = val2.Lists[list];
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val3.ParentWeb);
				if (val3.ID == publishingWeb.PagesListId)
				{
					foreach (Guid item in items)
					{
						SPListItem itemByUniqueId = val3.GetItemByUniqueId(item);
						VariationWorkItemHelper.EnqueuePropagatePageWorkItem(val, val2, ((SPItem)itemByUniqueId).ID, VariationJobType.SyncPagesButtonClick, DateTime.UtcNow, null);
					}
					return;
				}
				PropagateListItemWorkItem propagateListItemWorkItem = new PropagateListItemWorkItem(site, web, list, items);
				propagateListItemWorkItem.Enque();
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private PropagateListItemWorkItem(Guid site, Guid web, Guid list, List<Guid> items)
	{
		siteId = site;
		webId = web;
		listId = list;
		listItemIds = items;
	}

	public static PropagateListItemWorkItem Deserialize(string str)
	{
		PropagateListItemWorkItem result = new PropagateListItemWorkItem();
		try
		{
			result = CommonUtilities.DeserializeObjectFromXml<PropagateListItemWorkItem>(str);
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(1406734u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "Aborting variations operation because payload was not in the expected format: {0}. Exception: {1}", str, ex.Message);
		}
		return result;
	}

	public static string Serialize(PropagateListItemWorkItem obj)
	{
		return CommonUtilities.SerializeObjectToXml(obj);
	}
}
