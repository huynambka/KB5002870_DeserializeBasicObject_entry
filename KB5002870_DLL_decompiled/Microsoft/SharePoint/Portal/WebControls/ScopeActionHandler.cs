using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The ScopeActionHandler class is no longer supported and will be removed in a future release.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ScopeActionHandler : Control, IPostBackEventHandler
{
	public const string EditText = "edit";

	public const string MakeCopyText = "makecopy";

	public const string DeleteText = "delete";

	internal const string ScopeIDParam = "scope";

	private ScopesManager scopesManager;

	private SearchServiceApplication searchApp;

	private bool bSiteAdmin;

	internal ScopeActionHandler(ScopesManager scopesManager, SearchServiceApplication searchApp)
	{
		this.scopesManager = scopesManager;
		this.searchApp = searchApp;
		bSiteAdmin = (SPPersistedObject)null == (SPPersistedObject)(object)this.searchApp;
	}

	public void HookUpMenuItemToAction(HtmlMenuItem menuItem, string action)
	{
		string text = action + ";scope";
		if (action.Equals("edit", StringComparison.OrdinalIgnoreCase) || action.Equals("makecopy", StringComparison.OrdinalIgnoreCase))
		{
			menuItem.ScriptFunc = "PerformAction('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "')";
		}
		else if (action.Equals("delete", StringComparison.OrdinalIgnoreCase))
		{
			menuItem.ScriptFunc = "ConfirmDelete('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "')";
		}
		menuItem.ScriptFuncReplaceMode = true;
		menuItem.Parameters = "scope";
	}

	protected override void OnPreRender(EventArgs e)
	{
		string key = "ScopeActionHandler.DeletePrompt";
		if (!Page.ClientScript.IsClientScriptBlockRegistered(key))
		{
			string postBackEventReference = Page.ClientScript.GetPostBackEventReference(this, "%1");
			string text = StringResourceManager.GetString(LocStringId.Scopes_DeletePrompt_Text);
			string script = "\r\n                        <script language=\"javascript\">\r\n                            function PerformAction(arguments)\r\n                            {\r\n                                " + postBackEventReference.Replace("'%1'", "arguments") + ";\r\n                            }\r\n \r\n                            function ConfirmDelete(strArguments)\r\n                            {\r\n                                if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "'))\r\n                                {\r\n                                    " + postBackEventReference.Replace("'%1'", "strArguments") + ";\r\n                                }\r\n                            }\r\n                        </script>";
			Page.ClientScript.RegisterClientScriptBlock(GetType(), key, script);
		}
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		int num = eventArgument.IndexOf(";");
		if (-1 == num)
		{
			return;
		}
		string text = eventArgument.Substring(0, num);
		int num2 = int.Parse(eventArgument.Substring(num + 1), CultureInfo.InvariantCulture);
		using (PortalApplication.BeginSecurityContext())
		{
			if (text.Equals("edit", StringComparison.OrdinalIgnoreCase))
			{
				if ((SPPersistedObject)null == (SPPersistedObject)(object)searchApp)
				{
					SPUtility.Redirect("viewscopesettings.aspx?scope=" + num2, (SPRedirectFlags)5, HttpContext.Current);
				}
				else
				{
					SPUtility.Redirect(SearchApplicationAdminPageBase.FormatPageUrl("viewscopesettings.aspx?scope=" + num2, (IBackupRestore)(object)searchApp), (SPRedirectFlags)65, HttpContext.Current);
				}
				return;
			}
			if (text.Equals("makecopy", StringComparison.OrdinalIgnoreCase))
			{
				MakeCopy(scopesManager.AllScopes[num2]);
			}
			else if (text.Equals("delete", StringComparison.OrdinalIgnoreCase))
			{
				Scope scope = scopesManager.AllScopes[num2];
				scope.Delete();
			}
			SPUtility.Redirect(SPUtility.OriginalServerRelativeRequestUrl, (SPRedirectFlags)64, HttpContext.Current);
		}
	}

	private void MakeCopy(Scope scope)
	{
		SPSite val = (bSiteAdmin ? SPContext.Current.Site : null);
		Scope scope2 = null;
		int num = 1;
		string text = scope.Name;
		string text2 = StringResourceManager.GetString(LocStringId.ViewScopes_MakeCopy_Prefix_Text);
		string text3 = StringResourceManager.GetString(LocStringId.ViewScopes_MakeCopy_Suffix_Text);
		string text4 = string.Empty;
		while (true)
		{
			int num2 = text2.Length + text4.Length + text3.Length;
			if (num2 + text.Length > ScopesManager.MaxCharactersInName)
			{
				text = text.Substring(0, ScopesManager.MaxCharactersInName - num2);
			}
			try
			{
				scope2 = scopesManager.AllScopes.Create(text2 + text4 + text3 + text, scope.Description, (val != null) ? new Uri(val.Url) : null, scope.DisplayInAdminUI, scope.AlternateResultsPage, scope.CompilationType, scope.Filter);
			}
			catch (ArgumentException)
			{
				goto IL_00cb;
			}
			break;
			IL_00cb:
			num++;
			text4 = "(" + num + ") ";
		}
		foreach (ScopeRule rule in scope.Rules)
		{
			switch (rule.RuleType)
			{
			case ScopeRuleType.AllContent:
				scope2.Rules.CreateAllContentRule();
				break;
			case ScopeRuleType.Url:
			{
				UrlScopeRule urlScopeRule = rule as UrlScopeRule;
				scope2.Rules.CreateUrlRule(urlScopeRule.FilterBehavior, urlScopeRule.UrlRuleType, urlScopeRule.MatchingString);
				break;
			}
			case ScopeRuleType.PropertyQuery:
			{
				PropertyQueryScopeRule propertyQueryScopeRule = rule as PropertyQueryScopeRule;
				scope2.Rules.CreatePropertyQueryRule(propertyQueryScopeRule.FilterBehavior, propertyQueryScopeRule.Property, propertyQueryScopeRule.Value);
				break;
			}
			}
		}
	}
}
