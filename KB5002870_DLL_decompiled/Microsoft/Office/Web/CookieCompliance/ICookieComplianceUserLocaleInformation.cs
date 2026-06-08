namespace Microsoft.Office.Web.CookieCompliance;

public interface ICookieComplianceUserLocaleInformation
{
	string DataMarket { get; }

	string UiCulture { get; }

	string CountryCode { get; }

	string IpAddress { get; }

	string BestGuessLocale { get; }
}
