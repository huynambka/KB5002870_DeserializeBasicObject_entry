using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Win32;

internal class SafeMemoryMappedViewHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	private SafeMemoryMappedViewHandle()
		: base(ownsHandle: true)
	{
	}

	protected override bool ReleaseHandle()
	{
		return UnmapViewOfFile(handle);
	}

	[DllImport("kernel32.dll")]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SuppressUnmanagedCodeSecurity]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool UnmapViewOfFile(IntPtr lpBaseAddress);

	public unsafe void* ToPointer()
	{
		return handle.ToPointer();
	}
}
