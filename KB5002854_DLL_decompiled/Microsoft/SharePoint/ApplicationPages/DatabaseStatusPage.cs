using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class DatabaseStatusPage : ApplicationsManagementPage
{
	protected Label ProductVersionWarningLabel;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ProductVersionWarningLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ProductVersionWarning", new object[0]));
		ProductVersionWarningLabel.Visible = !SPProductVersions.ValidateJoinedServerInstalls(SPFarm.Local);
	}
}
