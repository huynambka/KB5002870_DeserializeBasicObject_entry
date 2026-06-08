using System;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.Utilities;

internal class SPTextWriter : TextWriter
{
	private bool m_isOpen;

	private SPChunkedStringBuffer m_sb;

	private static UnicodeEncoding s_encoding;

	private bool m_disposed;

	public SPChunkedStringBuffer Buffer => m_sb;

	public override Encoding Encoding
	{
		get
		{
			if (s_encoding == null)
			{
				s_encoding = new UnicodeEncoding(bigEndian: false, byteOrderMark: false);
			}
			return s_encoding;
		}
	}

	public SPTextWriter(SPChunkedStringBuffer sb, IFormatProvider formatProvider)
		: base(formatProvider)
	{
		if (sb == null)
		{
			throw new ArgumentNullException("sb");
		}
		m_sb = sb;
		m_isOpen = true;
	}

	protected override void Dispose(bool disposing)
	{
		if (!m_disposed)
		{
			if (disposing)
			{
				m_sb = null;
				m_isOpen = false;
				m_disposed = true;
			}
			base.Dispose(disposing);
		}
	}

	public override void Write(char value)
	{
		if (!m_isOpen)
		{
			throw new InvalidOperationException();
		}
		m_sb.Append(value);
	}

	public override void Write(char[] buffer)
	{
		if (!m_isOpen)
		{
			throw new InvalidOperationException();
		}
		m_sb.Append(buffer);
	}

	public override void Write(string value)
	{
		if (!m_isOpen)
		{
			throw new InvalidOperationException();
		}
		if (value != null)
		{
			m_sb.Append(value);
		}
	}

	public override void Write(int value)
	{
		m_sb.AppendBase10(value);
	}

	public override void Write(char[] buffer, int index, int count)
	{
		if (!m_isOpen)
		{
			throw new InvalidOperationException();
		}
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (index < 0)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (buffer.Length - index < count)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		m_sb.Append(buffer, index, count);
	}

	public void WriteUtf16String(IntPtr pData, int nLength)
	{
		m_sb.AppendUTF16String(pData, nLength);
	}
}
