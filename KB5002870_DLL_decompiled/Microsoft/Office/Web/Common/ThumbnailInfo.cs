using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common;

[DataContract]
public class ThumbnailInfo
{
	[DataMember]
	public string Size;

	[DataMember]
	public string AspectRatio;

	[DataMember]
	public string ImageType;

	[DataMember]
	public string Url;

	[DataMember]
	public string Width;

	[DataMember]
	public string Height;
}
