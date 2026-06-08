using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.CookieCompliance;
using Microsoft.CookieCompliance.Context;
using Microsoft.CookieCompliance.IPAddressResolver;
using Microsoft.CookieCompliance.NetStd.IP2Geo;
using Microsoft.CookieCompliance.NetStd.Monitor;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.Util;
using Microsoft.Office.Web.RequestParser;

namespace Microsoft.Office.Web.CookieCompliance;

public class CookieComplianceManager
{
	private const string CookieConsentGivenCookieName = "MSCC";

	private static IpAddressScrubber IpScrubber;

	private static ICookieConsentClient CookieConsentClientShared;

	private static IPAddressResolver IpResolver;

	private readonly HttpContextBase _context;

	private readonly ICookieComplianceSettings _settings;

	private readonly ICookieConsentClient _cookieConsentClient;

	private readonly ICookieComplianceUserLocaleInformation _userLocalInfo;

	static CookieComplianceManager()
	{
		IpScrubber = new IpAddressScrubber();
		InitializeCookieConsentShared();
	}

	private static void InitializeCookieConsentShared()
	{
		if (CookieConsentClientShared != null && IpResolver != null)
		{
			return;
		}
		try
		{
			CookieConsentClientShared = CookieConsentClientFactory.Create("officeapps.live.com", (ICookieConsentLogger)(object)CookieComplianceLogger.Instance);
			IpResolver = IPAddressResolverFactory.Create("officeapps.live.com", (ICookieConsentLogger)(object)CookieComplianceLogger.Instance);
		}
		catch (Exception exception)
		{
			ExceptionReporting.ReportExceptionTag(24385567u, (LogCategory)901, exception, "CookieComplianceClient creation failed");
			CookieConsentClientShared = null;
			IpResolver = null;
		}
	}

	private bool IsCookieConsentClientValid()
	{
		return _cookieConsentClient != null;
	}

	public static CookieComplianceManager CreateInstance()
	{
		HttpContextWrapper httpContextWrapper = new HttpContextWrapper(HttpContext.Current);
		ICookieComplianceSettings instance = CookieComplianceBrsSettings.Instance;
		return new CookieComplianceManager(userLocalInfo: new CookieComplianceUserLocaleInformation(httpContextWrapper.Request, IpResolver, IpScrubber, instance), context: httpContextWrapper, cookieConsentClient: CookieConsentClientShared, settings: instance);
	}

	public CookieComplianceManager(HttpContextBase context, ICookieConsentClient cookieConsentClient, ICookieComplianceSettings settings, ICookieComplianceUserLocaleInformation userLocalInfo)
	{
		_context = context;
		_settings = settings;
		_cookieConsentClient = cookieConsentClient;
		_userLocalInfo = userLocalInfo;
	}

	public bool IsConsentRequired()
	{
		bool flag = IsConsentRequired(_settings.IsCookieConsentGivenByHost, _context.Request.Url.Host, _context.Request.UserAgent);
		if (_settings.AdditionalLoggingIsEnabled)
		{
			Log.TraceTag(24516178u, (LogCategory)901, Log.Level.Info, "IsConsentRequired:{0}", flag);
		}
		return flag;
	}

