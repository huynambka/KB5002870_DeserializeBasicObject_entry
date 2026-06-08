using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class ToolbarCloseListItemButton : ToolbarImageButton, ToolbarButton.IRibbonEnabled
{
	internal override ToolbarButtonAction Action => ToolbarButtonAction.closeListItem;

	protected override InfoPathResourceManager.Ids DefaultCaptionId => InfoPathResourceManager.Ids.ToolbarButtonDefaultCaptionClose;

	protected override ServerFile Image => ServerFile.CloseImage;

	public virtual RibbonDefinition.CommandIndex RibbonCommand => RibbonDefinition.CommandIndex.Close;

	public virtual string RibbonControlId => RibbonDefinition.ListCloseControlId;

	public virtual string RibbonGroupId => RibbonDefinition.ListSubmitGroupId;

	internal ToolbarCloseListItemButton(Toolbar toolbar, string caption, string accessKey)
		: base(toolbar, caption, accessKey)
	{
	}

	internal override bool CanRender(Document document, XmlFormView xmlFormView)
	{
		if (ToolbarButton.IsListItemSolution(document) && !ToolbarButton.IsListItemDisplayModeWebPart(document))
		{
			return base.CanRender(document, xmlFormView);
		}
		return false;
	}
}
