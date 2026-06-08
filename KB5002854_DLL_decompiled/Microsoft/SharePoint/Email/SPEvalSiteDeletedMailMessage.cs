namespace Microsoft.SharePoint.Email;

internal class SPEvalSiteDeletedMailMessage : SPEvalSiteMailMessageBase
{
	public SPEvalSiteDeletedMailMessage(SPSite evalSite)
		: base(evalSite)
	{
		base.TemplateName = "EvalSiteDeleted";
	}
}
