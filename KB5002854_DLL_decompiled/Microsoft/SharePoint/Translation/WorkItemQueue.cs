using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal class WorkItemQueue
{
	private List<SPWorkItem> workItems;

	internal SPWorkItem FirstWorkItem
	{
		get
		{
			if (workItems.Count == 0)
			{
				return null;
			}
			return workItems[0];
		}
	}

	internal int Count => workItems.Count;

	internal WorkItemQueue(SPWorkItemCollection workItems)
	{
		CommonUtilities.ConfirmNotNull((object)workItems, "workItems");
		this.workItems = new List<SPWorkItem>(((SPBaseCollection)workItems).Count);
		PushAndSort(workItems);
	}

	private WorkItemQueue(List<SPWorkItem> workItems)
	{
		this.workItems = workItems;
	}

	internal void UpdateItem(SPWorkItem itemToUpdate, TranslationPayload newPayload, DateTime updateTime)
	{
		CommonUtilities.ConfirmNotNull((object)itemToUpdate, "item");
		CommonUtilities.ConfirmNotNull((object)newPayload, "payload");
		for (int i = 0; i < workItems.Count; i = checked(i + 1))
		{
			SPWorkItem val = workItems[i];
			if (val.Id == itemToUpdate.Id)
			{
				val.TextPayload = newPayload.Serialize();
				val.DeliveryDate = updateTime;
				workItems[i] = val;
				break;
			}
		}
		Sort();
	}

	internal void RemoveItem(SPWorkItem itemToRemove)
	{
		for (int i = 0; i < workItems.Count; i = checked(i + 1))
		{
			SPWorkItem val = workItems[i];
			if (val.Id == itemToRemove.Id)
			{
				workItems.RemoveAt(i);
				break;
			}
		}
	}

	internal WorkItemQueue Filter(SiteTenantMapping siteTenantMapping, List<Guid> throttledSiteIds, List<Guid> throttledTenantIds)
	{
		if (throttledSiteIds.Count == 0 && throttledTenantIds.Count == 0)
		{
			return this;
		}
		List<SPWorkItem> list = new List<SPWorkItem>();
		foreach (SPWorkItem workItem in workItems)
		{
			Guid item = siteTenantMapping[workItem.SiteId];
			if (!throttledTenantIds.Contains(item) && !throttledSiteIds.Contains(workItem.SiteId))
			{
				list.Add(workItem);
			}
		}
		return new WorkItemQueue(list);
	}

	internal void PushAndSort(SPWorkItemCollection itemsToAdd)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)itemsToAdd, "itemsToAdd");
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (SPWorkItem workItem in workItems)
		{
			hashSet.Add(workItem.Id);
		}
		foreach (SPWorkItem item in (SPBaseCollection)itemsToAdd)
		{
			SPWorkItem val = item;
			if (hashSet.Add(val.Id))
			{
				workItems.Add(val);
				continue;
			}
			ULS.SendTraceTag(2461855u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "WorkItemQueue.PushAndSort: Work item already exists in queue, skipping. (Work Item Id: {0}).", val.Id);
		}
		Sort();
	}

	private void Sort()
	{
		workItems.Sort(WorkItemComparison);
	}

	private static int WorkItemComparison(SPWorkItem first, SPWorkItem second)
	{
		if (first.DeliveryDate < second.DeliveryDate)
		{
			return -1;
		}
		if (first.DeliveryDate > second.DeliveryDate)
		{
			return 1;
		}
		return 0;
	}
}
