using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class ToolPaneDisplayMode : WebPartDisplayMode
{
	public override bool AssociatedWithToolZone => false;

	public override bool AllowPageDesign => true;

	protected ToolPaneDisplayMode(string name)
		: base(name)
	{
	}
}
