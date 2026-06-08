using System;
using System.IO;

namespace Microsoft.SharePoint.Client;

internal class ClientMethodsProcessorResult
{
	private string m_contentType;

	private Stream m_outputStream;

	public string ContentType => m_contentType;

	public Stream OutputStream => m_outputStream;

	internal ClientMethodsProcessorResult(string contentType, Stream outputStream)
	{
		if (contentType == null)
		{
			throw new ArgumentNullException("contentType");
		}
		if (outputStream == null)
		{
			throw new ArgumentNullException("outputStream");
		}
		m_contentType = contentType;
		m_outputStream = outputStream;
	}
}
