using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.GeocodeService;

[DataContract(Name = "DeviceType", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
public enum DeviceType
{
	[EnumMember]
	Desktop,
	[EnumMember]
	Mobile
}
