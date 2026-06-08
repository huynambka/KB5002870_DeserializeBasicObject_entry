using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ToolbarListDisplayDeleteItemButton : ToolbarImageButton, ToolbarButton.IRequiresPermission, ToolbarButton.IRibbonEnabled
{
	internal override ToolbarButtonAction Action => ToolbarButtonAction.listDisplayDeleteItem;

	protected override InfoPathResourceManager.Ids DefaultCaptionId => InfoPathResourceManager.Ids.ToolBarButtonDefaultCaptionDeleteItem;

	public SPBasePermissions Permissions => (SPBasePermissions)8;

	public PermissionContext PermissionContext => (PermissionContext)2;

	public bool RequiresListItem => true;

	public RibbonDefinition.CommandIndex RibbonCommand => RibbonDefinition.CommandIndex.ListDisplayDelete;

	public string RibbonControlId => RibbonDefinition.ListDisplayDeleteItemControlId;

	public string RibbonGroupId => RibbonDefinition.ManageGroupId;

	protected override ServerFile Image => ServerFile.DeleteListItem;

	internal ToolbarListDisplayDeleteItemButton(Toolbar toolbar, string caption, string accessKey)
		: base(toolbar, caption, accessKey)
	{
	}

	internal override bool CanRender(Document document, XmlFormView xmlFormView)
	{
		if (ToolbarButton.IsListItemSolution(document) && (xmlFormView.ListItemDisplayPage || ToolbarButton.IsListItemDisplayModeWebPart(document)) && document.HostInformation.IsListItemPage)
		{
			return base.CanRender(document, xmlFormView);
		}
		return false;
	}
}
