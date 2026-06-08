using System.ComponentModel;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal class SPCoordinatedFileLockBytes : SPCoordinatedLockBytesBase, ILockBytes, IClose
{
	private SPCoordinatedFileStream m_cfs;

	internal SPCoordinatedFileLockBytes(SPCoordinatedFileStream cfs)
		: base(cfs)
	{
		m_cfs = cfs;
	}

	internal unsafe override void ReadAtInternal(long offset, byte* data, uint cb, out uint cbRead)
	{
		long poffset = 0L;
		cbRead = 0u;
		SafeFileHandle safeFileHandle = m_cfs.SafeFileHandle;
		if (SPKernel32.SetFilePointerEx(safeFileHandle, offset, out poffset, 0) == 0)
		{
			throw new Win32Exception();
		}
		while (cb != 0)
		{
			uint numBytesRead = 0u;
			SPKernel32.ReadFile(safeFileHandle, data, cb, out numBytesRead);
			data += (int)numBytesRead;
			cb -= numBytesRead;
			cbRead += numBytesRead;
		}
	}

	internal unsafe override void WriteAtInternal(long offset, byte* data, uint cb, out uint cbWritten)
	{
		long poffset = 0L;
		cbWritten = 0u;
		SafeFileHandle safeFileHandle = m_cfs.SafeFileHandle;
		if (SPKernel32.SetFilePointerEx(safeFileHandle, offset, out poffset, 0) == 0)
		{
			throw new Win32Exception();
		}
		while (cb != 0)
		{
			uint numBytesWritten = 0u;
			SPKernel32.WriteFile(safeFileHandle, data, cb, out numBytesWritten);
			data += (int)numBytesWritten;
			cb -= numBytesWritten;
			cbWritten += numBytesWritten;
		}
	}
}
