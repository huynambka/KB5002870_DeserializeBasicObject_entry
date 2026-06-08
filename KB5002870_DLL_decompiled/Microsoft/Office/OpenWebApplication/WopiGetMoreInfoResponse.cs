using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiGetMoreInfoResponse
{
	[DataMember]
	public string PersonalFileStorageUrl { get; set; }

	[DataMember]
	public string StorageServiceDisplayName { get; set; }
}
