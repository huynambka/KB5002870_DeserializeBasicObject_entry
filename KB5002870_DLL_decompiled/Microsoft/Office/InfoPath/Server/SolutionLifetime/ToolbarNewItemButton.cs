using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ToolbarNewItemButton : ToolbarImageButton, ToolbarButton.IRequiresPermission
{
	internal override ToolbarButtonAction Action => ToolbarButtonAction.newItem;

	protected override InfoPathResourceManager.Ids DefaultCaptionId => InfoPathResourceManager.Ids.ToolBarButtonDefaultCaptionNewItem;

	public SPBasePermissions Permissions => (SPBasePermissions)2;

	public PermissionContext PermissionContext => (PermissionContext)4;

	public bool RequiresListItem => false;

	protected override ServerFile Image => ServerFile.NewListItem;

	internal ToolbarNewItemButton(Toolbar toolbar, string caption, string accessKey)
		: base(toolbar, caption, accessKey)
	{
	}

	internal override bool CanRender(Document document, XmlFormView xmlFormView)
	{
		if (ToolbarButton.IsListItemDisplayModeWebPart(document) && document.Browser.RenderType == RenderType.Quirks)
		{
			return base.CanRender(document, xmlFormView);
		}
		return false;
	}
}
