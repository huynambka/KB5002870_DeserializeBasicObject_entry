using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal class SPCoordinatedNativeBufferStream : Stream, ISPCoordinatedLockBytesSource, IDisposable
{
	private IntPtr m_intptr;

	private int m_cb;

	private MemoryStream m_mstm;

	private int m_position;

	private SPCoordinatedNativeBufferLockBytes m_cnblb;

	public override bool CanRead => true;

	public override bool CanSeek => true;

	public override bool CanWrite => true;

	public override long Length
	{
		get
		{
			if (m_mstm != null)
			{
				return m_mstm.Length;
			}
			return m_cb;
		}
	}

	public override long Position
	{
		get
		{
			if (m_mstm != null)
			{
				return m_mstm.Position;
			}
			return m_position;
		}
		set
		{
			if (m_mstm != null)
			{
				m_mstm.Position = value;
				return;
			}
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (value > int.MaxValue)
			{
				throw new ArgumentOutOfRangeException();
			}
			m_position = (int)value;
		}
	}

	internal MemoryStream MemoryStream => m_mstm;

	internal unsafe byte* Bytes => (byte*)(void*)m_intptr;

	public SPCoordinatedNativeBufferStream(IntPtr intptr, int cb)
	{
		m_intptr = intptr;
		m_cb = cb;
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && m_mstm != null)
			{
				m_mstm.Dispose();
				m_mstm = null;
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	public override void Flush()
	{
		if (m_mstm != null)
		{
			m_mstm.Flush();
		}
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (m_mstm != null)
		{
			return m_mstm.Read(buffer, offset, count);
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
		int num = m_cb - m_position;
		if (num > count)
		{
			num = count;
		}
		if (num <= 0)
		{
			return 0;
		}
		Marshal.Copy((IntPtr)((long)m_intptr + m_position), buffer, offset, num);
		m_position += num;
		return num;
	}

	public override int ReadByte()
	{
		if (m_mstm != null)
		{
			return m_mstm.ReadByte();
		}
		if (m_position >= m_cb)
		{
			return -1;
		}
		int result = Marshal.ReadByte(m_intptr, m_position);
		m_position++;
		return result;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		if (m_mstm != null)
		{
			return m_mstm.Seek(offset, origin);
		}
		long num = offset;
		switch (origin)
		{
		case SeekOrigin.Current:
			num += m_position;
			break;
		case SeekOrigin.End:
			num += m_cb;
			break;
		default:
			throw new ArgumentException();
		case SeekOrigin.Begin:
			break;
		}
		if (num < 0)
		{
			throw new IOException();
		}
		if (num > int.MaxValue)
		{
			throw new IOException();
		}
		m_position = (int)num;
		return m_position;
	}

	public override void SetLength(long length)
	{
		if (length != Length)
		{
			EnsureMemoryStream();
			m_mstm.SetLength(length);
		}
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		if (count > 0)
		{
			EnsureMemoryStream();
			m_mstm.Write(buffer, offset, count);
		}
	}

	public override void WriteByte(byte b)
	{
		EnsureMemoryStream();
		m_mstm.WriteByte(b);
	}

	public void EnsureOkToRead(SPInterval i)
	{
	}

	public void EnsureOkToWrite()
	{
	}

	internal MemoryStream EnsureMemoryStream()
	{
		if (m_mstm == null)
		{
			m_mstm = new MemoryStream(m_cb);
			m_mstm.SetLength(m_cb);
			Marshal.Copy(m_intptr, m_mstm.GetBuffer(), 0, m_cb);
			m_mstm.Position = m_position;
		}
		return m_mstm;
	}

	public ILockBytes GetLockBytes()
	{
		if (m_cnblb == null)
		{
			m_cnblb = new SPCoordinatedNativeBufferLockBytes(this);
		}
		return m_cnblb;
	}

	public virtual Stream GetStream()
	{
		return this;
	}

	public virtual void RestrictFillInterval(SPInterval i)
	{
	}
}
