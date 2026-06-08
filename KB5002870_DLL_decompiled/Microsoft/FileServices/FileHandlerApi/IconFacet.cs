using System.Runtime.Serialization;

namespace Microsoft.FileServices.FileHandlerApi;

[DataContract]
public class IconFacet
{
	[DataMember]
	public string Png1x { get; set; }

	[DataMember(Name = "png1.5x")]
	public string Png1_5x { get; set; }

	[DataMember]
	public string Png2x { get; set; }

	[DataMember]
	public string Svg { get; set; }
}
