using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities;

internal class SPTextReader : TextReader
{
	private SPChunkedStringBuffer m_spcrb;

	private int m_cPosition;

	private bool m_disposed;

	public int Position => m_cPosition;

	public SPTextReader(SPChunkedStringBuffer spcrb)
	{
		m_spcrb = spcrb;
	}

	protected override void Dispose(bool disposing)
	{
		if (!m_disposed)
		{
			if (disposing)
			{
				m_spcrb = null;
			}
			base.Dispose(disposing);
		}
	}

	public override int Peek()
	{
		if (m_spcrb == null)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
		char value = '0';
		if (m_spcrb.Read(m_cPosition, ref value))
		{
			return value;
		}
		return -1;
	}

	public override int Read()
	{
		if (m_spcrb == null)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
		char value = '0';
		if (m_spcrb.Read(m_cPosition, ref value))
		{
			m_cPosition++;
			return value;
		}
		return -1;
	}

	public override int Read(char[] buffer, int index, int count)
	{
		int num = m_spcrb.Read(buffer, index, m_cPosition, count);
		m_cPosition += num;
		return num;
	}

	public override string ReadToEnd()
	{
		throw new NotSupportedException();
	}

	public override string ToString()
	{
		return m_spcrb.ToString();
	}

	public override int ReadBlock(char[] buffer, int index, int count)
	{
		throw new NotImplementedException();
	}
}
