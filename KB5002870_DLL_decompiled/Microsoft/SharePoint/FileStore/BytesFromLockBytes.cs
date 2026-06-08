using System;
using System.IO;
using Cobalt;
using Cobalt.Base.IO;
using Microsoft.SharePoint.CoordinatedStreamBuffer;

namespace Microsoft.SharePoint.FileStore;

internal class BytesFromLockBytes : Bytes
{
	private readonly ILockBytes _lockBytes;

	public override bool CanRead
	{
		get
		{
			_lockBytes.Stat(out var pstatstg, STATFLAG.NONAME);
			return (pstatstg.grfMode & 1) == 0;
		}
	}

	public override bool CanWrite
	{
		get
		{
			_lockBytes.Stat(out var _, STATFLAG.NONAME);
			return 0 == 0;
		}
	}

	public override long Length
	{
		get
		{
			_lockBytes.Stat(out var pstatstg, STATFLAG.NONAME);
			return pstatstg.cbSize;
		}
	}

	public BytesFromLockBytes(ILockBytes lockBytes)
	{
		if (lockBytes == null)
		{
			throw new ArgumentException("Initializing BytesFromLockBytes with null ILockBytes.");
		}
		_lockBytes = lockBytes;
	}

	public override void Flush()
	{
		_lockBytes.Flush();
	}

	public override void SetLength(long value)
	{
		_lockBytes.SetSize(value);
	}

	public unsafe override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		fixed (byte* pv = &buffer[offset])
		{
			if (_lockBytes.ReadAt((long)rangeToRead.Min, pv, (uint)rangeToRead.Length, out var pcbRead) != 0)
			{
				throw new IOException("BytesFromLockBytes failed to read.");
			}
			return (int)pcbRead;
		}
	}

	public unsafe override void Write(Range rangeToWrite, byte[] buffer, int offset)
	{
		fixed (byte* pv = &buffer[offset])
		{
			if (_lockBytes.WriteAt((long)rangeToWrite.Min, pv, (uint)rangeToWrite.Length, out var _) != 0)
			{
				throw new IOException("BytesFromLockBytes failed to write.");
			}
		}
	}

	public override void EnsureConnected()
	{
	}
}
