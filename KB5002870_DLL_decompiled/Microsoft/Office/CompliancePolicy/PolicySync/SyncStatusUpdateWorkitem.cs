using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[Serializable]
public sealed class SyncStatusUpdateWorkitem : WorkItemBase
{
	public const int MaxBatchSizeNoLimit = 0;

	internal const int DefaultBatchSize = 100;

	private List<UnifiedPolicyStatus> statusUpdates;

	public IEnumerable<UnifiedPolicyStatus> StatusUpdates => statusUpdates;

	public string StatusUpdateSvcUrl { get; private set; }

	public int MaxBatchSize { get; private set; }

	public SyncStatusUpdateWorkitem(string externalIdentity, bool processNow, TenantContext tenantContext, IList<UnifiedPolicyStatus> statusUpdates, string statusUpdateSvcUrl)
		: this(externalIdentity, default(DateTime), processNow, tenantContext, statusUpdates, statusUpdateSvcUrl)
	{
	}

	public SyncStatusUpdateWorkitem(string externalIdentity, bool processNow, TenantContext tenantContext, IList<UnifiedPolicyStatus> statusUpdates, string statusUpdateSvcUrl, int maxBatchSize)
		: this(externalIdentity, default(DateTime), processNow, tenantContext, statusUpdates, statusUpdateSvcUrl, maxBatchSize)
	{
	}

	internal SyncStatusUpdateWorkitem(string externalIdentity, DateTime executeTimeUtc, bool processNow, TenantContext tenantContext, IList<UnifiedPolicyStatus> statusUpdates, string statusUpdateSvcUrl, int maxBatchSize = 0)
		: base(externalIdentity, executeTimeUtc, processNow, tenantContext, hasPersistentBackup: false)
	{
		ArgumentValidator.ThrowIfCollectionNullOrEmpty("statusUpdates", statusUpdates);
		ArgumentValidator.ThrowIfNullOrEmpty("statusUpdateSvcUrl", statusUpdateSvcUrl);
		Guid tenantId = statusUpdates.First().TenantId;
		if (statusUpdates.Any((UnifiedPolicyStatus s) => s.TenantId != tenantId))
		{
			throw new ArgumentException("The collection must contain statuses for a single tenant", "statusUpdates");
		}
		StatusUpdateSvcUrl = statusUpdateSvcUrl;
		base.TryCount = 0;
		MaxBatchSize = maxBatchSize;
		this.statusUpdates = statusUpdates.ToList();
		SetStatusUpdateTenantIds(this.statusUpdates, tenantContext);
	}

	public override bool Merge(WorkItemBase newWorkItem)
	{
		ArgumentValidator.ThrowIfNull("newWorkItem", newWorkItem);
		ArgumentValidator.ThrowIfWrongType("newWorkItem", newWorkItem, typeof(SyncStatusUpdateWorkitem));
		SyncStatusUpdateWorkitem syncStatusUpdateWorkitem = (SyncStatusUpdateWorkitem)newWorkItem;
		foreach (UnifiedPolicyStatus statusUpdate in syncStatusUpdateWorkitem.StatusUpdates)
		{
			int indexOfMatchingStatus = GetIndexOfMatchingStatus(statusUpdates, statusUpdate);
			if (indexOfMatchingStatus >= 0)
			{
				if (statusUpdates[indexOfMatchingStatus].Version.CompareTo(statusUpdate.Version) < 0)
				{
					statusUpdates[indexOfMatchingStatus] = statusUpdate;
				}
			}
			else
			{
				statusUpdates.Add(statusUpdate);
			}
		}
		if (base.ExecuteTimeUTC < newWorkItem.ExecuteTimeUTC)
		{
			base.ExecuteTimeUTC = newWorkItem.ExecuteTimeUTC;
		}
		return true;
	}

	public override bool IsEqual(WorkItemBase newWorkItem)
	{
		return this == newWorkItem;
	}

	public override Guid GetPrimaryKey()
	{
		return StatusUpdates.First().TenantId;
	}

	internal static int GetIndexOfMatchingStatus(IList<UnifiedPolicyStatus> statusCollection, UnifiedPolicyStatus newStatus)
	{
		for (int i = 0; i < statusCollection.Count; i++)
		{
			if (statusCollection[i].ObjectId == newStatus.ObjectId && statusCollection[i].ObjectType == newStatus.ObjectType && statusCollection[i].Workload == newStatus.Workload)
			{
				return i;
			}
		}
		return -1;
	}

	internal static void SetStatusUpdateTenantIds(IList<UnifiedPolicyStatus> statusUpdates, TenantContext tenantContext)
	{
		foreach (UnifiedPolicyStatus item in statusUpdates.Where((UnifiedPolicyStatus status) => status.TenantId == Guid.Empty))
		{
			item.TenantId = tenantContext.TenantId;
		}
	}

	internal bool IsOverLimit()
	{
		if (MaxBatchSize != 0)
		{
			return StatusUpdates.Count() > MaxBatchSize;
		}
		return false;
	}

	internal override WorkItemBase Split()
	{
		if (!IsOverLimit())
		{
			return null;
		}
		SyncStatusUpdateWorkitem result = new SyncStatusUpdateWorkitem(base.ExternalIdentity, base.ExecuteTimeUTC, base.ProcessNow, base.TenantContext, statusUpdates.GetRange(MaxBatchSize, statusUpdates.Count - MaxBatchSize), StatusUpdateSvcUrl, MaxBatchSize);
		statusUpdates = statusUpdates.GetRange(0, MaxBatchSize);
		return result;
	}

	internal override bool RoughCompare(object other)
	{
		if (!(other is SyncStatusUpdateWorkitem syncStatusUpdateWorkitem))
		{
			return false;
		}
		if (statusUpdates.Count == syncStatusUpdateWorkitem.statusUpdates.Count && StatusUpdateSvcUrl.Equals(syncStatusUpdateWorkitem.StatusUpdateSvcUrl, StringComparison.OrdinalIgnoreCase))
		{
			Dictionary<Guid, UnifiedPolicyStatus> dictionary = new Dictionary<Guid, UnifiedPolicyStatus>();
			foreach (UnifiedPolicyStatus statusUpdate in statusUpdates)
			{
				dictionary[statusUpdate.ObjectId] = statusUpdate;
			}
			foreach (UnifiedPolicyStatus statusUpdate2 in syncStatusUpdateWorkitem.statusUpdates)
			{
				if (!dictionary.ContainsKey(statusUpdate2.ObjectId))
				{
					return false;
				}
				UnifiedPolicyStatus unifiedPolicyStatus = dictionary[statusUpdate2.ObjectId];
				if (unifiedPolicyStatus.ErrorCode != statusUpdate2.ErrorCode || unifiedPolicyStatus.ObjectType != statusUpdate2.ObjectType || !unifiedPolicyStatus.Version.Equals(statusUpdate2.Version) || unifiedPolicyStatus.Workload != statusUpdate2.Workload || !(unifiedPolicyStatus.TenantId == statusUpdate2.TenantId))
				{
					return false;
				}
			}
			return base.RoughCompare(syncStatusUpdateWorkitem);
		}
		return false;
	}
}
