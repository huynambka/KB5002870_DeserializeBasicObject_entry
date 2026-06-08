using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.AnalysisServices.Common;

[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class StringMemoryStream : MemoryStream, IStream
{
	public void Clone(out IStream ppstm)
	{
		ppstm = null;
	}

	public void Read(byte[] pv, int cb, IntPtr pcbRead)
	{
		long val = Read(pv, 0, cb);
		if (pcbRead != IntPtr.Zero)
		{
			Marshal.WriteInt64(pcbRead, val);
		}
	}

	public void Write(byte[] pv, int cb, IntPtr pcbWritten)
	{
		Write(pv, 0, cb);
		if (pcbWritten != IntPtr.Zero)
		{
			if (IntPtr.Size == 4)
			{
				Marshal.WriteInt32(pcbWritten, cb);
			}
			else
			{
				Marshal.WriteInt64(pcbWritten, cb);
			}
		}
	}

	public void Seek(long dlibMove, int dwOrigin, IntPtr plibNewPosition)
	{
		long val = Seek(Math.Abs(dlibMove), (SeekOrigin)dwOrigin);
		if (plibNewPosition != IntPtr.Zero)
		{
			Marshal.WriteInt64(plibNewPosition, val);
		}
	}

	public void Stat(out System.Runtime.InteropServices.ComTypes.STATSTG pstatstg, int grfStatFlag)
	{
		pstatstg = default(System.Runtime.InteropServices.ComTypes.STATSTG);
	}

	public void Revert()
	{
	}

	public void Commit(int grfCommitFlags)
	{
		Flush();
	}

	public void CopyTo(IStream pstm, long cb, IntPtr pcbRead, IntPtr pcbWritten)
	{
	}

	public void LockRegion(long libOffset, long cb, int dwLockType)
	{
	}

	public void SetSize(long libNewSize)
	{
		SetLength(libNewSize);
	}

	public void UnlockRegion(long libOffset, long cb, int dwLockType)
	{
	}
}
