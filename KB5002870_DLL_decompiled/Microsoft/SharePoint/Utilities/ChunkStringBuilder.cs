using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.Utilities;

internal sealed class ChunkStringBuilder
{
	private class ChunkStringReader : TextReader
	{
		private int m_pos;

		private int m_sbIndex;

		private ChunkStringBuilder m_chunkStringBuilder;

		public ChunkStringReader(ChunkStringBuilder s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			m_chunkStringBuilder = s;
		}

		public override void Close()
		{
			Dispose(disposing: true);
		}

		protected override void Dispose(bool disposing)
		{
			m_chunkStringBuilder = null;
			m_pos = 0;
			base.Dispose(disposing);
		}

		public override int Peek()
		{
			if (m_chunkStringBuilder == null)
			{
				throw new InvalidOperationException();
			}
			if (m_sbIndex < m_chunkStringBuilder.m_sbs.Count && m_pos < m_chunkStringBuilder.m_sbs[m_sbIndex].Length)
			{
				return m_chunkStringBuilder.m_sbs[m_sbIndex][m_pos];
			}
			return -1;
		}

		public override int Read()
		{
			if (m_chunkStringBuilder == null)
			{
				throw new InvalidOperationException();
			}
			int result;
			if (m_sbIndex < m_chunkStringBuilder.m_sbs.Count && m_pos < m_chunkStringBuilder.m_sbs[m_sbIndex].Length)
			{
				result = m_chunkStringBuilder.m_sbs[m_sbIndex][m_pos];
				m_pos++;
				if (m_pos == m_chunkStringBuilder.m_sbs[m_sbIndex].Length)
				{
					m_sbIndex++;
					m_pos = 0;
				}
			}
			else
			{
				result = -1;
			}
			return result;
		}

		public override int Read(char[] buffer, int index, int count)
		{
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
			if (m_chunkStringBuilder == null)
			{
				throw new InvalidOperationException();
			}
			int num = 0;
			while (count > 0 && m_sbIndex < m_chunkStringBuilder.m_sbs.Count)
			{
				if (m_pos < m_chunkStringBuilder.m_sbs[m_sbIndex].Length)
				{
					int num2 = m_chunkStringBuilder.m_sbs[m_sbIndex].Length - m_pos;
					if (num2 > count)
					{
						num2 = count;
					}
					m_chunkStringBuilder.m_sbs[m_sbIndex].CopyTo(m_pos, buffer, index, num2);
					count -= num2;
					num += num2;
					index += num2;
					m_pos += num2;
				}
				if (m_pos >= m_chunkStringBuilder.m_sbs[m_sbIndex].Length)
				{
					m_pos = 0;
					m_sbIndex++;
				}
			}
			return num;
		}
	}

	private class UTF8ReadonlyStream : Stream
	{
		private ChunkStringBuilder m_chunkStringBuilder;

		private int m_sbIndex;

		private int m_pos;

		private byte[] m_bytes;

		public override bool CanRead => true;

		public override bool CanWrite => false;

		public override bool CanSeek => false;

		public override long Length
		{
			get
			{
				long num = 0L;
				for (int i = 0; i < m_chunkStringBuilder.m_sbs.Count; i++)
				{
					num += Encoding.UTF8.GetByteCount(m_chunkStringBuilder.m_sbs[i].ToString());
				}
				return num;
			}
		}

		public override long Position
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public UTF8ReadonlyStream(ChunkStringBuilder sb)
		{
			m_chunkStringBuilder = sb;
		}

		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		public override void Flush()
		{
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (buffer.Length - offset < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (m_chunkStringBuilder == null)
			{
				throw new InvalidOperationException();
			}
			int num = 0;
			while (count > 0 && m_sbIndex < m_chunkStringBuilder.m_sbs.Count)
			{
				if (m_bytes == null)
				{
					m_bytes = Encoding.UTF8.GetBytes(m_chunkStringBuilder.m_sbs[m_sbIndex].ToString());
				}
				if (m_pos < m_bytes.Length)
				{
					int num2 = m_bytes.Length - m_pos;
					if (num2 > count)
					{
						num2 = count;
					}
					Buffer.BlockCopy(m_bytes, m_pos, buffer, offset, num2);
					count -= num2;
					num += num2;
					offset += num2;
					m_pos += num2;
				}
				if (m_pos >= m_bytes.Length)
				{
					m_pos = 0;
					m_sbIndex++;
					m_bytes = null;
				}
			}
			return num;
		}

		public override int ReadByte()
		{
			while (m_sbIndex < m_chunkStringBuilder.m_sbs.Count)
			{
				if (m_bytes == null)
				{
					m_bytes = Encoding.UTF8.GetBytes(m_chunkStringBuilder.m_sbs[m_sbIndex].ToString());
					m_pos = 0;
				}
				if (m_pos < m_bytes.Length)
				{
					return m_bytes[m_pos++];
				}
				m_pos = 0;
				m_sbIndex++;
				m_bytes = null;
			}
			return -1;
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		public override void WriteByte(byte value)
		{
			throw new NotSupportedException();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				m_chunkStringBuilder = null;
			}
			base.Dispose(disposing);
		}
	}

