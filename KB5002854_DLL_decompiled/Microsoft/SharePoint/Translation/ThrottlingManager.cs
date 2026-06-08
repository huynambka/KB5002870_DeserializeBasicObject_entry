using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal class ThrottlingManager
{
	private WorkItemQueue workItemQueue;

	private TranslationThrottlingSettings settings;

	private List<Guid> throttledSites;

	private List<Guid> throttledTenants;

	private Dictionary<Guid, TimeSpan> siteQuota;

	private Dictionary<Guid, TimeSpan> tenantQuota;

	private SiteTenantMapping siteTenantMapping;

	internal ThrottlingManager(SPWorkItemCollection workItems, TranslationThrottlingSettings settings)
	{
		CommonUtilities.ConfirmNotNull((object)workItems, "workItems");
		CommonUtilities.ConfirmNotNull((object)settings, "settings");
		workItemQueue = new WorkItemQueue(workItems);
		siteTenantMapping = new SiteTenantMapping(workItems, workItemQueue);
		this.settings = settings;
		throttledSites = new List<Guid>();
		throttledTenants = new List<Guid>();
		siteQuota = new Dictionary<Guid, TimeSpan>();
		tenantQuota = new Dictionary<Guid, TimeSpan>();
		ULS.SendTraceTag(1639114u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ThrottlingManager: Successfully constructed ThrottlingManager. (Number of Work Items: {0}, Content DB: {1})", ((SPBaseCollection)workItems).Count, ((SPPersistedObject)workItems.ContentDatabase).Name);
	}

	internal void UpdateWorkItem(SPWorkItem workItem, SPWorkItemCollection workItems, ProcessWorkItemResult workItemResults, RecordCollection records, SPSite site, SPWeb web, TimeSpan itemDuration, TranslationPayload payload)
	{
		Guid iD = site.ID;
		Guid guid = Guid.Empty;
		if (siteTenantMapping.Contains(iD))
		{
			guid = siteTenantMapping[iD];
		}
		SPUser byID = web.SiteUsers.GetByID(workItem.UserId);
		SPList val = default(SPList);
		CommonUtilities.TryGetListByUrl(site.RootWeb, "Translation Status", ref val);
		if (val != null)
		{
			try
			{
				StateVisitor visitor = new StateVisitor(workItem, val, web, byID);
				records.Accept(visitor, RecordVisitOrder.None, latestSuccessesOnly: false, excludePreviouslyVisited: false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1639115u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "ThrottlingManager.GetNextWorkItem: StateVisitor failed, skipping state update. (Work Item: {0}, Site: {1}, Tenant: {2}, Exception: {3}).", workItem.Id, site.Url, (guid == Guid.Empty) ? "No Tenant" : guid.ToString("B", CultureInfo.InvariantCulture), ex);
				if (CommonUtilities.IsFatalException(ex))
				{
					throw;
				}
			}
		}
		checked
		{
			if (records == null || payload == null || workItemResults == ProcessWorkItemResult.Succeeded || workItemResults == ProcessWorkItemResult.Failed)
			{
				SPWorkItemCollection val2 = workItems.SubCollection(site, web, 0u, (uint)((SPBaseCollection)workItems).Count);
				val2.DeleteWorkItem(workItem.Id);
				workItemQueue.RemoveItem(workItem);
				switch (workItemResults)
				{
				case ProcessWorkItemResult.Succeeded:
					ULS.SendTraceTag(1639116u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ThrottlingManager.UpdateWorkItem: Work Item has completed.  (Work Item Id: {0}, Site Url: {1}, Site Id: {2}, Tenant Id: {3}, Duration: {4})", workItem.Id, site.Url, iD, (guid == Guid.Empty) ? "No Tenant" : guid.ToString("B"), itemDuration);
					break;
				case ProcessWorkItemResult.Failed:
					ULS.SendTraceTag(1639117u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ThrottlingManager.UpdateWorkItem: Work Item has failed.  (Work Item Id: {0}, Site Url: {1}, Site Id: {2}, Tenant Id: {3}, Duration: {4})", workItem.Id, site.Url, iD, (guid == Guid.Empty) ? "No Tenant" : guid.ToString("B"), itemDuration);
					break;
				}
			}
			else if (workItemResults == ProcessWorkItemResult.Throttled)
			{
				DateTime utcNow = DateTime.UtcNow;
				SPWorkItemCollection val3 = workItems.SubCollection(site, web, 0u, (uint)((SPBaseCollection)workItems).Count);
				val3.UpdateWorkItem(workItem.Id, utcNow, (byte[])null, payload.Serialize());
				workItemQueue.UpdateItem(workItem, payload, utcNow);
				ULS.SendTraceTag(1639118u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ThrottlingManager.UpdateWorkItem: Work Item has not completed, and will resume later.  (Work Item Id: {0}, Site Url: {1}, Site Id: {2}, Tenant Id: {3}, Duration: {4})", workItem.Id, site.Url, iD, (guid == Guid.Empty) ? "No Tenant" : guid.ToString("B"), itemDuration);
			}
			else
			{
				DateTime utcNow2 = DateTime.UtcNow;
				SPWorkItemCollection val4 = workItems.SubCollection(site, web, 0u, (uint)((SPBaseCollection)workItems).Count);
				val4.UpdateWorkItem(workItem.Id, utcNow2, (byte[])null, workItem.TextPayload);
				workItemQueue.RemoveItem(workItem);
				ULS.SendTraceTag(1639119u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ThrottlingManager.UpdateWorkItem: Work item has been delayed until next iteration.  (Work Item Id: {0}, Site Url: {1}, Site Id: {2}, Tenant Id: {3}, Duration: {4})", workItem.Id, site.Url, iD, guid, itemDuration);
			}
			ULS.SendTraceTag(1639120u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "ThrottlingManager.UpdateWorkItem: Updating site quota.  (Url: {0}, Site Id: {1}, Work Item Id: {2})", site.Url, iD, workItem.Id);
			if (siteQuota.TryGetValue(iD, out var value))
			{
				siteQuota[iD] = value + itemDuration;
			}
			else
			{
				siteQuota.Add(iD, itemDuration);
			}
			if (siteQuota[iD] >= settings.SiteMaximumTimeSpan)
			{
				throttledSites.Add(iD);
				ULS.SendTraceTag(1639121u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ThrottlingManager.UpdateWorkItem: Site has exceeded its time quota. Further jobs from this site will be throttled.  (Url: {0}, Site Id: {1}, Site Quota: {2}, Site Maximum: {3})", site.Url, iD, siteQuota[iD], settings.SiteMaximumTimeSpan.ToString());
				ULSEvent.eventTranslationSiteCollectionThrottled.Send(iD.ToString("B"), settings.SiteQuota.ToString(CultureInfo.InvariantCulture));
			}
			ULS.SendTraceTag(1639122u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "ThrottlingManager.UpdateWorkItem: Updating tenant quota.  (Tenant Id: {0}, Work Item Id: {1})", (guid == Guid.Empty) ? "No Tenant" : guid.ToString("B"), workItem.Id);
			if (tenantQuota.TryGetValue(guid, out value))
			{
				tenantQuota[guid] = value + itemDuration;
			}
			else
			{
				tenantQuota.Add(guid, itemDuration);
			}
			if (tenantQuota[guid] >= settings.TenantMaximumTimeSpan)
			{
				throttledTenants.Add(guid);
				ULS.SendTraceTag(1639123u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ThrottlingManager.UpdateWorkItem: Tenant has exceeded its time quota. Further jobs from this tenant will be throttled.  (Tenant Id: {0}, Tenant Quota: {1}, Tenant Maximum: {2})", (guid == Guid.Empty) ? "No Tenant" : guid.ToString("B"), tenantQuota[guid], settings.TenantMaximumTimeSpan.ToString());
				ULSEvent.eventTranslationTenantThrottled.Send(iD.ToString("B"), settings.TenantQuota.ToString(CultureInfo.InvariantCulture));
			}
		}
	}

	internal SPWorkItem GetNextWorkItem(out DateTime yieldTime, bool shouldStop)
	{
		if (this.workItemQueue.Count == 0 || shouldStop)
		{
			yieldTime = DateTime.UtcNow;
			if (this.workItemQueue.Count == 0)
			{
				ULS.SendTraceTag(1639124u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ThrottlingManager.GetNextWorkItem: No pending work items remain, Timer Job has completed.");
			}
			else if (shouldStop)
			{
				ULS.SendTraceTag(1639125u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ThrottlingManager.GetNextWorkItem: Timer Job requested stop.");
			}
			return null;
		}
		WorkItemQueue workItemQueue = this.workItemQueue.Filter(siteTenantMapping, throttledSites, throttledTenants);
		if (workItemQueue.Count == 0)
		{
			ResetThrottledSites();
			workItemQueue = this.workItemQueue.Filter(siteTenantMapping, throttledSites, throttledTenants);
			if (workItemQueue.Count == 0)
			{
				ResetThrottledTenants();
				workItemQueue = this.workItemQueue.Filter(siteTenantMapping, throttledSites, throttledTenants);
			}
		}
		SPWorkItem firstWorkItem = workItemQueue.FirstWorkItem;
		TimeSpan value;
		TimeSpan timeSpan = settings.TenantMaximumTimeSpan - (tenantQuota.TryGetValue(siteTenantMapping[firstWorkItem.SiteId], out value) ? value : default(TimeSpan));
		TimeSpan timeSpan2 = settings.SiteMaximumTimeSpan - (siteQuota.TryGetValue(firstWorkItem.SiteId, out value) ? value : default(TimeSpan));
		DateTime utcNow = DateTime.UtcNow;
		yieldTime = MinimumYieldTime(utcNow + timeSpan2, utcNow + timeSpan);
		ULS.SendTraceTag(1639127u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ThrottlingManager.GetNextWorkItem: Successfully selected next work item (Work Item Id: {0}, Yield Time(UTC): {1}).", firstWorkItem.Id, yieldTime);
		return firstWorkItem;
	}

	internal void EnqueueAdditionalWorkItems(SPWorkItemCollection moreItems)
	{
		CommonUtilities.ConfirmNotNull((object)moreItems, "moreItems");
		workItemQueue.PushAndSort(moreItems);
		siteTenantMapping.AddSitesToMapping(moreItems, workItemQueue);
	}

	private static DateTime MinimumYieldTime(DateTime siteMaxTime, DateTime tenantMaxTime)
	{
		if (siteMaxTime <= tenantMaxTime)
		{
			return siteMaxTime;
		}
		return tenantMaxTime;
	}

	private void ResetThrottledSites()
	{
		ULS.SendTraceTag(1639128u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ThrottlingManager.ResetThrottledSites: No un-throttled available sites, resetting quotas.");
		throttledSites.Clear();
		siteQuota.Clear();
	}

	private void ResetThrottledTenants()
	{
		ULS.SendTraceTag(1639129u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ThrottlingManager.ResetThrottledTenants: No un-throttled available tenants, resetting quotas.");
		if (throttledSites.Count > 0 || siteQuota.Count > 0)
		{
			ResetThrottledSites();
		}
		throttledTenants.Clear();
		tenantQuota.Clear();
	}
}
