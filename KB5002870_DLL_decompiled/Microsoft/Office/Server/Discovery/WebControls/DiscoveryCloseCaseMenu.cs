using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.WebControls;

public class DiscoveryCloseCaseMenu : WebControl
{
	protected override void CreateChildControls()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		base.CreateChildControls();
		MenuItemTemplate val = new MenuItemTemplate();
		val.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryCaseClosureMenuText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		val.Sequence = 1;
		val.ClientOnClickScript = "SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { \r\n                var options = SP.UI.$create_DialogOptions();\r\n                options.height = 350;\r\n                options.width = 675;\r\n                options.url = \"" + SPUtility.GetWebLayoutsFolder(SPContext.Current.Web) + "CloseCase.aspx\";\r\n                SP.UI.ModalDialog.showModalDialog(options);\r\n                });";
		Controls.Add((Control)(object)val);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}
}
