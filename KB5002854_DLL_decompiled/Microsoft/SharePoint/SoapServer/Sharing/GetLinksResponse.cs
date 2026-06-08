using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "GetLinksOperationResponse", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class GetLinksResponse
{
	[DataMember(IsRequired = true)]
	public string TokenizedViewLink { get; set; }

	[DataMember(IsRequired = true)]
	public string TokenizedEditLink { get; set; }

	public GetLinksResponse()
	{
		TokenizedViewLink = string.Empty;
		TokenizedEditLink = string.Empty;
	}
}
