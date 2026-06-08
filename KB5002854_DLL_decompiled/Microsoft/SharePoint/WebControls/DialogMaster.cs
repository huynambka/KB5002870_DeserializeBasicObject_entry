using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DialogMaster : MasterPage
{
	public Button OkButton;

	public HtmlForm DialogForm;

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

	public bool StrictMode { get; set; }

	public string Target
	{
		get
		{
			object obj = ViewState["Target"];
			if (obj != null && obj is string)
			{
				return (string)obj;
			}
			return "_self";
		}
		set
		{
			ViewState["Target"] = value;
		}
	}

	public string FormTarget
	{
		get
		{
			object obj = ViewState["FormTarget"];
			if (obj != null && obj is string)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["FormTarget"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "ClientIDVariables", "var dialogMasterOkButtonClientId = \"" + OkButton.ClientID + "\";");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		DialogForm.Target = FormTarget;
		Page.Header.Controls.Add(new LiteralControl("<base target=\"" + Target + "\">"));
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
	}

	protected string GetControlIdOrNullForClientScript(Control control)
	{
		if (control == null || string.IsNullOrEmpty(control.ClientID))
		{
			return "null";
		}
		return control.ClientID;
	}
}
