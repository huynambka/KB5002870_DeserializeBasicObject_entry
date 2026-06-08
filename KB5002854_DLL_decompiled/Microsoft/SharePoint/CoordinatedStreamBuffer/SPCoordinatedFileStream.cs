using System;
using System.IO;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal class SPCoordinatedFileStream : FileStream, ISPCoordinatedLockBytesSource, IDisposable
{
	private SPCoordinatedStreamBuffer m_csb;

	private bool m_fNeedFlush;

	private SPCoordinatedFileLockBytes m_cflb;

	public SPCoordinatedFileStream(SafeFileHandle handle, SPCoordinatedStreamBuffer csm)
		: base(handle, FileAccess.ReadWrite, 1, isAsync: false)
	{
		m_csb = csm;
		m_csb.OnIntervalFilled += OnFilledInterval;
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

	public override void SetLength(long length)
	{
		EnsureOkToWrite();
		base.SetLength(length);
	}

	public override void Write(byte[] array, int offset, int count)
	{
		EnsureOkToWrite();
		base.Write(array, offset, count);
	}

	public override void WriteByte(byte b)
	{
		EnsureOkToWrite();
		base.WriteByte(b);
	}

	private void OnFilledInterval(SPInterval i)
	{
		m_fNeedFlush = true;
	}

	public void EnsureOkToWrite()
	{
		m_csb.ResetUnneeded();
		m_csb.WaitForFullFile();
	}

	public void EnsureOkToRead(SPInterval i)
	{
		m_csb.WaitForIntervalFill(i);
		if (m_fNeedFlush)
		{
			m_fNeedFlush = false;
			Flush();
		}
	}

	public ILockBytes GetLockBytes()
	{
		if (m_cflb == null)
		{
			m_cflb = new SPCoordinatedFileLockBytes(this);
		}
		return m_cflb;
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
