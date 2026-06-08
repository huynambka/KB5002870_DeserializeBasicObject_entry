using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiPutRelativeFileResponse
{
	[DataMember]
	public string Url { get; set; }

	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string HostViewUrl { get; set; }

	[DataMember]
	public string HostEditUrl { get; set; }

	[DataMember]
	public string HostEditNewUrl { get; set; }
}
