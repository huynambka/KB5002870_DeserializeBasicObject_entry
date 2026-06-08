using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "ShareDisallowedReasonInfo", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class ShareDisallowedReasonInfo
{
	[DataMember(IsRequired = true)]
	public ShareDisallowedReason DisallowedReason { get; set; }

	[DataMember(IsRequired = true)]
	public ShareServerType ServerType { get; set; }

	[DataMember(IsRequired = true)]
	public string ServerData { get; set; }
}
