using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Services;

internal class Desktop : WindowObject
{
	public Desktop()
	{
	}

	private Desktop(HandleRef handle)
	{
		_safeHandle = new SafeDesktopHandle(handle.Handle);
	}

	public void OpenDesktop(string name, bool allowOtherAccountHook, bool inherit, WindowObjectRights access)
	{
		uint dwFlags = 0u;
		if (allowOtherAccountHook)
		{
			dwFlags = 1u;
		}
		IntPtr intPtr = Win32.OpenDesktop(name, dwFlags, inherit, (uint)access);
		if (intPtr == IntPtr.Zero)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		_safeHandle = new SafeDesktopHandle(intPtr);
	}

	public void CreateDesktop(string name, WindowObjectRights access, WindowObjectSecurity security)
	{
		CreateDesktop(name, allowOtherAccountHook: false, access, security);
	}

	public void CreateDesktop(string name, bool allowOtherAccountHook, WindowObjectRights access, WindowObjectSecurity security)
	{
		uint dwFlags = 0u;
		if (allowOtherAccountHook)
		{
			dwFlags = 1u;
		}
		IntPtr intPtr = Win32.CreateDesktop(name, null, IntPtr.Zero, dwFlags, (uint)access, security.GetSecurityDescriptorBinaryForm());
		if (intPtr == IntPtr.Zero)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		_safeHandle = new SafeDesktopHandle(intPtr);
	}
}
