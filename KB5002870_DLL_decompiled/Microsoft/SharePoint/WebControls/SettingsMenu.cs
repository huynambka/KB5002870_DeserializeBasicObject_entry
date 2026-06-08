using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SettingsMenu : ToolBarMenuButton
{
	public override string Text => SPHttpUtility.NoEncode(SPResource.GetString("ToolBarSettingsMenu"));

	protected override string DefaultTemplateName
	{
		get
		{
			if (List.BaseType == SPBaseType.Survey)
			{
				return "ToolbarSettingsMenuForSurvey";
			}
			return "ToolbarSettingsMenu";
		}
	}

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

	protected override void SetMenuItemProperties()
	{
		base.MenuTemplateControl.LargeIconMode = true;
		SPHttpUtility.UrlKeyValueEncode(base.RenderContext.RootFolderUrl);
		string text = "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncode(SPUtility.GetFullUrl(Web.Site, base.RenderContext.ViewContext.RedirectUrl), allowHashParameter: true));
		string text2 = "&AddToView=" + SPHttpUtility.UrlKeyValueEncode(base.RenderContext.ViewContext.ViewId.ToString());
		MenuItemTemplate menuItem = GetMenuItem("AddColumn");
		if (menuItem != null)
		{
			if (List.HasExternalDataSource)
			{
				menuItem.Visible = false;
			}
			else
			{
				string scriptLiteralToEncode = base.WebLayoutsPath + "fldNew.aspx?List=" + base.ListIdForUrlKeyValue + text + text2;
				scriptLiteralToEncode = SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode);
				if (Web.UIVersion > 3)
				{
					if (List.BaseType == SPBaseType.DocumentLibrary && base.View.BaseViewID != null && base.View.BaseViewID.Equals("3", StringComparison.Ordinal))
					{
						menuItem.ClientOnClickNavigateUrl = scriptLiteralToEncode;
					}
					else
					{
						menuItem.ClientOnClickScript = "javascript:if(typeof(ctx) != 'undefined') CoreInvoke('ShowInPopUI', event, ctx, '" + scriptLiteralToEncode + "'); else CoreInvoke('ShowInPopUI', event, null, '" + scriptLiteralToEncode + "');";
					}
				}
				else
				{
					menuItem.ClientOnClickNavigateUrl = scriptLiteralToEncode;
				}
			}
		}
		menuItem = GetMenuItem("AddQuestions");
		if (menuItem != null)
		{
			string scriptLiteralToEncode = base.WebLayoutsPath + "qstNew.aspx?List=" + base.ListIdForUrlKeyValue + text;
			menuItem.ClientOnClickNavigateUrl = scriptLiteralToEncode;
		}
		menuItem = GetMenuItem("AddView");
		if (menuItem != null)
		{
			string scriptLiteralToEncode = base.WebLayoutsPath + "ViewType.aspx?List=" + base.ListIdForUrlKeyValue + text;
			menuItem.ClientOnClickNavigateUrl = scriptLiteralToEncode;
		}
		menuItem = GetMenuItem("ListSettings");
		if (menuItem != null)
		{
			string scriptLiteralToEncode = ((List.BaseType != SPBaseType.Survey) ? (base.WebLayoutsPath + "listedit.aspx?List=" + base.ListIdForUrlKeyValue) : (base.WebLayoutsPath + "survedit.aspx?List=" + base.ListIdForUrlKeyValue));
			menuItem.ClientOnClickNavigateUrl = scriptLiteralToEncode;
			menuItem.Text = SPUtility.FormatStringWithListType(SPResource.GetString("ToolBarMenuItemSettings"), List, bInLowerCase: false);
			if (string.IsNullOrEmpty(menuItem.Description))
			{
				menuItem.Description = SPUtility.FormatStringWithListType(SPResource.GetString("ToolBarMenuItemSettingsDescription"), List, bInLowerCase: true);
			}
		}
		base.MenuControl.ID = "ListSettingsMenu";
		base.MenuControl.UseShortId = true;
	}
}
