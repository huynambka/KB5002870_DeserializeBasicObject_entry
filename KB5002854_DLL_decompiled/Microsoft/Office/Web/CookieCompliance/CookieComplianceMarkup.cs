using System.Collections.Generic;
using Microsoft.CookieCompliance;

namespace Microsoft.Office.Web.CookieCompliance;

public class CookieComplianceMarkup
{
	public IReadOnlyList<string> JavaScripts { get; }

	public string Markup { get; }

	public IReadOnlyList<string> Stylesheets { get; }

	public CookieComplianceMarkup(ConsentMarkup consentMarkup)
	{
		JavaScripts = consentMarkup.Javascripts;
		Markup = consentMarkup.Markup;
		Stylesheets = consentMarkup.Stylesheets;
	}
}
