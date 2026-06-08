using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ToolbarDeleteItemButton : ToolbarImageButton, ToolbarButton.IRequiresPermission, ToolbarButton.IRibbonEnabled
{
	internal override ToolbarButtonAction Action => ToolbarButtonAction.deleteItem;

	protected override InfoPathResourceManager.Ids DefaultCaptionId => InfoPathResourceManager.Ids.ToolBarButtonDefaultCaptionDeleteItem;

	public SPBasePermissions Permissions => (SPBasePermissions)8;

	public PermissionContext PermissionContext => (PermissionContext)2;

	public bool RequiresListItem => true;

	public RibbonDefinition.CommandIndex RibbonCommand => RibbonDefinition.CommandIndex.DeleteItem;

	public string RibbonControlId => RibbonDefinition.ListDeleteItemControlId;

	public string RibbonGroupId => RibbonDefinition.ListActionsGroupId;

	protected override ServerFile Image => ServerFile.DeleteListItem;

	internal ToolbarDeleteItemButton(Toolbar toolbar, string caption, string accessKey)
		: base(toolbar, caption, accessKey)
	{
	}

	internal override bool CanRender(Document document, XmlFormView xmlFormView)
	{
		bool flag = SiteAndWebCache.Fetch().IsUserLicensedForIPFS();
		if (ToolbarButton.IsListItemSolution(document) && !ToolbarButton.IsListItemDisplayModeWebPart(document) && document.HostInformation.IsListItemPage && flag)
		{
			return base.CanRender(document, xmlFormView);
		}
		return false;
	}
}
