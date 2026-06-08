using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "UsageInfo", ServerTypeId = "7ec28504-35f9-4fcf-a09f-401024417292", ValueObject = true)]
internal class SPUsageInfo_Client
{
	private long m_storage;

	private double m_storagePercentage;

	private long m_bandwidth;

	private long m_visits;

	private long m_hits;

	private long m_discussionStorage;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
	[ClientCallable]
	public long Storage => m_storage;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = 1)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
	[ClientCallable]
	public double StoragePercentageUsed => m_storagePercentage;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
	[ClientCallable]
	public long Bandwidth => m_bandwidth;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
	[ClientCallable]
	public long Visits => m_visits;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
	[ClientCallable]
	public long Hits => m_hits;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
	[ClientCallable]
	public long DiscussionStorage => m_discussionStorage;

	internal SPUsageInfo_Client()
	{
	}

	internal SPUsageInfo_Client(SPSite.UsageInfo usage, SPQuota quota)
	{
		m_storage = usage.Storage;
		if (quota != null && quota.StorageMaximumLevel != 0)
		{
			m_storagePercentage = (double)m_storage / (double)quota.StorageMaximumLevel;
		}
		m_bandwidth = usage.Bandwidth;
		m_visits = usage.Visits;
		m_hits = usage.Hits;
		m_discussionStorage = usage.DiscussionStorage;
	}
}
