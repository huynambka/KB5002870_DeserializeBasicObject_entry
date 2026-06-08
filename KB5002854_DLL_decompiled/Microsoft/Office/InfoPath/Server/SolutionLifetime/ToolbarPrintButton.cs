using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ToolbarPrintButton : ToolbarImageButton, ToolbarButton.IRibbonEnabled
{
	internal override ToolbarButtonAction Action => ToolbarButtonAction.print;

	protected override InfoPathResourceManager.Ids DefaultCaptionId => InfoPathResourceManager.Ids.ToolbarButtonDefaultCaptionPrint;

	protected override SQMDP SqmId => SQMDP.DATAID_IPFSCHROMENUMTOTALPRINTBUTTONS;

	protected override ServerFile Image => ServerFile.PrintImage;

	public RibbonDefinition.CommandIndex RibbonCommand => RibbonDefinition.CommandIndex.PrintView;

	public string RibbonControlId => RibbonDefinition.PrintViewLargeControlId;

	public string RibbonGroupId => RibbonDefinition.ViewsGroupId;

	internal ToolbarPrintButton(Toolbar toolbar, string caption, string accessKey)
		: base(toolbar, caption, accessKey)
	{
	}

	internal override bool CanRender(Document document, XmlFormView xmlFormView)
	{
		if (!_toolbar.PrintDisabled)
		{
			return base.CanRender(document, xmlFormView);
		}
		return false;
	}
}
