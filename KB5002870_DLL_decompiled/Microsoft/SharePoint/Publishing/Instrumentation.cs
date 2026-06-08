using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Publishing;

[DataContract]
internal class Instrumentation
{
	[DataMember(Name = "pingUrlBase")]
	public string PingUrlBase { get; set; }

	[DataMember(Name = "pageLoadPingUrl")]
	public string PageLoadPingUrl { get; set; }
}
