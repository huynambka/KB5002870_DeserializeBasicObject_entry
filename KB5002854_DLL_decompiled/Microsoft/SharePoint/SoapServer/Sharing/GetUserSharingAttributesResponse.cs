using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "GetUserSharingAttributesOperationResponse", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class GetUserSharingAttributesResponse
{
	[DataMember(IsRequired = true)]
	public bool CanShare { get; set; }

	[DataMember(IsRequired = true)]
	public int MaxRecipientsPerShare { get; set; }

	[DataMember(IsRequired = true)]
	public ShareDisallowedReasonInfo ShareDisallowedReasonInfo { get; set; }

	[DataMember(IsRequired = true)]
	public bool CanAccessTokenizedViewLink { get; set; }

	[DataMember(IsRequired = true)]
	public bool CanResetTokenizedViewLink { get; set; }

	[DataMember(IsRequired = true)]
	public bool CanAccessTokenizedEditLink { get; set; }

	[DataMember(IsRequired = true)]
	public bool CanResetTokenizedEditLink { get; set; }

	[DataMember(IsRequired = true)]
	public bool CanAddCustomMessage { get; set; }

	[DataMember(IsRequired = true)]
	public List<NetworkInfo> AvailableNetworks { get; internal set; }

	public GetUserSharingAttributesResponse()
	{
		CanAccessTokenizedViewLink = false;
		CanResetTokenizedViewLink = false;
		CanAccessTokenizedEditLink = false;
		CanResetTokenizedEditLink = false;
		CanAddCustomMessage = true;
		AvailableNetworks = null;
		MaxRecipientsPerShare = int.MaxValue;
	}
}
