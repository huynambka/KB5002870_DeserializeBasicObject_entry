using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using Cobalt.Base.IO;
using Microsoft.SharePoint.CoordinatedStreamBuffer;

namespace Microsoft.SharePoint.FileStore;

internal class LockBytesFromBytes : ILockBytes
{
	private readonly Bytes _bytes;

	private readonly byte[] _buffer = new byte[64320];

	public LockBytesFromBytes(Bytes bytes)
	{
		if (bytes == null)
		{
			throw new ArgumentException("Initializing LockBytesFromBytes with null Bytes.");
		}
		_bytes = bytes;
	}

	public unsafe int WriteAt(long offset, byte* pv, uint cb, out uint pcbWritten)
	{
		uint num = cb;
		while (num != 0)
		{
			uint num2 = ((num < 64320) ? num : 64320u);
			Marshal.Copy((IntPtr)pv, _buffer, 0, (int)num2);
			_bytes.Write(offset, _buffer, 0, (int)num2);
			num -= num2;
			offset += num2;
			pv += (int)num2;
		}
		pcbWritten = cb;
		return 0;
	}

	public unsafe int ReadAt(long offset, byte* pv, uint cb, out uint pcbRead)
	{
		uint num = cb;
		while (num != 0)
		{
			uint count = ((num < 64320) ? num : 64320u);
			int num2 = _bytes.ReadIfPossible(offset, _buffer, 0, (int)count);
			if (num2 == 0)
			{
				break;
			}
			Marshal.Copy(_buffer, 0, (IntPtr)pv, num2);
			num -= (uint)num2;
			offset += num2;
			pv += num2;
		}
		pcbRead = cb - num;
		return 0;
	}

	public void Flush()
	{
		if (!(_bytes is Atom))
		{
			_bytes.Flush();
		}
	}

	public void SetSize(long cb)
	{
		_bytes.SetLength(cb);
	}

	public int LockRegion(long offset, ulong cb, LOCKTYPE lockType)
	{
		return -2147287039;
	}

	public int UnlockRegion(long offset, ulong cb, LOCKTYPE lockType)
	{
		return -2147287039;
	}

	public void Stat(out System.Runtime.InteropServices.ComTypes.STATSTG statStorage, STATFLAG flags)
	{
		statStorage = new System.Runtime.InteropServices.ComTypes.STATSTG
		{
			cbSize = _bytes.Length,
			pwcsName = null,
			type = 3,
			mtime = 
			{
				dwLowDateTime = 0,
				dwHighDateTime = 0
			},
			ctime = 
			{
				dwLowDateTime = 0,
				dwHighDateTime = 0
			},
			atime = 
			{
				dwLowDateTime = 0,
				dwHighDateTime = 0
			},
			grfMode = 67108930,
			grfLocksSupported = 0,
			clsid = Guid.Empty,
			grfStateBits = 0,
			reserved = 0
		};
	}
}
