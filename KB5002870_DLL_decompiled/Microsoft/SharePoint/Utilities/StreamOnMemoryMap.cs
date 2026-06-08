using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Utilities;

internal class StreamOnMemoryMap : UnmanagedMemoryStream
{
	private Microsoft.SharePoint.Win32.SafeMemoryMappedViewHandle rawMemory;

	public unsafe StreamOnMemoryMap(SafeFileHandle mappedFileHandle, ulong length)
	{
		if (mappedFileHandle == null)
		{
			throw new ArgumentNullException("mappedFileHandle");
		}
		if (length < 0 || length > int.MaxValue)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		rawMemory = SPKernel32.MapViewOfFile(mappedFileHandle, 4u, 0u, 0u, (UIntPtr)length);
		if (rawMemory.IsInvalid)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		Initialize((byte*)rawMemory.ToPointer(), (long)length, (long)length, FileAccess.Read);
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			using (rawMemory)
			{
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	~StreamOnMemoryMap()
	{
		Dispose();
	}
}
