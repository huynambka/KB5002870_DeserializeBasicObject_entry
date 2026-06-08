using System;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal class SPCoordinatedMemoryStream : SPChunkedStream, ISPCoordinatedLockBytesSource, IDisposable
{
	private SPCoordinatedStreamBuffer m_csb;

	private SPCoordinatedMemoryStreamLockBytes m_cmslb;

	public SPCoordinatedMemoryStream(SPChunkedArrayList<byte> buf, SPCoordinatedStreamBuffer csm)
		: base(buf)
	{
		m_csb = csm;
	}

	internal unsafe override uint ReadAt(long offset, byte* data, uint cb)
	{
		SPInterval i = SPInterval.FromOffsetCount(offset, cb);
		EnsureOkToRead(i);
		return base.ReadAt(offset, data, cb);
	}

	public override int Read(byte[] array, int offset, int count)
	{
		SPInterval i = SPInterval.FromOffsetCount(Position, count);
		EnsureOkToRead(i);
		return base.Read(array, offset, count);
	}

	public override int ReadByte()
	{
		SPInterval i = SPInterval.FromOffsetCount(Position, 1L);
		EnsureOkToRead(i);
		return base.ReadByte();
	}

	public override void Write(byte[] array, int offset, int count)
	{
		m_csb.ResetUnneeded();
		EnsureOkToWrite();
		base.Write(array, offset, count);
	}

	public override void WriteByte(byte b)
	{
		m_csb.ResetUnneeded();
		EnsureOkToWrite();
		base.WriteByte(b);
	}

	public void EnsureOkToRead(SPInterval i)
	{
		m_csb.WaitForIntervalFill(i);
	}

	public void EnsureOkToWrite()
	{
		m_csb.WaitForFullFile();
	}

	public ILockBytes GetLockBytes()
	{
		if (m_cmslb == null)
		{
			m_cmslb = new SPCoordinatedMemoryStreamLockBytes(this);
		}
		return m_cmslb;
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && m_csb != null)
			{
				m_csb.Shutdown();
				m_csb = null;
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	public virtual Stream GetStream()
	{
		return this;
	}

	public virtual void RestrictFillInterval(SPInterval i)
	{
		m_csb.RestrictFillInterval(i);
	}
}
