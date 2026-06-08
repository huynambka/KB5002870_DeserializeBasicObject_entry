using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Data;

internal class SPBstrPtr : IDisposable
{
	private class NativeMethods
	{
		[DllImport("Oleaut32.dll", CharSet = CharSet.Unicode)]
		internal static extern IntPtr SysAllocStringLen([In][MarshalAs(UnmanagedType.LPWStr)] string s, uint cch);

		[DllImport("Oleaut32.dll", CharSet = CharSet.Unicode)]
		internal static extern void SysFreeString(IntPtr pbstr);
	}

	private IntPtr m_ptr;

	private int m_len;

	private bool m_Disposed;

	internal SPBstrPtr(int len)
	{
		m_ptr = new IntPtr(NativeMethods.SysAllocStringLen(null, checked((uint)len)).ToInt64());
		m_len = 0;
	}

	~SPBstrPtr()
	{
		Dispose(isDisposing: false);
	}

	internal long ToInt64()
	{
		return m_ptr.ToInt64();
	}

	internal IntPtr GetIntPtr()
	{
		return m_ptr;
	}

	internal void AppendChars(char[] source, int len)
	{
		checked
		{
			Marshal.Copy(source, 0, IntPtr.Add(m_ptr, m_len * Marshal.SystemDefaultCharSize), len);
			m_len += len;
		}
	}

	internal void AppendInt16(short num)
	{
		checked
		{
			Marshal.WriteInt16(IntPtr.Add(m_ptr, m_len * Marshal.SystemDefaultCharSize), num);
			m_len += 2;
		}
	}

	public void Dispose()
	{
		Dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool isDisposing)
	{
		if (!m_Disposed)
		{
			NativeMethods.SysFreeString(m_ptr);
			m_Disposed = true;
		}
	}
}
