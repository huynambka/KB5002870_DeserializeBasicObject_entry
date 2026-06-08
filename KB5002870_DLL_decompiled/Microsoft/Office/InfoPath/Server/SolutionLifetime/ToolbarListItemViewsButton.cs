using Microsoft.Office.InfoPath.Server.Controls;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ToolbarListItemViewsButton : ToolbarViewsButton
{
	internal override ToolbarButtonAction Action => ToolbarButtonAction.listItemViews;

	public override string RibbonControlId => RibbonDefinition.ListViewsControlId;

	public override string RibbonGroupId => RibbonDefinition.ListViewsGroupId;

	internal ToolbarListItemViewsButton(Toolbar toolbar, string caption, string accessKey)
		: base(toolbar, caption, accessKey)
	{
	}
}
