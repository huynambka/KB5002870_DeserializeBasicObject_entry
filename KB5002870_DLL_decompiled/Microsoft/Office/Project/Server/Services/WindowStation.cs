using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Services;

internal class WindowStation : WindowObject
{
	public WindowStation()
	{
	}

	private WindowStation(IntPtr handle)
	{
		_safeHandle = new SafeWindowStationHandle(handle);
	}

	public void Create(bool createOnly, WindowObjectRights access, WindowObjectSecurity security)
	{
		Create(null, createOnly, access, security);
	}

	public void Create(string name, WindowObjectRights access, WindowObjectSecurity security)
	{
		Create(name, createOnly: false, access, security);
	}

	public void Create(string name, bool createOnly, WindowObjectRights access, WindowObjectSecurity security)
	{
		uint dwFlags = 0u;
		if (createOnly)
		{
			dwFlags = 1u;
		}
		IntPtr intPtr = Win32.CreateWindowStation(name, dwFlags, (uint)access, security.GetSecurityDescriptorBinaryForm());
		if (intPtr == IntPtr.Zero)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		_safeHandle = new SafeWindowStationHandle(intPtr);
	}

	public static WindowStation GetProcessWindowStation()
	{
		return new WindowStation(Win32.GetProcessWindowStation());
	}

	public static void SetProcessWindowStation(WindowStation windowStation)
	{
		if (!Win32.SetProcessWindowStation(new HandleRef(windowStation, windowStation._safeHandle.DangerousGetHandle())))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
	}
}
