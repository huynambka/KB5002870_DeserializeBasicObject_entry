using System;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client;

internal class AttachmentStreamFromClient : ReadonlyWrapStream
{
	private ClientMethodsProcessor m_processor;

	private string m_streamId;

	private Stream m_underlyingStream;

	protected override Stream UnderlyingStream
	{
		get
		{
			if (m_underlyingStream == null)
			{
				m_underlyingStream = m_processor.GetInputAttachmentStreamAndRemoveFromContext(m_streamId);
			}
			return m_underlyingStream;
		}
	}

	internal AttachmentStreamFromClient(ClientMethodsProcessor processor, string streamId)
	{
		if (processor == null)
		{
			throw new ArgumentNullException("processor");
		}
		if (string.IsNullOrEmpty(streamId))
		{
			throw new ArgumentNullException("streamId");
		}
		m_processor = processor;
		m_streamId = streamId;
	}
}
