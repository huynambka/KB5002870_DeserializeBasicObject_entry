using System.Security.Permissions;
using System.Web.UI.Design;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class DeviceChannelPanelDesigner : ContainerControlDesigner
{
	public override string GetDesignTimeHtml(DesignerRegionCollection regions)
	{
		return CommonUtilities.GetRegionContentAsDesignTimeHtmlIfSingleRegionDesigner(base.GetDesignTimeHtml(regions), regions);
	}
}
