using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UploadMenu : ToolBarMenuButton
{
	public override string Text => SPHttpUtility.NoEncode(SPResource.GetString("ToolBarUploadMenu"));

	protected override string DefaultTemplateName => "ToolbarUploadMenu";

	protected override void SetMenuItemProperties()
	{
		if (base.DoclibExplorerView)
		{
			Visible = false;
			return;
		}
		if (base.RenderContext.List.BaseTemplate == SPListTemplateType.WebPageLibrary)
		{
			Visible = false;
			return;
		}
		base.MenuTemplateControl.LargeIconMode = true;
		base.MenuControl.MenuFormat = MenuFormat.ArrowSplitButton;
		base.MenuControl.HoverCellInActiveCssClass = "ms-splitbutton";
		base.MenuControl.HoverCellActiveCssClass = "ms-splitbuttonhover";
		string text = SPHttpUtility.UrlKeyValueEncode(base.RenderContext.RootFolderUrl);
		string text2 = base.WebLayoutsPath + "Upload.aspx?List=" + base.ListIdForUrlKeyValue + "&RootFolder=" + text + "&Source=" + SPHttpUtility.UrlKeyValueEncode(Web.Site.MakeFullUrl(SPRibbon.OriginalServerRelativeRequestUrl));
		string text3 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetServerRelativeUrlFromPrefixedUrl(text2));
		base.MenuControl.ClientOnClickScript = "EditItem2(event, '" + text3 + "')";
		MenuItemTemplate menuItem = GetMenuItem("Upload");
		if (menuItem != null)
		{
			menuItem.PermissionContext = PermissionContext.CurrentFolder;
			if (menuItem.Permissions == SPBasePermissions.EmptyMask)
			{
				menuItem.Permissions = SPBasePermissions.AddListItems;
			}
			menuItem.ClientOnClickScript = "EditItem2(event, '" + text3 + "');";
			SPListTemplateType baseTemplate = List.BaseTemplate;
			if (baseTemplate == SPListTemplateType.PictureLibrary)
			{
				menuItem.Text = SPResource.GetString("ToolBarMenuItemUploadPicture");
				menuItem.Description = SPResource.GetString("ToolBarMenuItemUploadPictureDescription");
			}
		}
		SPListTemplateType baseTemplate2 = List.BaseTemplate;
		if (baseTemplate2 == SPListTemplateType.PictureLibrary && Web.UIVersion < 15)
		{
			ScriptLink.Register(this, Page, "imglib.js", SPUtility.ContextCompatibilityLevel < 15, defer: false);
		}
		menuItem = GetMenuItem("MultipleUpload");
		if (menuItem != null)
		{
			text2 += "&MultipleUpload=1";
			menuItem.PermissionContext = PermissionContext.CurrentFolder;
			if (menuItem.Permissions == SPBasePermissions.EmptyMask)
			{
				menuItem.Permissions = SPBasePermissions.AddListItems | SPBasePermissions.UseClientIntegration;
			}
			if (baseTemplate2 == SPListTemplateType.PictureLibrary && Web.UIVersion < 15)
			{
				menuItem.ClientOnClickScript = "javascript:if (!TryLaunchPictureLibrary('" + SPHttpUtility.EcmaScriptStringLiteralEncode(List.ID.ToString()) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(Web.Site.MakeFullUrl(base.RenderContext.RootFolderUrl)) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(Web.Site.MakeFullUrl(List.ParentWebUrl)) + "')) { EditItem2(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetServerRelativeUrlFromPrefixedUrl(text2)) + "'); };";
				menuItem.Text = SPResource.GetString("ToolBarMenuItemMultiUploadPicture");
				menuItem.Description = SPResource.GetString("ToolBarMenuItemMultiUploadPictureDescription");
			}
			else
			{
				text3 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetServerRelativeUrlFromPrefixedUrl(text2));
				menuItem.ClientOnClickScript = "EditItem2(event, '" + text3 + "');";
			}
			menuItem.HiddenScript = "!GetMultipleUploadEnabled()";
		}
		base.MenuControl.ID = "UploadMenu";
		base.MenuControl.UseShortId = true;
	}
}
