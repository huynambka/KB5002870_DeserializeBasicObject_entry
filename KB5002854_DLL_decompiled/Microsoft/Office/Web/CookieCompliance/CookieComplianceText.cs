using Microsoft.CookieCompliance;

namespace Microsoft.Office.Web.CookieCompliance;

public class CookieComplianceText
{
	public string Message { get; }

	public string LearnMoreText { get; }

	public string LearnMoreUrl { get; }

	public CookieComplianceText(ConsentMessage consentMessage)
	{
		Message = consentMessage.Message;
		LearnMoreText = consentMessage.MoreInfoText;
		LearnMoreUrl = consentMessage.MoreInfoUrl;
	}
}
