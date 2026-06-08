using System;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

public sealed class MySiteRedirectWebPart : WebPartLoc
{
	protected override void OnPreRender(EventArgs e)
	{
		IPersonalPage personalPage = ((Control)(object)this).Page as IPersonalPage;
		if (personalPage == null)
		{
			ULS.SendTraceTag(5572682u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Not personal page for mysite redirect webpart");
		}
		CreatePersonalSpace.MySiteRedirect(((Control)(object)this).Page, personalPage.PersonalSite, personalPage.PersonalWeb, "AllDocuments");
		((WebPart)this).OnPreRender(e);
	}
}
