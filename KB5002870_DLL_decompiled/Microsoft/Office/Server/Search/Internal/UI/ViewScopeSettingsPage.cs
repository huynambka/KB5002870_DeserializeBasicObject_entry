using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ViewScopeSettingsPage : ScopesPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected PageLevelError pageLevelError;

	protected ControlPanelSections controlPanelSections;

	protected ControlPanelStatusRow titleStatusRow;

	protected ControlPanelStatusRow descriptionStatusRow;

	protected ControlPanelStatusRow updateStatusStatusRow;

	protected ControlPanelStatusRow targetResultsPageStatusRow;

	protected ControlPanelHyperLink changeScopeSettingsLink;

	protected Literal rulesTable;

	protected ControlPanelHyperLink newRuleLink;

	protected ControlPanelLinkButton deleteAllRulesButton;

	protected BreadcrumbSection breadcrumbs;

	private Scope scope;

	private bool fSiteSettingsUpgraded;

	private void Page_Load(object sender, EventArgs e)
	{
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SiteSettings siteSettings = new SiteSettings(SPContext.Current.Site);
			if (siteSettings.GetUpgradeStatus() == SiteSettingsUpgradeStatus.UpgradeComplete)
			{
				fSiteSettingsUpgraded = true;
			}
			string text = ((Page)(object)this).Request.QueryString["scope"];
			if (text == null)
			{
				DisplayError(ScopesUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scope_Error_ScopeNotFound_FormatText, text), canRetry: false);
				return;
			}
			try
			{
				int id = int.Parse(text, NumberFormatInfo.CurrentInfo);
				scope = base.ScopesManager.AllScopes[id];
				if (scope == null || !scope.DisplayInAdminUI || (scope.IsShared && ((UnsecuredLayoutsPageBase)this).Web.WebTemplateId != 3))
				{
					DisplayError(ScopesUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scope_Error_ScopeNotFound_FormatText, text), canRetry: false);
					return;
				}
			}
			catch (KeyNotFoundException)
			{
				DisplayError(ScopesUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scope_Error_ScopeNotFound_FormatText, text), canRetry: false);
				return;
			}
			((HyperLinkLoc)changeScopeSettingsLink).NavigateUrl = "scope.aspx?scope=" + scope.ID;
			((HyperLinkLoc)newRuleLink).NavigateUrl = "matchingrule.aspx?scope=" + scope.ID;
			if (fSiteSettingsUpgraded)
			{
				((Control)(object)changeScopeSettingsLink).Visible = false;
				((Control)(object)newRuleLink).Visible = false;
			}
			string text2 = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopeSettings_PageTitle_Text));
			pageTitle.Text = text2;
			pageHeader.Text = text2;
			titleStatusRow.Value1 = scope.Name;
			descriptionStatusRow.Value1 = scope.Description;
			ScopeCompilationState compilationState = scope.CompilationState;
			updateStatusStatusRow.Value1 = ScopesUtilities.FriendlyScopeCompilationState(scope, base.ScopesManager, bPlainText: true, fSiteSettingsUpgraded, null);
			if (compilationState == ScopeCompilationState.Empty || ScopeCompilationState.Invalid == compilationState)
			{
				updateStatusStatusRow.Value1NavigateUrl = "matchingrule.aspx?scope=" + scope.ID;
			}
			string text3;
			if (string.IsNullOrEmpty(scope.AlternateResultsPage))
			{
				text3 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Filters_EmptyValueLabel);
			}
			else
			{
				string url = SPContext.Current.Site.Url;
				string text4 = (string)SPContext.Current.Site.RootWeb.AllProperties["SRCH_ENH_FTR_URL"];
				if (!SPUrlUtility.IsUrlFull(scope.AlternateResultsPage) && !string.IsNullOrEmpty(text4))
				{
					url = StringUtils.ConcatUrls(url, text4);
					text3 = StringUtils.ConcatUrls(url, scope.AlternateResultsPage);
				}
				else
				{
					text3 = scope.AlternateResultsPage;
				}
				if (SPUrlUtility.IsUrlFull(text3))
				{
					text3 = SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(new Uri(text3), (SPUrlZone?)ServerApplication.CurrentUrlZone).ToString();
				}
			}
			targetResultsPageStatusRow.Value1 = text3;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<tr><td>&nbsp;</td><td colspan=4><table colspan=4 width=\"100%\">");
			stringBuilder.Append("<tr><td valign=\"top\" class=\"ms-propertysheet\"><b>");
			stringBuilder.Append(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopeSettings_RuleTable_RuleColumn_Title));
			stringBuilder.Append("</b></td><td valign=\"top\" class=\"ms-propertysheet\"><b>");
			stringBuilder.Append(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopeSettings_RuleTable_BehaviorColumn_Title));
			stringBuilder.Append("</b></td><td valign=\"top\" class=\"ms-propertysheet\"><b>");
			stringBuilder.Append(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopeSettings_RuleTable_ItemCountColumn_Title));
			stringBuilder.Append("</b> ");
			stringBuilder.Append(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopeSettings_RuleTable_Approximate_Text));
			stringBuilder.Append("</td></tr>");
			bool flag = false;
			int num = 0;
			foreach (ScopeRule rule in scope.Rules)
			{
				flag = true;
				stringBuilder.Append("<tr><td valign=\"top\" class=\"ms-propertysheet\">");
				bool flag2 = false;
				PropertyQueryScopeRule propertyQueryScopeRule = rule as PropertyQueryScopeRule;
				if (propertyQueryScopeRule != null && propertyQueryScopeRule.Property.Pid == 315)
				{
					flag2 = true;
				}
				string value = string.Empty;
				switch (rule.RuleType)
				{
				case ScopeRuleType.AllContent:
					value = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ScopeRule_RuleType_AllContent_Text);
					break;
				case ScopeRuleType.Url:
				{
					UrlScopeRule urlScopeRule = rule as UrlScopeRule;
					switch (urlScopeRule.UrlRuleType)
					{
					case UrlScopeRuleType.Folder:
						value = string.Format(CultureInfo.InvariantCulture, "{0} = {1}", new object[2]
						{
							Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopeSettings_RuleTable_Folder_Text),
							SPHttpUtility.HtmlEncode(urlScopeRule.MatchingString)
						});
						break;
					case UrlScopeRuleType.HostName:
						value = string.Format(CultureInfo.InvariantCulture, "{0} = {1}", new object[2]
						{
							Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopeSettings_RuleTable_HostName_Text),
							SPHttpUtility.HtmlEncode(urlScopeRule.MatchingString)
						});
						break;
					case UrlScopeRuleType.Domain:
						value = string.Format(CultureInfo.InvariantCulture, "{0} = {1}", new object[2]
						{
							Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopeSettings_RuleTable_Domain_Text),
							SPHttpUtility.HtmlEncode(urlScopeRule.MatchingString)
						});
						break;
					}
					break;
				}
				case ScopeRuleType.PropertyQuery:
					value = string.Format(CultureInfo.InvariantCulture, "{0} = {1}", new object[2]
					{
						propertyQueryScopeRule.Property.Name,
						SPHttpUtility.HtmlEncode(propertyQueryScopeRule.Value)
					});
					break;
				}
				if (!flag2)
				{
					stringBuilder.Append("<a id=\"rule_");
					stringBuilder.Append(num);
					stringBuilder.Append('_');
					switch (rule.FilterBehavior)
					{
					case ScopeRuleFilterBehavior.Include:
						stringBuilder.Append('i');
						break;
					case ScopeRuleFilterBehavior.Require:
						stringBuilder.Append('r');
						break;
					case ScopeRuleFilterBehavior.Exclude:
						stringBuilder.Append('e');
						break;
					}
					stringBuilder.Append('_');
					switch (rule.RuleType)
					{
					case ScopeRuleType.AllContent:
						stringBuilder.Append("ac");
						break;
					case ScopeRuleType.Url:
						stringBuilder.Append("wa");
						break;
					case ScopeRuleType.PropertyQuery:
						stringBuilder.Append("pq");
						break;
					}
					stringBuilder.Append("\" title=\"");
					stringBuilder.Append(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopeSettings_RuleTable_RuleColumn_Title));
					stringBuilder.Append(": ");
					stringBuilder.Append(value);
					stringBuilder.Append("\" href=\"matchingrule.aspx?scope=");
					stringBuilder.Append(scope.ID);
					stringBuilder.Append("&rule=" + rule.ID + "\">");
				}
				stringBuilder.Append(value);
				if (!flag2)
				{
					stringBuilder.Append("</a>");
				}
				stringBuilder.Append("</td>");
				stringBuilder.Append("<td valign=\"top\" class=\"ms-propertysheet\">");
				stringBuilder.Append(ScopesUtilities.FriendlyFilterBehavior(rule.FilterBehavior));
				stringBuilder.Append("</td>");
				stringBuilder.Append("<td valign=\"top\" class=\"ms-propertysheet\">");
				switch (rule.RuleType)
				{
				case ScopeRuleType.AllContent:
					stringBuilder.Append(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopeSettings_RuleTable_AllItems_Text));
					break;
				case ScopeRuleType.Url:
				case ScopeRuleType.PropertyQuery:
				{
					string value2;
					try
					{
						value2 = rule.Count.ToString(NumberFormatInfo.CurrentInfo);
					}
					catch (Exception)
					{
						value2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopeSettings_RuleTable_Error_Text);
					}
					stringBuilder.Append(value2);
					break;
				}
				}
				stringBuilder.Append("</td></tr>");
				num++;
			}
			if (flag)
			{
				stringBuilder.Append("<tr><td colspan=2></td><td valign=\"top\" align=\"right\" class=\"ms-propertysheet\"><b>");
				stringBuilder.Append(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopeSettings_RuleTable_Total_Text));
				stringBuilder.Append(" ");
				compilationState = scope.CompilationState;
				string value2;
				if (compilationState == ScopeCompilationState.Empty || ScopeCompilationState.Invalid == compilationState)
				{
					value2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopeSettings_RuleTable_Empty_Text);
				}
				else if (ScopeCompilationState.NeedsCompile == compilationState)
				{
					value2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopeSettings_RuleTable_NotYetCompiled_Text);
				}
				else
				{
					try
					{
						value2 = scope.Count.ToString(NumberFormatInfo.CurrentInfo);
					}
					catch (Exception)
					{
						value2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopeSettings_RuleTable_Error_Text);
					}
				}
				stringBuilder.Append(value2);
				stringBuilder.Append("</b></td></tr>");
			}
			stringBuilder.Append("</table></td></tr>");
			stringBuilder.Append("<tr><td height=10>&nbsp;</td></tr>");
			rulesTable.Text = stringBuilder.ToString();
			CreateClientScript();
			AddBreadcrumbs(breadcrumbs, ScopesPageType.ViewScopeSettings, 0);
			((WebControl)(object)deleteAllRulesButton).Enabled = false;
			if (flag)
			{
				((WebControl)(object)deleteAllRulesButton).Enabled = true;
				((LinkButtonLoc)deleteAllRulesButton).ClientOnClickScript = "javascript: return ConfirmDeleteAllRules()";
				((LinkButton)(object)deleteAllRulesButton).Click += DeleteAllRulesButtonClick;
			}
			if (fSiteSettingsUpgraded)
			{
				((Control)(object)deleteAllRulesButton).Visible = false;
			}
		}
		catch (UnauthorizedAccessException ex4)
		{
			SPUtility.HandleAccessDenied((Exception)ex4);
		}
	}

	private void CreateClientScript()
	{
		Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_DeletePrompt_Text);
		string text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopeSettings_DeleteRulesPrompt_Text);
		string script = "\r\n            <script defer language=\"javascript\">\r\n                function ConfirmDeleteAllRules()\r\n                {\r\n                    if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "'))\r\n                    {\r\n                        return true;\r\n                    }\r\n                    return false;\r\n                }\r\n            </script>";
		((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "__ConfirmDelete__", script);
	}

	private void DisplayError(string message, bool canRetry)
	{
		pageLevelError.ErrorText = message;
		if (!canRetry)
		{
			((WebControl)(object)changeScopeSettingsLink).Enabled = false;
			((WebControl)(object)newRuleLink).Enabled = false;
			((WebControl)(object)deleteAllRulesButton).Enabled = false;
		}
	}

	private void DeleteAllRulesButtonClick(object sender, EventArgs e)
	{
		List<ScopeRule> list = new List<ScopeRule>();
		foreach (ScopeRule rule in scope.Rules)
		{
			list.Add(rule);
		}
		foreach (ScopeRule item in list)
		{
			item.Delete();
		}
		SPUtility.Redirect("ViewScopeSettings.aspx", (SPRedirectFlags)1, HttpContext.Current, ((Page)(object)this).Request.Url.Query.TrimStart('?'));
	}
}
