using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class PJDlgMasterPage : MasterPage
{
	protected Button idOkButton;

	public Button OkButton => idOkButton;

	public string HelpKey
	{
		get
		{
			return ViewState["HelpKey"] as string;
		}
		set
		{
			ViewState["HelpKey"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "ClientIDVariables", "var dialogMasterOkButtonClientId = \"" + OkButton.ClientID + "\";");
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
	}
}
