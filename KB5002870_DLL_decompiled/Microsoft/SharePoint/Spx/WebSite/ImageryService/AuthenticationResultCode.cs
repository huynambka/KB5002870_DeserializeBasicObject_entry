using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "AuthenticationResultCode", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
public enum AuthenticationResultCode
{
	[EnumMember]
	None = 0,
	[EnumMember]
	NoCredentials = 1,
	[EnumMember]
	ValidCredentials = 2,
	[EnumMember]
	InvalidCredentials = 3,
	[EnumMember]
	CredentialsExpired = 4,
	[EnumMember]
	NotAuthorized = 7
}
