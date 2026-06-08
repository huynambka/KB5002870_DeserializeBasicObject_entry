using System;
using System.Runtime.Serialization;
using Microsoft.Office.CompliancePolicy.Dar;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Dar;

[DataContract]
public class SPTenantDarTaskInfo
{
	[DataMember]
	public string TenantId { get; set; }

	[DataMember]
	public string PolicyCenterUrl { get; set; }

	[DataMember]
	public int TaskCountTotal { get; set; }

	[DataMember]
	public int[] TaskCountsPerCategory { get; set; }

	[DataMember]
	public DateTime EarliestQueuedTime { get; set; }

	[DataMember]
	public double UsageIndex { get; set; }

	public SPTenantDarTaskInfo()
	{
		TaskCountsPerCategory = new int[Enum.GetNames(typeof(DarTaskCategory)).Length];
	}
}
