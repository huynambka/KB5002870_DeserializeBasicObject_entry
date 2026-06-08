using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FileSaveBinaryInformation", ServerTypeId = "c3de0784-43e6-4f12-bd0c-f0d9a34ebf93", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
internal class SPFileSaveBinaryInformation
{
	private byte[] m_content;

	private Stream m_contentStream;

	private string m_etagMatch;

	private bool m_checkRequiredFields;

	[ClientCallable]
	public byte[] Content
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

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonJavaScript)]
	public Stream ContentStream
	{
		get
		{
			return m_contentStream;
		}
		set
		{
			m_contentStream = value;
		}
	}

	[ClientCallable]
	public string ETag
	{
		get
		{
			return m_etagMatch;
		}
		set
		{
			m_etagMatch = value;
		}
	}

	[ClientCallable]
	public bool CheckRequiredFields
	{
		get
		{
			return m_checkRequiredFields;
		}
		set
		{
			m_checkRequiredFields = value;
		}
	}

	[ClientCallable]
	public Dictionary<string, object> FieldValues { get; set; }
}
