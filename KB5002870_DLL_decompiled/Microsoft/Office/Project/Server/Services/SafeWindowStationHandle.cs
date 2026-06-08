using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Services;

internal sealed class SafeWindowStationHandle : SafeWindowObjectHandle
{
	public SafeWindowStationHandle(IntPtr handle)
	{
		InitialSetHandle(handle);
	}

	protected override bool ReleaseHandle()
	{
		return Win32.CloseWindowStation(new HandleRef(this, handle));
	}
}
