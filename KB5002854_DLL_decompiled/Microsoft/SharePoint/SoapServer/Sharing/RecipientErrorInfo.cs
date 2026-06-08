using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "RecipientErrorInfo", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class RecipientErrorInfo
{
	[DataMember(IsRequired = true)]
	public IdentityInfo Recipient { get; set; }

	[DataMember(IsRequired = true)]
	public RecipientErrorReason ErrorReason { get; set; }

	[DataMember(IsRequired = true)]
	public string ErrorDetail { get; set; }

	[DataMember(IsRequired = false)]
	public string ServerData { get; set; }
}
