using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Utilities;

internal sealed class ChunkStreamBuilder
{
	private class ReadonlyChunkStream : Stream
	{
		private bool m_isOpen;

		private int m_chunkIndex;

		private int m_readPosition;

		private ChunkStreamBuilder m_sb;

		private bool m_owner;

		public override bool CanRead => m_isOpen;

		public override bool CanSeek => m_isOpen;

		public override bool CanWrite => false;

		public override long Length => m_sb.Length;

		public override long Position
		{
			get
			{
				long num = 0L;
				for (int i = 0; i < m_sb.ChunkCount - 1 && i < m_chunkIndex; i++)
				{
					num += m_sb.GetChunkSize(i);
				}
				return num + m_readPosition;
			}
			set
			{
				if (value < 0 || (value > 0 && value >= Length))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				long num = 0L;
				m_chunkIndex = 0;
				m_readPosition = 0;
				for (int i = 0; i < m_sb.ChunkCount; i++)
				{
					m_chunkIndex = i;
					long num2 = num;
					num += m_sb.GetChunkSize(i);
					if (num > value)
					{
						m_readPosition = (int)(value - num2);
						break;
					}
				}
			}
		}

		public ReadonlyChunkStream(ChunkStreamBuilder sb, bool owner)
		{
			m_sb = sb;
			m_isOpen = true;
			m_owner = owner;
		}

		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					m_isOpen = false;
					if (m_owner)
					{
						m_sb.Close();
					}
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		public override void Flush()
		{
			throw new NotSupportedException();
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			if (!m_isOpen)
			{
				throw new ObjectDisposedException(null);
			}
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
			int num = 0;
			while (count > 0 && m_chunkIndex < m_sb.ChunkCount)
			{
				int chunkSize = m_sb.GetChunkSize(m_chunkIndex);
				byte[] chunk = m_sb.GetChunk(m_chunkIndex);
				if (m_readPosition == chunkSize)
				{
					m_chunkIndex++;
					m_readPosition = 0;
					continue;
				}
				int num2 = Math.Min(chunkSize - m_readPosition, count);
				Buffer.BlockCopy(chunk, m_readPosition, buffer, offset, num2);
				m_readPosition += num2;
				offset += num2;
				count -= num2;
				num += num2;
			}
			return num;
		}

		public override int ReadByte()
		{
			if (!m_isOpen)
			{
				throw new ObjectDisposedException(null);
			}
			if (m_chunkIndex >= m_sb.ChunkCount)
			{
				return -1;
			}
			int chunkSize = m_sb.GetChunkSize(m_chunkIndex);
			if (m_readPosition == chunkSize)
			{
				m_chunkIndex++;
				m_readPosition = 0;
				if (m_chunkIndex >= m_sb.ChunkCount)
				{
					return -1;
				}
				chunkSize = m_sb.GetChunkSize(m_chunkIndex);
			}
			if (m_readPosition < chunkSize)
			{
				byte[] chunk = m_sb.GetChunk(m_chunkIndex);
				if (m_readPosition < chunk.Length)
				{
					return chunk[m_readPosition++];
				}
			}
			return -1;
		}

		public override long Seek(long offset, SeekOrigin loc)
		{
			long position = 0L;
			switch (loc)
			{
			case SeekOrigin.Begin:
				position = offset;
				break;
			case SeekOrigin.Current:
				position = Position + offset;
				break;
			case SeekOrigin.End:
				position = Length + offset;
				break;
			}
			Position = position;
			return Position;
		}

		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		public override void WriteByte(byte value)
		{
			throw new NotSupportedException();
		}
	}

	private bool m_isOpen;

	private int m_chunkSize;

	private List<byte[]> m_chunkBuffers;

	private byte[] m_buffer;

	private int m_position;

	private int ChunkCount => m_chunkBuffers.Count;

	public long Length
	{
		get
		{
			long num = 0L;
			for (int i = 0; i < ChunkCount; i++)
			{
				num += GetChunkSize(i);
			}
			return num;
		}
	}

