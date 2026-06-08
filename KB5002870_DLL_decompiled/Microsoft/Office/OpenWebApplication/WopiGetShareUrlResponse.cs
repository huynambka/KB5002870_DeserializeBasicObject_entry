using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiGetShareUrlResponse
{
	[DataMember]
	public string ShareUrl { get; set; }

	public WopiGetShareUrlResponse()
	{
		ShareUrl = string.Empty;
	}
}
