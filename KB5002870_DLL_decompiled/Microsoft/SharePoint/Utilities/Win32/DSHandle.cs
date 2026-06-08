using System;
using System.ComponentModel;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Win32;

internal sealed class DSHandle : IDisposable
{
	private IntPtr m_Value;

	public DSHandle()
	{
		m_Value = IntPtr.Zero;
	}

	public DSHandle(StringBuilder DomainController, StringBuilder DnsDomainName)
	{
		m_Value = IntPtr.Zero;
		if (AdvApi.DsBind(DomainController, DnsDomainName, out m_Value) != 0)
		{
			m_Value = IntPtr.Zero;
			throw new Win32Exception();
		}
	}

	~DSHandle()
	{
		UnBind();
	}

	public void Dispose()
	{
		UnBind();
		GC.SuppressFinalize(this);
	}

	public static implicit operator IntPtr(DSHandle handle)
	{
		return handle.m_Value;
	}

	public void Close()
	{
		Dispose();
	}

	private void UnBind()
	{
		if (IntPtr.Zero != m_Value && AdvApi.DsUnBind(m_Value) != 0)
		{
			throw new Win32Exception();
		}
	}
}
