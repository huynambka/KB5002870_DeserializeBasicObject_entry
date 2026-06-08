using System.Runtime.InteropServices.ComTypes;
using Microsoft.SharePoint.CoordinatedStreamBuffer;

namespace Microsoft.SharePoint.FileStore;

internal class CopyOnWriteLockBytes : ILockBytes
{
	private ILockBytes _underlyingLockBytes;

	private bool _needCopyOnWrite;

	public CopyOnWriteLockBytes(ILockBytes lockBytes, bool copyOnWrite = true)
	{
		_underlyingLockBytes = lockBytes;
		_needCopyOnWrite = copyOnWrite;
	}

	public unsafe int ReadAt(long offset, byte* pv, uint cb, out uint pcbRead)
	{
		return _underlyingLockBytes.ReadAt(offset, pv, cb, out pcbRead);
	}

	public unsafe int WriteAt(long offset, byte* pv, uint cb, out uint pcbWritten)
	{
		EnsureCopiedOnWrite();
		return _underlyingLockBytes.WriteAt(offset, pv, cb, out pcbWritten);
	}

	public void Flush()
	{
		EnsureCopiedOnWrite();
		_underlyingLockBytes.Flush();
	}

	public void SetSize(long cb)
	{
		EnsureCopiedOnWrite();
		_underlyingLockBytes.SetSize(cb);
	}

	public int LockRegion(long offset, ulong cb, LOCKTYPE lockType)
	{
		EnsureCopiedOnWrite();
		return _underlyingLockBytes.LockRegion(offset, cb, lockType);
	}

	public int UnlockRegion(long offset, ulong cb, LOCKTYPE lockType)
	{
		EnsureCopiedOnWrite();
		return _underlyingLockBytes.UnlockRegion(offset, cb, lockType);
	}

	public void Stat(out STATSTG pstatstg, STATFLAG statFlag)
	{
		_underlyingLockBytes.Stat(out pstatstg, statFlag);
	}

	private void EnsureCopiedOnWrite()
	{
		if (_needCopyOnWrite)
		{
			ILockBytes lockBytes = SPStreamUtils.CreateEmptyLockBytes(_underlyingLockBytes.GetLength());
			SPStreamUtils.CopyLockBytes(_underlyingLockBytes, lockBytes);
			_underlyingLockBytes = lockBytes;
			_needCopyOnWrite = true;
		}
	}
}