	public bool IsConsentRequired(bool isConsentGivenByHost, string siteDomain, string userAgent)
	{
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Invalid comparison between Unknown and I4
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Expected O, but got Unknown
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		if (_settings.IsCookieConsentRequiredByTestSwitch)
		{
			Log.TraceTag(24516179u, (LogCategory)901, Log.Level.Info, "Compliance cookie is enforced via test switch");
			return true;
		}
		if (_context.Request.Cookies["MSCC"] != null)
		{
			if (_settings.AdditionalLoggingIsEnabled)
			{
				Log.TraceTag(24937481u, (LogCategory)901, Log.Level.Info, "Consent cookie detected.  Consent is not required.");
			}
			return false;
		}
		if (Utils.IsSynthetic(userAgent, (Func<bool?>)null) ?? false)
		{
			Log.TraceTag(24753540u, (LogCategory)901, Log.Level.Verbose, "Compliance cookie is not enforced for Synthetic requests.");
			return false;
		}
		if (isConsentGivenByHost)
		{
			string wacRootDomain = _settings.WacRootDomain;
			HttpCookie httpCookie = new HttpCookie("MSCC");
			httpCookie.Value = (DateTime.UtcNow.Ticks / 10000000).ToString(CultureInfo.InvariantCulture);
			httpCookie.HttpOnly = false;
			httpCookie.Secure = true;
			httpCookie.Domain = wacRootDomain;
			if (_settings.AdditionalLoggingIsEnabled)
			{
				string traceMessage = DataMiningLoggingUtils.FormatValues("Writing cookie because the host gave us consent.", new Dictionary<string, object> { { "Domain", wacRootDomain } });
				Log.TraceTag(24937482u, (LogCategory)901, Log.Level.Info, traceMessage);
			}
			_context.Response.Cookies.Add(httpCookie);
			Log.TraceTag(24516180u, (LogCategory)901, Log.Level.Info, "Compliance cookie is given from host");
			return false;
		}
		ConsentStatus val = (ConsentStatus)1;
		if (!IsCookieConsentClientValid())
		{
			return false;
		}
		try
		{
			if (!string.IsNullOrEmpty(_userLocalInfo.DataMarket))
			{
				val = CookieConsentClientExtensions.IsConsentRequired(_cookieConsentClient, siteDomain, _userLocalInfo.DataMarket, (string)null);
				if (_settings.AdditionalLoggingIsEnabled)
				{
					Log.TraceTag(24933834u, (LogCategory)901, Log.Level.Info, "ConsentStatus for DataMarket: {0} was {1}", _userLocalInfo.DataMarket, val);
				}
			}
			if ((int)val != 0 && !string.IsNullOrEmpty(_userLocalInfo.UiCulture))
			{
				val = CookieConsentClientExtensions.IsConsentRequired(_cookieConsentClient, siteDomain, _userLocalInfo.UiCulture, (string)null);
				if (_settings.AdditionalLoggingIsEnabled)
				{
					Log.TraceTag(24933835u, (LogCategory)901, Log.Level.Info, "ConsentStatus for UiCulture: {0} was {1}", _userLocalInfo.UiCulture, val);
				}
			}
			if ((int)val != 0 && _context.Request != null)
			{
				if (!string.IsNullOrEmpty(_userLocalInfo.CountryCode))
				{
					val = _cookieConsentClient.IsConsentRequiredForRegion(siteDomain, _userLocalInfo.CountryCode, (IConsentContext)new HttpConsentContext(_context));
				}
				if (_settings.AdditionalLoggingIsEnabled)
				{
					Log.TraceTag(24933836u, (LogCategory)901, Log.Level.Info, "ConsentStatus for IP: {0} with countryCode {1} was {2}", IpScrubber.Scrub(_userLocalInfo.IpAddress), _userLocalInfo.CountryCode, val);
				}
			}
			if (_settings.ShowBannerForAllLocalesIsEnabled && (int)val != 0)
			{
				val = CookieConsentClientExtensions.IsConsentRequiredForRegion(_cookieConsentClient, siteDomain, "EUREGION", (HttpContextBase)null);
				Log.TraceTag(24933838u, (LogCategory)901, Log.Level.Info, "CookieCompliance is enabled for all locales.  Used locale {0} and got back consentStatus: {1}", "EUREGION", val);
			}
			if (_settings.AdditionalLoggingIsEnabled)
			{
				string traceMessage2 = DataMiningLoggingUtils.FormatValues("CookieComplianceCheckResult", new Dictionary<string, object>
				{
					{ "ConsentStatus", val },
					{ "SiteDomain", siteDomain },
					{
						"UserDataMarket",
						_userLocalInfo.DataMarket ?? "(null)"
					},
					{
						"UserUiCulture",
						_userLocalInfo.UiCulture ?? "(null)"
					},
					{ "IsConsentGivenByHost", isConsentGivenByHost }
				});
				Log.TraceTag(24385571u, (LogCategory)901, Log.Level.Info, traceMessage2);
			}
		}
		catch (Exception exception)
		{
			ExceptionReporting.ReportExceptionTag(24385600u, (LogCategory)901, exception, "Get cookie compliance status failed.  Forcing IsConsentRequired to Required");
			val = (ConsentStatus)0;
		}
		return (int)val == 0;
	}

	public CookieComplianceMarkup GetConsentMarkup()
	{
		ConsentMarkup consentContent = GetConsentContent("ConsentContent", (string locale) => _cookieConsentClient.GetConsentMarkup(locale));
		if (consentContent == null)
		{
			return null;
		}
		if (_settings.AdditionalLoggingIsEnabled)
		{
			Log.TraceTag(24516177u, (LogCategory)901, Log.Level.Info, "ConsentMarkup as {0}", consentContent);
		}
		return new CookieComplianceMarkup(consentContent);
	}

	public CookieComplianceText GetConsentText()
	{
		ConsentMessage consentContent = GetConsentContent("ConsentMessage", (string locale) => _cookieConsentClient.GetConsentMessage(locale));
		if (consentContent == null)
		{
			return null;
		}
		return new CookieComplianceText(consentContent);
	}

	private T GetConsentContent<T>(string logCaller, Func<string, T> resultFunc)
	{
		if (!IsCookieConsentClientValid())
		{
			return default(T);
		}
		T val = default(T);
		try
		{
			val = resultFunc(_userLocalInfo.BestGuessLocale);
		}
		catch (CultureNotFoundException ce)
		{
			CultureNotFoundLoggingThrottler.LogCultureNotFoundException(logCaller, ce);
			val = resultFunc("en-GB");
		}
		catch (Exception ex)
		{
			val = resultFunc("en-GB");
			Log.TraceTag(24385602u, (LogCategory)901, Log.Level.Warning, "{0} - Get cookie compliance content failed for locale {1} using locale {2} instead: {3}", logCaller, _userLocalInfo.BestGuessLocale, "en-GB", ex);
		}
		return val;
	}
}
