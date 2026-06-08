using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiFolderChild
{
	[DataMember]
	public string Url { get; set; }

	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string Version { get; set; }

	public WopiFolderChild()
	{
		Url = string.Empty;
		Name = string.Empty;
		Version = string.Empty;
	}
}
