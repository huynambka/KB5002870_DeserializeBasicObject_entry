using System;
using System.Web.UI;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class PageBgImageDialog : WebHostingDialogBase
{
	protected override string ResourcePrefix => "PageBgImageDialog";

	protected override void OnInit(EventArgs e)
	{
		InitializeComponent();
		((AdminPageBase)this).OnInit(e);
	}

	private void InitializeComponent()
	{
		((Control)(object)this).Load += Page_Load;
	}

	private void Page_Load(object sender, EventArgs e)
	{
	}
}
