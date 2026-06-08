using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200236C RID: 9068
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SettingsMenu : ToolBarMenuButton
	{
		// Token: 0x170069E5 RID: 27109
		// (get) Token: 0x06016306 RID: 90886 RVA: 0x008809F8 File Offset: 0x0087EBF8
		public override string Text
		{
			get
			{
				return SPHttpUtility.NoEncode(SPResource.GetString("ToolBarSettingsMenu", new object[0]));
			}
		}

		// Token: 0x170069E6 RID: 27110
		// (get) Token: 0x06016307 RID: 90887 RVA: 0x00880A0F File Offset: 0x0087EC0F
		protected override string DefaultTemplateName
		{
			get
			{
				if (this.List.BaseType == SPBaseType.Survey)
				{
					return "ToolbarSettingsMenuForSurvey";
				}
				return "ToolbarSettingsMenu";
			}
		}

		// Token: 0x06016308 RID: 90888 RVA: 0x00880A2C File Offset: 0x0087EC2C
		protected override void SetMenuItemProperties()
		{
			base.MenuTemplateControl.LargeIconMode = true;
			SPHttpUtility.UrlKeyValueEncode(base.RenderContext.RootFolderUrl);
			string text = "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncode(SPUtility.GetFullUrl(this.Web.Site, base.RenderContext.ViewContext.RedirectUrl), true));
			string text2 = "&AddToView=" + SPHttpUtility.UrlKeyValueEncode(base.RenderContext.ViewContext.ViewId.ToString());
			MenuItemTemplate menuItemTemplate = base.GetMenuItem("AddColumn");
			if (menuItemTemplate != null)
			{
				if (this.List.HasExternalDataSource)
				{
					menuItemTemplate.Visible = false;
				}
				else
				{
					string text3 = string.Concat(new string[] { base.WebLayoutsPath, "fldNew.aspx?List=", base.ListIdForUrlKeyValue, text, text2 });
					text3 = SPHttpUtility.EcmaScriptStringLiteralEncode(text3);
					if (this.Web.UIVersion > 3)
					{
						if (this.List.BaseType == SPBaseType.DocumentLibrary && base.View.BaseViewID != null && base.View.BaseViewID.Equals("3", StringComparison.Ordinal))
						{
							menuItemTemplate.ClientOnClickNavigateUrl = text3;
						}
						else
						{
							menuItemTemplate.ClientOnClickScript = string.Concat(new string[] { "javascript:if(typeof(ctx) != 'undefined') CoreInvoke('ShowInPopUI', event, ctx, '", text3, "'); else CoreInvoke('ShowInPopUI', event, null, '", text3, "');" });
						}
					}
					else
					{
						menuItemTemplate.ClientOnClickNavigateUrl = text3;
					}
				}
			}
			menuItemTemplate = base.GetMenuItem("AddQuestions");
			if (menuItemTemplate != null)
			{
				string text3 = base.WebLayoutsPath + "qstNew.aspx?List=" + base.ListIdForUrlKeyValue + text;
				menuItemTemplate.ClientOnClickNavigateUrl = text3;
			}
			menuItemTemplate = base.GetMenuItem("AddView");
			if (menuItemTemplate != null)
			{
				string text3 = base.WebLayoutsPath + "ViewType.aspx?List=" + base.ListIdForUrlKeyValue + text;
				menuItemTemplate.ClientOnClickNavigateUrl = text3;
			}
			menuItemTemplate = base.GetMenuItem("ListSettings");
			if (menuItemTemplate != null)
			{
				string text3;
				if (this.List.BaseType == SPBaseType.Survey)
				{
					text3 = base.WebLayoutsPath + "survedit.aspx?List=" + base.ListIdForUrlKeyValue;
				}
				else
				{
					text3 = base.WebLayoutsPath + "listedit.aspx?List=" + base.ListIdForUrlKeyValue;
				}
				menuItemTemplate.ClientOnClickNavigateUrl = text3;
				menuItemTemplate.Text = SPUtility.FormatStringWithListType(SPResource.GetString("ToolBarMenuItemSettings", new object[0]), this.List, false);
				if (string.IsNullOrEmpty(menuItemTemplate.Description))
				{
					menuItemTemplate.Description = SPUtility.FormatStringWithListType(SPResource.GetString("ToolBarMenuItemSettingsDescription", new object[0]), this.List, true);
				}
			}
			base.MenuControl.ID = "ListSettingsMenu";
			base.MenuControl.UseShortId = true;
		}

		// Token: 0x170069E7 RID: 27111
		// (get) Token: 0x06016309 RID: 90889 RVA: 0x00880CD1 File Offset: 0x0087EED1
		// (set) Token: 0x0601630A RID: 90890 RVA: 0x00880CD9 File Offset: 0x0087EED9
		public override bool Visible
		{
			get
			{
				return base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}
	}
}
