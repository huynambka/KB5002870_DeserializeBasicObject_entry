using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.Praise;

[DataContract]
public class PraisePost
{
	private class PraisePostPropertyNames
	{
		public const string BadgeId = "BadgeId";

		public const string Message = "Message";
	}

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public int? BadgeId { get; set; }

	[DataMember]
	[JsonProperty(PropertyName = "Message")]
	public string Message { get; set; }
}
