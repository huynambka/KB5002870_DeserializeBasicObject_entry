using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiActivityResponse
{
	[DataMember]
	public int Status { get; set; }

	[DataMember]
	public string Id { get; set; }

	[DataMember]
	public string Message { get; set; }

	public WopiActivityResponse()
	{
		Status = 3;
		Id = string.Empty;
		Message = string.Empty;
	}
}
