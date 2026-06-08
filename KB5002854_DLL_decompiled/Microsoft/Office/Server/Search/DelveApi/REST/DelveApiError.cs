using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.REST;

[DataContract]
internal class DelveApiError
{
	[DataMember]
	public string ErrorCategory { get; set; }

	[DataMember]
	public string ErrorMessage { get; set; }

	[DataMember]
	public DelveApiErrorCode ErrorCode { get; set; }

	[DataMember]
	public string ErrorId { get; set; }

	[DataMember]
	public string CorrelationId { get; set; }
}
