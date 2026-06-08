namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal class RemoveMappingToolBarCell : TransformerToolBarCell
{
	public RemoveMappingToolBarCell(string linkId)
	{
		base.Text = InternalHelper.GetString("DeleteConnectionButtonText");
		base.LinkID = linkId;
		base.DisplayMode = TransformerToolBar.DisplayMode.ImageAndText;
		base.EnableImage = "ppsremoveconnection.png";
		base.DisabledImage = "ppsremoveconnectiondisabled.png";
	}
}
