using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ToolbarSubmitListItemButton : ToolbarSubmitButton
{
	internal override ToolbarButtonAction Action => ToolbarButtonAction.submitListItem;

	protected override InfoPathResourceManager.Ids DefaultCaptionId => InfoPathResourceManager.Ids.ToolbarButtonDefaultCaptionSave;

	public override string RibbonControlId => RibbonDefinition.ListSubmitControlId;

	public override string RibbonGroupId => RibbonDefinition.ListSubmitGroupId;

	internal ToolbarSubmitListItemButton(Toolbar toolbar, string caption, string accessKey)
		: base(toolbar, caption, accessKey)
	{
	}

	internal override bool CanRender(Document document, XmlFormView xmlFormView)
	{
		bool flag = SiteAndWebCache.Fetch().IsUserLicensedForIPFS();
		if (!ToolbarButton.IsListItemDisplayModeWebPart(document) && flag)
		{
			return base.CanRender(document, xmlFormView);
		}
		return false;
	}
}
