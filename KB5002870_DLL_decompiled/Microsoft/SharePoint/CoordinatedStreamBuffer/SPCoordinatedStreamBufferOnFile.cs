using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal class SPCoordinatedStreamBufferOnFile : SPCoordinatedStreamBuffer, IClose
{
	private const int S_OK = 0;

	internal const string s_DiskAllocs = "TotalCoordinatedStreamBufferDiskAllocs";

	private FileStream m_stm;

	private SPCoordinatedFileStream m_cfs;

	internal SPCoordinatedStreamBufferOnFile(long offsetMax)
		: base(offsetMax)
	{
		SafeFileHandle handle = null;
		using (SPRequest sPRequest = SPFarm.RequestNoAuth)
		{
			IntPtr preexistingHandle = sPRequest.CreateTemporaryFile(1073741824u);
			handle = new SafeFileHandle(preexistingHandle, ownsHandle: true);
		}
		m_stm = new FileStream(handle, FileAccess.Write, 1, isAsync: false);
		object obj = SPThreadContext.Get("TotalCoordinatedStreamBufferDiskAllocs");
		SPThreadContext.Set("TotalCoordinatedStreamBufferDiskAllocs", (obj != null) ? ((long)obj + 1) : 1);
	}

	public override void SetLength(long length)
	{
		m_stm.SetLength(length);
	}

	[PreserveSig]
	public unsafe override int FillAtOffsetFromIntPtr(long offset, byte* data, uint length)
	{
		long poffset = 0L;
		uint num = length;
		SafeFileHandle safeFileHandle = m_stm.SafeFileHandle;
		if (SPKernel32.SetFilePointerEx(safeFileHandle, offset, out poffset, 0) == 0)
		{
			return Marshal.GetHRForLastWin32Error();
		}
		while (num != 0)
		{
			uint numBytesWritten = 0u;
			if (SPKernel32.WriteFile(safeFileHandle, data, num, out numBytesWritten) == 0)
			{
				return Marshal.GetHRForLastWin32Error();
			}
			data += (int)numBytesWritten;
			num -= numBytesWritten;
		}
		MarkFilled(SPInterval.FromOffsetCount(offset, length));
		return 0;
	}

	public override void FillAtOffsetFromByteArray(long offset, byte[] rgb, int length, int rgbOffset)
	{
		m_stm.Position = offset;
		m_stm.Write(rgb, rgbOffset, length);
		MarkFilled(SPInterval.FromOffsetCount(offset, length));
	}

	public override void FillFromChunkedByteArray(SPChunkedArray<byte> chunkedarr)
	{
		long num = 0L;
		foreach (SPArrayChunk<byte> chunk in chunkedarr.Chunks)
		{
			FillAtOffsetFromByteArray(num, chunk.ArrayChunk, chunk.Length, 0);
			num += chunk.Length;
		}
	}

	public override Stream GetStream()
	{
		EnsureStream();
		return m_cfs;
	}

	public override ILockBytes GetLockBytes()
	{
		EnsureStream();
		return m_cfs.GetLockBytes();
	}

	public virtual void Close()
	{
		DoneFilling();
	}

	internal override void DoneFilling()
	{
		if (m_stm != null)
		{
			m_stm.Dispose();
			m_stm = null;
		}
	}

	private void EnsureStream()
	{
		if (m_cfs != null)
		{
			return;
		}
		SafeFileHandle sfhOld = m_stm.SafeFileHandle;
		SafeFileHandle sfhNew = null;
		int error = 0;
		SecurityContext.RunAsProcess(delegate
		{
			sfhNew = SPKernel32.ReOpenFile(sfhOld, SPKernel32.FileAccessFlags.GENERIC_READ | SPKernel32.FileAccessFlags.GENERIC_WRITE, FileShare.ReadWrite | FileShare.Delete, FileOptions.None);
			if (sfhNew.IsInvalid)
			{
				error = Marshal.GetLastWin32Error();
			}
		});
		if (error != 0)
		{
			SPKernel32.GetFileType(sfhOld);
			throw new Win32Exception(error);
		}
		m_cfs = new SPCoordinatedFileStream(sfhNew, this);
	}
}
