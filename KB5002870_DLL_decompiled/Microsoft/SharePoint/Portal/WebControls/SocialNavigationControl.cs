using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(DesignTimeHtmlProviderDesigner))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SocialNavigationControl : UserControl, INamingContainer
{
	private int m_CompatibilityLevel = 14;

	private int m_MySiteHostCompatibilityLevel = 15;

	private string MySiteHostURL { get; set; }

	private string ProfileURL { get; set; }

	private string MyAlertsURL { get; set; }

	private string MyLanguageAndRegionURL { get; set; }

	private string MyProfileSettingsURL { get; set; }

	private int CompatibilityLevel
	{
		get
		{
			return m_CompatibilityLevel;
		}
		set
		{
			m_CompatibilityLevel = value;
		}
	}

	private int MySiteHostCompatibilityLevel => m_MySiteHostCompatibilityLevel;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (SocialControlHelper.IsDeprecateTagsAndNotesUIOn)
		{
			Visible = false;
		}
		else if (SocialControlHelper.CheckUserAccess)
		{
			SocialControlHelper.EnsureProfileUrlsCached();
			ProfileURL = SocialControlHelper.ProfileURL;
			MySiteHostURL = SocialControlHelper.MySiteHostURL;
			MyAlertsURL = SocialControlHelper.MyAlertsURL;
			MyLanguageAndRegionURL = SocialControlHelper.MyLanguageAndRegionURL;
			MyProfileSettingsURL = SocialControlHelper.MyProfileSettingsURL;
			SPSite site = SPContext.Current.Site;
			if (site != null)
			{
				CompatibilityLevel = site.CompatibilityLevel;
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		EnsureChildControls();
		if (!string.IsNullOrEmpty(ProfileURL) || !string.IsNullOrEmpty(MySiteHostURL))
		{
			SetMyProfileMenuJavascript();
		}
	}

	private void SetMyProfileMenuJavascript()
	{
		DebugStringBuilder debugStringBuilder = new DebugStringBuilder();
		string text = ClientID + "_insertMyProfileMenu";
		if (CompatibilityLevel < 15)
		{
			debugStringBuilder.AppendLine("function " + text + "() {");
			debugStringBuilder.AppendLine("    var menus = document.getElementsByTagName('menu');");
			debugStringBuilder.AppendLine("    if (menus == null)  return;");
			debugStringBuilder.AppendLine("    var menu = null;");
			debugStringBuilder.AppendLine("    for (var i=0, len=menus.length; i<len; i++) {");
			debugStringBuilder.AppendLine("        if (menus[i].id.lastIndexOf('PersonalActionMenu') != -1) {");
			debugStringBuilder.AppendLine("            menu = menus[i]; break;");
			debugStringBuilder.AppendLine("        }");
			debugStringBuilder.AppendLine("    }");
			debugStringBuilder.AppendLine("    if (menu == null)   return;");
			bool flag = false;
			bool flag2 = false;
			if (!string.IsNullOrEmpty(ProfileURL))
			{
				flag = true;
				debugStringBuilder.AppendLine("    var elm = document.createElement('ie:menuitem');");
				debugStringBuilder.AppendLine("    elm.setAttribute('menugroupid', '50');");
				debugStringBuilder.AppendLine("    elm.setAttribute('description', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7775)) + "');");
				debugStringBuilder.AppendLine("    elm.setAttribute('text', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7773)) + "');");
				debugStringBuilder.AppendLine("    elm.setAttribute('onmenuclick', 'STSNavigate2(event,\\'" + SPHttpUtility.EcmaScriptStringLiteralEncode(ProfileURL) + "\\')');");
				debugStringBuilder.AppendLine("    elm.setAttribute('id', 'ID_MySiteLinksMenu');");
			}
			if (!string.IsNullOrEmpty(MySiteHostURL))
			{
				flag2 = true;
				debugStringBuilder.AppendLine("    var elm2 = document.createElement('ie:menuitem');");
				debugStringBuilder.AppendLine("    elm2.setAttribute('menugroupid', '50');");
				debugStringBuilder.AppendLine("    elm2.setAttribute('description', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)1736)) + "');");
				debugStringBuilder.AppendLine("    elm2.setAttribute('text', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)1735)) + "');");
				debugStringBuilder.AppendLine("    elm2.setAttribute('onmenuclick', 'STSNavigate2(event,\\'" + SPHttpUtility.EcmaScriptStringLiteralEncode(MySiteHostURL) + "\\')');");
				debugStringBuilder.AppendLine("    elm2.setAttribute('id', 'ID_MySiteMenu');");
			}
			debugStringBuilder.AppendLine("    var sep = null;");
			debugStringBuilder.AppendLine("    for (var i=0, len=menu.childNodes.length; i<len; i++) {");
			debugStringBuilder.AppendLine("        if (menu.childNodes[i].id == undefined || menu.childNodes[i].id == '') {");
			debugStringBuilder.AppendLine("            sep = menu.childNodes[i]; break;");
			debugStringBuilder.AppendLine("        }");
			debugStringBuilder.AppendLine("    }");
			if (flag)
			{
				debugStringBuilder.AppendLine("    if (sep != null)");
				debugStringBuilder.AppendLine("        menu.insertBefore(sep.cloneNode(true), menu.firstChild);");
				debugStringBuilder.AppendLine("    menu.insertBefore(elm, menu.firstChild);");
			}
			if (flag2)
			{
				debugStringBuilder.AppendLine("    if (sep != null)");
				debugStringBuilder.AppendLine("        menu.insertBefore(sep.cloneNode(true), menu.firstChild);");
				debugStringBuilder.AppendLine("    menu.insertBefore(elm2, menu.firstChild);");
			}
			debugStringBuilder.AppendLine("};");
		}
		else
		{
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = string.Empty;
			string text5 = string.Empty;
			string text6 = string.Empty;
			bool flag3 = MySiteHostCompatibilityLevel >= 15;
			bool flag4 = !string.IsNullOrEmpty(ProfileURL) && !string.IsNullOrEmpty(MyLanguageAndRegionURL) && !SocialControlHelper.IsUserSettingsProviderAvailable;
			if (flag3)
			{
				text2 = MyProfileSettingsURL;
				text3 = (SocialControlHelper.IsUserSettingsProviderAvailable ? StringResourceManager.GetString((LocStringId)1738) : StringResourceManager.GetString((LocStringId)1737));
				if (flag4)
				{
					text4 = MyLanguageAndRegionURL;
					text5 = StringResourceManager.GetString((LocStringId)1742);
					text6 = StringResourceManager.GetString((LocStringId)1741);
				}
			}
			debugStringBuilder.AppendLine("function " + text + "() {");
			debugStringBuilder.AppendLine("    SP.SOD.executeFunc('socialdata.js', 'InsertMyProfileMenu', function() {");
			debugStringBuilder.AppendLine("        InsertMyProfileMenu('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ProfileURL) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7775)) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7774)) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text5) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text6) + "', " + flag3.ToString().ToLowerInvariant() + ", " + flag4.ToString().ToLowerInvariant() + ");");
			debugStringBuilder.AppendLine("    });");
			debugStringBuilder.AppendLine("}");
		}
		debugStringBuilder.AppendLine("if (typeof(_spBodyOnLoadFunctionNames) != 'undefined' && _spBodyOnLoadFunctionNames != null) { _spBodyOnLoadFunctionNames.push('" + text + "'); }");
		SPPageContentManager.RegisterStartupScript(Page, GetType(), text, debugStringBuilder.ToString());
	}

	protected override object SaveViewState()
	{
		object obj = base.SaveViewState();
		return new object[6] { obj, ProfileURL, MySiteHostURL, MyAlertsURL, MyLanguageAndRegionURL, MyProfileSettingsURL };
	}

	protected override void LoadViewState(object savedState)
	{
		if (savedState != null)
		{
			object[] array = (object[])savedState;
			if (array[0] != null)
			{
				base.LoadViewState(array[0]);
			}
			if (array[1] != null)
			{
				ProfileURL = (string)array[1];
			}
			if (array[2] != null)
			{
				MySiteHostURL = (string)array[2];
			}
			if (array[3] != null)
			{
				MyAlertsURL = (string)array[3];
			}
			if (array[4] != null)
			{
				MyLanguageAndRegionURL = (string)array[4];
			}
			if (array[5] != null)
			{
				MyProfileSettingsURL = (string)array[5];
			}
		}
	}
}
