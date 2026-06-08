using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.EmailDigest;

[DataContract]
internal class EmailDigestDocument : IDisposable
{
	[DataMember]
	internal string Title { get; set; }

	[DataMember]
	internal Person Author { get; set; }

	[DataMember]
	internal string Path { get; set; }

	[DataMember]
	internal string ServerRedirectedUrl { get; set; }

	[DataMember]
	internal DocumentPreview DocumentPreview { get; set; }

	[DataMember]
	internal TidbitData TidbitData { get; set; }

	[DataMember]
	internal string DocAction { get; set; }

	[DataMember]
	internal EmailDigestUtils.ClientName DocType { get; set; }

	[DataMember]
	internal string DocLocation { get; set; }

	[DataMember]
	internal DocTypePicture DocTypePicture { get; set; }

	[DataMember]
	internal string LastModified { get; set; }

	[DataMember]
	internal EmailDigestEdge EmailDigestEdge { get; set; }

	[DataMember]
	internal string DocId { get; set; }

	public void Dispose()
	{
		if (DocumentPreview != null)
		{
			DocumentPreview.Dispose();
		}
		if (DocTypePicture != null)
		{
			DocTypePicture.Dispose();
		}
	}
}
