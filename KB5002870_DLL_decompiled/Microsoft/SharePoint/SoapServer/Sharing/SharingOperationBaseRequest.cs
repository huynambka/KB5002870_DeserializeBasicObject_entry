using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "SharingOperationBaseRequest", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class SharingOperationBaseRequest
{
	[DataMember(IsRequired = true)]
	public string ClientAppId { get; set; }

	[DataMember(IsRequired = true)]
	public string Market { get; set; }

	public SharingOperationBaseRequest()
	{
		ClientAppId = "Microsoft SharePoint 15.0";
		Market = "en-us";
	}
}
