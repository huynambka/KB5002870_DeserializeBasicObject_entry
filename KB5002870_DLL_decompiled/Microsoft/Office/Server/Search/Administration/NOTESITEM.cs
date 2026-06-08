using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public struct NOTESITEM
{
	[DataMember]
	public string itemId;

	[DataMember]
	public DateTime lastModifiedTime;

	[DataMember]
	public string displayUrl;

	[DataMember]
	public SecurityDescriptor securityDesc;

	[DataMember]
	public PROPERTY[] itemProps;

	[DataMember]
	public INDEXABLECONTENT itemContent;

	[DataMember]
	public NOTESATTACHMENTID[] attachmentId;
}
