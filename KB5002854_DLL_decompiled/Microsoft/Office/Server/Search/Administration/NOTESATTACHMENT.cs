using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public struct NOTESATTACHMENT
{
	[DataMember]
	public NOTESATTACHMENTID attachmentId;

	[DataMember]
	public INDEXABLECONTENT attachmentContent;
}
