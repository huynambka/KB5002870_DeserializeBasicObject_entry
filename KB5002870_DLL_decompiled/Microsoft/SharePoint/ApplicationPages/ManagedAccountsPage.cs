using System;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManagedAccountsPage : OperationsPage
{
	protected ToolBarButton MenuItemNew;

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			SetMenuItemNavigateUrlAppendGoToPage(MenuItemNew, "/_admin/registeraccount.aspx");
		}
	}

	internal static void SetMenuItemNavigateUrlAppendGoToPage(ToolBarButton menuItem, string url)
	{
		url = SPHttpUtility.UrlPathEncode(url, false);
		menuItem.NavigateUrl = "javascript:GoToPage('" + SPHttpUtility.EcmaScriptStringLiteralEncode(url) + "');";
	}
}
