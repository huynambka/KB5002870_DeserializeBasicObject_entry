using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Xml;
using Microsoft.Office.Server.Data;

namespace Microsoft.SharePoint.Publishing;

internal class SPChunkedStream : Stream
{
	private SPChunkedArrayList<byte> m_buf;

	private int m_cPos;

	private bool m_disposed;

	public static long MaxValue = 2147483647L;

	public override long Length
	{
		get
		{
			if (m_buf == null)
			{
				throw new ObjectDisposedException(GetType().FullName);
			}
			return m_buf.Length;
		}
	}

	public long Capacity
	{
		get
		{
			if (m_buf == null)
			{
				throw new ObjectDisposedException(GetType().FullName);
			}
			return m_buf.Capacity;
		}
	}

	public override long Position
	{
		get
		{
			if (m_buf == null)
			{
				throw new ObjectDisposedException(GetType().FullName);
			}
			return m_cPos;
		}
		set
		{
			if (m_buf == null)
			{
				throw new ObjectDisposedException(GetType().FullName);
			}
			if (value > MaxValue)
			{
				throw new ArgumentOutOfRangeException();
			}
			m_cPos = checked((int)value);
		}
	}

	public override bool CanRead
	{
		get
		{
			if (m_buf == null)
			{
				throw new ObjectDisposedException(GetType().FullName);
			}
			return true;
		}
	}

	public override bool CanSeek
	{
		get
		{
			if (m_buf == null)
			{
				throw new ObjectDisposedException(GetType().FullName);
			}
			return true;
		}
	}

	public override bool CanTimeout
	{
		get
		{
			if (m_buf == null)
			{
				throw new ObjectDisposedException(GetType().FullName);
			}
			return false;
		}
	}

	public override bool CanWrite
	{
		get
		{
			if (m_buf == null)
			{
				throw new ObjectDisposedException(GetType().FullName);
			}
			return true;
		}
	}

	public int ChunkSize => SPChunkedArray<byte>.ChunkSize;

	public SPChunkedStream()
	{
		m_buf = new SPChunkedArrayList<byte>(4096);
		m_cPos = 0;
	}

	public SPChunkedStream(int capacity)
	{
		m_buf = new SPChunkedArrayList<byte>(capacity);
		m_cPos = 0;
	}

	public SPChunkedStream(SPChunkedArrayList<byte> buf)
	{
		if (buf == null)
		{
			throw new ArgumentNullException();
		}
		m_buf = buf;
		m_cPos = 0;
	}

	public override void Flush()
	{
	}

	public override void SetLength(long value)
	{
		if (value > MaxValue)
		{
			throw new ArgumentOutOfRangeException();
		}
		m_buf.SetLength(checked((int)value));
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		if (m_buf == null)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
		checked
		{
			long num = origin switch
			{
				SeekOrigin.Begin => 0L, 
				SeekOrigin.Current => m_cPos, 
				SeekOrigin.End => m_buf.Length, 
				_ => 0L, 
			} + offset;
			if (num < 0)
			{
				throw new IOException("Seeking before the beginning of the stream");
			}
			if (num > MaxValue)
			{
				throw new ArgumentOutOfRangeException();
			}
			m_cPos = (int)num;
			return m_cPos;
		}
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (m_buf == null)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
		if (m_cPos >= m_buf.Length)
		{
			return 0;
		}
		int num = m_buf.Read(buffer, offset, m_cPos, count);
		checked
		{
			m_cPos += num;
			return num;
		}
	}

	public override int ReadByte()
	{
		if (m_buf == null)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
		if (m_cPos >= m_buf.Length)
		{
			return -1;
		}
		byte value = 0;
		checked
		{
			if (m_buf.Read(m_cPos, ref value))
			{
				m_cPos++;
				return value;
			}
			return -1;
		}
	}

	internal unsafe virtual uint ReadAt(long offset, byte* data, uint cb)
	{
		if (m_buf == null)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
		return ReadAt(m_buf, offset, data, cb);
	}

