using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[DataContract(Name = "ItineraryWarningSeverity", Namespace = "http://dev.virtualearth.net/webservices/v1/route")]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
public enum ItineraryWarningSeverity
{
	[EnumMember]
	None,
	[EnumMember]
	LowImpact,
	[EnumMember]
	Minor,
	[EnumMember]
	Moderate,
	[EnumMember]
	Serious
}
