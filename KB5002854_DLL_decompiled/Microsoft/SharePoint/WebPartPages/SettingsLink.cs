using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SettingsLink : Control, IDesignTimeHtmlProvider
{
	private string _linkText = string.Empty;

	private string _attributeString = string.Empty;

	public SettingsLink()
	{
	}

	public SettingsLink(string linkText)
	{
		_linkText = linkText;
	}

	internal void AddToAttributeString(string attribute, string value)
	{
		_attributeString = SPMenuCollection.AddAttributeToString(_attributeString, attribute, value);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (WebPartManager.GetCurrentWebPartManager(Page) is SPWebPartManager { ValidZonesForSettings: not false, DownLevelRender: false } sPWebPartManager)
		{
			StringWriter stringWriter = new StringWriter();
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Span);
			SPMenuCollection.Render(SPMenuCollection.MenuName.Settings, htmlTextWriter, renderPopup: true, sPWebPartManager, null);
			htmlTextWriter.RenderEndTag();
			Page.ClientScript.RegisterStartupScript(typeof(AuthenticationButton), "SettingsLinkDropdownMenu", stringWriter.ToString());
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (!(WebPartManager.GetCurrentWebPartManager(Page) is SPWebPartManager { ValidZonesForSettings: not false } sPWebPartManager))
		{
			return;
		}
		if (sPWebPartManager.BrowserType == BrowserType.Type3)
		{
			if (sPWebPartManager.CanCustomizePages && sPWebPartManager.CanPersonalizeWebParts)
			{
				string valueToEncode = string.Empty;
				string valueToEncode2 = string.Empty;
				string valueToEncode3 = string.Empty;
				if (sPWebPartManager.PersonalizationMode)
				{
					valueToEncode2 = WebPartPageResource.GetString("ChangesForAllUsersTitleBar");
					valueToEncode3 = WebPartPageResource.GetString("ChangesForAllUsersToolTipTitleBar");
					valueToEncode = "javascript:MSOMode_SetMode(true)";
				}
				else if (sPWebPartManager.CustomizationMode)
				{
					valueToEncode2 = WebPartPageResource.GetString("ChangesOnlyForMeTitleBar");
					valueToEncode3 = WebPartPageResource.GetString("ChangesOnlyForMeToolTipTitleBar");
					valueToEncode = "javascript:MSOMode_SetMode(false)";
				}
				output.Write($"<a tabindex='0' title=\"{SPHttpUtility.HtmlEncode(valueToEncode3)}\" href=\"{SPHttpUtility.NoEncode(valueToEncode)}\">{SPHttpUtility.HtmlEncode(valueToEncode2)}</a>");
			}
			return;
		}
		bool flag = !sPWebPartManager.DownLevelRender;
		bool personalizationMode = sPWebPartManager.PersonalizationMode;
		string valueToEncode4 = WebPartPageResource.GetString(personalizationMode ? "ModifyMyPageToolTip" : "ModifySharedPageToolTip");
		if (_linkText.Length == 0)
		{
			_linkText = WebPartPageResource.GetString(personalizationMode ? "ModifyMyPage" : "ModifySharedPage");
		}
		AddToAttributeString("title", SPHttpUtility.HtmlEncode(valueToEncode4));
		AddToAttributeString("tabindex", "0");
		AddToAttributeString("accesskey", SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SettingsAccelerator")));
		AddToAttributeString("id", "ModifyPageLink");
		if (flag)
		{
			AddToAttributeString("onkeydown", "WebPartMenuKeyboardClick(this, 13, 40, event)");
			AddToAttributeString("onclick", SPHttpUtility.NoEncode("OpenWebPartMenu('MSOMenu_SettingsMenu', this);"));
		}
		else
		{
			AddToAttributeString("href", "#");
			AddToAttributeString("onclick", SPHttpUtility.NoEncode(ToolPane.GetShowToolPaneEventInternal(null, SPWebPartManager.NavigationDisplayMode, PostbackSource.TitlebarShow)));
		}
		output.Write("<a style='cursor:hand' ");
		output.Write(_attributeString);
		output.Write(">");
		if (sPWebPartManager.InDesignMode)
		{
			output.Write("<img align=\"absbottom\" border=0 src=\"");
			output.Write(SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(personalizationMode ? "images/PerUsr.gif" : "images/AllUsr.gif")));
			output.Write("\" alt=\"");
			output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(personalizationMode ? "PersonalView" : "SharedView")));
			output.Write("\" />");
		}
		output.Write(SPHttpUtility.HtmlEncode(_linkText));
		if (flag)
		{
			output.Write("<img align=\"absbottom\" src=\"");
			output.Write(SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/menudark.gif")));
			output.Write("\" alt=\"");
			output.Write(SPHttpUtility.HtmlEncode(valueToEncode4));
			output.Write("\" />");
		}
		output.Write("</a>");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		if (_linkText.Length == 0)
		{
			_linkText = WebPartPageResource.GetString("ModifySharedPage");
		}
		return "<span><nobr> " + SPHttpUtility.HtmlEncode(_linkText) + "</nobr></span>";
	}
}
