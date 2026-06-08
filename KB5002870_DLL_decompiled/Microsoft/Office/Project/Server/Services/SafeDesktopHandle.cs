using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Services;

internal sealed class SafeDesktopHandle : SafeWindowObjectHandle
{
	public SafeDesktopHandle(IntPtr handle)
	{
		InitialSetHandle(handle);
	}

	protected override bool ReleaseHandle()
	{
		return Win32.CloseWindowStation(new HandleRef(this, handle));
	}
}
