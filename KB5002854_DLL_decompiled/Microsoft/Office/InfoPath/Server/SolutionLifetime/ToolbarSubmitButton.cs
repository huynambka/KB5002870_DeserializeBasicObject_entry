using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class ToolbarSubmitButton : ToolbarImageButton, ToolbarButton.IRibbonEnabled
{
	internal override ToolbarButtonAction Action => ToolbarButtonAction.submit;

	protected override InfoPathResourceManager.Ids DefaultCaptionId => InfoPathResourceManager.Ids.ToolbarButtonDefaultCaptionSubmit;

	protected override SQMDP SqmId => SQMDP.DATAID_IPFSCHROMENUMTOTALSUBMITBUTTONS;

	protected override ServerFile Image => ServerFile.SubmitImage;

	public RibbonDefinition.CommandIndex RibbonCommand => RibbonDefinition.CommandIndex.Submit;

	public virtual string RibbonControlId => RibbonDefinition.SubmitControlId;

	public virtual string RibbonGroupId => RibbonDefinition.FormActionsGroupId;

	internal ToolbarSubmitButton(Toolbar toolbar, string caption, string accessKey)
		: base(toolbar, caption, accessKey)
	{
	}

	internal override bool CanRender(Document document, XmlFormView xmlFormView)
	{
		if (!_toolbar.SubmitDisabled)
		{
			return base.CanRender(document, xmlFormView);
		}
		return false;
	}
}
