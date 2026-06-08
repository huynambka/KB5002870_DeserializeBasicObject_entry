using System;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal class AutoThreadCulture : IDisposable
{
	private CultureInfo m_dataCulture;

	private CultureInfo m_uiCulture;

	public AutoThreadCulture()
	{
		m_uiCulture = Thread.CurrentThread.CurrentUICulture;
		m_dataCulture = Thread.CurrentThread.CurrentCulture;
		ULS.SendTraceTag(6580238u, ULSCat.msoulscat_ACCSRV_Unknown, ULSTraceLevel.Medium, "AutoThreadCulture: CurrentUICulture='{0}'; CurrentDataCulture='{1}'. Setting cultures.", m_uiCulture.Name, m_dataCulture.Name);
		GlobalizationUtilities.IntializeThreadCultures();
	}

	public void Dispose()
	{
		ULS.SendTraceTag(1731555938u, ULSCat.msoulscat_ACCSRV_Unknown, ULSTraceLevel.Medium, "AutoThreadCulture.Dispose: Restoring thread cultures: OriginalUICulture: '{0}' OriginalDataCulture: '{1}'.", m_uiCulture.Name, m_dataCulture.Name);
		GlobalizationUtilities.SetThreadCultures(m_uiCulture, m_dataCulture);
	}
}
