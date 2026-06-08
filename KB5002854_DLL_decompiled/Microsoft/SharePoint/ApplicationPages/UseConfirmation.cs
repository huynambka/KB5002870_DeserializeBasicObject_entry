using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class UseConfirmation : WebAdminPageBase
{
	protected Label Label_UseConfirmation;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		SPSite site = ((UnsecuredLayoutsPageBase)this).Web.Site;
		if (site == null || site.Url == null)
		{
			return;
		}
		SPUtility.EnsureSiteAdminAccess(((UnsecuredLayoutsPageBase)this).Web);
		if (site.ConfirmUsage())
		{
			string text = SPHttpUtility.HtmlEncode(site.Url);
			if (text != null && Label_UseConfirmation != null && Label_UseConfirmation.Text != null)
			{
				Label_UseConfirmation.Text = Label_UseConfirmation.Text.Replace("%1", text);
			}
		}
	}
}
