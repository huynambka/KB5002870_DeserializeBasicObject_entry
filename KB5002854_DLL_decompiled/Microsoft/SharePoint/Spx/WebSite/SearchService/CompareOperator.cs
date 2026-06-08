using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "CompareOperator", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
public enum CompareOperator
{
	[EnumMember]
	Equals,
	[EnumMember]
	GreaterThan,
	[EnumMember]
	GreaterThanOrEquals,
	[EnumMember]
	LessThan,
	[EnumMember]
	LessThanOrEquals
}
