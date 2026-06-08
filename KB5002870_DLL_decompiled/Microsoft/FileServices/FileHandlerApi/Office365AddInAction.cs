using System.Runtime.Serialization;

namespace Microsoft.FileServices.FileHandlerApi;

[DataContract]
public class Office365AddInAction
{
	[DataMember]
	public string Type { get; set; }

	[DataMember]
	public string DisplayName { get; set; }

	[DataMember]
	public IconFacet Icon { get; set; }

	[DataMember]
	public string ShortDisplayName { get; set; }

	[DataMember]
	public string Url { get; set; }

	[DataMember]
	public string[] Platforms { get; set; }

	[DataMember]
	public AvailableOnFacet AvailableOn { get; set; }
}
