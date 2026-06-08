using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class RequestSignal
{
	[DataMember]
	public string Title { get; set; }

	[DataMember]
	public string ActorId { get; set; }

	[DataMember]
	public string ImpressionId { get; set; }

	[DataMember]
	public string SourcePage { get; set; }

	[DataMember]
	public Dictionary<string, string> Items { get; set; }

	[DataMember]
	public string DocumentId { get; set; }

	[DataMember]
	public string DocumentUrl { get; set; }

	[DataMember]
	public string DocumentPosition { get; set; }

	[DataMember]
	public string ClickType { get; set; }

	[DataMember]
	public string UserEmail { get; set; }

	[DataMember]
	public string Context { get; set; }

	[DataMember]
	public string TagName { get; set; }

	[DataMember]
	[JsonConverter(typeof(StringEnumConverter))]
	public RequestSignalType Type { get; set; }

	[DataMember]
	public string QueryText { get; set; }

	[DataMember]
	public bool AddTagToActor { get; set; }

	[DataMember]
	public bool FollowTag { get; set; }
}
