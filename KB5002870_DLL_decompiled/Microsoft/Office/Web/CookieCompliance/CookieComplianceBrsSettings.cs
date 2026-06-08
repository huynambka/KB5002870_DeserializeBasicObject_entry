using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.Web.CookieCompliance;

public class CookieComplianceBrsSettings : ICookieComplianceSettings
{
	private const string EssentialCookiesBrsName = "MSCCCookies";

	private const string ShowBannerForAllLocalesBrsName = "CookieComplianceShowBannerForAllLocalesIsEnabled";

	private const string WacRootDomainBrsName = "WacRootDomain";

	private const string AdditionalLoggingQueryString = "wd_ccl";

	private const string VerificationCookiesQueryString = "wd_vcc";

	private const string CookieConsentGivenByHostQueryString = "mscc";

	private const string RequireCookieConsentQueryString = "wd_ccr";

	public const string VerificationCookieInBeginRequest = "MSVCC_BR";

	public const string VerificationCookieInEndRequest = "MSVCC_ER";

	public EssentialCookiesWrapper EssentialCookies { get; private set; }

	public bool ShowBannerForAllLocalesIsEnabled { get; private set; }

	public bool AdditionalLoggingIsEnabled => HttpContext.Current?.Request?.QueryString["wd_ccl"] == "1";

	public bool IsCookieConsentGivenByHost => HttpContext.Current?.Request.QueryString["mscc"] == "1";

	public bool IsCookieConsentRequiredByTestSwitch => HttpContext.Current?.Request.QueryString["wd_ccr"] == "1";

	public bool VerificationCookiesIsEnabled => HttpContext.Current?.Request?.QueryString["wd_vcc"] == "1";

	public bool VerificationCookiesWithLongExpirationIsEnabled => HttpContext.Current?.Request?.QueryString["wd_vcc"] == "2";

	public string WacRootDomain { get; private set; }

	public static ICookieComplianceSettings Instance { get; } = new CookieComplianceBrsSettings();

	private CookieComplianceBrsSettings()
	{
		InitializeEssentialCookies();
		InitializeShowBannerForAllLocales();
		InitializeWacRootDomain();
		Config.OnSettingChanged += OnSettingChanged;
	}

	private void InitializeEssentialCookies()
	{
		List<string> value = Config.GetValue("MSCCCookies", new List<string>
		{
			"^AADAccessToken(?:=|$)", "^AADAuth(?:=|$)", "^AADAuthCode(?:=|$)", "^AADNonce(?:=|$)", "^AADSID(?:=|$)", "^AADState(?:=|$)", "^ASP.NET_SessionId(?:=|$)", "^BIGipCookie(?:=|$)", "^DcLcid(?:=|$)", "^E(?:=|$)",
			"^LDH(?:=|$)", "^MSCC(?:=|$)", "^MSPAuth(?:=|$)", "^MSPProf(?:=|$)", "^pdc(?:\\d{1,10}|[\\da-f]{1,4})(?:=|$)", "^PPLState(?:=|$)", "^PrivNote(?:=|$)", "^s_id(?:=|$)", "^WLSSC(?:=|$)", "^wla42(?:=|$)",
			"^wlidperf(?:=|$)", "^xid(?:=|$)", "^xidseq(?:=|$)"
		});
		EssentialCookies = new EssentialCookiesWrapper(value);
	}

	private void InitializeShowBannerForAllLocales()
	{
		ShowBannerForAllLocalesIsEnabled = Config.GetValue("CookieComplianceShowBannerForAllLocalesIsEnabled", defaultValue: false);
	}

	private void InitializeWacRootDomain()
	{
		WacRootDomain = Config.GetClusterSpecificValueWithFallback("WacRootDomain", "");
	}

	private void OnSettingChanged(object sender, SettingChangedEventArgs e)
	{
		if (string.Equals(e.Name, "MSCCCookies", StringComparison.OrdinalIgnoreCase))
		{
			InitializeEssentialCookies();
		}
		else if (string.Equals(e.Name, "CookieComplianceShowBannerForAllLocalesIsEnabled", StringComparison.OrdinalIgnoreCase))
		{
			InitializeShowBannerForAllLocales();
		}
		else if (string.Equals(e.Name, "WacRootDomain", StringComparison.OrdinalIgnoreCase))
		{
			InitializeWacRootDomain();
		}
	}
}
