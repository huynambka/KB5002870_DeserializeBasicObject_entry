using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ToolbarSaveButton : ToolbarImageButton, ToolbarButton.IRibbonEnabled
{
	internal override ToolbarButtonAction Action => ToolbarButtonAction.save;

	protected override InfoPathResourceManager.Ids DefaultCaptionId => InfoPathResourceManager.Ids.ToolbarButtonDefaultCaptionSave;

	protected override SQMDP SqmId => SQMDP.DATAID_IPFSCHROMENUMTOTALSAVEBUTTONS;

	protected override ServerFile Image => ServerFile.SaveImage;

	public RibbonDefinition.CommandIndex RibbonCommand => RibbonDefinition.CommandIndex.Save;

	public string RibbonControlId => RibbonDefinition.SaveControlId;

	public string RibbonGroupId => RibbonDefinition.FormActionsGroupId;

	internal ToolbarSaveButton(Toolbar toolbar, string caption, string accessKey)
		: base(toolbar, caption, accessKey)
	{
	}

	internal override bool CanRender(Document document, XmlFormView xmlFormView)
	{
		if (document.SaveFeature == Document.SaveType.Save && !_toolbar.SaveDisabled)
		{
			return base.CanRender(document, xmlFormView);
		}
		return false;
	}
}
