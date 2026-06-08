using System;
using System.Globalization;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Util;

internal static class CultureUtils
{
	internal class RequestCultureData
	{
		private bool _isCultureSet;

		private CultureInfo _originalUICulture;

		private CultureInfo _originalCulture;

		internal bool IsCultureSet
		{
			get
			{
				return _isCultureSet;
			}
			set
			{
				_isCultureSet = value;
			}
		}

		internal CultureInfo OriginalCulture
		{
			get
			{
				return _originalCulture;
			}
			set
			{
				_originalCulture = value;
			}
		}

		internal CultureInfo OriginalUICulture
		{
			get
			{
				return _originalUICulture;
			}
			set
			{
				_originalUICulture = value;
			}
		}

		internal RequestCultureData(bool isCultureSet, CultureInfo originalCulture, CultureInfo originalUiCulture)
		{
			_isCultureSet = isCultureSet;
			_originalCulture = originalCulture;
			_originalUICulture = originalUiCulture;
		}
	}

	internal static string DefaultCultureName => CultureInfo.CurrentUICulture.Name;

	private static bool IsCultureSetForRequest()
	{
		return GlobalStorage.GetItem<RequestCultureData>(GlobalItems.CultureData)?.IsCultureSet ?? false;
	}

	internal static void AssertCultureSetForRequest()
	{
	}

	internal static void AssertCultureNotAlreadySet()
	{
	}

	internal static void BypassCultureVerificationForRequest()
	{
		GlobalStorage.SetItem(GlobalItems.CultureData, new RequestCultureData(isCultureSet: true, null, null));
	}

	internal static void SetCultureForPostbackRequest(HttpContext httpContext, EventLogStart eventLogStart)
	{
		if (eventLogStart != null && eventLogStart.WebCurrentCulture != null && eventLogStart.WebCurrentUICulture != null)
		{
			SetCultureForRequest(eventLogStart.WebCurrentCulture, eventLogStart.WebCurrentUICulture);
		}
		else
		{
			SetCultureForRequest(httpContext);
		}
	}

