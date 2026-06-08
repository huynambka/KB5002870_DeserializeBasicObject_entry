using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "PictureInfo", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class PictureInfo
{
	[DataMember(IsRequired = true)]
	public string Url { get; set; }

	[DataMember(IsRequired = true)]
	public string ImageType { get; set; }

	[DataMember(IsRequired = true)]
	public int Width { get; set; }

	[DataMember(IsRequired = true)]
	public int Height { get; set; }
}
