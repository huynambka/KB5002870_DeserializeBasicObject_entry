using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TopologyViewWebPart : WebPart
{
	private TopologyView m_TopologyView;

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		m_TopologyView = (TopologyView)Page.LoadControl("~/_admin/TopologyView.ascx");
		m_TopologyView.ShowRemoveLink = false;
		Controls.Add(m_TopologyView);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		m_TopologyView.RenderControl(output);
	}
}