	internal static void SetCultureForWebServiceRequest(SPWeb web, int lcid)
	{
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			cultureInfo2 = new CultureInfo(lcid);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1831957095u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "InfoPath WebService was called using an invalid lcid {0}", lcid);
		}
		CultureInfo fallbackCulture;
		switch (IsResourceInstalledForCulture(cultureInfo2, out fallbackCulture))
		{
		case CultureResourcesStatus.Installed:
			cultureInfo = cultureInfo2;
			break;
		case CultureResourcesStatus.LanguageFallbackAvailable:
			cultureInfo = fallbackCulture;
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831957096u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Uninstalled culture {0} was requested by web service, using culture {1} instead for this request", lcid, CultureInfo.CurrentUICulture);
			}
			break;
		case CultureResourcesStatus.NeutralFallbackAvailable:
		case CultureResourcesStatus.Nonexistent:
			cultureInfo = (SetRequestCultureFromSPWeb(null, web, cultureInfo2) ? null : fallbackCulture);
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831957097u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Uninstalled culture {0} was requested by web service, using culture {1} instead for this request", lcid, CultureInfo.CurrentUICulture);
			}
			break;
		}
		if (cultureInfo != null)
		{
			SetCultureForRequest(cultureInfo2, cultureInfo);
		}
	}

	internal static void SetCultureForConversion(ConversionContext context)
	{
		if (!IsCultureSetForRequest())
		{
			if (context.Mode == ConversionContext.ConversionMode.Runtime)
			{
				SetCultureForRequest(HttpContext.Current);
			}
			else
			{
				SetCultureForRequest(CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
			}
		}
	}

	internal static void SetCultureForPartialTrustRequest(GlobalPTCContext partialTrustContext)
	{
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			cultureInfo = new CultureInfo(partialTrustContext.CurrentCultureLcid);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1831957099u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "Could not determine request culture to use for partial trust code processing. Requested LCID:{0}");
		}
		try
		{
			cultureInfo2 = new CultureInfo(partialTrustContext.CurrentUICultureLcid);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1831957100u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "Could not determine request culture to use for partial trust code processing. Requested LCID:{0}");
		}
		if (cultureInfo != null && cultureInfo2 != null)
		{
			SetCultureForRequest(cultureInfo, cultureInfo2);
		}
		else
		{
			SetRequestCultureFromSPWeb(null, null, cultureInfo);
		}
	}

	internal static void SetCultureForRequest(HttpContext httpContext)
	{
		if (!IsCultureSetForRequest())
		{
			if (httpContext != null)
			{
				SPWeb web = ((SPContext.Current != null) ? SPContext.Current.Web : null);
				SetRequestCultureFromSPWeb(httpContext, web, null);
			}
			else
			{
				ULS.ShipAssertTag(1831957104u, ULSCat.msoulscat_formservices_runtime, httpContext != null);
			}
		}
	}

	private static void SetCultureForRequest(CultureInfo currentCulture, CultureInfo currentUICulture)
	{
		CultureInfo originalUiCulture = null;
		CultureInfo originalCulture = null;
		RequestCultureData item = GlobalStorage.GetItem<RequestCultureData>(GlobalItems.CultureData);
		if (item == null || (item.OriginalCulture == null && item.OriginalUICulture == null))
		{
			if (currentUICulture != null && !currentUICulture.Equals(Thread.CurrentThread.CurrentUICulture))
			{
				AssertCultureNotAlreadySet();
				originalUiCulture = Thread.CurrentThread.CurrentUICulture;
				Thread.CurrentThread.CurrentUICulture = currentUICulture;
			}
			if (currentCulture != null && !currentCulture.Equals(Thread.CurrentThread.CurrentCulture))
			{
				AssertCultureNotAlreadySet();
				originalCulture = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = currentCulture;
			}
			GlobalStorage.SetItem(GlobalItems.CultureData, new RequestCultureData(isCultureSet: true, originalCulture, originalUiCulture));
		}
	}

	private static void SetCurrentCultureFromSPRegionalSettings()
	{
		if (SPContext.Current != null)
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo((int)SPContext.Current.RegionalSettings.LocaleId);
		}
	}

	private static bool SetRequestCultureFromSPWeb(HttpContext httpContext, SPWeb web, CultureInfo cultureOverride)
	{
		if (httpContext != null && httpContext.Handler is Page)
		{
			IHttpHandler handler = httpContext.Handler;
			IRequiresCultureInfo val = (IRequiresCultureInfo)((handler is IRequiresCultureInfo) ? handler : null);
			if (val == null || val.RequiresCultureInfo)
			{
				SetCurrentCultureFromSPRegionalSettings();
				BypassCultureVerificationForRequest();
				return true;
			}
		}
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		if (web == null && httpContext != null)
		{
			web = SiteAndWebCache.Fetch().EnsureRequestWeb();
		}
		if (web != null)
		{
			if (IsCultureSetForRequest())
			{
				return true;
			}
			try
			{
				SPUtility.SetThreadCulture(web);
				SetCurrentCultureFromSPRegionalSettings();
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(1831957108u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "SPUtility.SetThreadCulture failed due to the web being unavailable: {0}", ex.ToString());
				return false;
			}
			if (cultureOverride != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureOverride;
			}
			GlobalStorage.SetItem(GlobalItems.CultureData, new RequestCultureData(isCultureSet: true, currentCulture, currentUICulture));
			return true;
		}
		return false;
	}

	private static CultureResourcesStatus IsResourceInstalledForCulture(CultureInfo requestedCulture, out CultureInfo fallbackCulture)
	{
		string text = null;
		fallbackCulture = null;
		if (requestedCulture == null)
		{
			return CultureResourcesStatus.Nonexistent;
		}
		text = InfoPathResourceManager.GetStringByCultureInfo(InfoPathResourceManager.Ids.LocalizedLayoutsSubfolderName, requestedCulture);
		if (requestedCulture.LCID.ToString(CultureInfo.InvariantCulture) == text)
		{
			return CultureResourcesStatus.Installed;
		}
		if (int.TryParse(text, out var result))
		{
			try
			{
				fallbackCulture = new CultureInfo(result);
			}
			catch (ArgumentException)
			{
				ULS.ShipAssertTag(1831957109u, ULSCat.msoulscat_formservices_runtime, false, "Invalid LCID {0} read from resources for culture {1}", text, requestedCulture.Name);
			}
		}
		if (fallbackCulture != null)
		{
			if (fallbackCulture.LCID != 1033 || requestedCulture.Name.StartsWith(fallbackCulture.Name.Substring(0, 3), StringComparison.Ordinal))
			{
				return CultureResourcesStatus.LanguageFallbackAvailable;
			}
			return CultureResourcesStatus.NeutralFallbackAvailable;
		}
		return CultureResourcesStatus.Nonexistent;
	}
}
