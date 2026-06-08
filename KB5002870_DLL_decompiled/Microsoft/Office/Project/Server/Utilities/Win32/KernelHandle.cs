using System;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Utilities.Win32;

internal sealed class KernelHandle : IDisposable
{
	private IntPtr m_Value;

	public KernelHandle()
	{
		m_Value = IntPtr.Zero;
	}

	public KernelHandle(IntPtr hObject)
	{
		m_Value = hObject;
	}

	~KernelHandle()
	{
		if (IntPtr.Zero != m_Value)
		{
			Kernel.CloseHandle(m_Value);
		}
	}

	public void Dispose()
	{
		if (IntPtr.Zero != m_Value && !Kernel.CloseHandle(m_Value))
		{
			ULS.SendTraceTag(1701929781u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "KernelHandle failed to close handle properly, memory may have been leaked.");
		}
		GC.SuppressFinalize(this);
	}

	public static implicit operator IntPtr(KernelHandle handle)
	{
		return handle.m_Value;
	}

	public void Close()
	{
		Dispose();
	}
}
