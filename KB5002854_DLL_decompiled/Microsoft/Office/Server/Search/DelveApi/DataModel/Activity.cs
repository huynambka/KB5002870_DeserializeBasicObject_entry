using System;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class Activity
{
	[DataMember]
	[JsonConverter(typeof(StringEnumConverter))]
	public ActivityType Type { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public int Count { get; set; }

	[DataMember(Name = "Timestamp")]
	public DateTime UtcTimestamp => Timestamp.UtcDateTime;

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public User User { get; set; }

	[IgnoreDataMember]
	[JsonIgnore]
	internal DateTimeOffset Timestamp { get; set; }
}
