using System.IO;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FileCreationInformation", ServerTypeId = "{f5c8173c-cae6-4469-a7af-3879ca3c617c}", ValueObject = true)]
internal class SPFileCreationInformation
{
	private string m_url;

	private byte[] m_content;

	private Stream m_contentStream;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinLength, Value = 1)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.RelativeOrAbsoluteUrl)]
	[ClientCallable]
	public string Url
	{
		get
		{
			return m_url;
		}
		set
		{
			m_url = value;
		}
	}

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
	public bool Overwrite { get; set; }
}
