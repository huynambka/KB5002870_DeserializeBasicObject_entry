using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ToolbarCloseDisplayListItemButton : ToolbarImageButton, ToolbarButton.IRibbonEnabled
{
	internal override ToolbarButtonAction Action => ToolbarButtonAction.listDisplayCloseItem;

	protected override InfoPathResourceManager.Ids DefaultCaptionId => InfoPathResourceManager.Ids.ToolbarButtonDefaultCaptionClose;

	protected override ServerFile Image => ServerFile.CloseImage;

	public RibbonDefinition.CommandIndex RibbonCommand => RibbonDefinition.CommandIndex.ListDisplayCloseId;

	public string RibbonControlId => RibbonDefinition.ListDisplayCloseItemControlId;

	public string RibbonGroupId => RibbonDefinition.CloseGroupId;

	internal ToolbarCloseDisplayListItemButton(Toolbar toolbar, string caption, string accessKey)
		: base(toolbar, caption, accessKey)
	{
	}

	internal override bool CanRender(Document document, XmlFormView xmlFormView)
	{
		if (ToolbarButton.IsListItemDisplayModeWebPart(document))
		{
			return base.CanRender(document, xmlFormView);
		}
		return false;
	}
}
