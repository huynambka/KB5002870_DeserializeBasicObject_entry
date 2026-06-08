using System;
using System.IO;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class DimeReader
{
	private Stream m_stream;

	private DimeRecord m_currentRecord;

	private TransportCapabilities m_Options;

	private bool m_closed;

	public TransportCapabilities Options => m_Options;

	public DimeReader(Stream stream)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (!stream.CanRead)
		{
			throw new ArgumentException(XmlaSR.DimeReader_CannotReadFromStream);
		}
		m_stream = stream;
		m_Options = null;
	}

	public DimeRecord ReadRecord()
	{
		if (m_closed)
		{
			throw new InvalidOperationException(XmlaSR.DimeReader_IsClosed);
		}
		if (m_currentRecord != null)
		{
			if (m_currentRecord.EndOfMessage)
			{
				return null;
			}
			m_currentRecord.Close();
		}
		m_currentRecord = new DimeRecord(m_stream);
		if (m_Options == null)
		{
			m_Options = m_currentRecord.Options;
		}
		if (m_currentRecord.TypeFormat == TypeFormatEnum.None && m_currentRecord.EndOfMessage)
		{
			m_currentRecord.Close();
			return null;
		}
		return m_currentRecord;
	}

	public void Close()
	{
		if (m_closed)
		{
			return;
		}
		if (m_currentRecord != null)
		{
			if (m_currentRecord.CanRead)
			{
				throw new InvalidOperationException(XmlaSR.DimeReader_PreviousRecordStreamStillOpened);
			}
			while (!m_currentRecord.EndOfMessage)
			{
				if (ReadRecord() != null)
				{
					m_currentRecord.Close(endOfMessage: false);
				}
			}
			m_currentRecord.Close();
		}
		m_closed = true;
	}
}
