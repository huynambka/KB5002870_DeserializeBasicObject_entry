using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common;

[DataContract]
public class ProcessImageInfo
{
	[DataMember]
	public ImageInfo OriginalImageInfo { get; set; }

	[DataMember]
	public byte[] ResizedImage { get; set; }

	[DataMember]
	public ImageInfo ResizedImageInfo { get; set; }

	[DataMember]
	public ValidatedImageInfo ValidatedImageInfo { get; set; }

	[DataMember]
	public byte[] ImageToSave { get; set; }

	public ProcessImageInfo()
	{
		OriginalImageInfo = new ImageInfo();
		ResizedImageInfo = new ImageInfo();
	}
}
