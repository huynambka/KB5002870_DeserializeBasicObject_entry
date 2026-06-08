using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "IdentityInfo", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class IdentityInfo
{
	[DataMember(IsRequired = true)]
	public string Identifier { get; set; }

	[DataMember(IsRequired = true)]
	public IdentityType IdentityType { get; set; }

	[DataMember(IsRequired = true)]
	public string EmailAddress { get; set; }

	public IdentityInfo()
	{
		Identifier = string.Empty;
		IdentityType = IdentityType.Individual;
		EmailAddress = string.Empty;
	}

	public IdentityInfo(IdentityInfo identityInfo)
	{
		Identifier = identityInfo.Identifier;
		IdentityType = identityInfo.IdentityType;
		EmailAddress = identityInfo.EmailAddress;
	}
}
