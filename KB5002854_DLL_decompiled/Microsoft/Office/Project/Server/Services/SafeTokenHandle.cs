using System;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Office.Project.Server.Services;

internal sealed class SafeTokenHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	internal static SafeTokenHandle InvalidHandle => new SafeTokenHandle(IntPtr.Zero);

	private SafeTokenHandle()
		: base(ownsHandle: true)
	{
	}

	internal SafeTokenHandle(IntPtr handle)
		: base(ownsHandle: true)
	{
		SetHandle(handle);
	}

	protected override bool ReleaseHandle()
	{
		return Win32.CloseDesktop(new HandleRef(this, handle));
	}
}
