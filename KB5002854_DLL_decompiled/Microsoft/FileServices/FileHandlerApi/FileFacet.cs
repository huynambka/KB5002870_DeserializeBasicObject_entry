using System.Runtime.Serialization;

namespace Microsoft.FileServices.FileHandlerApi;

[DataContract]
public class FileFacet
{
	[DataMember]
	public string[] Extensions { get; set; }
}
