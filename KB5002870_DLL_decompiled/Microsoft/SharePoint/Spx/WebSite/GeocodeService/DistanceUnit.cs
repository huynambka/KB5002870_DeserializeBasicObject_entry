using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.GeocodeService;

[DataContract(Name = "DistanceUnit", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
public enum DistanceUnit
{
	[EnumMember]
	Kilometer,
	[EnumMember]
	Mile
}
