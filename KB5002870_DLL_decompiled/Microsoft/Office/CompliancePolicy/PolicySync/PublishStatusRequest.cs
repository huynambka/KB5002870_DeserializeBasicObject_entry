using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
[KnownType(typeof(PolicyVersion))]
[KnownType(typeof(SyncCallerContext))]
[KnownType(typeof(UnifiedPolicyStatus))]
public class PublishStatusRequest
{
	[DataMember]
	public SyncCallerContext CallerContext { get; set; }

	[DataMember]
	public IEnumerable<UnifiedPolicyStatus> ConfigurationStatuses { get; set; }
}
