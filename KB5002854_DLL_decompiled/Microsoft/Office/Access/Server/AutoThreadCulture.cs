using System;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server;

internal class AutoThreadCulture : IDisposable
{
	public enum CultureSource
	{
		WebRegionalSettings,
		UserRegionalSettings
	}

	private string m_dataCultureName;

	private string m_uiCultureName;

	public AutoThreadCulture()
		: this(CultureSource.UserRegionalSettings)
	{
	}

	public AutoThreadCulture(CultureSource source)
	{
		ULS.SendTraceTag(5277079u, ULSCat.msoulscat_ACCSRV14_Unknown, ULSTraceLevel.Verbose, "AutoThreadCulture.AutoThreadCulture: Setting thread culture. Source: '{0}'.", source);
		StoreCurrentThreadCultures();
		switch (source)
		{
		case CultureSource.WebRegionalSettings:
			SetThreadCulturesFromWebRegionalSettings();
			break;
		case CultureSource.UserRegionalSettings:
			SetThreadCulturesFromUserRegionalSettings();
			break;
		default:
			ULS.SendTraceTag(5277080u, ULSCat.msoulscat_ACCSRV14_Unknown, ULSTraceLevel.Unexpected, "AutoThreadCulture.AutoThreadCulture: Unknown culture source. Unable to set culture.");
			break;
		}
	}

	public AutoThreadCulture(SPWeb web)
	{
		ULS.SendTraceTag(5277081u, ULSCat.msoulscat_ACCSRV14_Unknown, ULSTraceLevel.Verbose, "AutoThreadCulture.AutoThreadCulture: Setting thread culture using web regional settings. Web URL: '{0}'.", web.Url);
		StoreCurrentThreadCultures();
		SetThreadCulturesFromWebRegionalSettings(web);
	}

	public void Dispose()
	{
		RestoreThreadCultures();
	}

	private static void SetThreadCulturesFromUserRegionalSettings()
	{
		GlobalizationUtilities.IntializeCulturesFromFrontEnd();
	}

	private static void SetThreadCulturesFromWebRegionalSettings()
	{
		SPContext current = SPContext.Current;
		SPWeb web;
		if (current != null && (web = current.Web) != null)
		{
			SetThreadCulturesFromWebRegionalSettings(web);
			return;
		}
		ULS.SendTraceTag(5277082u, ULSCat.msoulscat_ACCSRV14_Unknown, ULSTraceLevel.High, "AutoThreadCulture.SetThreadCulturesFromWebRegionalSettings: No context or web available.");
		GlobalizationUtilities.IntializeCulturesFromFrontEnd();
	}

	private static void SetThreadCulturesFromWebRegionalSettings(SPWeb web)
	{
		GlobalizationUtilities.SetThreadCultures(web);
	}

	private void StoreCurrentThreadCultures()
	{
		m_dataCultureName = Thread.CurrentThread.CurrentCulture.Name;
		m_uiCultureName = Thread.CurrentThread.CurrentUICulture.Name;
	}

	private void RestoreThreadCultures()
	{
		ULS.SendTraceTag(5277084u, ULSCat.msoulscat_ACCSRV14_Unknown, ULSTraceLevel.Verbose, "AutoThreadCulture.RestoreThreadCultures: Restoring thread culture. Original Data Culture: '{0}'. Original UI Culture: '{1}'.", m_dataCultureName, m_uiCultureName);
		GlobalizationUtilities.RestoreThreadCultures(m_uiCultureName, m_dataCultureName);
	}
}
