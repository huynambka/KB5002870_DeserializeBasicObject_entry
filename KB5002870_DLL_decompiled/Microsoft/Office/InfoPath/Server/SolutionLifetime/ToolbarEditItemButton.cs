using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ToolbarEditItemButton : ToolbarImageButton, ToolbarButton.IRequiresPermission, ToolbarButton.IRibbonEnabled
{
	internal override ToolbarButtonAction Action => ToolbarButtonAction.editItem;

	protected override InfoPathResourceManager.Ids DefaultCaptionId => InfoPathResourceManager.Ids.ToolBarButtonDefaultCaptionEditItem;

	public SPBasePermissions Permissions => (SPBasePermissions)4;

	public PermissionContext PermissionContext => (PermissionContext)2;

	public bool RequiresListItem => true;

	public RibbonDefinition.CommandIndex RibbonCommand => RibbonDefinition.CommandIndex.ListDisplayEdit;

	public string RibbonControlId => RibbonDefinition.ListDisplayEditItemControlId;

	public string RibbonGroupId => RibbonDefinition.ManageGroupId;

	protected override ServerFile Image => ServerFile.EditListItem;

	internal ToolbarEditItemButton(Toolbar toolbar, string caption, string accessKey)
		: base(toolbar, caption, accessKey)
	{
	}

	internal override bool CanRender(Document document, XmlFormView xmlFormView)
	{
		bool flag = SiteAndWebCache.Fetch().IsUserLicensedForIPFS();
		if (ToolbarButton.IsListItemDisplayModeWebPart(document) && ToolbarButton.IsCurrentItemVersion(document) && flag)
		{
			return base.CanRender(document, xmlFormView);
		}
		return false;
	}
}
