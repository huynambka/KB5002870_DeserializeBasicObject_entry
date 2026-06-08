using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "LogicalOperator", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
public enum LogicalOperator
{
	[EnumMember]
	And,
	[EnumMember]
	Or
}
