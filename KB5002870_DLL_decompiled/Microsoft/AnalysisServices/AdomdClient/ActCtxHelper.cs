using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class ActCtxHelper : IDisposable
{
	private IntPtr InvalidHandleValue = (IntPtr)(-1);

	private IntPtr hCtx;

	private IntPtr lpCookie;

	private bool disposed;

	public ActCtxHelper(string manifestFile)
	{
		lpCookie = InvalidHandleValue;
		hCtx = InvalidHandleValue;
		StringBuilder stringBuilder = new StringBuilder(1024);
		if (UnsafeNclNativeMethods.GetModuleFileName(IntPtr.Zero, stringBuilder, stringBuilder.Capacity) == 0)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		string lpSource = Path.Combine(Path.GetDirectoryName(stringBuilder.ToString()), manifestFile);
		ACTCTX actctx = new ACTCTX
		{
			cbSize = Marshal.SizeOf(typeof(ACTCTX)),
			lpSource = lpSource
		};
		hCtx = UnsafeNclNativeMethods.CreateActCtxW(ref actctx);
		if (hCtx == InvalidHandleValue)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		if (!UnsafeNclNativeMethods.ActivateActCtx(hCtx, out lpCookie))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
	}

	~ActCtxHelper()
	{
		Dispose(disposing: false);
	}

	private void ReleaseResources()
	{
		if (lpCookie != InvalidHandleValue)
		{
			UnsafeNclNativeMethods.DeactivateActCtx(0, lpCookie);
		}
		lpCookie = InvalidHandleValue;
		if (hCtx == InvalidHandleValue)
		{
			UnsafeNclNativeMethods.ReleaseActCtx(hCtx);
		}
		hCtx = InvalidHandleValue;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			ReleaseResources();
			disposed = true;
		}
	}
}
