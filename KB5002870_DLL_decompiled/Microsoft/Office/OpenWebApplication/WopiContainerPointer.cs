using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiContainerPointer
{
	[DataMember]
	public string Url { get; set; }

	[DataMember]
	public string Name { get; set; }

	public WopiContainerPointer()
	{
		Url = string.Empty;
		Name = string.Empty;
	}
}
