using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[DataContract(Name = "TravelMode", Namespace = "http://dev.virtualearth.net/webservices/v1/route")]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
public enum TravelMode
{
	[EnumMember]
	Driving,
	[EnumMember]
	Walking
}
