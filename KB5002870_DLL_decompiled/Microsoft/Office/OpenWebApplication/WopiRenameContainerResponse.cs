using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiRenameContainerResponse
{
	[DataMember]
	public string Name { get; set; }
}
