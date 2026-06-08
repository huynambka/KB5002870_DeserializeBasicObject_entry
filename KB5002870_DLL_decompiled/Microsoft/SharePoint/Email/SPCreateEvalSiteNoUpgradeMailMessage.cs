using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Email;

internal class SPCreateEvalSiteNoUpgradeMailMessage : SPSourceAndEvalSiteMailMessageBase
{
	public SPCreateEvalSiteNoUpgradeMailMessage(SPSite sourceSite, SPSite evalsite)
		: base(sourceSite, evalsite)
	{
		base.TemplateName = "EvalSiteCreationWithNoUpgrade";
		base.Context["evalsiteupgradeurl"] = SPUtility.GetWebLayoutsFolder(evalsite.RootWeb) + "siteupgrade.aspx";
	}
}
