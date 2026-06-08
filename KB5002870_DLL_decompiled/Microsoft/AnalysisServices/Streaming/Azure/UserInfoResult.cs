using System.Runtime.Serialization;

namespace Microsoft.AnalysisServices.Streaming.Azure;

[DataContract]
public sealed class UserInfoResult
{
	[DataMember]
	public string ObjectId { get; set; }

	[DataMember]
	public string UserPrincipalName { get; set; }

	[DataMember]
	public string TenantId { get; set; }
}
