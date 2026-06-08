using System;
using System.Globalization;
using System.Threading;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class ThreadCultureManager : IDisposable
{
	private CultureInfo _originalCulture;

	private CultureInfo _originalUICulture;

	internal static ThreadCultureManager PreserveCurrent()
	{
		return new ThreadCultureManager();
	}

	internal static ThreadCultureManager TemporaryChangeTo(CultureInfo culture, CultureInfo uiCulture)
	{
		return new ThreadCultureManager(culture, uiCulture);
	}

	private ThreadCultureManager()
	{
		_originalCulture = CultureInfo.CurrentCulture;
		_originalUICulture = CultureInfo.CurrentUICulture;
	}

	private ThreadCultureManager(CultureInfo culture, CultureInfo uiCulture)
	{
		_originalCulture = CultureInfo.CurrentCulture;
		_originalUICulture = CultureInfo.CurrentUICulture;
		Thread.CurrentThread.CurrentCulture = culture;
		Thread.CurrentThread.CurrentUICulture = uiCulture;
	}

	private void RestoreOriginalCulture()
	{
		if (!CultureInfo.CurrentCulture.Equals(_originalCulture))
		{
			Thread.CurrentThread.CurrentCulture = _originalCulture;
		}
		if (!CultureInfo.CurrentUICulture.Equals(_originalUICulture))
		{
			Thread.CurrentThread.CurrentUICulture = _originalUICulture;
		}
	}

	void IDisposable.Dispose()
	{
		RestoreOriginalCulture();
	}
}
