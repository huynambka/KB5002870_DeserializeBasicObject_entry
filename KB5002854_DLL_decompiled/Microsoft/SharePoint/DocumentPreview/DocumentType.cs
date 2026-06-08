using System.Runtime.Serialization;

namespace Microsoft.SharePoint.DocumentPreview;

[DataContract]
internal class DocumentType
{
	[DataMember]
	public string FileExtension { get; set; }

	[DataMember]
	public bool Always { get; set; }

	[DataMember]
	public bool MultiPreview { get; set; }
}
