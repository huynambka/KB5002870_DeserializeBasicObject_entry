using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
[KnownType(typeof(SyncCallerContext))]
[KnownType(typeof(TenantCookie))]
[KnownType(typeof(TenantCookieCollection))]
public class GetChangesRequest
{
	[DataMember]
	public SyncCallerContext CallerContext { get; set; }

	[DataMember]
	public TenantCookieCollection TenantCookies { get; set; }
}
