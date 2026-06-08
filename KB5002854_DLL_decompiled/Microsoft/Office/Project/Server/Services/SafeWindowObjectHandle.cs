using System;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Office.Project.Server.Services;

internal abstract class SafeWindowObjectHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	public SafeWindowObjectHandle()
		: base(ownsHandle: true)
	{
	}

	public SafeWindowObjectHandle(IntPtr handle)
		: base(ownsHandle: true)
	{
		InitialSetHandle(handle);
	}

	public void InitialSetHandle(IntPtr handle)
	{
		SetHandle(handle);
	}
}
