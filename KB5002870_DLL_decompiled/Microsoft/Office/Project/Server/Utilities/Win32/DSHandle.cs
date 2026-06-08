using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Utilities.Win32;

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
		ULS.ShipAssertTag(1701929782u, ULSCat.msoulscat_OSRV_General, false, "{0}", string.Format(CultureInfo.InvariantCulture, "Object not explicitly disposed. ({0})", new object[1] { this }));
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
