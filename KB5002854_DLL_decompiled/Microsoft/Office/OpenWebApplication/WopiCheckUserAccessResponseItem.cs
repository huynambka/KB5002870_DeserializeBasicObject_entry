using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiCheckUserAccessResponseItem
{
	[DataMember]
	public string Id { get; set; }

	[DataMember]
	public string Provider { get; set; }

	[DataMember]
	public int Status { get; set; }

	[DataMember]
	public string Message { get; set; }

	[DataMember]
	public bool UserCanRead { get; set; }

	[DataMember]
	public bool UserCanReview { get; set; }

	[DataMember]
	public bool UserCanWrite { get; set; }

	public WopiCheckUserAccessResponseItem()
	{
		Id = string.Empty;
		Provider = string.Empty;
		Status = 0;
		Message = string.Empty;
		UserCanRead = false;
		UserCanReview = false;
		UserCanWrite = false;
	}
}
