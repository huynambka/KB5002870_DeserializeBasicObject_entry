using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class FixupRedirectPage : UnsecuredLayoutsPageBase
{
	protected override void OnLoad(EventArgs e)
	{
		RedirectPage();
	}

	internal void RedirectPage()
	{
		HttpUrlBuilder httpUrlBuilder = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PublishingFixupRedirectPage_OnLoad", TaggingUtilities.ReserveTag(7222667u), TaggingUtilities.ReserveTag(7222668u), TaggingUtilities.ReserveTag(7222669u), (SPLogType)0);
		try
		{
			HttpUrlBuilder pageUrl = new HttpUrlBuilder(CommonUtilities.CurrentUri);
			httpUrlBuilder = TaxonomyNavUrlFixup.DecodeRedirectPageUrl(((UnsecuredLayoutsPageBase)this).Site, pageUrl);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1624194u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "FixupRedirect.aspx: Unable to resolve target URL: " + ex.Message);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7222670u), ex);
			CommonUtilities.SendFileNotFoundResponse((Page)(object)this);
			return;
		}
		if (httpUrlBuilder == null)
		{
			ULS.SendTraceTag(1624195u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "FixupRedirect.aspx: Unable to resolve target URL");
			CommonUtilities.SendFileNotFoundResponse((Page)(object)this);
		}
		else
		{
			ULS.SendTraceTag(132040u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "FixupRedirect.aspx: Redirecting to " + httpUrlBuilder.ToString());
			sPReliabilityMonitor.Success();
			SPUtility.Redirect(httpUrlBuilder.ToString(), (SPRedirectFlags)16, ((Control)(object)this).Context);
		}
	}
}
