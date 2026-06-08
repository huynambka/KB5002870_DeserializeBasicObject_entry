using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiEcosystemPointer
{
	[DataMember]
	public string Url { get; set; }

	public WopiEcosystemPointer()
	{
		Url = string.Empty;
	}
}
