using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration;

[DataContract(Namespace = "http://pinpoint.microsoft.com/ns/2011/05/ApplicationIdentityData/Service", Name = "ApplicationIdentityData")]
internal class SPMarketplaceApplicationIdentityData
{
	[DataMember]
	public string AccountId { get; set; }

	[DataMember]
	public string ApplicationClientId { get; set; }

	[DataMember]
	public string ApplicationIdentityId { get; set; }

	[DataMember]
	public string DisplayName { get; set; }

	[DataMember]
	public string Domain { get; set; }

	[DataMember]
	public string RedirectUri { get; set; }
}
