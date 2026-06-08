using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
[KnownType(typeof(PolicyVersion))]
[KnownType(typeof(PublishMonitoringStatus))]
[KnownType(typeof(SyncCallerContext))]
public class PublishMonitoringStatusRequest
{
	[DataMember]
	public SyncCallerContext CallerContext { get; set; }

	[DataMember]
	public IEnumerable<PublishMonitoringStatus> MonitoringStatuses { get; set; }
}
