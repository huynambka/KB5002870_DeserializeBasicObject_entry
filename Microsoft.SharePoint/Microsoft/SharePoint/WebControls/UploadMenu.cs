using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002367 RID: 9063
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class UploadMenu : ToolBarMenuButton
	{
		// Token: 0x170069E0 RID: 27104
		// (get) Token: 0x060162F5 RID: 90869 RVA: 0x0087EE48 File Offset: 0x0087D048
		public override string Text
		{
			get
			{
				return SPHttpUtility.NoEncode(SPResource.GetString("ToolBarUploadMenu", new object[0]));
			}
		}

		// Token: 0x170069E1 RID: 27105
		// (get) Token: 0x060162F6 RID: 90870 RVA: 0x0087EE5F File Offset: 0x0087D05F
		protected override string DefaultTemplateName
		{
			get
			{
				return "ToolbarUploadMenu";
			}
		}

		// Token: 0x060162F7 RID: 90871 RVA: 0x0087EE68 File Offset: 0x0087D068
		protected override void SetMenuItemProperties()
		{
			if (base.DoclibExplorerView)
			{
				this.Visible = false;
				return;
			}
			if (base.RenderContext.List.BaseTemplate == SPListTemplateType.WebPageLibrary)
			{
				this.Visible = false;
				return;
			}
			base.MenuTemplateControl.LargeIconMode = true;
			base.MenuControl.MenuFormat = MenuFormat.ArrowSplitButton;
			base.MenuControl.HoverCellInActiveCssClass = "ms-splitbutton";
			base.MenuControl.HoverCellActiveCssClass = "ms-splitbuttonhover";
			string text = SPHttpUtility.UrlKeyValueEncode(base.RenderContext.RootFolderUrl);
			string text2 = string.Concat(new string[]
			{
				base.WebLayoutsPath,
				"Upload.aspx?List=",
				base.ListIdForUrlKeyValue,
				"&RootFolder=",
				text,
				"&Source=",
				SPHttpUtility.UrlKeyValueEncode(this.Web.Site.MakeFullUrl(SPRibbon.OriginalServerRelativeRequestUrl))
			});
			string text3 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetServerRelativeUrlFromPrefixedUrl(text2));
			base.MenuControl.ClientOnClickScript = "EditItem2(event, '" + text3 + "')";
			MenuItemTemplate menuItemTemplate = base.GetMenuItem("Upload");
			if (menuItemTemplate != null)
			{
				menuItemTemplate.PermissionContext = PermissionContext.CurrentFolder;
				if (menuItemTemplate.Permissions == SPBasePermissions.EmptyMask)
				{
					menuItemTemplate.Permissions = SPBasePermissions.AddListItems;
				}
				menuItemTemplate.ClientOnClickScript = "EditItem2(event, '" + text3 + "');";
				SPListTemplateType baseTemplate = this.List.BaseTemplate;
				if (baseTemplate == SPListTemplateType.PictureLibrary)
				{
					menuItemTemplate.Text = SPResource.GetString("ToolBarMenuItemUploadPicture", new object[0]);
					menuItemTemplate.Description = SPResource.GetString("ToolBarMenuItemUploadPictureDescription", new object[0]);
				}
			}
			SPListTemplateType baseTemplate2 = this.List.BaseTemplate;
			if (baseTemplate2 == SPListTemplateType.PictureLibrary && this.Web.UIVersion < 15)
			{
				ScriptLink.Register(this, this.Page, "imglib.js", SPUtility.ContextCompatibilityLevel < 15, false);
			}
			menuItemTemplate = base.GetMenuItem("MultipleUpload");
			if (menuItemTemplate != null)
			{
				text2 += "&MultipleUpload=1";
				menuItemTemplate.PermissionContext = PermissionContext.CurrentFolder;
				if (menuItemTemplate.Permissions == SPBasePermissions.EmptyMask)
				{
					menuItemTemplate.Permissions = SPBasePermissions.AddListItems | SPBasePermissions.UseClientIntegration;
				}
				if (baseTemplate2 == SPListTemplateType.PictureLibrary && this.Web.UIVersion < 15)
				{
					menuItemTemplate.ClientOnClickScript = string.Concat(new string[]
					{
						"javascript:if (!TryLaunchPictureLibrary('",
						SPHttpUtility.EcmaScriptStringLiteralEncode(this.List.ID.ToString()),
						"', '",
						SPHttpUtility.EcmaScriptStringLiteralEncode(this.Web.Site.MakeFullUrl(base.RenderContext.RootFolderUrl)),
						"', '",
						SPHttpUtility.EcmaScriptStringLiteralEncode(this.Web.Site.MakeFullUrl(this.List.ParentWebUrl)),
						"')) { EditItem2(event, '",
						SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetServerRelativeUrlFromPrefixedUrl(text2)),
						"'); };"
					});
					menuItemTemplate.Text = SPResource.GetString("ToolBarMenuItemMultiUploadPicture", new object[0]);
					menuItemTemplate.Description = SPResource.GetString("ToolBarMenuItemMultiUploadPictureDescription", new object[0]);
				}
				else
				{
					text3 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetServerRelativeUrlFromPrefixedUrl(text2));
					menuItemTemplate.ClientOnClickScript = "EditItem2(event, '" + text3 + "');";
				}
				menuItemTemplate.HiddenScript = "!GetMultipleUploadEnabled()";
			}
			base.MenuControl.ID = "UploadMenu";
			base.MenuControl.UseShortId = true;
		}
	}
}
