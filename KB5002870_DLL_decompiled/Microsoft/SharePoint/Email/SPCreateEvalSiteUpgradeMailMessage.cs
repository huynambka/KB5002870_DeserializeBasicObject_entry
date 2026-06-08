namespace Microsoft.SharePoint.Email;

internal class SPCreateEvalSiteUpgradeMailMessage : SPSourceAndEvalSiteMailMessageBase
{
	public SPCreateEvalSiteUpgradeMailMessage(SPSite sourceSite, SPSite evalsite)
		: base(sourceSite, evalsite)
	{
		base.TemplateName = "EvalSiteCreationWithUpgrade";
	}
}
