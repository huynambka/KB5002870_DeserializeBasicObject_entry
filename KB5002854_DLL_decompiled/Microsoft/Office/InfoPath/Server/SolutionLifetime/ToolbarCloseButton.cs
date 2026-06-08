using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class ToolbarCloseButton : ToolbarCloseListItemButton, ToolbarButton.IRibbonEnabled
{
	internal override ToolbarButtonAction Action => ToolbarButtonAction.close;

	public override RibbonDefinition.CommandIndex RibbonCommand => RibbonDefinition.CommandIndex.Close;

	public override string RibbonControlId => RibbonDefinition.CloseControlId;

	public override string RibbonGroupId => RibbonDefinition.FormActionsGroupId;

	internal ToolbarCloseButton(Toolbar toolbar, string caption, string accessKey)
		: base(toolbar, caption, accessKey)
	{
	}

	internal override bool CanRender(Document document, XmlFormView xmlFormView)
	{
		return true;
	}
}
