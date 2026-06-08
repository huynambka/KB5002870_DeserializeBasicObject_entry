using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Publishing;

[DataContract]
internal class TimeZoneResponse
{
	[DataMember(Name = "_type")]
	public string Type { get; set; }

	[DataMember(Name = "instrumentation")]
	public Instrumentation Instrumentation { get; set; }

	[DataMember(Name = "timeZone")]
	public TimeZone TimeZone { get; set; }
}
