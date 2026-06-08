using System;
using System.IO;

namespace Microsoft.SharePoint.Client.ServerRuntime;

internal class TextPeekReader : TextReader
{
	internal const int EOF = -1;

	private int m_count;

	private TextReader m_reader;

	private int m_bufferSize;

	private char[] m_buffer;

	private int m_bufferCount;

	private int m_bufferOffset;

	public int BufferSize => m_bufferSize;

	public int Offset => m_count;

	public TextPeekReader(TextReader reader)
	{
		m_bufferSize = 1024;
		m_buffer = new char[m_bufferSize];
		m_reader = reader;
	}

	public TextPeekReader(TextReader reader, int bufferSize)
	{
		m_bufferSize = bufferSize;
		m_buffer = new char[m_bufferSize];
		m_reader = reader;
	}

	public override void Close()
	{
		base.Close();
		m_reader.Close();
	}

	public override int Peek()
	{
		return Peek(0);
	}

	public int Peek(int position)
	{
		if (position > m_bufferSize)
		{
			throw new ArgumentOutOfRangeException("position");
		}
		if (m_bufferOffset + position < m_bufferCount)
		{
			return m_buffer[m_bufferOffset + position];
		}
		FillBuffer();
		if (m_bufferOffset + position < m_bufferCount)
		{
			return m_buffer[m_bufferOffset + position];
		}
		return -1;
	}

	public override int Read()
	{
		int result;
		if (m_bufferOffset < m_bufferCount)
		{
			result = m_buffer[m_bufferOffset];
			m_bufferOffset++;
			m_count++;
			return result;
		}
		result = m_reader.Read();
		if (result != -1)
		{
			m_count++;
		}
		return result;
	}

	public int Peek(char[] buffer, int count)
	{
		if (count > m_bufferSize)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		int i;
		for (i = 0; m_bufferOffset + i < m_bufferCount && i < count; i++)
		{
			buffer[i] = m_buffer[m_bufferOffset + i];
		}
		if (count > i)
		{
			FillBuffer();
			for (; m_bufferOffset + i < m_bufferCount && i < count; i++)
			{
				buffer[i] = m_buffer[m_bufferOffset + i];
			}
		}
		return i;
	}

	public int Read(char[] buffer, int count)
	{
		return Read(buffer, 0, count);
	}

	public override int Read(char[] buffer, int offset, int count)
	{
		int num = 0;
		while (m_bufferOffset < m_bufferCount && num < count)
		{
			buffer[num + offset] = m_buffer[m_bufferOffset];
			num++;
			m_bufferOffset++;
			m_count++;
		}
		int num2;
		while (num < count && (num2 = m_reader.Read(buffer, num + offset, count - num)) > 0)
		{
			num += num2;
			m_count += num2;
		}
		return num;
	}

	private void FillBuffer()
	{
		for (int i = m_bufferOffset; i < m_bufferCount; i++)
		{
			m_buffer[i - m_bufferOffset] = m_buffer[i];
		}
		m_bufferCount -= m_bufferOffset;
		m_bufferOffset = 0;
		int num;
		while (m_bufferCount < m_bufferSize && (num = m_reader.Read(m_buffer, m_bufferCount, m_bufferSize - m_bufferCount)) > 0)
		{
			m_bufferCount += num;
		}
	}

	public int Skip()
	{
		return Skip(1);
	}

	public int Skip(int count)
	{
		int num = 0;
		while (num < count && m_bufferOffset < m_bufferCount)
		{
			num++;
			m_bufferOffset++;
			m_count++;
		}
		if (num < count)
		{
			m_bufferOffset = 0;
			m_bufferCount = 0;
			do
			{
				int num2 = m_reader.Read();
				if (num2 == -1)
				{
					break;
				}
				num++;
				m_count++;
			}
			while (num < count);
		}
		return num;
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			m_reader.Dispose();
		}
	}
}
