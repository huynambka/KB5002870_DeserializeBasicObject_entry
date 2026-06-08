using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Win32;

internal class SafeKernelObjectHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	internal DateTime m_creationTime = DateTime.UtcNow;

	internal DateTime CreationTime => m_creationTime;

	public SafeKernelObjectHandle()
		: base(ownsHandle: true)
	{
	}

	public SafeKernelObjectHandle(IntPtr handle)
		: this(handle, takeOwnership: true)
	{
	}

	public SafeKernelObjectHandle(IntPtr handle, bool takeOwnership)
		: base(takeOwnership)
	{
		SetHandle(handle);
	}

	protected override bool ReleaseHandle()
	{
		return CloseHandle(handle);
	}

	[DllImport("kernel32.dll")]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SuppressUnmanagedCodeSecurity]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CloseHandle(IntPtr handle);
}
