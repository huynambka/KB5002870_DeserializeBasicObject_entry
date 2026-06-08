using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class LibraryHandle : SafeHandle
{
	public override bool IsInvalid
	{
		get
		{
			if (!(handle == IntPtr.Zero))
			{
				return base.IsClosed;
			}
			return true;
		}
	}

	protected LibraryHandle()
		: base(IntPtr.Zero, ownsHandle: true)
	{
	}

	protected override bool ReleaseHandle()
	{
		return FreeLibrary(handle) != 0;
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[SuppressUnmanagedCodeSecurity]
	private static extern int FreeLibrary([In] IntPtr hModule);

	[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
	private static extern IntPtr GetProcAddress([In] LibraryHandle hModule, [In][MarshalAs(UnmanagedType.LPStr)] string lpProcName);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern uint GetLastError();

	protected void ThrowOnError()
	{
		throw new Win32Exception((int)GetLastError());
	}

	protected IntPtr CheckEmptyHandle(IntPtr handle)
	{
		if (handle == IntPtr.Zero)
		{
			ThrowOnError();
		}
		return handle;
	}

	protected Delegate GetDelegate(string functionName, Type delegateType)
	{
		IntPtr procAddress = GetProcAddress(this, functionName);
		if (procAddress == IntPtr.Zero)
		{
			throw new Win32Exception((int)GetLastError());
		}
		return Marshal.GetDelegateForFunctionPointer(procAddress, delegateType);
	}
}
