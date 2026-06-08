using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class PlaceHolderCatalogZone : CatalogZone
{
	public PlaceHolderCatalogZone()
	{
		ID = "MSOTlPn_PlaceHolderCatalogZone";
	}

	protected override void OnDisplayModeChanged(object sender, WebPartDisplayModeEventArgs e)
	{
	}

	protected override void CreateChildControls()
	{
	}

	protected override void Render(HtmlTextWriter writer)
	{
	}
}
