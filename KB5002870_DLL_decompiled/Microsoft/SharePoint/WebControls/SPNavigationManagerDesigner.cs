using System.Collections;
using System.Security.Permissions;
using System.Web.UI.Design;
using System.Web.UI.Design.WebControls;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class SPNavigationManagerDesigner : PanelContainerDesigner
{
	protected override void AddDesignTimeCssAttributes(IDictionary styleAttributes)
	{
		if (base.Component is SPNavigationManager sPNavigationManager && sPNavigationManager.CalculateVisible())
		{
			base.AddDesignTimeCssAttributes(styleAttributes);
		}
		else
		{
			styleAttributes["display"] = "none";
		}
	}

	public override string GetDesignTimeHtml(DesignerRegionCollection regions)
	{
		if (base.Component is SPNavigationManager sPNavigationManager && sPNavigationManager.CalculateVisible())
		{
			return base.GetDesignTimeHtml(regions);
		}
		return "<div display=\"none\"></div>";
	}
}
