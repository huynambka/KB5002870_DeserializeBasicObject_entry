using System;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Utilities.Win32;

internal sealed class LibraryHandle : IDisposable
{
	private IntPtr m_Value;

	public LibraryHandle()
	{
		m_Value = IntPtr.Zero;
	}

	public LibraryHandle(IntPtr hHandle)
	{
		m_Value = hHandle;
	}

	~LibraryHandle()
	{
		if (IntPtr.Zero != m_Value && Kernel.FreeLibrary(m_Value))
		{
			m_Value = IntPtr.Zero;
		}
	}

	public void Dispose()
	{
		if (IntPtr.Zero != m_Value)
		{
			if (!Kernel.FreeLibrary(m_Value))
			{
				ULS.SendTraceTag(1701929783u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "LibraryHandle failed to close handle properly, memory may have been leaked.");
			}
			m_Value = IntPtr.Zero;
		}
		GC.SuppressFinalize(this);
	}

	public static implicit operator IntPtr(LibraryHandle handler)
	{
		return handler.m_Value;
	}
}
