namespace Microsoft.Office.Web.CookieCompliance;

public interface ICookieComplianceSettings
{
	EssentialCookiesWrapper EssentialCookies { get; }

	bool AdditionalLoggingIsEnabled { get; }

	bool IsCookieConsentGivenByHost { get; }

	bool IsCookieConsentRequiredByTestSwitch { get; }

	bool ShowBannerForAllLocalesIsEnabled { get; }

	bool VerificationCookiesIsEnabled { get; }

	bool VerificationCookiesWithLongExpirationIsEnabled { get; }

	string WacRootDomain { get; }
}
