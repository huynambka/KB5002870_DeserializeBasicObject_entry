using System;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class SafeLocalAllocHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	internal const string KERNEL32 = "kernel32.dll";

	internal static SafeLocalAllocHandle InvalidHandle => new SafeLocalAllocHandle(IntPtr.Zero);

	private SafeLocalAllocHandle()
		: base(ownsHandle: true)
	{
	}

	internal SafeLocalAllocHandle(IntPtr handle)
		: base(ownsHandle: true)
	{
		SetHandle(handle);
	}

	protected override bool ReleaseHandle()
	{
		return NativeMethods.LocalFree(handle) == IntPtr.Zero;
	}
}
