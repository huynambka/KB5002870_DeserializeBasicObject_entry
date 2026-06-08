using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishingContext : WebControl
{
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void OnLoad(EventArgs e)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		if (Page.IsPostBack)
		{
			text = HttpContext.Current.Request.Form.Get("MSOAuthoringConsole_FormContext");
			text2 = HttpContext.Current.Request.Form.Get("MSOAC_EditDuringWorkflow");
		}
		if (text == null)
		{
			text = string.Empty;
		}
		if (text2 == null)
		{
			text2 = string.Empty;
		}
		SPPageContentManager.RegisterHiddenField(Page, "MSOAuthoringConsole_FormContext", text);
		SPPageContentManager.RegisterHiddenField(Page, "MSOAC_EditDuringWorkflow", text2);
		base.OnLoad(e);
	}
}
