using System.Security.Permissions;
using System.Web.UI.Design;

namespace Microsoft.SharePoint.WebPartPages;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class ToolPaneWebZoneDesigner : ControlDesigner
{
	protected override bool UsePreviewControl => true;

	public override string GetDesignTimeHtml()
	{
		return CreatePlaceHolderDesignTimeHtml();
	}
}
