using System.Runtime.Serialization;

namespace Microsoft.FileServices.FileHandlerApi;

[DataContract]
public class AvailableOnFacet
{
	[DataMember]
	public FileFacet File { get; set; }

	[DataMember]
	public bool AllowMultiSelect { get; set; }

	[DataMember]
	public bool AllowFolders { get; set; }

	[DataMember]
	public WebFacet Web { get; set; }
}