	public ChunkStreamBuilder()
	{
		m_chunkSize = 65536;
		int num = 1024;
		m_buffer = new byte[num];
		m_position = 0;
		m_chunkBuffers = new List<byte[]>();
		m_chunkBuffers.Add(m_buffer);
		m_isOpen = true;
	}

	public void Close()
	{
		m_isOpen = false;
		m_buffer = null;
		m_chunkBuffers = null;
		m_position = 0;
	}

	private void EnsureChunkSize(int count)
	{
		if (m_buffer.Length == m_chunkSize)
		{
			if (m_position == m_buffer.Length)
			{
				m_buffer = new byte[m_chunkSize];
				m_chunkBuffers.Add(m_buffer);
				m_position = 0;
			}
			return;
		}
		int num = m_buffer.Length;
		int num2 = num - m_position;
		while (num < m_chunkSize && count > num2)
		{
			num *= 2;
			num2 = num - m_position;
		}
		if (num != m_buffer.Length)
		{
			byte[] array = new byte[num];
			Buffer.BlockCopy(m_buffer, 0, array, 0, m_position);
			m_chunkBuffers.RemoveAt(m_chunkBuffers.Count - 1);
			m_buffer = array;
			m_chunkBuffers.Add(m_buffer);
		}
	}

	public void Write(byte[] buffer)
	{
		if (!m_isOpen)
		{
			throw new ObjectDisposedException(null);
		}
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		Write(buffer, 0, buffer.Length);
	}

	public void Write(byte[] buffer, int offset, int count)
	{
		if (!m_isOpen)
		{
			throw new ObjectDisposedException(null);
		}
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
		while (count > 0)
		{
			EnsureChunkSize(count);
			int num = Math.Min(count, m_buffer.Length - m_position);
			Buffer.BlockCopy(buffer, offset, m_buffer, m_position, num);
			m_position += num;
			offset += num;
			count -= num;
		}
	}

	public void WriteByte(byte value)
	{
		if (!m_isOpen)
		{
			throw new ObjectDisposedException(null);
		}
		EnsureChunkSize(1);
		m_buffer[m_position++] = value;
	}

	private int GetChunkSize(int chunkIndex)
	{
		if (chunkIndex > m_chunkBuffers.Count)
		{
			throw new ArgumentOutOfRangeException("chunkIndex");
		}
		if (chunkIndex == m_chunkBuffers.Count - 1)
		{
			return m_position;
		}
		return m_chunkBuffers[chunkIndex].Length;
	}

	private byte[] GetChunk(int chunkIndex)
	{
		return m_chunkBuffers[chunkIndex];
	}

	public void CopyFrom(Stream stream)
	{
		if (!m_isOpen)
		{
			throw new ObjectDisposedException(null);
		}
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		byte[] array = new byte[1024];
		int count;
		while ((count = stream.Read(array, 0, array.Length)) != 0)
		{
			Write(array, 0, count);
		}
	}

	public void WriteTo(Stream stream)
	{
		if (!m_isOpen)
		{
			throw new ObjectDisposedException(null);
		}
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		for (int i = 0; i < ChunkCount; i++)
		{
			int chunkSize = GetChunkSize(i);
			byte[] chunk = GetChunk(i);
			stream.Write(chunk, 0, chunkSize);
		}
	}

	internal static void CopyStream(Stream src, Stream dest)
	{
		if (src == null)
		{
			throw new ArgumentNullException("src");
		}
		if (dest == null)
		{
			throw new ArgumentNullException("dest");
		}
		byte[] array = new byte[1024];
		int count;
		while ((count = src.Read(array, 0, array.Length)) != 0)
		{
			dest.Write(array, 0, count);
		}
	}

	public Stream CreateReadonlyStream()
	{
		if (!m_isOpen)
		{
			throw new ObjectDisposedException(null);
		}
		return new ReadonlyChunkStream(this, owner: true);
	}

	internal Stream CreateReadonlyStream(bool owner)
	{
		if (!m_isOpen)
		{
			throw new ObjectDisposedException(null);
		}
		return new ReadonlyChunkStream(this, owner);
	}
}
