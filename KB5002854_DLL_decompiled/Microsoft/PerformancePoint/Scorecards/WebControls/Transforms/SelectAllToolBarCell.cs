namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal class SelectAllToolBarCell : TransformerToolBarCell
{
	public SelectAllToolBarCell(string linkId)
	{
		base.Text = InternalHelper.GetString("ConditionalVisibility.SelectAll");
		base.LinkID = linkId;
		base.DisplayMode = TransformerToolBar.DisplayMode.ImageAndText;
		base.EnableImage = "ppsselectall.png";
		base.DisabledImage = "ppsselectalldisabled.png";
	}
}
