using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public interface ICustomizeToolPane
{
	string ToolPaneTemplate { get; }

	bool ShowZoneIdentification();

	void CreateToolPaneControls(ToolPane toolpane);
}
