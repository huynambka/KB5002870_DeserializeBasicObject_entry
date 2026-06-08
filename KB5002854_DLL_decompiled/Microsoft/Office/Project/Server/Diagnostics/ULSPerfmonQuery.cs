using System;

namespace Microsoft.Office.Project.Server.Diagnostics;

internal class ULSPerfmonQuery : IDisposable
{
	private bool m_disposed;

	private ULS.PerfmonQueryHandle m_handle;

	private ULSPerfmonQuery(PCIDBase pcid, int instanceHandle)
	{
		m_handle = ULS.PerfmonOpenQuery(pcid, instanceHandle);
	}

	public static ULSPerfmonQuery OpenQuery(PCIDBase pcid, int instanceHandle)
	{
		if (pcid == null)
		{
			return null;
		}
		ULSPerfmonQuery uLSPerfmonQuery = new ULSPerfmonQuery(pcid, instanceHandle);
		if (uLSPerfmonQuery.m_handle.IsInvalid)
		{
			return null;
		}
		return uLSPerfmonQuery;
	}

	public static ULSPerfmonQuery OpenQuery(PCIDBase pcid, ULSPerfmonInstance instance)
	{
		if (pcid == null || instance == null)
		{
			return null;
		}
		ULSPerfmonQuery uLSPerfmonQuery = new ULSPerfmonQuery(pcid, instance.GetHandle());
		if (uLSPerfmonQuery.m_handle.IsInvalid)
		{
			return null;
		}
		return uLSPerfmonQuery;
	}

	public bool GetLongValue(out long value)
	{
		value = 0L;
		if (m_disposed)
		{
			return false;
		}
		return ULS.PerfmonGetLongValue(m_handle, out value);
	}

	public bool GetDoubleValue(out double value)
	{
		value = 0.0;
		if (m_disposed)
		{
			return false;
		}
		return ULS.PerfmonGetDoubleValue(m_handle, out value);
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
			ULS.SendExceptionTag(963862837u, ULSCat.msoulscat_ULS, ex);
		}
	}
}
