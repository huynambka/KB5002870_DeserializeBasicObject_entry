using System;
using System.Runtime.Serialization;

namespace AzureJobs.Messaging;

[DataContract]
public class PointerMessage : AbstractMessage
{
	[DataMember(Name = "blobUri")]
	internal Uri m_blobUri;

	[DataMember(Name = "blob")]
	internal string BlobName;

	private string m_content;

	public override string Content
	{
		get
		{
			return m_content;
		}
		set
		{
			m_content = value;
		}
	}

	public PointerMessage(string blobName)
	{
		BlobName = blobName;
	}

	public PointerMessage(Uri blobUri)
	{
		m_blobUri = blobUri;
	}
}
