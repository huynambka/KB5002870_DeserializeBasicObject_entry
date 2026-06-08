using System;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[Serializable]
public sealed class SyncNotificationInfo
{
	public DateTime ArrivalTimeUTC { get; set; }

	public string Id { get; set; }

	public string SyncSvcUrl { get; set; }

	public Workload LogicalWorkload { get; set; }

	public string SyncChangeInfos { get; set; }

	public bool SyncNow { get; set; }

	public bool FullSync { get; set; }

	public string WorkloadCorrelationId { get; set; }

	public SyncNotificationInfo(string id, string syncSvcUrl, Workload logicalWorkload, string[] changeInfos, bool syncNow, bool fullSync)
		: this(id, syncSvcUrl, logicalWorkload, changeInfos, syncNow, fullSync, id)
	{
	}

	public SyncNotificationInfo(string id, string syncSvcUrl, Workload logicalWorkload, string[] changeInfos, bool syncNow, bool fullSync, string workloadCorrelationId)
	{
		ArrivalTimeUTC = DateTime.UtcNow;
		Id = id;
		SyncSvcUrl = syncSvcUrl;
		LogicalWorkload = logicalWorkload;
		SyncNow = syncNow;
		FullSync = fullSync;
		SyncChangeInfos = string.Join(".", changeInfos);
		WorkloadCorrelationId = workloadCorrelationId;
	}

	internal SyncNotificationInfo()
	{
	}
}
