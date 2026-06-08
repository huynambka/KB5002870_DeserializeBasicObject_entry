using System;
using System.IO;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class DimeWriter
{
	private const int ChunkSizeDefault = 1024;

	private Stream m_stream;

	private DimeRecord m_currentRecord;

	private TransportCapabilities m_Options;

	private bool m_closed;

	private bool m_firstRecord;

	private int m_defaultChunkSize;

	internal int DefaultChunkSize
	{
		set
		{
			if (value <= 0)
			{
				throw new ArgumentException(XmlaSR.DimeWriter_InvalidDefaultChunkSize);
			}
			m_defaultChunkSize = value;
		}
	}

	public TransportCapabilities Options
	{
		set
		{
			m_Options = value;
		}
	}

	public DimeWriter(Stream stream)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (!stream.CanWrite)
		{
			throw new ArgumentException(XmlaSR.DimeWriter_CannotWriteToStream, "stream");
		}
		m_stream = stream;
		m_firstRecord = true;
		m_defaultChunkSize = 1024;
		m_Options = null;
	}

	public DimeRecord CreateRecord(Uri id, string type, TypeFormatEnum typeFormat, int contentLength)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (m_closed)
		{
			throw new InvalidOperationException(XmlaSR.DimeWriter_WriterIsClosed);
		}
		if (m_currentRecord != null)
		{
			m_currentRecord.Close(endOfMessage: false);
		}
		m_currentRecord = new DimeRecord(m_stream, id, type, typeFormat, m_firstRecord, contentLength, m_defaultChunkSize);
		m_currentRecord.Options = m_Options;
		m_firstRecord = false;
		return m_currentRecord;
	}

	public void Close()
	{
		if (!m_closed)
		{
			if (m_currentRecord != null)
			{
				m_currentRecord.Close(endOfMessage: true);
				m_currentRecord = null;
			}
			m_closed = true;
		}
	}
}
