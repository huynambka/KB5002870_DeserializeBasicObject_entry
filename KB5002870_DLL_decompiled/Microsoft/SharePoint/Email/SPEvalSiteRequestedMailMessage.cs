namespace Microsoft.SharePoint.Email;

internal class SPEvalSiteRequestedMailMessage : SPMailMessage
{
	public SPEvalSiteRequestedMailMessage(SPSite sourceSite)
		: base(sourceSite.RootWeb)
	{
		base.TemplateName = "EvalSiteRequested";
		base.Context["sourcesiteurl"] = sourceSite.Url;
	}
}
