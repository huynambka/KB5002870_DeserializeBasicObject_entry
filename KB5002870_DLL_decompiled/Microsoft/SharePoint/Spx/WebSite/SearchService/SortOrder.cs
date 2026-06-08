using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "SortOrder", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
public enum SortOrder
{
	[EnumMember]
	Relevance,
	[EnumMember]
	Distance,
	[EnumMember]
	Rating,
	[EnumMember]
	Popularity
}
