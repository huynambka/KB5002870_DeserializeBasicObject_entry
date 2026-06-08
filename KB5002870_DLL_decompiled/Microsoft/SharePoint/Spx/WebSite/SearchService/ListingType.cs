using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "ListingType", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
public enum ListingType
{
	[EnumMember]
	Business,
	[EnumMember]
	CommunityContent,
	[EnumMember]
	Person,
	[EnumMember]
	Unknown
}
