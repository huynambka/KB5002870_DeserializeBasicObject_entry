namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal class SelectNoneToolBarCell : TransformerToolBarCell
{
	public SelectNoneToolBarCell(string linkId)
	{
		base.Text = InternalHelper.GetString("ConditionalVisibility.SelectNone");
		base.LinkID = linkId;
		base.DisplayMode = TransformerToolBar.DisplayMode.ImageAndText;
		base.EnableImage = "ppsselectnone.png";
		base.DisabledImage = "ppsselectnonedisabled.png";
	}
}
