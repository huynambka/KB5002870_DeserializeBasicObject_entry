using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ApplicationAssociationsViewWebPart : WebPart
{
	private ApplicationAssociationsView m_ApplicationAssociationsView;

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		m_ApplicationAssociationsView = (ApplicationAssociationsView)Page.LoadControl("~/_admin/ApplicationAssociationsView.ascx");
		Controls.Add(m_ApplicationAssociationsView);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		m_ApplicationAssociationsView.RenderControl(output);
	}
}
