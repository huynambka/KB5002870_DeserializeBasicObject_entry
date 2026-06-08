using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "UriScheme", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
public enum UriScheme
{
	[EnumMember]
	Http,
	[EnumMember]
	Https
}
