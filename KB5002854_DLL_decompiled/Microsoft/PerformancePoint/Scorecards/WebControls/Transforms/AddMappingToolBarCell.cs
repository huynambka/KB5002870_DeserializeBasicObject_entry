namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal class AddMappingToolBarCell : TransformerToolBarCell
{
	public AddMappingToolBarCell(string linkId)
	{
		base.Text = InternalHelper.GetString("AddConnectionButtonText");
		base.LinkID = linkId;
		base.DisplayMode = TransformerToolBar.DisplayMode.ImageAndText;
		base.EnableImage = "ppsaddconnection.png";
		base.DisabledImage = "ppsaddconnectiondisabled.png";
	}
}
