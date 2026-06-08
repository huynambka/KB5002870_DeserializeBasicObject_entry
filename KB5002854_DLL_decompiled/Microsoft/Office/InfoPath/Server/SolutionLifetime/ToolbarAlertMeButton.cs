using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ToolbarAlertMeButton : ToolbarButton, ToolbarButton.IRequiresPermission, ToolbarButton.IRibbonEnabled
{
	internal override ToolbarButtonAction Action => ToolbarButtonAction.alertMe;

	protected override InfoPathResourceManager.Ids DefaultCaptionId => InfoPathResourceManager.Ids.ToolBarButtonDefaultCaptionAlertMe;

	public SPBasePermissions Permissions => (SPBasePermissions)549755813888L;

	public PermissionContext PermissionContext => (PermissionContext)0;

	public bool RequiresListItem => true;

	public RibbonDefinition.CommandIndex RibbonCommand => RibbonDefinition.CommandIndex.ListDisplayAlertMe;

	public string RibbonControlId => RibbonDefinition.ListDisplayAlertMeControlId;

	public string RibbonGroupId => RibbonDefinition.ManageGroupId;

	internal ToolbarAlertMeButton(Toolbar toolbar, string caption, string accessKey)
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
