using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common;

[DataContract]
public class ValidatedImageInfo
{
	[DataMember]
	public int PixelWidth { get; set; }

	[DataMember]
	public int PixelHeight { get; set; }

	[DataMember]
	public string ContentType { get; set; }

	[DataMember]
	public byte[] ValidatedImage { get; set; }
}
