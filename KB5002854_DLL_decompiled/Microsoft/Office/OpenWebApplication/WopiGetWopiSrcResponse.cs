using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiGetWopiSrcResponse
{
	[DataMember]
	public string Url { get; set; }

	public WopiGetWopiSrcResponse()
	{
		Url = string.Empty;
	}
}
