using System;
using System.Globalization;
using System.Threading;

namespace Microsoft.SharePoint.Utilities;

internal class ThreadCultureScope : IDisposable
{
	private bool m_fDisposed;

	private CultureInfo m_culture = Thread.CurrentThread.CurrentCulture;

	private CultureInfo m_uiCulture = Thread.CurrentThread.CurrentUICulture;

	public ThreadCultureScope(SPWeb web)
	{
		SPUtility.SetThreadCulture(web);
	}

	public ThreadCultureScope(CultureInfo culture, CultureInfo uiCulture)
	{
		SPUtility.SetThreadCulture(culture, uiCulture);
	}

	public void Dispose()
	{
		if (!m_fDisposed)
		{
			m_fDisposed = true;
			SPUtility.SetThreadCulture(m_culture, m_uiCulture);
		}
	}
}
