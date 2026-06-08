using System;
using System.IO;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.EmailDigest;

[DataContract]
internal class DocTypePicture : IDisposable
{
	[DataMember]
	internal string Id { get; set; }

	internal Stream Data { get; set; }

	[DataMember]
	internal string MimeType { get; set; }

	[DataMember]
	internal string Link { get; set; }

	public void Dispose()
	{
		if (Data != null)
		{
			Data.Dispose();
		}
	}
}
