using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class ContactUsControlDialog : WebHostingDialogBase
{
	protected Label labelIntro;

	protected override string ResourcePrefix => "ContactUsControlDialog";

	protected static string GetDefaultEmail()
	{
		return PublicSite.GetProperty(SPContext.Current.Web, "OwnerEmailID");
	}

	protected void Page_Load(object sender, EventArgs e)
	{
		((Control)(object)this).DataBind();
	}

	protected override void OnPreRender(EventArgs e)
	{
		labelIntro.Text = GetString("DlgIntro");
		base.OnPreRender(e);
	}
}
