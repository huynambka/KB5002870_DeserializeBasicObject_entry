namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal class InvertSelectsToolBarCell : TransformerToolBarCell
{
	public InvertSelectsToolBarCell(string linkId)
	{
		base.Text = InternalHelper.GetString("ConditionalVisibility.InvertSelection");
		base.LinkID = linkId;
		base.DisplayMode = TransformerToolBar.DisplayMode.ImageAndText;
		base.EnableImage = "ppsinvert.png";
		base.DisabledImage = "ppsinvertdisabled.png";
	}
}
