using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Publishing;

[DataContract]
internal class TimeZone
{
	[DataMember(Name = "id")]
	public string Id { get; set; }

	[DataMember(Name = "primaryCityTime")]
	public PrimaryCityTime PrimaryCityTime { get; set; }
}
