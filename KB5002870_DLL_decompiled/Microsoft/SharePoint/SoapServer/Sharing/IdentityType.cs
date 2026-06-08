using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "IdentityType", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public enum IdentityType
{
	[EnumMember]
	Individual,
	[EnumMember]
	IndividualEmail,
	[EnumMember]
	Group,
	[EnumMember]
	GroupEmail,
	[EnumMember]
	Network,
	[EnumMember]
	Link
}
