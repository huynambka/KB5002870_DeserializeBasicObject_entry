using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F5A RID: 12122
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SettingsLink : Control, IDesignTimeHtmlProvider
	{
		// Token: 0x0601D65A RID: 120410 RVA: 0x00A1C12C File Offset: 0x00A1A32C
		public SettingsLink()
		{
		}

		// Token: 0x0601D65B RID: 120411 RVA: 0x00A1C14A File Offset: 0x00A1A34A
		public SettingsLink(string linkText)
		{
			this._linkText = linkText;
		}

		// Token: 0x0601D65C RID: 120412 RVA: 0x00A1C16F File Offset: 0x00A1A36F
		internal void AddToAttributeString(string attribute, string value)
		{
			this._attributeString = SPMenuCollection.AddAttributeToString(this._attributeString, attribute, value);
		}

		// Token: 0x0601D65D RID: 120413 RVA: 0x00A1C184 File Offset: 0x00A1A384
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
			if (spwebPartManager != null && spwebPartManager.ValidZonesForSettings && !spwebPartManager.DownLevelRender)
			{
				StringWriter stringWriter = new StringWriter();
				HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
				htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Span);
				SPMenuCollection.Render(SPMenuCollection.MenuName.Settings, htmlTextWriter, true, spwebPartManager, null);
				htmlTextWriter.RenderEndTag();
				this.Page.ClientScript.RegisterStartupScript(typeof(AuthenticationButton), "SettingsLinkDropdownMenu", stringWriter.ToString());
			}
		}

		// Token: 0x0601D65E RID: 120414 RVA: 0x00A1C200 File Offset: 0x00A1A400
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
			if (spwebPartManager == null || !spwebPartManager.ValidZonesForSettings)
			{
				return;
			}
			if (spwebPartManager.BrowserType == BrowserType.Type3)
			{
				if (spwebPartManager.CanCustomizePages && spwebPartManager.CanPersonalizeWebParts)
				{
					string text = string.Empty;
					string text2 = string.Empty;
					string text3 = string.Empty;
					if (spwebPartManager.PersonalizationMode)
					{
						text2 = WebPartPageResource.GetString("ChangesForAllUsersTitleBar");
						text3 = WebPartPageResource.GetString("ChangesForAllUsersToolTipTitleBar");
						text = "javascript:MSOMode_SetMode(true)";
					}
					else if (spwebPartManager.CustomizationMode)
					{
						text2 = WebPartPageResource.GetString("ChangesOnlyForMeTitleBar");
						text3 = WebPartPageResource.GetString("ChangesOnlyForMeToolTipTitleBar");
						text = "javascript:MSOMode_SetMode(false)";
					}
					output.Write(string.Format("<a tabindex='0' title=\"{0}\" href=\"{1}\">{2}</a>", SPHttpUtility.HtmlEncode(text3), SPHttpUtility.NoEncode(text), SPHttpUtility.HtmlEncode(text2)));
					return;
				}
			}
			else
			{
				bool flag = !spwebPartManager.DownLevelRender;
				bool personalizationMode = spwebPartManager.PersonalizationMode;
				string @string = WebPartPageResource.GetString(personalizationMode ? "ModifyMyPageToolTip" : "ModifySharedPageToolTip");
				if (this._linkText.Length == 0)
				{
					this._linkText = WebPartPageResource.GetString(personalizationMode ? "ModifyMyPage" : "ModifySharedPage");
				}
				this.AddToAttributeString("title", SPHttpUtility.HtmlEncode(@string));
				this.AddToAttributeString("tabindex", "0");
				this.AddToAttributeString("accesskey", SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SettingsAccelerator")));
				this.AddToAttributeString("id", "ModifyPageLink");
				if (flag)
				{
					this.AddToAttributeString("onkeydown", "WebPartMenuKeyboardClick(this, 13, 40, event)");
					this.AddToAttributeString("onclick", SPHttpUtility.NoEncode("OpenWebPartMenu('MSOMenu_SettingsMenu', this);"));
				}
				else
				{
					this.AddToAttributeString("href", "#");
					this.AddToAttributeString("onclick", SPHttpUtility.NoEncode(ToolPane.GetShowToolPaneEventInternal(null, SPWebPartManager.NavigationDisplayMode, PostbackSource.TitlebarShow)));
				}
				output.Write("<a style='cursor:hand' ");
				output.Write(this._attributeString);
				output.Write(">");
				if (spwebPartManager.InDesignMode)
				{
					output.Write("<img align=\"absbottom\" border=0 src=\"");
					output.Write(SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(personalizationMode ? "images/PerUsr.gif" : "images/AllUsr.gif")));
					output.Write("\" alt=\"");
					output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(personalizationMode ? "PersonalView" : "SharedView")));
					output.Write("\" />");
				}
				output.Write(SPHttpUtility.HtmlEncode(this._linkText));
				if (flag)
				{
					output.Write("<img align=\"absbottom\" src=\"");
					output.Write(SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/menudark.gif")));
					output.Write("\" alt=\"");
					output.Write(SPHttpUtility.HtmlEncode(@string));
					output.Write("\" />");
				}
				output.Write("</a>");
			}
		}

		// Token: 0x0601D65F RID: 120415 RVA: 0x00A1C4AF File Offset: 0x00A1A6AF
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			if (this._linkText.Length == 0)
			{
				this._linkText = WebPartPageResource.GetString("ModifySharedPage");
			}
			return "<span><nobr> " + SPHttpUtility.HtmlEncode(this._linkText) + "</nobr></span>";
		}

		// Token: 0x04018A28 RID: 100904
		private string _linkText = string.Empty;

		// Token: 0x04018A29 RID: 100905
		private string _attributeString = string.Empty;
	}
}
