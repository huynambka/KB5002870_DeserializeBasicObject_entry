namespace Microsoft.SharePoint.Email;

internal class SPEvalSiteNearingExpiryMailMessage : SPEvalSiteMailMessageBase
{
	public SPEvalSiteNearingExpiryMailMessage(SPSite evalSite)
		: base(evalSite)
	{
		base.TemplateName = "EvalSiteNearingExpiry";
	}
}
