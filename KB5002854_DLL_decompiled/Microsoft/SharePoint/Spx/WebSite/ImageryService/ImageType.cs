using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "ImageType", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
public enum ImageType
{
	[EnumMember]
	Default,
	[EnumMember]
	Png,
	[EnumMember]
	Jpeg,
	[EnumMember]
	Gif
}
