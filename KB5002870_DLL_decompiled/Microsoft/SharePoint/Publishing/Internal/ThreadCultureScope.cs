using System;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class ThreadCultureScope : IDisposable
{
	private bool disposed;

	private CultureInfo culture = Thread.CurrentThread.CurrentCulture;

	private CultureInfo uiCulture = Thread.CurrentThread.CurrentUICulture;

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
		if (!disposed)
		{
			disposed = true;
			SPUtility.SetThreadCulture(culture, uiCulture);
		}
	}
}
