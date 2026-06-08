using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

internal class ScopesUtilities
{
	internal const int GlobalQueryExclusionID = 3;

	internal static string Title = "Title";

	internal static string EditTitle = "EditTitle";

	internal static string UpdateStatus = "UpdateStatus";

	internal static string Count = "Count";

	internal static string GroupField = "GroupField";

	internal static string ScopeID = "ScopeID";

	internal static string DisabledMenuItems = "DisabledMenuItems";

	internal static string GroupID = "GroupID";

	internal static string SharedScope = "SharedScope";

	private static string MakeCopyText = "makecopy";

	private static string DeleteText = "delete";

	internal static string FriendlyTimeSpan(TimeSpan span, bool includeIn)
	{
		StringBuilder stringBuilder = new StringBuilder(includeIn ? Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyTime_In_Text) : "");
		span += new TimeSpan(0, 0, 1);
		if ((int)span.TotalSeconds <= 1)
		{
			stringBuilder.Append(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyTime_OneSecond_Text));
		}
		else if ((int)span.TotalSeconds < 60)
		{
			stringBuilder.AppendFormat(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyTime_Seconds_FormatText), (int)span.TotalSeconds);
		}
		else if ((int)span.TotalMinutes == 1)
		{
			stringBuilder.Append(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyTime_OneMinute_Text));
		}
		else if ((int)span.TotalMinutes < 60)
		{
			stringBuilder.AppendFormat(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyTime_Minutes_FormatText), span.Minutes);
		}
		else if ((int)span.TotalHours == 1)
		{
			stringBuilder.Append(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyTime_OneHour_Text));
		}
		else if ((int)span.TotalHours < 24)
		{
			stringBuilder.AppendFormat(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyTime_HoursMinutes_FormatText), span.Hours, span.Minutes);
		}
		else if ((int)span.TotalDays == 1)
		{
			stringBuilder.AppendFormat(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyTime_OneDay_Text), (int)span.TotalDays);
		}
		else
		{
			stringBuilder.AppendFormat(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyTime_Days_FormatText), (int)span.TotalDays);
		}
		return stringBuilder.ToString();
	}

	internal static string FriendlyScopeCompilationState(Scope scope, ScopesManager scopes, bool bPlainText, bool fUpgradedSite, SearchServiceApplication searchApp)
	{
		switch (scope.CompilationState)
		{
		case ScopeCompilationState.Empty:
		case ScopeCompilationState.Invalid:
		{
			if (bPlainText)
			{
				string text = string.Empty;
				if (!fUpgradedSite)
				{
					text = " - " + Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyCompilationState_AddRules_Text);
				}
				return StringResourceManager.GetString(LocStringId.ScopesCompilationStateEmpty) + text;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringResourceManager.GetString(LocStringId.ScopesCompilationStateEmpty));
			if (!fUpgradedSite)
			{
				stringBuilder.Append(" - <a href=\"");
				stringBuilder.Append(((SPPersistedObject)(object)searchApp != (SPPersistedObject)null) ? (SearchApplicationAdminPageBase.FormatPageUrl("matchingrule.aspx", (IBackupRestore)(object)searchApp) + "&scope=" + scope.ID) : ("matchingrule.aspx?scope=" + scope.ID));
				stringBuilder.Append("\">");
				stringBuilder.Append(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyCompilationState_AddRules_Text));
				stringBuilder.Append("</a>");
			}
			return stringBuilder.ToString();
		}
		case ScopeCompilationState.QueryExpanded:
		case ScopeCompilationState.Compiled:
			return Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyCompilationState_Ready_Text);
		case ScopeCompilationState.NeedsCompile:
			if (scopes.CompilationScheduleType == ScopesCompilationScheduleType.None)
			{
				return Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyCompilationState_NeedsCompile_Text);
			}
			return FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyCompilationState_NeedsCompile_FormatText, FriendlyTimeSpan(scopes.NextCompilationTime.ToLocalTime() - DateTime.Now, includeIn: true));
		case ScopeCompilationState.NeedsRecompile:
			if (scopes.CompilationScheduleType == ScopesCompilationScheduleType.None)
			{
				return Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyCompilationState_NeedsRecompile_Text);
			}
			return FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyCompilationState_NeedsRecompile_FormatText, FriendlyTimeSpan(scopes.NextCompilationTime - DateTime.UtcNow, includeIn: true));
		default:
			return string.Empty;
		}
	}

	internal static string FriendlyFilterBehavior(ScopeRuleFilterBehavior behavior)
	{
		return behavior switch
		{
			ScopeRuleFilterBehavior.Include => Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyFilterBehavior_Include_Text), 
			ScopeRuleFilterBehavior.Require => Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyFilterBehavior_Require_Text), 
			ScopeRuleFilterBehavior.Exclude => Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_FriendlyFilterBehavior_Exclude_Text), 
			_ => string.Empty, 
		};
	}

	internal static string FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId locIdString, object insert1)
	{
		return string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(locIdString), new object[1] { insert1 });
	}

	internal static string FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId locIdString, object insert1, object insert2)
	{
		return string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(locIdString), new object[2] { insert1, insert2 });
	}

	internal static string FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId locIdString, object insert1, object insert2, object insert3)
	{
		return string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(locIdString), new object[3] { insert1, insert2, insert3 });
	}

	internal static string ComputeUiErrorMessage(Microsoft.SharePoint.Portal.WebControls.LocStringId baseMessageLocId, Exception ex)
	{
		string result;
		if (SearchAdminUtils.ClassifyException<SqlException>(ex))
		{
			result = FormatString(baseMessageLocId, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ProfileAdmin_GeneralError_Text));
			ULS.SendExceptionTag(1679459u, ULSCat.msoulscat_SEARCH_Admin, ex, "Scopes Admin Error: {0}", ex.ToString());
		}
		else if (SearchAdminUtils.ClassifyException<ArgumentException>(ex))
		{
			result = FormatString(baseMessageLocId, ex.Message);
		}
		else
		{
			result = FormatString(baseMessageLocId, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddFederatedLocation_GenericError_Text));
			ULS.SendExceptionTag(1679488u, ULSCat.msoulscat_SEARCH_Admin, ex, "Scopes Admin Error: {0}", ex.ToString());
		}
		return result;
	}

	internal static string GetDisplayGroupHtmlIDSuffix(int id, ScopeDisplayGroup group)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('_');
		stringBuilder.Append(id);
		if (string.Equals(group.Name, StringResourceManager.GetString(LocStringId.ScopeDisplayGroup_SearchDropdown_Name), StringComparison.CurrentCulture))
		{
			stringBuilder.Append("_sd");
		}
		if (string.Equals(group.Name, StringResourceManager.GetString(LocStringId.ScopeDisplayGroup_AdvancedSearch_Name), StringComparison.CurrentCulture))
		{
			stringBuilder.Append("_as");
		}
		return stringBuilder.ToString();
	}

	internal static DataTable CreateScopesDataTable(bool bSiteAdmin)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn(Title));
		dataTable.Columns.Add(new DataColumn(EditTitle));
		dataTable.Columns.Add(new DataColumn(UpdateStatus));
		dataTable.Columns.Add(new DataColumn(Count));
		dataTable.Columns.Add(new DataColumn(GroupField));
		dataTable.Columns.Add(new DataColumn(ScopeID));
		dataTable.Columns.Add(new DataColumn(DisabledMenuItems));
		dataTable.Columns.Add(new DataColumn(SharedScope));
		return dataTable;
	}

	internal static void GetListScopes(DataTable listScopes, ScopesManager scopesManager, SearchServiceApplication searchApplication)
	{
		string format = StringResourceManager.GetString(LocStringId.ViewScopes_SharedColumn_Title);
		string format2 = StringResourceManager.GetString(LocStringId.ViewScopes_ConsumerColumn_Title);
		int num = 0;
		IEnumerable sharedScopes = scopesManager.GetSharedScopes();
		foreach (Scope item in sharedScopes)
		{
			if (item.DisplayInAdminUI)
			{
				num++;
			}
		}
		foreach (Scope item2 in sharedScopes)
		{
			if (item2.DisplayInAdminUI)
			{
				AddRow(item2, ref listScopes, bSiteAdmin: false, fSiteSettingsUpgraded: true, string.Format(CultureInfo.InvariantCulture, format, new object[1] { num }), scopesManager, searchApplication);
			}
		}
		foreach (Consumer consumer in scopesManager.Consumers)
		{
			if ("shared" == consumer.Name)
			{
				continue;
			}
			try
			{
				num = 0;
				IEnumerable scopesForSite = scopesManager.GetScopesForSite(consumer.Url);
				foreach (Scope item3 in scopesForSite)
				{
					if (item3.DisplayInAdminUI)
					{
						num++;
					}
				}
				foreach (Scope item4 in scopesForSite)
				{
					if (item4.DisplayInAdminUI)
					{
						AddRow(item4, ref listScopes, bSiteAdmin: false, fSiteSettingsUpgraded: true, string.Format(CultureInfo.InvariantCulture, format2, new object[2]
						{
							consumer.Url.ToString(),
							num
						}), scopesManager, searchApplication);
					}
				}
			}
			catch (DeletedConcurrencyException)
			{
			}
		}
	}

	internal static void GetListSiteAdminScopes(DataTable listScopes, ScopesManager scopesManager, bool fSiteSettingsUpgraded)
	{
		string format = StringResourceManager.GetString(LocStringId.ViewScopes_ConsumerColumn_Title);
		string format2 = StringResourceManager.GetString(LocStringId.ViewScopes_ScopesByDG_UnusedScopes);
		Uri siteUrl = new Uri(SPContext.Current.Site.Url);
		int num = 0;
		foreach (ScopeDisplayGroup item in scopesManager.GetDisplayGroupsForSite(siteUrl))
		{
			if (!item.DisplayInAdminUI)
			{
				continue;
			}
			num = 0;
			foreach (Scope item2 in item)
			{
				if (item2.DisplayInAdminUI)
				{
					num++;
				}
			}
			foreach (Scope item3 in item)
			{
				if (item3.DisplayInAdminUI)
				{
					AddRow(item3, ref listScopes, bSiteAdmin: true, fSiteSettingsUpgraded, string.Format(CultureInfo.InvariantCulture, format, new object[2] { item.Name, num }), scopesManager, null);
				}
			}
		}
		num = 0;
		foreach (Scope item4 in scopesManager.GetUnusedScopesForSite(siteUrl))
		{
			if (item4.DisplayInAdminUI)
			{
				num++;
			}
		}
		foreach (Scope item5 in scopesManager.GetUnusedScopesForSite(siteUrl))
		{
			if (item5.DisplayInAdminUI)
			{
				AddRow(item5, ref listScopes, bSiteAdmin: true, fSiteSettingsUpgraded, string.Format(CultureInfo.InvariantCulture, format2, new object[1] { num }), scopesManager, null);
			}
		}
	}

	internal static void AddRow(Scope scope, ref DataTable table, bool bSiteAdmin, bool fSiteSettingsUpgraded, string groupString, ScopesManager scopesManager, SearchServiceApplication searchApplication)
	{
		bool bPlainText = (scope.IsShared && bSiteAdmin) || (!scope.IsShared && !bSiteAdmin);
		DataRow dataRow = table.NewRow();
		dataRow[GroupField] = groupString;
		dataRow[Title] = scope.Name;
		dataRow[UpdateStatus] = FriendlyScopeCompilationState(scope, scopesManager, bPlainText, fSiteSettingsUpgraded, searchApplication);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (scope.ID >= 0 && scope.ID <= 3)
		{
			flag2 = true;
		}
		if (bSiteAdmin)
		{
			string text = StringResourceManager.GetString(LocStringId.ViewScopes_Checkmark_Text);
			dataRow[SharedScope] = (scope.IsShared ? ("<img src=\"/_layouts/images/chkmrk.gif\" alt=\"" + text + "\"/>") : string.Empty);
			if (scope.IsShared)
			{
				flag2 = true;
				flag = true;
			}
			if (fSiteSettingsUpgraded)
			{
				flag2 = true;
				flag3 = true;
			}
		}
		else
		{
			flag2 = true;
			flag3 = true;
		}
		dataRow[Count] = string.Empty;
		dataRow[ScopeID] = scope.ID.ToString(NumberFormatInfo.CurrentInfo);
		if (!flag)
		{
			dataRow[EditTitle] = (bSiteAdmin ? ("viewscopesettings.aspx?scope=" + scope.ID) : (SearchApplicationAdminPageBase.FormatPageUrl("viewscopesettings.aspx", (IBackupRestore)(object)searchApplication) + "&scope=" + scope.ID));
		}
		string text2 = string.Empty;
		if (flag2)
		{
			text2 = "deleteMenuItemTemplate";
		}
		if (flag)
		{
			text2 = ((text2.Length > 0) ? (text2 + ",editMenuItemTemplate") : "editMenuItemTemplate");
		}
		if (flag3)
		{
			text2 = ((text2.Length > 0) ? (text2 + ",copyMenuItemTemplate") : "copyMenuItemTemplate");
		}
		dataRow[DisabledMenuItems] = text2;
		table.Rows.Add(dataRow);
	}

	internal static void AddScriptToPage(Page page, Control control)
	{
		string key = "ScopeActionHandler.DeletePrompt";
		if (!page.ClientScript.IsClientScriptBlockRegistered(key))
		{
			string postBackEventReference = page.ClientScript.GetPostBackEventReference(control, "%1");
			string text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_DeletePrompt_Text);
			string script = "\r\n                        <script language=\"javascript\">\r\n                            function PerformAction(arguments)\r\n                            {\r\n                                " + postBackEventReference.Replace("'%1'", "arguments") + ";\r\n                            }\r\n \r\n                            function ConfirmDelete(strArguments)\r\n                            {\r\n                                if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "'))\r\n                                {\r\n                                    " + postBackEventReference.Replace("'%1'", "strArguments") + ";\r\n                                }\r\n                            }\r\n                        </script>";
			page.ClientScript.RegisterClientScriptBlock(control.GetType(), key, script);
		}
	}

	internal static void ProcessCallBackEvents(string eventArgument, ScopesManager scopesManager)
	{
		int num = eventArgument.IndexOf(";");
		if (-1 == num)
		{
			return;
		}
		string a = eventArgument.Substring(0, num);
		int num2 = int.Parse(eventArgument.Substring(num + 1), CultureInfo.InvariantCulture);
		Scope scope = null;
		scope = scopesManager.AllScopes[num2];
		if (scope != null)
		{
			if (string.Equals(a, MakeCopyText, StringComparison.OrdinalIgnoreCase))
			{
				MakeCopy(scope, !IsInCentralAdmin(), scopesManager);
			}
			else if (string.Equals(a, DeleteText, StringComparison.OrdinalIgnoreCase) && num2 > 3)
			{
				scope.Delete();
			}
		}
	}

	internal static bool IsInCentralAdmin()
	{
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			return SPContext.Current.Web.WebTemplateId == 3;
		}
		ULS.SendTraceTag(1718511156u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ScopesUtilities.IsInCentralAdmin was called without a site's context!");
		throw new InvalidOperationException();
	}

	internal static void MakeCopy(Scope scope, bool bSiteAdmin, ScopesManager scopesManager)
	{
		SPSite val = (bSiteAdmin ? SPContext.Current.Site : null);
		Scope scope2 = null;
		int num = 1;
		string text = scope.Name;
		string text2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopes_MakeCopy_Prefix_Text);
		string text3 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ViewScopes_MakeCopy_Suffix_Text);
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
				scope2 = scopesManager.AllScopes.Create(text2 + text4 + text3 + text, scope.Description, (val != null) ? new Uri(val.Url) : null, scope.DisplayInAdminUI, scope.AlternateResultsPage, scope.CompilationType);
			}
			catch (ArgumentException)
			{
				goto IL_00bb;
			}
			break;
			IL_00bb:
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

	internal static DataTable GetListDisplayGroups(ScopesManager scopesManager)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn(Title));
		dataTable.Columns.Add(new DataColumn(EditTitle));
		dataTable.Columns.Add(new DataColumn(GroupID));
		dataTable.Columns.Add(new DataColumn(Count));
		dataTable.Columns.Add(new DataColumn(DisabledMenuItems));
		StringResourceManager.GetString(LocStringId.ViewScopes_ConsumerColumn_Title);
		StringResourceManager.GetString(LocStringId.ViewScopes_ScopesByDG_UnusedScopes);
		Uri siteUrl = new Uri(SPContext.Current.Site.Url);
		int num = 0;
		foreach (ScopeDisplayGroup item in scopesManager.GetDisplayGroupsForSite(siteUrl))
		{
			if (!item.DisplayInAdminUI)
			{
				continue;
			}
			num = 0;
			foreach (Scope item2 in item)
			{
				if (item2.DisplayInAdminUI)
				{
					num++;
				}
			}
			DataRow dataRow = dataTable.NewRow();
			dataRow[Title] = item.Name;
			dataRow[GroupID] = item.ID.ToString(CultureInfo.InvariantCulture);
			dataRow[Count] = num;
			if (item.IsUndeletable)
			{
				dataRow[DisabledMenuItems] = "deleteMenuItemTemplate";
			}
			dataRow[EditTitle] = "scopedisplaygroup.aspx?group=" + item.ID;
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	internal static void EnsureConsumer(ScopesManager scopesManager)
	{
		Uri url = new Uri(SPContext.Current.Site.Url);
		string asConsumerName = Consumer.GetAsConsumerName(url);
		scopesManager.Consumers.EnsureRegistered(asConsumerName);
	}
}
