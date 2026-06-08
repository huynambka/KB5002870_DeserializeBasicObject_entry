using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveEmbed;

[DataContract]
internal class DelveEmbedError
{
	[DataMember]
	public string ErrorCategory { get; set; }

	[DataMember]
	public string ErrorMessage { get; set; }

	[DataMember]
	public DelveEmbedErrorCode ErrorCode { get; set; }

	[DataMember]
	public string ErrorId { get; set; }

	[DataMember]
	public string CorrelationId { get; set; }
}
