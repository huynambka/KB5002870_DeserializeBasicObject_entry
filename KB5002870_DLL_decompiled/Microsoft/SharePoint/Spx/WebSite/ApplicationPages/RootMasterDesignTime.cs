using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class RootMasterDesignTime : SharepointLayoutsPageBase
{
	protected HtmlTableRow iwsWHElemLogo;

	protected void Page_Load(object sender, EventArgs e)
	{
		if (WHUtils.IsEmailEditMode(((Page)this).Request))
		{
			iwsWHElemLogo.Visible = false;
		}
	}
}