	private const int MaxChunkLength = 20000;

	private const int StringBuilderMaxCapacity = 20100;

	private List<StringBuilder> m_sbs;

	private StringBuilder m_sb;

	public char this[int index]
	{
		get
		{
			for (int i = 0; i < m_sbs.Count; i++)
			{
				StringBuilder stringBuilder = m_sbs[i];
				if (index >= stringBuilder.Length)
				{
					index -= stringBuilder.Length;
					continue;
				}
				return stringBuilder[index];
			}
			throw new ArgumentOutOfRangeException("index");
		}
		set
		{
			for (int i = 0; i < m_sbs.Count; i++)
			{
				StringBuilder stringBuilder = m_sbs[i];
				if (index >= stringBuilder.Length)
				{
					index -= stringBuilder.Length;
					continue;
				}
				stringBuilder[index] = value;
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}
	}

	public int Length
	{
		get
		{
			int num = 0;
			for (int i = 0; i < m_sbs.Count; i++)
			{
				num += m_sbs[i].Length;
			}
			return num;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			int num = 0;
			for (num = 0; num < m_sbs.Count; num++)
			{
				StringBuilder stringBuilder = m_sbs[num];
				if (value >= stringBuilder.Length)
				{
					value -= stringBuilder.Length;
					continue;
				}
				stringBuilder.Length = value;
				value = 0;
				m_sb = stringBuilder;
				break;
			}
			if (value == 0)
			{
				if (num + 1 < m_sbs.Count)
				{
					m_sbs.RemoveRange(num + 1, m_sbs.Count - num - 1);
				}
			}
			else
			{
				Append('\0', value);
			}
		}
	}

	public ChunkStringBuilder()
	{
		m_sbs = new List<StringBuilder>();
		m_sb = CreateStringBuilder();
		m_sbs.Add(m_sb);
	}

	public ChunkStringBuilder(string value)
	{
		m_sbs = new List<StringBuilder>();
		if (value == null)
		{
			return;
		}
		if (value.Length <= 20000)
		{
			m_sb = CreateStringBuilder();
			m_sb.Append(value);
			m_sbs.Add(m_sb);
			return;
		}
		for (int i = 0; i < value.Length; i += 20000)
		{
			int num = 20000;
			if (i + num > value.Length)
			{
				num = value.Length - i;
			}
			m_sb = CreateStringBuilder();
			m_sb.Append(value, i, num);
			m_sbs.Add(m_sb);
		}
	}

	private static StringBuilder CreateStringBuilder()
	{
		return new StringBuilder(16, 20100);
	}

	private void CreateNewBufferIfNecessary()
	{
		if (m_sb.Length >= 20000)
		{
			m_sb = CreateStringBuilder();
			m_sbs.Add(m_sb);
		}
	}

	public ChunkStringBuilder Append(bool value)
	{
		m_sb.Append(value);
		CreateNewBufferIfNecessary();
		return this;
	}

	public ChunkStringBuilder Append(byte value)
	{
		m_sb.Append(value);
		CreateNewBufferIfNecessary();
		return this;
	}

	public ChunkStringBuilder Append(char value)
	{
		m_sb.Append(value);
		CreateNewBufferIfNecessary();
		return this;
	}

	public ChunkStringBuilder Append(decimal value)
	{
		m_sb.Append(value);
		CreateNewBufferIfNecessary();
		return this;
	}

	public ChunkStringBuilder Append(double value)
	{
		m_sb.Append(value);
		CreateNewBufferIfNecessary();
		return this;
	}

	public ChunkStringBuilder Append(char[] value)
	{
		return Append(value, 0, value.Length);
	}

	public ChunkStringBuilder Append(short value)
	{
		m_sb.Append(value);
		CreateNewBufferIfNecessary();
		return this;
	}

	public ChunkStringBuilder Append(int value)
	{
		m_sb.Append(value);
		CreateNewBufferIfNecessary();
		return this;
	}

	public ChunkStringBuilder Append(long value)
	{
		m_sb.Append(value);
		CreateNewBufferIfNecessary();
		return this;
	}

	public ChunkStringBuilder Append(sbyte value)
	{
		m_sb.Append(value);
		CreateNewBufferIfNecessary();
		return this;
	}

	public ChunkStringBuilder Append(float value)
	{
		m_sb.Append(value);
		CreateNewBufferIfNecessary();
		return this;
	}

	public ChunkStringBuilder Append(string value)
	{
		if (value != null)
		{
			int num = 0;
			CreateNewBufferIfNecessary();
			while (num < value.Length)
			{
				int val = 20000 - m_sb.Length;
				int num2 = Math.Min(value.Length - num, val);
				m_sb.Append(value.Substring(num, num2));
				num += num2;
				CreateNewBufferIfNecessary();
			}
		}
		return this;
	}

	public ChunkStringBuilder Append(ushort value)
	{
		m_sb.Append(value);
		CreateNewBufferIfNecessary();
		return this;
	}

	public ChunkStringBuilder Append(uint value)
	{
		m_sb.Append(value);
		CreateNewBufferIfNecessary();
		return this;
	}

	public ChunkStringBuilder Append(ulong value)
	{
		m_sb.Append(value);
		CreateNewBufferIfNecessary();
		return this;
	}

	public ChunkStringBuilder Append(char value, int repeatCount)
	{
		CreateNewBufferIfNecessary();
		while (repeatCount > 0)
		{
			int num = 20000 - m_sb.Length;
			int num2 = ((repeatCount > num) ? num : repeatCount);
			m_sb.Append(value, num2);
			repeatCount -= num2;
			CreateNewBufferIfNecessary();
		}
		return this;
	}

	public ChunkStringBuilder Append(string value, int startIndex, int count)
	{
		if (value != null)
		{
			CreateNewBufferIfNecessary();
			while (count > 0)
			{
				int num = 20000 - m_sb.Length;
				int num2 = ((count > num) ? num : count);
				m_sb.Append(value, startIndex, num2);
				startIndex += num2;
				count -= num2;
				CreateNewBufferIfNecessary();
			}
		}
		return this;
	}

	public ChunkStringBuilder Append(char[] value, int startIndex, int count)
	{
		if (value != null)
		{
			CreateNewBufferIfNecessary();
			while (count > 0)
			{
				int num = 20000 - m_sb.Length;
				int num2 = ((count > num) ? num : count);
				m_sb.Append(value, startIndex, num2);
				startIndex += num2;
				count -= num2;
				CreateNewBufferIfNecessary();
			}
		}
		return this;
	}

	public ChunkStringBuilder AppendLine()
	{
		Append(Environment.NewLine);
		return this;
	}

	public ChunkStringBuilder AppendLine(string value)
	{
		Append(value);
		AppendLine();
		return this;
	}

	private void SurrogatePairAdjust()
	{
		for (int num = m_sbs.Count - 1; num >= 0; num--)
		{
			if (m_sbs[num].Length == 0)
			{
				m_sbs.RemoveAt(num);
			}
		}
		for (int i = 0; i < m_sbs.Count - 1; i++)
		{
			char highSurrogate = m_sbs[i][m_sbs[i].Length - 1];
			char c = m_sbs[i + 1][0];
			if (char.IsSurrogatePair(highSurrogate, c))
			{
				m_sbs[i].Append(c);
				m_sbs[i + 1].Remove(0, 1);
			}
		}
	}

	public void WriteContentTo(TextWriter writer)
	{
		for (int i = 0; i < m_sbs.Count; i++)
		{
			writer.Write(m_sbs[i].ToString());
		}
	}

	public void WriteContentAsRawXml(XmlWriter writer)
	{
		SurrogatePairAdjust();
		for (int i = 0; i < m_sbs.Count; i++)
		{
			writer.WriteRaw(m_sbs[i].ToString());
		}
	}

	public void WriteContentAsUTF8(Stream stream)
	{
		SurrogatePairAdjust();
		for (int i = 0; i < m_sbs.Count; i++)
		{
			StringBuilder stringBuilder = m_sbs[i];
			byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
			stream.Write(bytes, 0, bytes.Length);
		}
	}

	public TextWriter CreateTextWriter(IFormatProvider formatProvider)
	{
		return new ChunkStringWriter(this, formatProvider);
	}

	public XmlWriter CreateXmlWriter()
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		xmlWriterSettings.NewLineHandling = NewLineHandling.Entitize;
		return XmlWriter.Create(CreateTextWriter(CultureInfo.InvariantCulture), xmlWriterSettings);
	}

	public TextReader CreateTextReader()
	{
		return new ChunkStringReader(this);
	}

	public Stream CreateUTF8ReadonlyStream()
	{
		SurrogatePairAdjust();
		return new UTF8ReadonlyStream(this);
	}
}
