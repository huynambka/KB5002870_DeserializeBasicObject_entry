using System;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Office.Project.Server.Diagnostics;

internal class ULSPerfmonInstance : IDisposable
{
	private class ULSPerfmonHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		internal ULSPerfmonHandle(int preexistingHandle)
			: base(ownsHandle: true)
		{
			SetHandle(new IntPtr(preexistingHandle));
		}

		protected override bool ReleaseHandle()
		{
			if (handle != IntPtr.Zero)
			{
				ULS.PerfmonInstanceClose(handle.ToInt32());
				handle = IntPtr.Zero;
				return true;
			}
			return false;
		}

		public static explicit operator int(ULSPerfmonHandle o)
		{
			return o.handle.ToInt32();
		}
	}

	private bool m_disposed;

	private readonly string m_name;

	private readonly ULSPerfmonHandle m_handle;

	internal int GetHandle()
	{
		return (int)m_handle;
	}

	public ULSPerfmonInstance(POIDBase poid, string name)
	{
		int preexistingHandle = ULS.PerfmonInstanceCreate(poid, name);
		m_handle = new ULSPerfmonHandle(preexistingHandle);
		m_name = name;
	}

	public void Dispose()
	{
		m_disposed = true;
		try
		{
			m_handle.Dispose();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(930309729u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public void PerfmonEvent(PCIDBase pcid)
	{
		if (m_disposed)
		{
			throw new ObjectDisposedException(m_name);
		}
		ULS.PerfmonInstanceEvent((int)m_handle, pcid);
	}

	public void PerfmonSet(PCIDBase pcid, long value)
	{
		if (m_disposed)
		{
			throw new ObjectDisposedException(m_name);
		}
		ULS.PerfmonInstanceSet((int)m_handle, pcid, value);
	}

	public void PerfmonIncrement(PCIDBase pcid, long value)
	{
		if (m_disposed)
		{
			throw new ObjectDisposedException(m_name);
		}
		ULS.PerfmonInstanceIncrement((int)m_handle, pcid, value);
	}
}
