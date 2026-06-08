using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiContainerChildFile
{
	[DataMember]
	public string Url { get; set; }

	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public long Size { get; set; }

	[DataMember]
	public string Version { get; set; }

	[DataMember]
	public string LastModifiedTime { get; set; }

	public WopiContainerChildFile()
	{
		Url = string.Empty;
		Name = string.Empty;
		Size = 0L;
		Version = string.Empty;
		LastModifiedTime = string.Empty;
	}
}
