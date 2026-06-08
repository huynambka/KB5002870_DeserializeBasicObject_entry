using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiRenameFileResponse
{
	[DataMember]
	public string Name { get; set; }
}
