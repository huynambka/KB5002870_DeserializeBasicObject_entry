using System.Runtime.Serialization;

namespace AzureJobs.Messaging;

[DataContract]
public abstract class AbstractMessage
{
	public abstract string Content { get; set; }

	[DataMember(Name = "messageId")]
	public string MessageId { get; set; }

	[DataMember(Name = "retrievalCount")]
	internal int RetrievalCount { get; set; }

	[DataMember(Name = "attributionId")]
	public string AttributionId { get; set; }
}
