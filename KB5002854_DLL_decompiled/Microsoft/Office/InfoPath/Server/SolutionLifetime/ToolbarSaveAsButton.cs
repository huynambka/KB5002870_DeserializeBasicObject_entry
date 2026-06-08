using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ToolbarSaveAsButton : ToolbarButton, ToolbarButton.IRibbonEnabled
{
	internal override ToolbarButtonAction Action => ToolbarButtonAction.saveAs;

	protected override InfoPathResourceManager.Ids DefaultCaptionId => InfoPathResourceManager.Ids.ToolbarButtonDefaultCaptionSaveAs;

	public RibbonDefinition.CommandIndex RibbonCommand => RibbonDefinition.CommandIndex.SaveAs;

	public string RibbonControlId => RibbonDefinition.SaveAsControlId;

	public string RibbonGroupId => RibbonDefinition.FormActionsGroupId;

	internal ToolbarSaveAsButton(Toolbar toolbar, string caption, string accessKey)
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
