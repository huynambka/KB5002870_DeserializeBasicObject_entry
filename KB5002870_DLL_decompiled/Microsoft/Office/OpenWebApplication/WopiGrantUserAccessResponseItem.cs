using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiGrantUserAccessResponseItem
{
	[DataMember]
	public string Id { get; set; }

	[DataMember]
	public string Provider { get; set; }

	[DataMember]
	public int Status { get; set; }

	[DataMember]
	public string Message { get; set; }

	public WopiGrantUserAccessResponseItem()
	{
		Id = string.Empty;
		Provider = string.Empty;
		Status = 0;
		Message = string.Empty;
	}
}
