using System.Security.Permissions;
using System.Web.UI.Design;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SiteElementControlDesigner : ContainerControlDesigner
{
	public override string GetDesignTimeHtml(DesignerRegionCollection regions)
	{
		if (!(base.Component is SiteElementControl siteElementControl))
		{
			return string.Empty;
		}
		return ((BaseFieldControl)siteElementControl).ItemFieldValue.ToString();
	}
}
