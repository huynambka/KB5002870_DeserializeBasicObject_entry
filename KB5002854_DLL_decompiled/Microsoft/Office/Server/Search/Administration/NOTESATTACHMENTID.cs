using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public struct NOTESATTACHMENTID
{
	[DataMember]
	public string itemId;

	[DataMember]
	public string attachmentName;
}
