using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal class SiteTenantMapping
{
	private Dictionary<Guid, Guid> internalMapping;

	internal Guid this[Guid siteId] => internalMapping[siteId];

	internal SiteTenantMapping(SPWorkItemCollection workItems, WorkItemQueue workItemQueue)
	{
		CommonUtilities.ConfirmNotNull((object)workItems, "workItems");
		CommonUtilities.ConfirmNotNull((object)workItemQueue, "workItemQueue");
		internalMapping = new Dictionary<Guid, Guid>();
		AddSitesToMapping(workItems, workItemQueue);
	}

	internal bool Contains(Guid siteId)
	{
		return internalMapping.ContainsKey(siteId);
	}

	internal void AddSitesToMapping(SPWorkItemCollection workItems, WorkItemQueue workItemQueue)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)workItems, "workItems");
		CommonUtilities.ConfirmNotNull((object)workItemQueue, "workItemQueue");
		foreach (SPWorkItem item in (SPBaseCollection)workItems)
		{
			SPWorkItem val = item;
			if (internalMapping.ContainsKey(val.SiteId))
			{
				continue;
			}
			try
			{
				TranslationPayload translationPayload = TranslationPayload.Create(val.TextPayload);
				internalMapping.Add(val.SiteId, translationPayload.TenantId);
			}
			catch (ArgumentOutOfRangeException ex)
			{
				SPSite val2 = new SPSite(val.SiteId);
				try
				{
					SPWeb val3 = val2.OpenWeb(val.WebId);
					try
					{
						ULS.SendTraceTag(1639113u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "SiteTenantMapping.AddSitesToMapping: WorkItem has an invalid payload, deleting. (Work Item: {0}, Site: {1}, Web: {2}, Exception: {3})", val.Id, val2.Url, val3.Url, ex);
						SPWorkItemCollection val4 = workItems.SubCollection(val2, val3, 0u, checked((uint)((SPBaseCollection)workItems).Count));
						val4.DeleteWorkItem(val.Id);
						workItemQueue.RemoveItem(val);
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
	}
}
