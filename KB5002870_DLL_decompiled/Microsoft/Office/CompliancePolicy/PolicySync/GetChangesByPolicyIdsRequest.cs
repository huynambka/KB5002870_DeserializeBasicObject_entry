using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
[KnownType(typeof(PolicyIdsCookie))]
[KnownType(typeof(SyncCallerContext))]
public class GetChangesByPolicyIdsRequest
{
	[DataMember]
	public SyncCallerContext CallerContext { get; set; }

	[DataMember]
	public PolicyIdsCookieCollection PolicyIdsCookies { get; set; }
}
