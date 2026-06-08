using System;

namespace Microsoft.SharePoint.Utilities.Win32;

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
		if (IntPtr.Zero != m_Value)
		{
			Kernel.CloseHandle(m_Value);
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
