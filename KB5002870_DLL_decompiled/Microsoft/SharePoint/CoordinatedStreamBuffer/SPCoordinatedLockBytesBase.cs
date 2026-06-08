using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal abstract class SPCoordinatedLockBytesBase : ILockBytes, IClose
{
	private const int STG_E_READFAULT = -2147287010;

	private const int STG_E_WRITEFAULT = -2147287011;

	private const int STG_E_INVALIDFUNCTION = -2147287039;

	private const int S_OK = 0;

	private const int STGM_DELETEONRELEASE = 67108864;

	private const int STGM_SHARE_DENY_NONE = 64;

	private const int STGM_READWRITE = 2;

	private const int STGY_LOCKBYTES = 3;

	private ISPCoordinatedLockBytesSource m_clbs;

	internal ISPCoordinatedLockBytesSource LockBytesSource => m_clbs;

	internal SPCoordinatedLockBytesBase(ISPCoordinatedLockBytesSource clbs)
	{
		m_clbs = clbs;
	}

	[PreserveSig]
	public unsafe virtual int ReadAt(long offset, byte* data, uint cb, out uint cbRead)
	{
		uint num = cb;
		long length = m_clbs.Length;
		if (offset > length)
		{
			num = 0u;
			offset = 0L;
		}
		else if (offset + cb > length)
		{
			num = (uint)(length - offset);
		}
		SPInterval i = SPInterval.FromOffsetCount(offset, num);
		m_clbs.EnsureOkToRead(i);
		ReadAtInternal(offset, data, num, out cbRead);
		return 0;
	}

	[PreserveSig]
	public unsafe virtual int WriteAt(long offset, byte* data, uint cb, out uint cbWritten)
	{
		m_clbs.EnsureOkToWrite();
		if (cb != 0)
		{
			WriteAtInternal(offset, data, cb, out cbWritten);
		}
		else
		{
			cbWritten = 0u;
		}
		if (cbWritten >= cb)
		{
			return 0;
		}
		return -2147287011;
	}

	public virtual void Flush()
	{
		m_clbs.Flush();
	}

	public virtual void SetSize(long cb)
	{
		m_clbs.SetLength(cb);
	}

	[PreserveSig]
	public virtual int LockRegion(long offset, ulong length, LOCKTYPE type)
	{
		return -2147287039;
	}

	[PreserveSig]
	public virtual int UnlockRegion(long offset, ulong length, LOCKTYPE type)
	{
		return -2147287039;
	}

	public virtual void Stat(out System.Runtime.InteropServices.ComTypes.STATSTG statStorage, STATFLAG flags)
	{
		statStorage = default(System.Runtime.InteropServices.ComTypes.STATSTG);
		statStorage.pwcsName = null;
		statStorage.type = 3;
		statStorage.cbSize = m_clbs.Length;
		statStorage.mtime.dwLowDateTime = 0;
		statStorage.mtime.dwHighDateTime = 0;
		statStorage.ctime = statStorage.mtime;
		statStorage.atime = statStorage.mtime;
		statStorage.grfMode = 67108930;
		statStorage.grfLocksSupported = 0;
		statStorage.clsid = Guid.Empty;
		statStorage.grfStateBits = 0;
		statStorage.reserved = 0;
	}

	public virtual void Close()
	{
		if (m_clbs != null)
		{
			m_clbs.Dispose();
			m_clbs = null;
		}
	}

	public Stream GetStream()
	{
		return m_clbs.GetStream();
	}

	internal unsafe abstract void ReadAtInternal(long offset, byte* data, uint cb, out uint cbRead);

	internal unsafe abstract void WriteAtInternal(long offset, byte* data, uint cb, out uint cbWritten);
}