	internal unsafe static uint ReadAt(SPChunkedArrayList<byte> buf, long offset, byte* data, uint cb)
	{
		checked
		{
			int num = ((cb > (uint)MaxValue) ? ((int)MaxValue) : ((int)cb));
			if (offset > buf.Length || offset > MaxValue)
			{
				return 0u;
			}
			if (offset + num > buf.Length)
			{
				num = (int)(buf.Length - offset);
			}
			if (num == 0)
			{
				return 0u;
			}
			int index = (int)offset;
			int num2 = num;
			int num3 = SPChunkedArray<byte>.GetChunkIndex(index);
			int offsetInChunk = SPChunkedArray<byte>.GetOffsetInChunk(index);
			SPArrayChunk<byte> chunk = buf.GetChunk(num3);
			byte[] arrayChunk = chunk.ArrayChunk;
			if (offsetInChunk + num <= SPChunkedArray<byte>.ChunkSize)
			{
				Marshal.Copy(arrayChunk, offsetInChunk, (IntPtr)data, num2);
			}
			else
			{
				Marshal.Copy(arrayChunk, offsetInChunk, (IntPtr)data, SPChunkedArray<byte>.ChunkSize - offsetInChunk);
				num2 -= SPChunkedArray<byte>.ChunkSize - offsetInChunk;
				unchecked
				{
					data = (byte*)checked(unchecked((nuint)data) + unchecked((nuint)checked(SPChunkedArray<byte>.ChunkSize - offsetInChunk)));
					while (num2 > SPChunkedArray<byte>.ChunkSize)
					{
						checked
						{
							num3++;
							chunk = buf.GetChunk(num3);
							arrayChunk = chunk.ArrayChunk;
							Marshal.Copy(arrayChunk, 0, (IntPtr)data, SPChunkedArray<byte>.ChunkSize);
							num2 -= SPChunkedArray<byte>.ChunkSize;
						}
						data = (byte*)checked(unchecked((nuint)data) + unchecked((nuint)SPChunkedArray<byte>.ChunkSize));
					}
				}
				if (num2 > 0)
				{
					num3++;
					chunk = buf.GetChunk(num3);
					arrayChunk = chunk.ArrayChunk;
					Marshal.Copy(arrayChunk, 0, (IntPtr)data, num2);
				}
			}
			return (uint)num;
		}
	}

	internal unsafe uint WriteAt(long offset, byte* data, uint cb)
	{
		if (m_buf == null)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
		return WriteAt(m_buf, offset, data, cb);
	}

	internal unsafe static uint WriteAt(SPChunkedArrayList<byte> buf, long offset, byte* data, uint cb)
	{
		if (offset > MaxValue)
		{
			throw new ArgumentException("offset");
		}
		checked
		{
			if (offset + cb > MaxValue)
			{
				throw new ArgumentException("cb");
			}
			if (offset + cb > buf.Length)
			{
				buf.SetLength((int)(offset + cb));
			}
			int index = (int)offset;
			int num = (int)cb;
			int num2 = SPChunkedArray<byte>.GetChunkIndex(index);
			int offsetInChunk = SPChunkedArray<byte>.GetOffsetInChunk(index);
			SPArrayChunk<byte> chunk = buf.GetChunk(num2);
			byte[] arrayChunk = chunk.ArrayChunk;
			if (offsetInChunk + num <= SPChunkedArray<byte>.ChunkSize)
			{
				Marshal.Copy((IntPtr)data, arrayChunk, offsetInChunk, num);
			}
			else
			{
				Marshal.Copy((IntPtr)data, arrayChunk, offsetInChunk, SPChunkedArray<byte>.ChunkSize - offsetInChunk);
				num -= SPChunkedArray<byte>.ChunkSize - offsetInChunk;
				unchecked
				{
					data = (byte*)checked(unchecked((nuint)data) + unchecked((nuint)checked(SPChunkedArray<byte>.ChunkSize - offsetInChunk)));
					while (num > SPChunkedArray<byte>.ChunkSize)
					{
						checked
						{
							num2++;
							chunk = buf.GetChunk(num2);
							arrayChunk = chunk.ArrayChunk;
							Marshal.Copy((IntPtr)data, arrayChunk, 0, SPChunkedArray<byte>.ChunkSize);
							num -= SPChunkedArray<byte>.ChunkSize;
						}
						data = (byte*)checked(unchecked((nuint)data) + unchecked((nuint)SPChunkedArray<byte>.ChunkSize));
					}
				}
				if (num > 0)
				{
					num2++;
					chunk = buf.GetChunk(num2);
					arrayChunk = chunk.ArrayChunk;
					Marshal.Copy((IntPtr)data, arrayChunk, 0, num);
				}
			}
			return cb;
		}
	}

	internal void WriteValue(XmlWriter writer)
	{
		throw new NotImplementedException();
	}

	internal void WriteString(XmlWriter writer)
	{
		throw new NotImplementedException();
	}

	internal void WriteRaw(XmlWriter writer)
	{
		throw new NotImplementedException();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		if (m_buf == null)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
		m_buf.Write(buffer, offset, m_cPos, count);
		checked
		{
			m_cPos += count;
		}
	}

	public override void WriteByte(byte value)
	{
		if (m_buf == null)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
		m_buf.Write(value, m_cPos);
		checked
		{
			m_cPos++;
		}
	}

	public override void Close()
	{
		base.Close();
	}

	protected override void Dispose(bool disposing)
	{
		if (!m_disposed)
		{
			if (disposing)
			{
				m_buf = null;
				m_disposed = true;
			}
			base.Dispose(disposing);
		}
	}

	public static void CopyStream(Stream sourceStream, SPChunkedStream destStream, long cbLength)
	{
		byte[] array = new byte[65536];
		checked
		{
			try
			{
				sourceStream.Position = 0L;
				int num;
				do
				{
					num = sourceStream.Read(array, 0, array.Length);
					if (num > 0)
					{
						destStream.Write(array, 0, (cbLength < num) ? ((int)cbLength) : num);
						cbLength -= num;
					}
				}
				while (num >= array.Length && cbLength > 0);
			}
			catch (Exception)
			{
				destStream.Close();
				destStream.Dispose();
				throw;
			}
		}
	}
}
