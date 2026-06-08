using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

[DataContract]
public class ErrorDetails
{
	[DataMember]
	public string Code { get; set; }

	[DataMember]
	public string Message { get; set; }

	[DataMember]
	public string Target { get; set; }

	[DataMember]
	public ErrorLevel Level { get; set; }
}
