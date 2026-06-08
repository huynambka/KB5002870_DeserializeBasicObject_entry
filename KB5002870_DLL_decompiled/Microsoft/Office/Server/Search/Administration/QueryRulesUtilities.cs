using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.Utilities;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Administration;

internal class QueryRulesUtilities
{
	private class XmlHelper
	{
		public const string LinesTag = "Lines";

		public const string LineTag = "Line";

		public const string AttributeTag = "attribute";

		public const string ItemTag = "item";

		public const string HeadingAttribute = "heading";

		public const string HeadingClassAttribute = "headingclass";

		public const string LineTypeAttribute = "linetype";

		public const string NameAttribute = "name";

		public const string ValueAttribute = "value";

		public const string SelectedAttribute = "selected";

		public const string DropDownListAttributeValue = "dropdownlist";

		public const string TextAttributeValue = "text";

		public const string IdAttributeValue = "id";

		public const string OnChangeAttributeValue = "onchange";

		public const string SelectedAttributeValue = "selected";

		public const string TitleAttributeValue = "title";

		public const string ClassAttributeValue = "class";

		public const string DisabledAttributeValue = "disabled";
	}

	private class GroupStats
	{
		public Guid Id { get; set; }

		public int RulesInGroup { get; set; }

		public int RulesInFilteredList { get; set; }

		public bool ShouldStyleNextRuleDeactivated { get; set; }
	}

	private const string PrefixHtmlTemplate = "<div class=\"ms-qrmenuouter\" {0} >{1}{2}<div class=\"{3}\">";

	private const string QueryRuleSelectionEventTemplate = "onmouseover=\"ChangeQRChkBoxVisibility('{0}', true);\" onmouseout=\"OnMouseOutQRChkBox('{0}');\"";

	private const string QueryRuleSelectionTemplate = "<div class=\"ms-qrmenuCheckBox\"><input id=\"{0}\" type=\"checkbox\" onclick=\"ChangeQRChkBoxVisibility('{0}', this.checked);\"/></div>";

	private const string QueryRuleGroupOrderingTemplate = "<div class=\"ms-qrGroupOrder\"><select {0} id=\"{1}\" onchange=ChangeQueryRuleOrder(this)>{2}</select></div>";

	private const string SuffixHtmlTemplate = "</div>{0}</div>";

	private const string QueryGroupOptionTemplate = "<option {0} value=\"{1}\">{2}</option>";

	private const int MaxSummaryLength = 50;

	private const int MaxQueryRuleDisplayNameSize = 50;

	private const string MakeCopyText = "makecopy";

	private const string DeleteText = "delete";

	private const string DeactivateText = "deactivate";

	private const string ActivateText = "activate";

	private const string ViewText = "view";

	private const string EditText = "edit";

	private const string ReorderText = "reorder";

	private const string ChangeProcessingDirectiveText = "changeprocdir";

	private const string FilterText = "filter";

	internal static string DisplayName = "DisplayName";

	internal static string Modified = "Modified";

	internal static string Conditions = "Conditions";

	internal static string Actions = "Actions";

	internal static string GroupFieldDisplayText = "GroupFieldDisplayText";

	internal static string QueryRuleId = "QueryRuleId";

	internal static string GroupId = "GroupId";

	internal static string MenuPrefixHtml = "MenuPrefixHtml";

	internal static string MenuSuffixHtml = "MenuSuffixHtml";

	internal static string EditUrl = "EditUrl";

	internal static string HiddenMenuItems = "HiddenMenuItems";

	internal static string DisabledMenuItems = "DisabledMenuItems";

	internal static string Status = "Status";

	internal static string IsActive = "IsActive";

	internal static string SharedByText = "SharedByText";

	internal static string SharedByLevel = "SharedByLevel";

	internal static string IsGroupHeader = "IsGroupHeader";

	internal static string IsLastInGroup = "IsLastInGroup";

	internal static string IsDeactivatedAtHigherLevel = "IsDeactivatedAtHigherLevel";

	internal static string ResultBlockQuery = "ResultBlockQuery";

	internal static string QueryRuleQuery = "QueryRuleQuery";

	public static List<string> IgnoredQueryBuilderProperties = new List<string> { "RowLimit", "SortList", "RefinementFilters", "RankRules" };

	internal static DataTable CreateQueryRulesDataTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn(DisplayName));
		dataTable.Columns.Add(new DataColumn(QueryRuleId, Type.GetType("System.Guid")));
		dataTable.Columns.Add(new DataColumn(Modified));
		dataTable.Columns.Add(new DataColumn(Conditions));
		dataTable.Columns.Add(new DataColumn(Actions));
		dataTable.Columns.Add(new DataColumn(GroupFieldDisplayText));
		dataTable.Columns.Add(new DataColumn(GroupId, Type.GetType("System.Guid")));
		dataTable.Columns.Add(new DataColumn(MenuPrefixHtml));
		dataTable.Columns.Add(new DataColumn(MenuSuffixHtml));
		dataTable.Columns.Add(new DataColumn(EditUrl));
		dataTable.Columns.Add(new DataColumn(Status));
		dataTable.Columns.Add(new DataColumn(IsActive, typeof(bool)));
		dataTable.Columns.Add(new DataColumn(SharedByText));
		dataTable.Columns.Add(new DataColumn(SharedByLevel));
		dataTable.Columns.Add(new DataColumn(IsGroupHeader, typeof(bool)));
		dataTable.Columns.Add(new DataColumn(IsLastInGroup, typeof(bool)));
		dataTable.Columns.Add(new DataColumn(HiddenMenuItems));
		dataTable.Columns.Add(new DataColumn(DisabledMenuItems));
		dataTable.Columns.Add(new DataColumn(IsDeactivatedAtHigherLevel, typeof(bool)));
		return dataTable;
	}

	private static void AddRow(QueryRule rule, IEnumerable<Microsoft.Office.Server.Search.Query.Rules.BestBet> bestBetCollection, ref DataRow row, Dictionary<Guid, QueryRuleGroup> groupDictionary, QueryRuleDebuggabilityData debuggingData, SearchObjectFilter filter, Guid ssaId, FilterType filterType, Dictionary<Guid, GroupStats> groupStatistics, IEnumerable<Source> activeSources, UserSegmentCollection userSegments, Dictionary<string, int> perLevelRuleCounts, UrlBuilder editPageUrlBuilder)
	{
		row[DisplayName] = TrimStringToMaxSize(rule.DisplayName, 50);
		row[QueryRuleId] = rule.Id;
		row[Modified] = SPUtility.FormatDate(SPContext.Current.Web, rule.LastModified, (SPDateFormat)1);
		row[Conditions] = GetConditionsSummaryXml(rule, debuggingData, activeSources, userSegments);
		row[Actions] = GetQueryActionsSummaryXml(rule, bestBetCollection, debuggingData);
		row[HiddenMenuItems] = GetHiddenMenuItems(rule);
		row[IsActive] = rule.IsActive;
		if (rule.GroupId.HasValue && !rule.GroupId.Equals(Guid.Empty) && groupDictionary != null && groupDictionary.ContainsKey(rule.GroupId.Value))
		{
			QueryRuleGroup queryRuleGroup = groupDictionary[rule.GroupId.Value];
			row[GroupFieldDisplayText] = queryRuleGroup.Name + " " + queryRuleGroup.LastModified.ToString();
			row[GroupId] = queryRuleGroup.Id;
			row[IsLastInGroup] = false;
			if (filterType == FilterType.Query && !groupStatistics[queryRuleGroup.Id].ShouldStyleNextRuleDeactivated && rule.ProcessingDirective == GroupProcessingDirective.Stop)
			{
				groupStatistics[queryRuleGroup.Id].ShouldStyleNextRuleDeactivated = true;
			}
			else if (groupStatistics[queryRuleGroup.Id].ShouldStyleNextRuleDeactivated)
			{
				row[IsActive] = false;
			}
		}
		AddMenuHtmlToRow(rule, groupDictionary, row, filterType, groupStatistics);
		row[EditUrl] = ((rule.IsReadOnly || !rule.IsUIModifiable()) ? string.Empty : GetQueryRuleEditPageUrl(rule, rule.Owner.Level, editPageUrlBuilder));
		row[HiddenMenuItems] = GetHiddenMenuItems(rule);
		row[DisabledMenuItems] = GetDisabledMenuItems(rule, filter);
		AddSharedByInformationToRow(rule, row, perLevelRuleCounts);
		row[IsGroupHeader] = false;
		row[IsDeactivatedAtHigherLevel] = rule.IsDeactivatedAtHigherLevel;
	}

	private static void AddSharedByInformationToRow(QueryRule rule, DataRow row, Dictionary<string, int> perLevelRuleCounts)
	{
		string format = string.Empty;
		string text = rule.Owner.Level.ToString();
		if (!rule.Consumer.Equals(rule.Owner))
		{
			if (rule.IsSystem)
			{
				format = StringResourceManager.GetString(LocStringId.ListQueryRules_SharedBySharepoint_Text);
				text = "System";
			}
			else if (rule.Owner.Level == SearchObjectLevel.Ssa)
			{
				format = StringResourceManager.GetString(LocStringId.ListQueryRules_SharedByServiceApplication_Text);
			}
			else if (rule.Owner.Level == SearchObjectLevel.SPSiteSubscription)
			{
				format = StringResourceManager.GetString(LocStringId.ListQueryRules_SharedByTenant_Text);
			}
			else if (rule.Owner.Level == SearchObjectLevel.SPSite)
			{
				format = StringResourceManager.GetString(LocStringId.ListQueryRules_SharedBySiteCollection_Text);
			}
		}
		else if (rule.IsSystem && rule.Owner.Level == SearchObjectLevel.Ssa)
		{
			format = StringResourceManager.GetString(LocStringId.ListQueryRules_SharedBySharepoint_Text);
			text = "System";
		}
		else if (rule.Consumer.Level == SearchObjectLevel.SPWeb)
		{
			format = StringResourceManager.GetString(LocStringId.ListQueryRules_LocalRulesSite_Text);
		}
		else if (rule.Consumer.Level == SearchObjectLevel.SPSite)
		{
			format = StringResourceManager.GetString(LocStringId.ListQueryRules_LocalRulesSiteCollection_Text);
		}
		else if (rule.Consumer.Level == SearchObjectLevel.SPSiteSubscription)
		{
			format = StringResourceManager.GetString(LocStringId.ListQueryRules_LocalRulesTenant_Text);
		}
		else if (rule.Consumer.Level == SearchObjectLevel.Ssa)
		{
			format = StringResourceManager.GetString(LocStringId.ListQueryRules_LocalRulesSearchService_Text);
		}
		format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { perLevelRuleCounts[text] });
		row[SharedByText] = format;
		row[SharedByLevel] = text;
	}

	private static void AddGroupRow(QueryRule rule, ref DataRow row, Dictionary<Guid, QueryRuleGroup> groupDictionary, bool shouldShowGroupRuleCount, Dictionary<Guid, GroupStats> groupStatiscs, Dictionary<string, int> perLevelRuleCounts)
	{
		if (rule.GroupId.HasValue)
		{
			QueryRuleGroup queryRuleGroup = groupDictionary[rule.GroupId.Value];
			IOrderedEnumerable<QueryRule> orderedEnumerable = queryRuleGroup.QueryRules.OrderByDescending((QueryRule r) => r.LastModified);
			DateTime lastModified = queryRuleGroup.LastModified;
			if (orderedEnumerable != null && orderedEnumerable.Count() > 0 && lastModified < orderedEnumerable.First().LastModified)
			{
				lastModified = orderedEnumerable.First().LastModified;
			}
			string value = queryRuleGroup.Name;
			if (shouldShowGroupRuleCount && groupStatiscs.ContainsKey(queryRuleGroup.Id))
			{
				value = $"{queryRuleGroup.Name} ({groupStatiscs[queryRuleGroup.Id].RulesInFilteredList}/{groupStatiscs[queryRuleGroup.Id].RulesInGroup})";
			}
			row[DisplayName] = value;
			row[Modified] = SPUtility.FormatDate(SPContext.Current.Web, lastModified, (SPDateFormat)1);
			row[HiddenMenuItems] = "editMenuItemTemplate,deleteMenuItemTemplate,copyMenuItemTemplate,activateMenuItemTemplate,deactivateMenuItemTemplate";
			AddSharedByInformationToRow(rule, row, perLevelRuleCounts);
			row[IsGroupHeader] = true;
		}
	}

	private static string GetHiddenMenuItems(QueryRule rule)
	{
		bool flag = true;
		bool flag2 = true;
		bool flag3 = true;
		if (!rule.IsUIModifiable())
		{
			flag2 = false;
		}
		if (rule.IsReadOnly)
		{
			flag = false;
		}
		flag3 = rule.IsActive;
		StringBuilder stringBuilder = new StringBuilder();
		bool flag4 = false;
		if (!flag)
		{
			stringBuilder.Append(flag4 ? "," : string.Empty);
			stringBuilder.Append("deleteMenuItemTemplate");
			flag4 = true;
		}
		if (!flag2)
		{
			stringBuilder.Append(flag4 ? "," : string.Empty);
			stringBuilder.Append("copyMenuItemTemplate, viewMenuItemTemplate");
			flag4 = true;
		}
		if (flag3)
		{
			stringBuilder.Append(flag4 ? "," : string.Empty);
			stringBuilder.Append("activateMenuItemTemplate");
			flag4 = true;
		}
		else
		{
			stringBuilder.Append(flag4 ? "," : string.Empty);
			stringBuilder.Append("deactivateMenuItemTemplate");
			flag4 = true;
		}
		return stringBuilder.ToString();
	}

	private static string GetDisabledMenuItems(QueryRule rule, SearchObjectFilter filter)
	{
		CommonUtility.ConfirmNotNull(rule, "rule");
		CommonUtility.ConfirmNotNull(filter, "filter");
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		if (!rule.IsUIModifiable() || rule.IsReadOnly || rule.Owner.Level > filter.Owner.Level)
		{
			stringBuilder.Append(flag ? "," : string.Empty);
			stringBuilder.Append("editMenuItemTemplate");
			flag = true;
		}
		if (!rule.IsActive && rule.IsDeactivatedAtHigherLevel)
		{
			stringBuilder.Append(flag ? "," : string.Empty);
			stringBuilder.Append("activateMenuItemTemplate");
		}
		return stringBuilder.ToString();
	}

	private static void AddMenuHtmlToRow(QueryRule rule, Dictionary<Guid, QueryRuleGroup> groupDictionary, DataRow row, FilterType filterType, Dictionary<Guid, GroupStats> groupStatistics)
	{
		if (rule.Owner.Equals(rule.Consumer) && !rule.IsSystem)
		{
			string text = "qrcb_" + rule.Id.ToString();
			string text2 = string.Format(CultureInfo.InvariantCulture, "onmouseover=\"ChangeQRChkBoxVisibility('{0}', true);\" onmouseout=\"OnMouseOutQRChkBox('{0}');\"", new object[1] { text });
			string text3 = string.Format(CultureInfo.InvariantCulture, "<div class=\"ms-qrmenuCheckBox\"><input id=\"{0}\" type=\"checkbox\" onclick=\"ChangeQRChkBoxVisibility('{0}', this.checked);\"/></div>", new object[1] { text });
			string text4 = string.Empty;
			string text5 = "ms-qrmenuinnernogroup";
			if (rule.GroupId.HasValue && !rule.GroupId.Equals(Guid.Empty) && groupDictionary != null && groupDictionary.ContainsKey(rule.GroupId.Value))
			{
				string text6 = "qrddl_" + rule.Id.ToString();
				QueryRuleGroup queryRuleGroup = groupDictionary[rule.GroupId.Value];
				QueryRule item = queryRuleGroup.QueryRules[rule.Id];
				int count = queryRuleGroup.QueryRules.Count;
				int num = queryRuleGroup.QueryRules.IndexOf(item);
				string text7 = string.Empty;
				if (count > 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					for (int i = 0; i < count; i++)
					{
						if (i == num)
						{
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<option {0} value=\"{1}\">{2}</option>", new object[3]
							{
								"selected=\"selected\"",
								i,
								i + 1
							});
						}
						else
						{
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<option {0} value=\"{1}\">{2}</option>", new object[3]
							{
								string.Empty,
								i,
								i + 1
							});
						}
					}
					text7 = stringBuilder.ToString();
				}
				string text8 = string.Empty;
				GroupStats value = null;
				groupStatistics.TryGetValue(rule.GroupId.Value, out value);
				if (filterType != FilterType.None && value != null && value.RulesInFilteredList != value.RulesInGroup)
				{
					text8 = "disabled=\"disabled\"";
				}
				text4 = string.Format(CultureInfo.InvariantCulture, "<div class=\"ms-qrGroupOrder\"><select {0} id=\"{1}\" onchange=ChangeQueryRuleOrder(this)>{2}</select></div>", new object[3] { text8, text6, text7 });
				text5 = "ms-qrmenuinner";
			}
			string value2 = string.Format(CultureInfo.InvariantCulture, "<div class=\"ms-qrmenuouter\" {0} >{1}{2}<div class=\"{3}\">", text2, text3, text4, text5);
			string menuSuffixHtml = GetMenuSuffixHtml(rule);
			row[MenuPrefixHtml] = value2;
			row[MenuSuffixHtml] = menuSuffixHtml;
			return;
		}
		string empty = string.Empty;
		string empty2 = string.Empty;
		string text9 = string.Empty;
		string text10 = "ms-qrmenuinnernogroup";
		if (rule.GroupId.HasValue && !rule.GroupId.Equals(Guid.Empty) && groupDictionary != null && groupDictionary.ContainsKey(rule.GroupId.Value))
		{
			string text11 = "qrddl_" + rule.Id.ToString();
			QueryRuleGroup queryRuleGroup2 = groupDictionary[rule.GroupId.Value];
			QueryRule item2 = queryRuleGroup2.QueryRules[rule.Id];
			int count2 = queryRuleGroup2.QueryRules.Count;
			int num2 = queryRuleGroup2.QueryRules.IndexOf(item2);
			string text12 = string.Empty;
			if (count2 > 0)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				for (int j = 0; j < count2; j++)
				{
					if (j == num2)
					{
						stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "<option {0} value=\"{1}\">{2}</option>", new object[3]
						{
							"selected=\"selected\"",
							j,
							j + 1
						});
					}
					else
					{
						stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "<option {0} value=\"{1}\">{2}</option>", new object[3]
						{
							string.Empty,
							j,
							j + 1
						});
					}
				}
				text12 = stringBuilder2.ToString();
			}
			text9 = string.Format(CultureInfo.InvariantCulture, "<div class=\"ms-qrGroupOrder\"><select {0} id=\"{1}\" onchange=ChangeQueryRuleOrder(this)>{2}</select></div>", new object[3] { "disabled=\"disabled\"", text11, text12 });
			text10 = "ms-qrmenuinner";
		}
		string value3 = string.Format(CultureInfo.InvariantCulture, "<div class=\"ms-qrmenuouter\" {0} >{1}{2}<div class=\"{3}\">", empty2, empty, text9, text10);
		string menuSuffixHtml2 = GetMenuSuffixHtml(rule);
		row[MenuPrefixHtml] = value3;
		row[MenuSuffixHtml] = menuSuffixHtml2;
	}

	private static string GetMenuSuffixHtml(QueryRule rule)
	{
		string text = ((!rule.StartDate.HasValue && !rule.EndDate.HasValue) ? string.Empty : ("<div class=\"ms-menusubtext\"><span class=\"ms-vb ms-metadata\">" + string.Format(CultureInfo.InstalledUICulture, "{0} - {1}", new object[2]
		{
			rule.StartDate.HasValue ? SPUtility.FormatDate(SPContext.Current.Web, rule.StartDate.Value, (SPDateFormat)1) : StringResourceManager.GetString(LocStringId.ListQueryRules_AnyTime_Text),
			rule.EndDate.HasValue ? SPUtility.FormatDate(SPContext.Current.Web, rule.EndDate.Value, (SPDateFormat)1) : StringResourceManager.GetString(LocStringId.ListQueryRules_AnyTime_Text)
		}) + "</span></div>"));
		string text2 = (rule.IsActive ? string.Empty : ("<div class=\"ms-menusubtext\"><span class=\"ms-vb ms-metadata\">" + StringResourceManager.GetString(LocStringId.ListQueryRules_Inactive_Text) + "</span></div>"));
		string text3 = (((SPFarm.Local.UserLicensingEnabled || SearchAdminUtils.IsSPFSKU()) && rule.IsEnterpriseOnly) ? ("<div class=\"ms-menusubtext\"><span class=\"ms-vb ms-metadata\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString(LocStringId.ListQueryRules_EnterpriseOnly_ToolTip)) + "\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ListQueryRules_EnterpriseOnly_Text)) + "</span></div>") : string.Empty);
		string text4 = string.Empty;
		if (rule.IsSystem && (rule.Owner.Level == SearchObjectLevel.SPWeb || rule.Owner.Level == SearchObjectLevel.SPSite || rule.Owner.Level == SearchObjectLevel.SPSiteSubscription))
		{
			text4 = "<div class=\"ms-menusubtext\"><span class=\"ms-vb ms-metadata\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString(LocStringId.ListQueryRules_ProvidedBySharepoint_Text)) + "\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ListQueryRules_ProvidedBySharepoint_Text)) + "</span></div>";
		}
		return string.Format(CultureInfo.InvariantCulture, "</div>{0}</div>", new object[1] { text + text2 + text3 + text4 });
	}

	internal static string GetConditionsSummaryXml(QueryRule rule, QueryRuleDebuggabilityData debuggingData, IEnumerable<Source> activeSources, UserSegmentCollection userSegments)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (StringWriter w = new StringWriter(stringBuilder))
		{
			using XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
			xmlTextWriter.WriteStartElement("Lines");
			if (!rule.IsUIModifiable())
			{
				string text = StringResourceManager.GetString(LocStringId.ListQueryRules_RuleNotModifiable_Text);
				xmlTextWriter.WriteStartElement("Line");
				xmlTextWriter.WriteAttributeString("linetype", "text");
				xmlTextWriter.WriteAttributeString("heading", string.Empty);
				xmlTextWriter.WriteStartElement("item");
				xmlTextWriter.WriteString(text);
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				return stringBuilder.ToString();
			}
			AddQueryConditionsXml(rule.QueryConditions, debuggingData, xmlTextWriter);
			AddContextConditionsXml(rule.ContextConditions, xmlTextWriter, activeSources, userSegments);
			xmlTextWriter.WriteEndElement();
		}
		return stringBuilder.ToString();
	}

	private static void AddContextConditionsXml(ContextConditionCollection contextConditionCollection, XmlTextWriter conditionsXmlWriter, IEnumerable<Source> activeSources, UserSegmentCollection userSegments)
	{
		QueryRuleContextConditionsSummaryBuilder queryRuleContextConditionsSummaryBuilder = new QueryRuleContextConditionsSummaryBuilder(contextConditionCollection, activeSources, userSegments);
		if (!string.IsNullOrEmpty(queryRuleContextConditionsSummaryBuilder.SourceConditionSummary))
		{
			conditionsXmlWriter.WriteStartElement("Line");
			conditionsXmlWriter.WriteAttributeString("linetype", "text");
			conditionsXmlWriter.WriteAttributeString("heading", QueryRuleContextConditionsSummaryBuilder.SourceConditionHeading ?? string.Empty);
			conditionsXmlWriter.WriteStartElement("attribute");
			conditionsXmlWriter.WriteAttributeString("name", "class");
			conditionsXmlWriter.WriteString("ms-textSmall ms-qrline");
			conditionsXmlWriter.WriteEndElement();
			conditionsXmlWriter.WriteStartElement("item");
			conditionsXmlWriter.WriteString(TrimSummaryToMaxSize(queryRuleContextConditionsSummaryBuilder.SourceConditionSummary) ?? string.Empty);
			conditionsXmlWriter.WriteEndElement();
			conditionsXmlWriter.WriteEndElement();
		}
		if (!string.IsNullOrEmpty(queryRuleContextConditionsSummaryBuilder.CategoryConditionSummary))
		{
			conditionsXmlWriter.WriteStartElement("Line");
			conditionsXmlWriter.WriteAttributeString("linetype", "text");
			conditionsXmlWriter.WriteAttributeString("heading", QueryRuleContextConditionsSummaryBuilder.CategoryConditionHeading ?? string.Empty);
			conditionsXmlWriter.WriteStartElement("attribute");
			conditionsXmlWriter.WriteAttributeString("name", "class");
			conditionsXmlWriter.WriteString("ms-textSmall ms-qrline");
			conditionsXmlWriter.WriteEndElement();
			conditionsXmlWriter.WriteStartElement("item");
			conditionsXmlWriter.WriteString(TrimSummaryToMaxSize(queryRuleContextConditionsSummaryBuilder.CategoryConditionSummary) ?? string.Empty);
			conditionsXmlWriter.WriteEndElement();
			conditionsXmlWriter.WriteEndElement();
		}
		if (!string.IsNullOrEmpty(queryRuleContextConditionsSummaryBuilder.UserSegmentConditionSummary))
		{
			conditionsXmlWriter.WriteStartElement("Line");
			conditionsXmlWriter.WriteAttributeString("linetype", "text");
			conditionsXmlWriter.WriteAttributeString("heading", QueryRuleContextConditionsSummaryBuilder.UserSegmentConditionHeading ?? string.Empty);
			conditionsXmlWriter.WriteStartElement("attribute");
			conditionsXmlWriter.WriteAttributeString("name", "class");
			conditionsXmlWriter.WriteString("ms-textSmall ms-qrline");
			conditionsXmlWriter.WriteEndElement();
			conditionsXmlWriter.WriteStartElement("item");
			conditionsXmlWriter.WriteString(TrimSummaryToMaxSize(queryRuleContextConditionsSummaryBuilder.UserSegmentConditionSummary) ?? string.Empty);
			conditionsXmlWriter.WriteEndElement();
			conditionsXmlWriter.WriteEndElement();
		}
	}

	private static void AddQueryConditionsXml(QueryConditionCollection conditions, QueryRuleDebuggabilityData debuggingData, XmlTextWriter conditionsXmlWriter)
	{
		QueryConditionSummaryVisitor queryConditionSummaryVisitor = new QueryConditionSummaryVisitor(conditions);
		foreach (QueryConditionSummary summary in queryConditionSummaryVisitor.Summaries)
		{
			conditionsXmlWriter.WriteStartElement("Line");
			conditionsXmlWriter.WriteAttributeString("linetype", "text");
			conditionsXmlWriter.WriteAttributeString("heading", summary.Heading ?? string.Empty);
			if (debuggingData != null && debuggingData.MatchingCondition.HasValue && !summary.Id.Equals(debuggingData.MatchingCondition))
			{
				conditionsXmlWriter.WriteAttributeString("headingclass", "ms-textLarge ms-qrlineheadingdisabled");
				conditionsXmlWriter.WriteStartElement("attribute");
				conditionsXmlWriter.WriteAttributeString("name", "class");
				conditionsXmlWriter.WriteString("ms-textSmall ms-qrlinedisabled");
				conditionsXmlWriter.WriteEndElement();
			}
			else
			{
				conditionsXmlWriter.WriteStartElement("attribute");
				conditionsXmlWriter.WriteAttributeString("name", "class");
				conditionsXmlWriter.WriteString("ms-textSmall ms-qrline");
				conditionsXmlWriter.WriteEndElement();
			}
			conditionsXmlWriter.WriteStartElement("item");
			conditionsXmlWriter.WriteString(TrimSummaryToMaxSize(summary.Summary) ?? string.Empty);
			conditionsXmlWriter.WriteEndElement();
			conditionsXmlWriter.WriteEndElement();
			if (debuggingData == null || !debuggingData.MatchingCondition.HasValue || !summary.Id.Equals(debuggingData.MatchingCondition) || debuggingData.BoundVariables.Count <= 0)
			{
				continue;
			}
			foreach (string boundVariable in debuggingData.BoundVariables)
			{
				if (!string.IsNullOrEmpty(boundVariable))
				{
					conditionsXmlWriter.WriteStartElement("Line");
					conditionsXmlWriter.WriteAttributeString("linetype", "text");
					conditionsXmlWriter.WriteAttributeString("heading", string.Empty);
					conditionsXmlWriter.WriteStartElement("attribute");
					conditionsXmlWriter.WriteAttributeString("name", "class");
					conditionsXmlWriter.WriteString("ms-textSmall ms-qrline");
					conditionsXmlWriter.WriteEndElement();
					conditionsXmlWriter.WriteStartElement("item");
					conditionsXmlWriter.WriteString(boundVariable ?? string.Empty);
					conditionsXmlWriter.WriteEndElement();
					conditionsXmlWriter.WriteEndElement();
				}
			}
		}
	}

	internal static string GetQueryActionsSummaryXml(QueryRule rule, IEnumerable<Microsoft.Office.Server.Search.Query.Rules.BestBet> bestBetCollection, QueryRuleDebuggabilityData debuggingData)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (StringWriter w = new StringWriter(stringBuilder))
		{
			using XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
			xmlTextWriter.WriteStartElement("Lines");
			if (!rule.IsUIModifiable())
			{
				xmlTextWriter.WriteEndElement();
				return stringBuilder.ToString();
			}
			QueryRuleActionSummaryBuilder queryRuleActionSummaryBuilder = new QueryRuleActionSummaryBuilder(rule, bestBetCollection);
			if (rule.AssignBestBetsAction != null)
			{
				xmlTextWriter.WriteStartElement("Line");
				xmlTextWriter.WriteAttributeString("linetype", "text");
				xmlTextWriter.WriteAttributeString("heading", queryRuleActionSummaryBuilder.AssignBestBetActionHeading);
				xmlTextWriter.WriteStartElement("attribute");
				xmlTextWriter.WriteAttributeString("name", "class");
				xmlTextWriter.WriteString("ms-textSmall ms-qrline");
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteStartElement("item");
				xmlTextWriter.WriteString(TrimSummaryToMaxSize(queryRuleActionSummaryBuilder.AssignBestBetActionSummary) ?? string.Empty);
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
			}
			if (rule.CreateResultBlockActions != null && rule.CreateResultBlockActions.Count > 0)
			{
				if (!string.IsNullOrEmpty(queryRuleActionSummaryBuilder.CreateAlwaysShowResultBlockActionSummary))
				{
					xmlTextWriter.WriteStartElement("Line");
					xmlTextWriter.WriteAttributeString("linetype", "text");
					xmlTextWriter.WriteAttributeString("heading", queryRuleActionSummaryBuilder.CreateAlwaysShownResultBlockActionHeading ?? string.Empty);
					xmlTextWriter.WriteStartElement("attribute");
					xmlTextWriter.WriteAttributeString("name", "class");
					xmlTextWriter.WriteString("ms-textSmall ms-qrline");
					xmlTextWriter.WriteEndElement();
					if (debuggingData == null || debuggingData.ActionQueries == null)
					{
						xmlTextWriter.WriteStartElement("item");
						xmlTextWriter.WriteString(TrimSummaryToMaxSize(queryRuleActionSummaryBuilder.CreateAlwaysShowResultBlockActionSummary) ?? string.Empty);
						xmlTextWriter.WriteEndElement();
						xmlTextWriter.WriteEndElement();
					}
					else
					{
						bool flag = true;
						foreach (CreateResultBlockAction createResultBlockAction in rule.CreateResultBlockActions)
						{
							if (createResultBlockAction != null && createResultBlockAction.AlwaysShow && queryRuleActionSummaryBuilder.CreateAlwaysShowResultBlockActionTitles.ContainsKey(createResultBlockAction.Id) && debuggingData.ActionQueries.ContainsKey(createResultBlockAction.Id))
							{
								if (!flag)
								{
									xmlTextWriter.WriteStartElement("Line");
									xmlTextWriter.WriteAttributeString("linetype", "text");
									xmlTextWriter.WriteAttributeString("heading", string.Empty);
									xmlTextWriter.WriteStartElement("attribute");
									xmlTextWriter.WriteAttributeString("name", "class");
									xmlTextWriter.WriteString("ms-textSmall ms-qrline");
									xmlTextWriter.WriteEndElement();
								}
								xmlTextWriter.WriteStartElement("item");
								string text = queryRuleActionSummaryBuilder.CreateAlwaysShowResultBlockActionTitles[createResultBlockAction.Id];
								if (debuggingData.BlockTitles.ContainsKey(createResultBlockAction.Id) && !string.IsNullOrWhiteSpace(debuggingData.BlockTitles[createResultBlockAction.Id]))
								{
									text = debuggingData.BlockTitles[createResultBlockAction.Id];
								}
								xmlTextWriter.WriteString((text + ": " + debuggingData.ActionQueries[createResultBlockAction.Id]) ?? string.Empty);
								xmlTextWriter.WriteEndElement();
								xmlTextWriter.WriteEndElement();
								flag = false;
							}
						}
					}
				}
				if (!string.IsNullOrEmpty(queryRuleActionSummaryBuilder.CreateRankedResultBlockActionSummary))
				{
					xmlTextWriter.WriteStartElement("Line");
					xmlTextWriter.WriteAttributeString("linetype", "text");
					xmlTextWriter.WriteAttributeString("heading", queryRuleActionSummaryBuilder.CreateRankedResultBlockActionHeading ?? string.Empty);
					xmlTextWriter.WriteStartElement("attribute");
					xmlTextWriter.WriteAttributeString("name", "class");
					xmlTextWriter.WriteString("ms-textSmall ms-qrline");
					xmlTextWriter.WriteEndElement();
					if (debuggingData == null || debuggingData.ActionQueries == null)
					{
						xmlTextWriter.WriteStartElement("item");
						xmlTextWriter.WriteString(TrimSummaryToMaxSize(queryRuleActionSummaryBuilder.CreateRankedResultBlockActionSummary) ?? string.Empty);
						xmlTextWriter.WriteEndElement();
						xmlTextWriter.WriteEndElement();
					}
					else
					{
						bool flag2 = true;
						foreach (CreateResultBlockAction createResultBlockAction2 in rule.CreateResultBlockActions)
						{
							if (createResultBlockAction2 != null && !createResultBlockAction2.AlwaysShow && queryRuleActionSummaryBuilder.CreateRankedResultBlockActionTitles.ContainsKey(createResultBlockAction2.Id) && debuggingData.ActionQueries.ContainsKey(createResultBlockAction2.Id))
							{
								if (!flag2)
								{
									xmlTextWriter.WriteStartElement("Line");
									xmlTextWriter.WriteAttributeString("linetype", "text");
									xmlTextWriter.WriteAttributeString("heading", string.Empty);
									xmlTextWriter.WriteStartElement("attribute");
									xmlTextWriter.WriteAttributeString("name", "class");
									xmlTextWriter.WriteString("ms-textSmall ms-qrline");
									xmlTextWriter.WriteEndElement();
								}
								xmlTextWriter.WriteStartElement("item");
								string text2 = queryRuleActionSummaryBuilder.CreateRankedResultBlockActionTitles[createResultBlockAction2.Id];
								if (debuggingData.BlockTitles.ContainsKey(createResultBlockAction2.Id) && !string.IsNullOrWhiteSpace(debuggingData.BlockTitles[createResultBlockAction2.Id]))
								{
									text2 = debuggingData.BlockTitles[createResultBlockAction2.Id];
								}
								xmlTextWriter.WriteString((text2 + ": " + debuggingData.ActionQueries[createResultBlockAction2.Id]) ?? string.Empty);
								xmlTextWriter.WriteEndElement();
								xmlTextWriter.WriteEndElement();
								flag2 = false;
							}
						}
					}
				}
			}
			if (rule.ChangeQueryAction != null)
			{
				if (debuggingData == null || debuggingData.ActionQueries == null || !debuggingData.ActionQueries.ContainsKey(rule.ChangeQueryAction.Id))
				{
					xmlTextWriter.WriteStartElement("Line");
					xmlTextWriter.WriteAttributeString("linetype", "text");
					xmlTextWriter.WriteAttributeString("heading", queryRuleActionSummaryBuilder.ChangeQueryActionHeading ?? string.Empty);
					xmlTextWriter.WriteStartElement("item");
					xmlTextWriter.WriteString(TrimSummaryToMaxSize(queryRuleActionSummaryBuilder.ChangeQueryActionSummary) ?? string.Empty);
					xmlTextWriter.WriteEndElement();
					xmlTextWriter.WriteEndElement();
				}
				else
				{
					string format = StringResourceManager.GetString(LocStringId.ListQueryRules_NewQueryTextPrefix_Text);
					xmlTextWriter.WriteStartElement("Line");
					xmlTextWriter.WriteAttributeString("linetype", "text");
					xmlTextWriter.WriteAttributeString("heading", queryRuleActionSummaryBuilder.ChangeQueryActionHeading);
					if (debuggingData.ShouldDisableChangeQueryAction)
					{
						xmlTextWriter.WriteStartElement("attribute");
						xmlTextWriter.WriteAttributeString("name", "class");
						xmlTextWriter.WriteString("ms-disabled");
						xmlTextWriter.WriteEndElement();
					}
					if (debuggingData.ActionTooltips.ContainsKey(rule.ChangeQueryAction.Id))
					{
						xmlTextWriter.WriteStartElement("attribute");
						xmlTextWriter.WriteAttributeString("name", "title");
						xmlTextWriter.WriteString(debuggingData.ActionTooltips[rule.ChangeQueryAction.Id]);
						xmlTextWriter.WriteEndElement();
					}
					xmlTextWriter.WriteStartElement("item");
					xmlTextWriter.WriteString(string.Format(format, debuggingData.ActionQueries[rule.ChangeQueryAction.Id] ?? string.Empty));
					xmlTextWriter.WriteEndElement();
					xmlTextWriter.WriteEndElement();
				}
			}
			if (rule.GroupId.HasValue)
			{
				_ = rule.ProcessingDirective;
				string text3 = "qrpd_" + rule.Id.ToString();
				xmlTextWriter.WriteStartElement("Line");
				xmlTextWriter.WriteAttributeString("linetype", "dropdownlist");
				xmlTextWriter.WriteAttributeString("heading", string.Empty);
				xmlTextWriter.WriteStartElement("attribute");
				xmlTextWriter.WriteAttributeString("name", "id");
				xmlTextWriter.WriteString(text3);
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteStartElement("attribute");
				xmlTextWriter.WriteAttributeString("name", "onchange");
				xmlTextWriter.WriteString("ChangeQueryRuleProcDir(this);");
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteStartElement("attribute");
				xmlTextWriter.WriteAttributeString("name", "title");
				xmlTextWriter.WriteString(StringResourceManager.GetString(LocStringId.ListQueryRules_ProcessingDirectiveToolTip_Text));
				xmlTextWriter.WriteEndElement();
				if (!rule.Owner.Equals(rule.Consumer))
				{
					xmlTextWriter.WriteStartElement("attribute");
					xmlTextWriter.WriteAttributeString("name", "disabled");
					xmlTextWriter.WriteString("disabled");
					xmlTextWriter.WriteEndElement();
				}
				xmlTextWriter.WriteStartElement("attribute");
				xmlTextWriter.WriteAttributeString("name", "class");
				xmlTextWriter.WriteString("ms-textSmall ms-qrline");
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteStartElement("item");
				xmlTextWriter.WriteAttributeString("value", 0.ToString());
				if (rule.ProcessingDirective == GroupProcessingDirective.Stop)
				{
					xmlTextWriter.WriteAttributeString("selected", "selected");
				}
				xmlTextWriter.WriteString(StringResourceManager.GetString(LocStringId.ListQueryRules_ProcessingDirectiveStop_Text));
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteStartElement("item");
				xmlTextWriter.WriteAttributeString("value", 1.ToString());
				if (rule.ProcessingDirective == GroupProcessingDirective.Continue)
				{
					xmlTextWriter.WriteAttributeString("selected", "selected");
				}
				xmlTextWriter.WriteString(StringResourceManager.GetString(LocStringId.ListQueryRules_ProcessingDirectiveContinue_Text));
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
			}
			xmlTextWriter.WriteEndElement();
		}
		return stringBuilder.ToString();
	}

	private static string TrimSummaryToMaxSize(string summary)
	{
		return TrimStringToMaxSize(summary, 50);
	}

	internal static string TrimStringToMaxSize(string stringToTrim, int maxLength)
	{
		if (string.IsNullOrEmpty(stringToTrim))
		{
			return stringToTrim;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(stringToTrim.Substring(0, (stringToTrim.Length > maxLength) ? maxLength : stringToTrim.Length));
		if (stringToTrim.Length > maxLength)
		{
			stringBuilder.Append("...");
		}
		return stringBuilder.ToString();
	}

	internal static DataTable GetFilteredQueryRulesDatatable(SearchObjectFilter filter, QueryRuleManager ruleManager, QueryRuleCollection ruleCollection, QueryRuleGroupCollection groupCollection, FilterType filterType, string filterValue, DateTime? publishingDate, Guid? sourceId, Guid userSegmentId, Guid categoryTermSetId, Guid category, Guid ssaId, IEnumerable<Source> activeSources, UserSegmentCollection userSegments, UrlBuilder editPageUrlBuilder)
	{
		Dictionary<Guid, QueryRuleDebuggabilityData> debuggabilityDataDictionary = null;
		DataTable dataTable = CreateQueryRulesDataTable();
		List<QueryRule> orderedRulesForLevel = GetOrderedRulesForLevel(ruleCollection, SearchObjectLevel.SPWeb);
		List<QueryRule> orderedRulesForLevel2 = GetOrderedRulesForLevel(ruleCollection, SearchObjectLevel.SPSite);
		List<QueryRule> orderedRulesForLevel3 = GetOrderedRulesForLevel(ruleCollection, SearchObjectLevel.SPSiteSubscription);
		List<QueryRule> orderedRulesForLevel4 = GetOrderedRulesForLevel(ruleCollection, SearchObjectLevel.Ssa);
		List<QueryRule> list = new List<QueryRule>();
		if (orderedRulesForLevel != null && orderedRulesForLevel.Count > 0)
		{
			list.AddRange(orderedRulesForLevel);
		}
		if (orderedRulesForLevel2 != null && orderedRulesForLevel2.Count > 0)
		{
			list.AddRange(orderedRulesForLevel2);
		}
		if (orderedRulesForLevel3 != null && orderedRulesForLevel3.Count > 0)
		{
			list.AddRange(orderedRulesForLevel3);
		}
		if (orderedRulesForLevel4 != null && orderedRulesForLevel4.Count > 0)
		{
			list.AddRange(orderedRulesForLevel4);
		}
		IEnumerable<QueryRule> enumerable = list;
		if (publishingDate.HasValue)
		{
			enumerable = list.Where((QueryRule rule) => (!rule.StartDate.HasValue || (rule.StartDate.HasValue && rule.StartDate <= publishingDate.Value)) && (!rule.EndDate.HasValue || (rule.EndDate.HasValue && rule.EndDate >= publishingDate.Value)));
		}
		if (sourceId.HasValue)
		{
			enumerable = enumerable.Where((QueryRule rule) => DoesSourceSatisfyContextCondition(rule, sourceId.Value));
		}
		if (userSegmentId != Guid.Empty)
		{
			enumerable = enumerable.Where((QueryRule rule) => DoesUserSegmentSatisfyContextCondition(rule, userSegmentId));
		}
		if (categoryTermSetId != Guid.Empty)
		{
			enumerable = enumerable.Where((QueryRule rule) => DoesCategorySatisfyContextCondition(rule, categoryTermSetId, category));
		}
		Dictionary<Guid, QueryRuleGroup> dictionary = new Dictionary<Guid, QueryRuleGroup>();
		foreach (QueryRuleGroup item in groupCollection)
		{
			dictionary.Add(item.Id, item);
		}
		IEnumerable<QueryRule> enumerable2 = enumerable;
		IEnumerable<Microsoft.Office.Server.Search.Query.Rules.BestBet> enumerable3 = null;
		switch (filterType)
		{
		case FilterType.Query:
			enumerable2 = GetQueryRulesForQuery(filterValue, filter.Owner.Context.Web, enumerable, out debuggabilityDataDictionary, sourceId);
			break;
		case FilterType.PromotedResultContains:
			enumerable3 = GetRequiredBestBets(ruleManager, enumerable, filter);
			enumerable2 = GetQueryRulesForBestBetContains(filterValue, enumerable, enumerable3);
			break;
		case FilterType.Expired:
			enumerable2 = GetExpiredQueryRules(list, publishingDate);
			break;
		case FilterType.ToReview:
			enumerable2 = GetToReviewQueryRules(list, publishingDate);
			break;
		case FilterType.HasResultBlocks:
			enumerable2 = GetQueryRulesWithResultBlocks(enumerable);
			break;
		case FilterType.HasChangeQueries:
			enumerable2 = GetQueryRulesWithChangeQueries(enumerable);
			break;
		case FilterType.HasPromotedResults:
			enumerable2 = GetQueryRulesWithPromotedResults(enumerable);
			break;
		case FilterType.AllActive:
			enumerable2 = GetActiveQueryRules(enumerable);
			break;
		case FilterType.AllInactive:
			enumerable2 = GetInActiveQueryRules(enumerable);
			break;
		}
		Dictionary<Guid, GroupStats> dictionary2 = PrepareGroupStatistics(enumerable2, groupCollection);
		if (filterType != FilterType.PromotedResultContains)
		{
			enumerable3 = GetRequiredBestBets(ruleManager, enumerable2, filter);
		}
		Dictionary<string, int> perLevelRuleCounts = PreparePerLevelRuleCounts(enumerable2);
		QueryRule queryRule = null;
		DataRow dataRow = null;
		foreach (QueryRule item2 in enumerable2)
		{
			QueryRuleDebuggabilityData debuggingData = null;
			if (debuggabilityDataDictionary != null && debuggabilityDataDictionary.ContainsKey(item2.Id))
			{
				debuggingData = debuggabilityDataDictionary[item2.Id];
			}
			if ((item2.GroupId.HasValue && queryRule == null) || (item2.GroupId.HasValue && queryRule != null && !queryRule.GroupId.HasValue) || (item2.GroupId.HasValue && queryRule != null && queryRule.GroupId.HasValue && queryRule.GroupId.Value != item2.GroupId.Value))
			{
				DataRow row = dataTable.NewRow();
				AddGroupRow(item2, ref row, dictionary, filterType != FilterType.None, dictionary2, perLevelRuleCounts);
				dataTable.Rows.Add(row);
			}
			if ((queryRule != null && queryRule.GroupId.HasValue && !item2.GroupId.HasValue) || (queryRule != null && queryRule.GroupId.HasValue && item2.GroupId.HasValue && queryRule.GroupId.Value != item2.GroupId.Value))
			{
				dataRow[IsLastInGroup] = true;
			}
			DataRow row2 = dataTable.NewRow();
			AddRow(item2, enumerable3, ref row2, dictionary, debuggingData, filter, ssaId, filterType, dictionary2, activeSources, userSegments, perLevelRuleCounts, editPageUrlBuilder);
			dataTable.Rows.Add(row2);
			queryRule = item2;
			dataRow = row2;
		}
		return dataTable;
	}

	private static IEnumerable<Microsoft.Office.Server.Search.Query.Rules.BestBet> GetRequiredBestBets(QueryRuleManager ruleManager, IEnumerable<QueryRule> filteredRules, SearchObjectFilter filter)
	{
		List<Microsoft.Office.Server.Search.Query.Rules.BestBet> list = new List<Microsoft.Office.Server.Search.Query.Rules.BestBet>();
		IEnumerable<QueryRule> enumerable = filteredRules.Where((QueryRule rule) => rule.AssignBestBetsAction != null);
		if (enumerable == null || enumerable.Count() <= 0)
		{
			return list;
		}
		IEnumerable<SearchObjectLevel> enumerable2 = enumerable.Select((QueryRule rule) => rule.Owner.Level);
		if (enumerable2 == null || enumerable2.Count() <= 0)
		{
			return list;
		}
		enumerable2 = enumerable2.Distinct();
		SPContext context = filter.Owner.Context;
		if (enumerable2.Contains(SearchObjectLevel.SPWeb))
		{
			SearchObjectOwner webOwner = new SearchObjectOwner(SearchObjectLevel.SPWeb, context.Web);
			AddBestBetsForALevel(ruleManager, list, webOwner);
		}
		if (enumerable2.Contains(SearchObjectLevel.SPSite))
		{
			SearchObjectOwner webOwner2 = new SearchObjectOwner(SearchObjectLevel.SPSite, context.Web);
			AddBestBetsForALevel(ruleManager, list, webOwner2);
		}
		if (enumerable2.Contains(SearchObjectLevel.SPSiteSubscription))
		{
			SearchObjectOwner webOwner3 = new SearchObjectOwner(SearchObjectLevel.SPSiteSubscription, context.Web);
			AddBestBetsForALevel(ruleManager, list, webOwner3);
		}
		if (enumerable2.Contains(SearchObjectLevel.Ssa))
		{
			SearchObjectOwner webOwner4 = new SearchObjectOwner(SearchObjectLevel.Ssa, context.Web);
			AddBestBetsForALevel(ruleManager, list, webOwner4);
		}
		return list;
	}

	private static void AddBestBetsForALevel(QueryRuleManager ruleManager, List<Microsoft.Office.Server.Search.Query.Rules.BestBet> bestBets, SearchObjectOwner webOwner)
	{
		SearchObjectFilter filter = new SearchObjectFilter(webOwner);
		Microsoft.Office.Server.Search.Query.Rules.BestBetCollection bestBets2 = ruleManager.GetBestBets(filter);
		if (bestBets2 != null && bestBets2.Count >= 0)
		{
			bestBets.AddRange(bestBets2);
		}
	}

	private static Dictionary<string, int> PreparePerLevelRuleCounts(IEnumerable<QueryRule> filteredRules)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary.Add("System", filteredRules.Count((QueryRule rule) => rule.Owner.Level == SearchObjectLevel.Ssa && rule.IsSystem));
		dictionary.Add(SearchObjectLevel.Ssa.ToString(), filteredRules.Count((QueryRule rule) => rule.Owner.Level == SearchObjectLevel.Ssa && !rule.IsSystem));
		dictionary.Add(SearchObjectLevel.SPSiteSubscription.ToString(), filteredRules.Count((QueryRule rule) => rule.Owner.Level == SearchObjectLevel.SPSiteSubscription));
		dictionary.Add(SearchObjectLevel.SPSite.ToString(), filteredRules.Count((QueryRule rule) => rule.Owner.Level == SearchObjectLevel.SPSite));
		dictionary.Add(SearchObjectLevel.SPWeb.ToString(), filteredRules.Count((QueryRule rule) => rule.Owner.Level == SearchObjectLevel.SPWeb));
		return dictionary;
	}

	private static Dictionary<Guid, GroupStats> PrepareGroupStatistics(IEnumerable<QueryRule> filteredRules, QueryRuleGroupCollection groupCollection)
	{
		Dictionary<Guid, GroupStats> dictionary = new Dictionary<Guid, GroupStats>();
		IEnumerable<QueryRule> source = filteredRules.Where((QueryRule qr) => qr.GroupId.HasValue);
		HashSet<Guid> source2 = new HashSet<Guid>(source.Select((QueryRule qr) => qr.GroupId.Value));
		IEnumerable<Guid> enumerable = source2.Distinct();
		foreach (Guid groupId in enumerable)
		{
			GroupStats groupStats = new GroupStats();
			groupStats.Id = groupId;
			groupStats.RulesInGroup = groupCollection[groupId].QueryRules.Count;
			Func<QueryRule, bool> predicate = (QueryRule qr) => qr.GroupId.Value == groupId;
			groupStats.RulesInFilteredList = source.Where(predicate).Count();
			groupStats.ShouldStyleNextRuleDeactivated = false;
			dictionary.Add(groupId, groupStats);
		}
		return dictionary;
	}

	private static bool DoesSourceSatisfyContextCondition(QueryRule rule, Guid sourceId)
	{
		if (rule == null)
		{
			return false;
		}
		if (rule.ContextConditions == null || rule.ContextConditions.Count <= 0)
		{
			return true;
		}
		IEnumerable<SourceContextCondition> enumerable = from cc in rule.ContextConditions
			where cc is SourceContextCondition
			select cc as SourceContextCondition;
		if (enumerable == null || enumerable.Count() <= 0)
		{
			return true;
		}
		SourceContextCondition sourceContextCondition = enumerable.FirstOrDefault((SourceContextCondition c) => c.SourceId == sourceId);
		if (sourceContextCondition != null)
		{
			return true;
		}
		return false;
	}

	private static bool DoesCategorySatisfyContextCondition(QueryRule rule, Guid categoryTermSetId, Guid categoryTermId)
	{
		if (rule == null)
		{
			return false;
		}
		if (rule.ContextConditions == null || rule.ContextConditions.Count <= 0)
		{
			return true;
		}
		IEnumerable<CategoryContextCondition> enumerable = from cc in rule.ContextConditions
			where cc is CategoryContextCondition
			select cc as CategoryContextCondition;
		if (enumerable == null || enumerable.Count() <= 0)
		{
			return true;
		}
		CategoryContextCondition categoryContextCondition = enumerable.FirstOrDefault((CategoryContextCondition c) => (c.TermSetId == categoryTermSetId && c.TermId == categoryTermId) || (c.TermSetId == categoryTermSetId && c.TermId == Guid.Empty));
		if (categoryContextCondition != null)
		{
			return true;
		}
		return false;
	}

	private static bool DoesUserSegmentSatisfyContextCondition(QueryRule rule, Guid userSegmentId)
	{
		if (rule == null)
		{
			return false;
		}
		if (rule.ContextConditions == null || rule.ContextConditions.Count <= 0)
		{
			return true;
		}
		IEnumerable<UserSegmentContextCondition> enumerable = from cc in rule.ContextConditions
			where cc is UserSegmentContextCondition
			select cc as UserSegmentContextCondition;
		if (enumerable == null || enumerable.Count() <= 0)
		{
			return true;
		}
		UserSegmentContextCondition userSegmentContextCondition = enumerable.FirstOrDefault((UserSegmentContextCondition c) => c.UserSegmentId == userSegmentId);
		if (userSegmentContextCondition != null)
		{
			return true;
		}
		return false;
	}

	private static List<QueryRule> GetOrderedRulesForLevel(QueryRuleCollection allRules, SearchObjectLevel filterLevel)
	{
		IEnumerable<QueryRule> source = allRules.Where((QueryRule queryRule) => queryRule.Owner.Level == filterLevel);
		IOrderedEnumerable<QueryRule> orderedEnumerable = source.OrderByDescending((QueryRule r) => r.LastModified);
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		List<QueryRule> list = new List<QueryRule>();
		foreach (QueryRule rule in orderedEnumerable)
		{
			if (!rule.GroupId.HasValue)
			{
				list.Add(rule);
			}
			else if (!dictionary.ContainsKey(rule.GroupId.Value))
			{
				IEnumerable<QueryRule> collection = from r in source
					where r.GroupId.HasValue && r.GroupId.Value == rule.GroupId.Value
					orderby r.OrderInGroup
					select r;
				list.AddRange(collection);
				dictionary.Add(rule.GroupId.Value, value: true);
			}
		}
		return list;
	}

	private static IEnumerable<QueryRule> GetInActiveQueryRules(IEnumerable<QueryRule> rulesForFiltering)
	{
		if (rulesForFiltering == null || rulesForFiltering.Count() <= 0)
		{
			return new List<QueryRule>();
		}
		return rulesForFiltering.Where((QueryRule rule) => !rule.IsActive);
	}

	private static IEnumerable<QueryRule> GetActiveQueryRules(IEnumerable<QueryRule> rulesForFiltering)
	{
		if (rulesForFiltering == null || rulesForFiltering.Count() <= 0)
		{
			return new List<QueryRule>();
		}
		return rulesForFiltering.Where((QueryRule rule) => rule.IsActive);
	}

	private static IEnumerable<QueryRule> GetQueryRulesWithPromotedResults(IEnumerable<QueryRule> rulesForFiltering)
	{
		if (rulesForFiltering == null || rulesForFiltering.Count() <= 0)
		{
			return new List<QueryRule>();
		}
		return rulesForFiltering.Where((QueryRule rule) => rule.AssignBestBetsAction != null && rule.AssignBestBetsAction.BestBetIds != null && rule.AssignBestBetsAction.BestBetIds.Count > 0);
	}

	private static IEnumerable<QueryRule> GetQueryRulesWithChangeQueries(IEnumerable<QueryRule> rulesForFiltering)
	{
		if (rulesForFiltering == null || rulesForFiltering.Count() <= 0)
		{
			return new List<QueryRule>();
		}
		return rulesForFiltering.Where((QueryRule rule) => rule.ChangeQueryAction != null);
	}

	private static IEnumerable<QueryRule> GetQueryRulesWithResultBlocks(IEnumerable<QueryRule> rulesForFiltering)
	{
		if (rulesForFiltering == null || rulesForFiltering.Count() <= 0)
		{
			return new List<QueryRule>();
		}
		return rulesForFiltering.Where((QueryRule rule) => rule.CreateResultBlockActions != null && rule.CreateResultBlockActions.Count > 0);
	}

	private static IEnumerable<QueryRule> GetToReviewQueryRules(IEnumerable<QueryRule> rulesForFiltering, DateTime? publishingDate)
	{
		if (rulesForFiltering == null || rulesForFiltering.Count() <= 0)
		{
			return new List<QueryRule>();
		}
		DateTime filterTime = DateTime.UtcNow;
		if (publishingDate.HasValue)
		{
			return rulesForFiltering.Where((QueryRule rule) => rule.ReviewDate.HasValue && rule.ReviewDate <= filterTime && (!rule.StartDate.HasValue || rule.StartDate <= publishingDate.Value));
		}
		return rulesForFiltering.Where((QueryRule rule) => rule.ReviewDate.HasValue && rule.ReviewDate <= filterTime);
	}

	private static IEnumerable<QueryRule> GetExpiredQueryRules(IEnumerable<QueryRule> rulesForFiltering, DateTime? publishingDate)
	{
		if (rulesForFiltering == null || rulesForFiltering.Count() <= 0)
		{
			return new List<QueryRule>();
		}
		DateTime filterTime = DateTime.UtcNow;
		if (publishingDate.HasValue)
		{
			return rulesForFiltering.Where((QueryRule rule) => rule.EndDate.HasValue && rule.EndDate < filterTime && (!rule.StartDate.HasValue || rule.StartDate <= publishingDate.Value));
		}
		return rulesForFiltering.Where((QueryRule rule) => rule.EndDate.HasValue && rule.EndDate < filterTime);
	}

	private static IEnumerable<QueryRule> GetQueryRulesForBestBetContains(string filterValue, IEnumerable<QueryRule> rulesForFiltering, IEnumerable<Microsoft.Office.Server.Search.Query.Rules.BestBet> bestBets)
	{
		if (rulesForFiltering == null || rulesForFiltering.Count() <= 0)
		{
			yield break;
		}
		if (string.IsNullOrEmpty(filterValue))
		{
			foreach (QueryRule item in rulesForFiltering)
			{
				yield return item;
			}
			yield break;
		}
		IEnumerable<Guid> matchingBestBetIds = from bestbet in bestBets
			where (!string.IsNullOrEmpty(bestbet.Title) && bestbet.Title.Contains(filterValue)) || (!string.IsNullOrEmpty(bestbet.Description) && bestbet.Description.Contains(filterValue)) || (bestbet.Url != null && bestbet.Url.ToString().Contains(filterValue))
			select bestbet.Id;
		foreach (QueryRule rule in rulesForFiltering)
		{
			if (rule.AssignBestBetsAction == null)
			{
				continue;
			}
			BestBetIdCollection bestBetIds = rule.AssignBestBetsAction.BestBetIds;
			foreach (Guid bbId in bestBetIds)
			{
				if (matchingBestBetIds.Contains(bbId))
				{
					yield return rule;
				}
			}
		}
	}

	private static IEnumerable<QueryRule> GetQueryRulesForQuery(string filterValue, SPWeb currentWeb, IEnumerable<QueryRule> allRules, out Dictionary<Guid, QueryRuleDebuggabilityData> debuggabilityDataDictionary, Guid? sourceId)
	{
		debuggabilityDataDictionary = new Dictionary<Guid, QueryRuleDebuggabilityData>();
		if (string.IsNullOrEmpty(filterValue))
		{
			return allRules;
		}
		List<Guid> filteredRuleIds = new List<Guid>();
		Dictionary<string, Microsoft.Office.Server.Search.Query.Query> dictionary = new Dictionary<string, Microsoft.Office.Server.Search.Query.Query>();
		KeywordQuery keywordQuery = new KeywordQuery(currentWeb);
		keywordQuery.QueryText = filterValue;
		keywordQuery.Properties["EvaluationOnly"] = true;
		keywordQuery.SourceId = (sourceId.HasValue ? sourceId.Value : new Guid("8413CD39-2156-4E00-B54D-11EFD9ABDB89"));
		dictionary.Add("Evaluation Results", keywordQuery);
		SearchExecutor searchExecutor = new SearchExecutor();
		Dictionary<string, ResultTableCollection> dictionary2 = null;
		try
		{
			dictionary2 = searchExecutor.ExecuteQueries(dictionary);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2228864u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exception while evaluating query rules for filter value: {0}, Exception: {1}", filterValue, Logs.ExceptionInfo(ex));
			throw;
		}
		if (dictionary2.ContainsKey("Evaluation Results"))
		{
			ResultTableCollection resultTableCollection = dictionary2["Evaluation Results"];
			ResultTable resultTable = resultTableCollection.Filter("TableType", "EvaluationResults").First();
			foreach (DataRow row in resultTable.Table.Rows)
			{
				if (row.IsNull("QueryRuleId"))
				{
					continue;
				}
				QueryRuleDebuggabilityData queryRuleDebuggabilityData = new QueryRuleDebuggabilityData();
				queryRuleDebuggabilityData.ShouldDisableChangeQueryAction = false;
				Guid guid = (Guid)row["QueryRuleId"];
				filteredRuleIds.Add(guid);
				if (!row.IsNull("MatchedConditionId"))
				{
					queryRuleDebuggabilityData.MatchingCondition = (Guid)row["MatchedConditionId"];
					string text = row["BoundVariables"] as string;
					string[] array = text.Split(new string[1] { ">,<" }, StringSplitOptions.RemoveEmptyEntries);
					string[] array2 = array;
					foreach (string text2 in array2)
					{
						if (!string.IsNullOrEmpty(text2) && !text2.Contains("}=<>"))
						{
							string text3 = SPSearchUtility.DecodeQueryRuleEvaluationFieldValue(text2.Replace("<", string.Empty).Replace(">", string.Empty));
							if (!string.IsNullOrEmpty(text3))
							{
								queryRuleDebuggabilityData.BoundVariables.Add(text3);
							}
						}
					}
				}
				string input = row["QueryActionQueries"] as string;
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				Dictionary<string, string> dictionary3 = javaScriptSerializer.Deserialize<Dictionary<string, string>>(input) ?? null;
				queryRuleDebuggabilityData.ActionQueries = null;
				if (dictionary3 != null)
				{
					queryRuleDebuggabilityData.ActionQueries = dictionary3.ToDictionary((KeyValuePair<string, string> x) => Guid.Parse(x.Key), (KeyValuePair<string, string> x) => x.Value);
				}
				string input2 = row["QueryActionTooltips"] as string;
				Dictionary<string, string> dictionary4 = javaScriptSerializer.Deserialize<Dictionary<string, string>>(input2) ?? null;
				queryRuleDebuggabilityData.ActionTooltips = null;
				if (dictionary4 != null)
				{
					queryRuleDebuggabilityData.ActionTooltips = dictionary4.ToDictionary((KeyValuePair<string, string> x) => Guid.Parse(x.Key), (KeyValuePair<string, string> x) => x.Value);
				}
				string input3 = row["QueryActionBlockTitles"] as string;
				Dictionary<string, string> dictionary5 = javaScriptSerializer.Deserialize<Dictionary<string, string>>(input3) ?? null;
				queryRuleDebuggabilityData.BlockTitles = null;
				if (dictionary5 != null)
				{
					queryRuleDebuggabilityData.BlockTitles = dictionary5.ToDictionary((KeyValuePair<string, string> x) => Guid.Parse(x.Key), (KeyValuePair<string, string> x) => x.Value);
				}
				debuggabilityDataDictionary.Add(guid, queryRuleDebuggabilityData);
			}
		}
		IEnumerable<QueryRule> enumerable = allRules.Where((QueryRule rule) => filteredRuleIds.Contains(rule.Id));
		if (enumerable == null || enumerable.Count() <= 0)
		{
			return enumerable;
		}
		IEnumerable<QueryRule> enumerable2 = enumerable.Where((QueryRule rule) => rule.ChangeQueryAction != null && rule.IsActive);
		if (enumerable2 != null && enumerable2.Count() > 1)
		{
			foreach (QueryRule item in enumerable2)
			{
				if (!debuggabilityDataDictionary.ContainsKey(item.Id))
				{
					ULS.SendTraceTag(2446681u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Rule with Id %s exists in the filtered list but does not have any debugging data", item.Id.ToString());
				}
				else
				{
					debuggabilityDataDictionary[item.Id].ShouldDisableChangeQueryAction = true;
				}
			}
		}
		return enumerable;
	}

	internal static ListItem[] GetFiltersList()
	{
		List<ListItem> list = new List<ListItem>();
		list.Add(new ListItem(StringResourceManager.GetString(LocStringId.ListQueryRules_FilterTestAQuery_Text), FilterType.Query.ToString()));
		list.Add(new ListItem(StringResourceManager.GetString(LocStringId.ListQueryRules_FilterPromotedResultContains_Text), FilterType.PromotedResultContains.ToString()));
		list.Add(new ListItem(StringResourceManager.GetString(LocStringId.ListQueryRules_FilterActive_Text), FilterType.AllActive.ToString()));
		list.Add(new ListItem(StringResourceManager.GetString(LocStringId.ListQueryRules_FilterInactive_Text), FilterType.AllInactive.ToString()));
		list.Add(new ListItem(StringResourceManager.GetString(LocStringId.ListQueryRules_FilterRequiresReview_Text), FilterType.ToReview.ToString()));
		list.Add(new ListItem(StringResourceManager.GetString(LocStringId.ListQueryRules_FilterExpired_Text), FilterType.Expired.ToString()));
		list.Add(new ListItem(StringResourceManager.GetString(LocStringId.ListQueryRules_FilterAddsPromotedResults_Text), FilterType.HasPromotedResults.ToString()));
		list.Add(new ListItem(StringResourceManager.GetString(LocStringId.ListQueryRules_FilterAddsResultBlocks_Text), FilterType.HasResultBlocks.ToString()));
		list.Add(new ListItem(StringResourceManager.GetString(LocStringId.ListQueryRules_FilterChangesRankedResults_Text), FilterType.HasChangeQueries.ToString()));
		return list.ToArray();
	}

	internal static void ProcessCallBackEvents(string eventArgument, QueryRuleManager ruleManager, QueryRuleCollection ruleCollection, QueryRuleGroupCollection groupCollection, SearchObjectFilter filter, Guid ssaId, UrlBuilder editRulePageUrlBuilder)
	{
		string[] array = eventArgument.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length < 2)
		{
			return;
		}
		string text = array[0];
		if (text.Equals("filter", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		string g = array[1];
		int result = -1;
		if ((!text.Equals("reorder", StringComparison.OrdinalIgnoreCase) && !text.Equals("changeprocdir", StringComparison.OrdinalIgnoreCase)) || (array.Length == 3 && int.TryParse(array[2], out result)))
		{
			Guid id = new Guid(g);
			QueryRule queryRule = ruleCollection[id];
			if (text.Equals("makecopy", StringComparison.OrdinalIgnoreCase))
			{
				SPUtility.Redirect(GetQueryRuleEditPageUrl(queryRule, filter.Level, editRulePageUrlBuilder) + "&copyrule=1", (SPRedirectFlags)64, HttpContext.Current);
			}
			else if (text.Equals("delete", StringComparison.OrdinalIgnoreCase))
			{
				ruleCollection.RemoveQueryRule(queryRule);
			}
			else if (text.Equals("deactivate", StringComparison.OrdinalIgnoreCase) && queryRule.IsActive)
			{
				queryRule.IsActive = false;
				queryRule.UpdateActiveStatus();
			}
			else if (text.Equals("activate", StringComparison.OrdinalIgnoreCase) && !queryRule.IsActive)
			{
				queryRule.IsActive = true;
				queryRule.UpdateActiveStatus();
			}
			else if (text.Equals("reorder", StringComparison.OrdinalIgnoreCase) && queryRule.GroupId.HasValue)
			{
				QueryRuleGroup queryRuleGroup = groupCollection[queryRule.GroupId.Value];
				QueryRule item = queryRuleGroup.QueryRules[queryRule.Id];
				queryRuleGroup.QueryRules.MoveTo(result, item);
				queryRuleGroup.Update();
			}
			else if (text.Equals("changeprocdir", StringComparison.OrdinalIgnoreCase) && queryRule.GroupId.HasValue)
			{
				QueryRuleGroup queryRuleGroup2 = groupCollection[queryRule.GroupId.Value];
				QueryRule queryRule2 = queryRuleGroup2.QueryRules[queryRule.Id];
				queryRule2.ProcessingDirective = (GroupProcessingDirective)result;
				queryRuleGroup2.Update();
			}
			else if (text.Equals("view", StringComparison.OrdinalIgnoreCase))
			{
				SPUtility.Redirect(GetQueryRuleEditPageUrl(queryRule, filter.Level, editRulePageUrlBuilder) + "&view=1", (SPRedirectFlags)64, HttpContext.Current);
			}
			else if (text.Equals("edit", StringComparison.OrdinalIgnoreCase))
			{
				SPUtility.Redirect(GetQueryRuleEditPageUrl(queryRule, filter.Level, editRulePageUrlBuilder), (SPRedirectFlags)64, HttpContext.Current);
			}
		}
	}

	internal static string GetQueryRuleEditPageUrl(QueryRule rule, SearchObjectLevel level, UrlBuilder editRuleUrlBuilder)
	{
		string empty = string.Empty;
		editRuleUrlBuilder.SetParam("Id", rule.Id.ToString());
		if (level == SearchObjectLevel.Ssa)
		{
			SPUtility.DetermineRedirectUrl(editRuleUrlBuilder.URL, (SPRedirectFlags)64, HttpContext.Current, string.Empty, ref empty);
		}
		else
		{
			SPUtility.DetermineRedirectUrl(editRuleUrlBuilder.URL, (SPRedirectFlags)69, HttpContext.Current, string.Empty, ref empty);
		}
		return empty;
	}

	internal static void AddScriptToPage(ListQueryRulesPage page, Control control)
	{
		string text = "QueryRulesHandler.ScriptActions";
		string postBackEventReference = ((Page)(object)page).ClientScript.GetPostBackEventReference(control, "%1");
		string text2 = StringResourceManager.GetString(LocStringId.ListQueryRules_DeleteRulesPrompt_Text);
		string text3 = StringResourceManager.GetString(LocStringId.ListQueryRules_NoSourceSelected_Text);
		string text4 = StringResourceManager.GetString(LocStringId.ListQueryRules_NoQueryRulesSelected_Text);
		string text5 = StringResourceManager.GetString(LocStringId.ListQueryRules_FilterTestAQueryDisabledPrompt_Text);
		string text6 = StringResourceManager.GetString(LocStringId.ListQueryRules_FilterTestAQueryEnabledPrompt_Text);
		string text7 = StringResourceManager.GetString(LocStringId.ListQueryRules_PromotedResultsContainsPrompt_Text);
		string clientID = page.FilterListControl.ClientID;
		string clientID2 = page.FilterTextControl.ClientID;
		string clientID3 = page.FilterLinkControl.ClientID;
		string clientID4 = page.UserSegmentListControl.ClientID;
		string clientID5 = page.CategoryListControl.ClientID;
		string clientID6 = page.SourceListControl.ClientID;
		string text8 = "var arrFilterCtrlMap = [];";
		int num = 0;
		foreach (ListItem item in page.FilterListControl.Items)
		{
			if (Enum.TryParse<FilterType>(item.Value, out var result))
			{
				switch (result)
				{
				case FilterType.Query:
				{
					object obj9 = text8;
					text8 = string.Concat(obj9, "\n arrFilterCtrlMap[", num, "] = '", SPHttpUtility.EcmaScriptStringLiteralEncode(clientID2), "';");
					break;
				}
				case FilterType.Expired:
				{
					object obj8 = text8;
					text8 = string.Concat(obj8, "\n arrFilterCtrlMap[", num, "] = '';");
					break;
				}
				case FilterType.PromotedResultContains:
				{
					object obj7 = text8;
					text8 = string.Concat(obj7, "\n arrFilterCtrlMap[", num, "] = '", SPHttpUtility.EcmaScriptStringLiteralEncode(clientID2), "';");
					break;
				}
				case FilterType.ToReview:
				{
					object obj6 = text8;
					text8 = string.Concat(obj6, "\n arrFilterCtrlMap[", num, "] = '';");
					break;
				}
				case FilterType.HasResultBlocks:
				{
					object obj5 = text8;
					text8 = string.Concat(obj5, "\n arrFilterCtrlMap[", num, "] = '';");
					break;
				}
				case FilterType.HasChangeQueries:
				{
					object obj4 = text8;
					text8 = string.Concat(obj4, "\n arrFilterCtrlMap[", num, "] = '';");
					break;
				}
				case FilterType.HasPromotedResults:
				{
					object obj3 = text8;
					text8 = string.Concat(obj3, "\n arrFilterCtrlMap[", num, "] = '';");
					break;
				}
				case FilterType.AllActive:
				{
					object obj2 = text8;
					text8 = string.Concat(obj2, "\n arrFilterCtrlMap[", num, "] = '';");
					break;
				}
				case FilterType.AllInactive:
				{
					object obj = text8;
					text8 = string.Concat(obj, "\n arrFilterCtrlMap[", num, "] = '';");
					break;
				}
				}
				num++;
			}
		}
		string text9 = "\r\nfunction PerformAction(arguments)\r\n{\r\n   " + postBackEventReference.Replace("'%1'", "arguments") + ";\r\n}\r\nfunction ChangeQueryRuleOrder(ddlOrder)\r\n{\r\n   var pbArg = 'reorder;';\r\n   if (ddlOrder == null)\r\n      return;\r\n   if (ddlOrder.id == null || ddlOrder.id == '')\r\n      return;\r\n   var ddlPrefix = 'qrddl_';\r\n   var prefixLen = ddlPrefix.length;\r\n   var id = ddlOrder.id.substring(prefixLen);\r\n   pbArg += id;\r\n\r\n   if (ddlOrder.selectedIndex < 0)\r\n      return;\r\n   pbArg += ';' + ddlOrder.selectedIndex;\r\n   PerformAction(pbArg);\r\n} \r\n\r\nfunction ChangeQueryRuleProcDir(ddlPD)\r\n{\r\n   var pbArg = 'changeprocdir;';\r\n   if (ddlPD == null)\r\n      return;\r\n   if (ddlPD.id == null || ddlPD.id == '')\r\n      return;\r\n   var ddlPrefix = 'qrpd_';\r\n   var prefixLen = ddlPrefix.length;\r\n   var id = ddlPD.id.substring(prefixLen);\r\n   pbArg += id;\r\n\r\n   if (ddlPD.selectedIndex < 0)\r\n      return;\r\n   pbArg += ';' + ddlPD.selectedIndex;\r\n   PerformAction(pbArg);\r\n} \r\n\r\nfunction ConfirmDelete(strArguments)\r\n{\r\n   if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "'))\r\n   {\r\n      " + postBackEventReference.Replace("'%1'", "strArguments") + ";\r\n   }\r\n}\r\nvar qrmouseOutId = new Object();\r\nfunction OnMouseOutQRChkBox(chkBoxId)\r\n{\r\n   if (chkBoxId == null || chkBoxId == '')\r\n      return;\r\n\r\n   if (chkBoxId in qrmouseOutId)\r\n   {\r\n      clearTimeout(qrmouseOutId[chkBoxId]);\r\n   }\r\n\r\n   var id = window.setTimeout(function(){ChangeQRChkBoxVisibility(chkBoxId, false);}, 700);\r\n   \r\n   qrmouseOutId[chkBoxId] = id;\r\n}\r\nfunction ChangeQRChkBoxVisibility(chkBoxId, isVisible)\r\n{\r\n   if (chkBoxId == null || chkBoxId == '')\r\n      return;\r\n   var chkBox = document.getElementById(chkBoxId);\r\n   if (chkBox == null)\r\n      return;\r\n   if (chkBoxId in qrmouseOutId)\r\n   {\r\n      if (qrmouseOutId[chkBoxId] != undefined)\r\n         clearTimeout(qrmouseOutId[chkBoxId]);\r\n      delete qrmouseOutId[chkBoxId];\r\n   }\r\n   if (chkBox.checked)\r\n   {\r\n      chkBox.style.visibility = \"visible\";\r\n      return;\r\n   }\r\n\r\n   chkBox.style.visibility = isVisible ? \"visible\" : \"hidden\";\r\n}\r\nfunction Opendialog(pagename)\r\n{\r\n   var options = {width:500, height:300};\r\n   var cbPrefix = \"qrcb_\";\r\n   var chkboxes = GetAllCheckBoxesWithPrefix(cbPrefix);\r\n   var seperator = \"\";\r\n   var l = chkboxes.length;\r\n   var ids = \"\";\r\n   var cbPrefixLen = cbPrefix.length;\r\n   for (i=0; i<l; i++)\r\n   {\r\n      if (chkboxes[i] == null || chkboxes[i].checked == false)\r\n      {\r\n         continue;\r\n      }\r\n      var elemid = chkboxes[i].getAttribute(\"id\");\r\n      var id = elemid.substring(cbPrefixLen);\r\n      ids += seperator + id;\r\n      seperator = \",\";\r\n   }\r\n   if (ids == null || ids == '')\r\n   {\r\n      alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "');\r\n      return;\r\n   }\r\n   var args = new Array();\r\n   args[0] = ids;\r\n\r\n   SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { SP.UI.ModalDialog.commonModalDialogOpen(pagename, options, pdialogCallback, args); });\r\n}\r\nfunction pdialogCallback(dialogResult, returnValue)\r\n{\r\n  if (dialogResult == 1)\r\n   window.location.href = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.OriginalServerRelativeRequestUrl) + "';\r\n}\r\nfunction GetAllCheckBoxesWithPrefix(prefix)\r\n{\r\n   var cbs = new Array();\r\n   var allInputs = document.getElementsByTagName(\"INPUT\");\r\n   var l = allInputs.length;\r\n   for (i=0; i<l; i++)\r\n   {\r\n      var input = allInputs[i];\r\n      if (input == null)\r\n         continue;\r\n      var type = input.getAttribute(\"type\");\r\n      if (type == null || type != \"checkbox\")\r\n         continue;\r\n      var id = input.getAttribute(\"id\");\r\n      if (id == null || id.indexOf(prefix) != 0)\r\n         continue;\r\n      cbs.push(allInputs[i]);\r\n   }\r\n   return cbs;\r\n}\r\n   if (window.addEventListener)\r\n   {\r\n       window.addEventListener('load', function() { var ddlFilterList = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID) + "'); OnFilterLoad(ddlFilterList) }, false);\r\n   }\r\n   else\r\n   {\r\n      if (window.attachEvent)\r\n      {\r\n         window.attachEvent('onload', function() {  var ddlFilterList = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID) + "'); OnFilterLoad(ddlFilterList) });\r\n      }\r\n   }\r\nfunction OnSourceListChange()\r\n{\r\n   var tbFilterId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID2) + "';\r\n   var tbFilter = document.getElementById(tbFilterId);\r\n   var sourceListId ='" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID6) + "';\r\n   var sourceList = document.getElementById(sourceListId);\r\n   var ddlFilterList = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID) + "');\r\n\r\n   if (sourceList.selectedIndex == 0 && sourceList.options[sourceList.selectedIndex].value == '0' && ddlFilterList.selectedIndex == 0)\r\n   {\r\n      tbFilter.disabled = true;\r\n   }\r\n   else if (sourceList.selectedIndex == 0 && sourceList.options[sourceList.selectedIndex].value != '0')\r\n   {\r\n      tbFilter.disabled = false;\r\n   }\r\n   else if (sourceList.selectedIndex > 0 && sourceList.options[sourceList.selectedIndex].value == 'all')\r\n   {\r\n      tbFilter.disabled = true;\r\n   }\r\n   else\r\n   {\r\n      tbFilter.disabled = false;\r\n   }\r\n   ChangeFilterValuePrompt(sourceList, ddlFilterList, tbFilter, false);\r\n}\r\nfunction OnFilterLoad(list)\r\n{\r\n   OnFilterEvent(list, false);\r\n}\r\nfunction OnFilterEvent(list, shouldPostBack)\r\n{   \r\n" + text8 + "\r\n\r\n   if (list == null)\r\n       return;\r\n   var selInd = list.selectedIndex;\r\n   var selFilterValueCtrlId = arrFilterCtrlMap[selInd];\r\n\r\n   var tbFilterId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID2) + "';\r\n   var tbFilter = document.getElementById(tbFilterId);\r\n\r\n   var lnkFilterId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID3) + "';\r\n   var lnkFilter = document.getElementById(lnkFilterId);\r\n\r\n   var sourceListId ='" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID6) + "';\r\n   var sourceList = document.getElementById(sourceListId);\r\n\r\n\r\n   var userSegmentId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID4) + "';\r\n   var userSegment = document.getElementById(userSegmentId);\r\n\r\n   var categoryId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID5) + "';\r\n   var category = document.getElementById(categoryId);\r\n    \r\n   if (selFilterValueCtrlId != tbFilterId)\r\n   {\r\n      tbFilter.style.display = 'none';\r\n      tbFilter.parentNode.style.display = 'none';\r\n      lnkFilter.style.display = 'none';\r\n   }\r\n   else\r\n   {\r\n      tbFilter.style.display = '';\r\n      tbFilter.parentNode.style.display = '';\r\n      tbFilter.disabled = false;\r\n      lnkFilter.style.display = '';\r\n   }\r\n\r\n   if (sourceList != null && \r\n       sourceList.selectedIndex == 0 && \r\n       sourceList.options[sourceList.selectedIndex].value == '0' && \r\n       selInd == 0 && \r\n       tbFilter.style.display == '')\r\n   {\r\n      tbFilter.disabled = true;\r\n   }\r\n   else if (sourceList != null && \r\n       sourceList.selectedIndex > 0 && \r\n       sourceList.options[sourceList.selectedIndex].value == 'all' && \r\n       selInd == 0 && \r\n       tbFilter.style.display == '')\r\n   {\r\n      tbFilter.disabled = true;\r\n   }\r\n\r\n   ChangeFilterValuePrompt(sourceList, list, tbFilter, false);\r\n\r\n   if (shouldPostBack)\r\n      FilterQueryRules(selFilterValueCtrlId == tbFilterId, true);\r\n}\r\nfunction OnListChange()\r\n{\r\n   PerformAction('ListSelectionChange');\r\n}\r\nfunction OnFilterChange(list)\r\n{\r\n   OnFilterEvent(list, true);\r\n}\r\nfunction FilterQueryRules(removeFilter, keepselection)\r\n{   " + text8 + "\r\n   var ddlFilterId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID) + "';\r\n   var ddlFilter = document.getElementById(ddlFilterId);\r\n   if (ddlFilter == null || ddlFilter.selectedIndex < 0)\r\n      return;\r\n\r\n   var tbFilterId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID2) + "';\r\n   var tbFilter = document.getElementById(tbFilterId);\r\n   if (tbFilter == null)\r\n      return;\r\n\r\n   if (removeFilter == false && tbFilter.style.display == '' && tbFilter.value == '')\r\n   {\r\n      removeFilter = true;\r\n      keepselection = true;\r\n   }\r\n   var ddlSourceId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID6) + "';\r\n   var ddlSource = document.getElementById(ddlSourceId);\r\n   if (ddlSource == null || ddlSource.selectedIndex < 0)\r\n     return;\r\n\r\n   var ddlUserSegmentId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID4) + "';\r\n   var ddlUserSegment = document.getElementById(ddlUserSegmentId);\r\n   if (ddlUserSegment == null ||  ddlUserSegment.selectedIndex < 0)\r\n     return;\r\n   \r\n   var ddlCategoryId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID5) + "';\r\n   var ddlCategory = document.getElementById(ddlCategoryId);\r\n   if (ddlCategory == null || ddlCategory.selectedIndex < 0)\r\n     return;  \r\n\r\n\r\n   var pbArg = removeFilter == true ? 'filterremove;' :'filter;';\r\n   pbArg = removeFilter == true && keepselection == true ? 'filterremovekeepselection' : pbArg;\r\n   pbArg += ddlFilter.selectedIndex;\r\n   pbArg += ';' + tbFilter.value;\r\n   pbArg += ';' + ddlSource.value;\r\n   pbArg += ';' + ddlUserSegment.value;\r\n   pbArg += ';' + ddlCategory.value;\r\n   PerformAction(pbArg);\r\n}\r\nfunction OnFilterValueEvent(hasFocus)\r\n{\r\n   var tbFilterId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID2) + "';\r\n   var tbFilter = document.getElementById(tbFilterId);\r\n   var sourceListId ='" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID6) + "';\r\n   var sourceList = document.getElementById(sourceListId);\r\n   var ddlFilterList = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID) + "');\r\n   ChangeFilterValuePrompt(sourceList, ddlFilterList, tbFilter, hasFocus);\r\n}\r\nfunction ChangeFilterValuePrompt(sourceList, filterList, filterValue, hasFocus)\r\n{\r\n   if (filterList == null || filterValue == null || sourceList == null)\r\n      return;\r\n   var testAQueryDisabledPrompt = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text5) + "';\r\n   var testAQueryEnabledPrompt = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text6) + "';\r\n   var promotedResultsPrompt = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text7) + "';\r\n   var noSourceSelected = false;\r\n   if ((sourceList.selectedIndex == 0 && sourceList.options[sourceList.selectedIndex].value == '0') ||\r\n       (sourceList.selectedIndex > 0 && sourceList.options[sourceList.selectedIndex].value == 'all'))\r\n      noSourceSelected = true;\r\n\r\n   var promptValue = '';\r\n\r\n   if (filterList.selectedIndex == 0 && noSourceSelected)\r\n      promptValue = testAQueryDisabledPrompt;\r\n   else if (filterList.selectedIndex == 0 && !noSourceSelected)\r\n      promptValue = testAQueryEnabledPrompt;\r\n   else if (filterList.selectedIndex == 1)\r\n      promptValue = promotedResultsPrompt;\r\n\r\n  filterValue.title = promptValue;\r\n   if (!hasFocus && \r\n       (filterValue.value == '' ||\r\n        filterValue.value == testAQueryDisabledPrompt ||\r\n        filterValue.value == testAQueryEnabledPrompt ||\r\n        filterValue.value == promotedResultsPrompt)\r\n      )\r\n      filterValue.value = promptValue;\r\n   else if (hasFocus && \r\n             (filterValue.value == testAQueryEnabledPrompt ||\r\n              filterValue.value == promotedResultsPrompt))\r\n      filterValue.value = '';\r\n}\r\nfunction FilterBoxKeyPress(removeFilter, keepselection, e)\r\n{\r\n   if (window.event)\r\n      e = window.event;\r\n   if (e.keyCode == 13)\r\n   {\r\n      FilterQueryRules(removeFilter, keepselection);\r\n   }\r\n   return false;\r\n}\r\nfunction AddNewRule()\r\n{\r\n   var sourceListId ='" + SPHttpUtility.EcmaScriptStringLiteralEncode(clientID6) + "';\r\n   var sourceList = document.getElementById(sourceListId);\r\n   var sourceListSelectedIndex = sourceList.selectedIndex;\r\n   if (sourceList != null\r\n       && sourceListSelectedIndex == 0\r\n       && sourceList.options[sourceListSelectedIndex].value == '0')\r\n   {\r\n      alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "');\r\n   }\r\n   else if (sourceList != null\r\n       && sourceListSelectedIndex > 0\r\n       && sourceList.options[sourceListSelectedIndex].value == 'all')\r\n   {\r\n      alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "');\r\n   }\r\n   else\r\n   {\r\n\r\n      __doPostBack('__Page','addnewrule');\r\n   }\r\n}\r\n";
		SPPageContentManager.RegisterStartupScript((Page)(object)page, control.GetType(), text, text9);
	}

	internal static ListItem[] GetGroupNamesAsListItems(SearchObjectFilter filter, QueryRuleManager ruleManager)
	{
		List<ListItem> list = new List<ListItem>();
		QueryRuleGroupCollection queryRuleGroups = ruleManager.GetQueryRuleGroups(filter);
		foreach (QueryRuleGroup item in queryRuleGroups)
		{
			list.Add(new ListItem(item.Name, item.Id.ToString()));
		}
		return list.ToArray();
	}

	internal static bool IsInCentralAdmin()
	{
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			return SPContext.Current.Web.WebTemplateId == 3;
		}
		ULS.SendTraceTag(909519u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ScopesUtilities.IsInCentralAdmin was called without a site's context!");
		throw new InvalidOperationException();
	}

	internal static void AddSelectedQueryRulesToNewGroup(List<Guid> seletedIds, QueryRuleManager queryRuleManager, QueryRuleCollection ruleCollection, QueryRuleGroupCollection groupCollection, string groupName, SearchObjectFilter filter)
	{
		DataVerification.ThrowIfNull(queryRuleManager, "queryRuleManager");
		DataVerification.ThrowIfNull(seletedIds, "selectedIds");
		filter.IncludeHigherLevel = false;
		QueryRuleGroup queryRuleGroup = groupCollection.CreateQueryRuleGroup(groupName);
		AddSelectedRulesToGroup(seletedIds, groupCollection, ruleCollection, queryRuleGroup);
	}

	internal static void AddSelectedQueryRulesToExistingGroup(List<Guid> seletedIds, QueryRuleManager queryRuleManager, QueryRuleCollection ruleCollection, QueryRuleGroupCollection groupCollection, Guid existingGroupId, SearchObjectFilter filter)
	{
		DataVerification.ThrowIfNull(queryRuleManager, "queryRuleManager");
		DataVerification.ThrowIfNull(seletedIds, "selectedIds");
		filter.IncludeHigherLevel = false;
		QueryRuleGroup queryRuleGroup = groupCollection[existingGroupId];
		AddSelectedRulesToGroup(seletedIds, groupCollection, ruleCollection, queryRuleGroup);
	}

	internal static void RemoveSelectedQueryRulesFromCurrentGroup(List<Guid> seletedIds, QueryRuleManager queryRuleManager, QueryRuleCollection ruleCollection, QueryRuleGroupCollection groupCollection, SearchObjectFilter filter)
	{
		DataVerification.ThrowIfNull(queryRuleManager, "queryRuleManager");
		DataVerification.ThrowIfNull(seletedIds, "selectedIds");
		filter.IncludeHigherLevel = false;
		if (seletedIds.Count <= 0)
		{
			return;
		}
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (Guid seletedId in seletedIds)
		{
			QueryRule rule = ruleCollection[seletedId];
			QueryRuleGroup queryRuleGroup = RemoveRuleFromCurrentGroup(groupCollection, rule, shouldUpdate: false);
			if (queryRuleGroup != null)
			{
				hashSet.Add(queryRuleGroup.Id);
			}
		}
		if (hashSet.Count <= 0)
		{
			return;
		}
		IEnumerable<Guid> enumerable = hashSet.Distinct();
		foreach (Guid item in enumerable)
		{
			groupCollection[item].Update();
		}
	}

	private static void AddSelectedRulesToGroup(List<Guid> seletedIds, QueryRuleGroupCollection groups, QueryRuleCollection rules, QueryRuleGroup group)
	{
		if (seletedIds.Count <= 0)
		{
			return;
		}
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (Guid seletedId in seletedIds)
		{
			QueryRule queryRule = rules[seletedId];
			if (!queryRule.GroupId.HasValue || !(queryRule.GroupId.Value == group.Id))
			{
				QueryRuleGroup queryRuleGroup = RemoveRuleFromCurrentGroup(groups, queryRule, shouldUpdate: false);
				if (queryRuleGroup != null)
				{
					hashSet.Add(queryRuleGroup.Id);
				}
				group.QueryRules.Add(queryRule, GroupProcessingDirective.Continue);
			}
		}
		hashSet.Add(group.Id);
		if (hashSet.Count <= 0)
		{
			return;
		}
		IEnumerable<Guid> enumerable = hashSet.Distinct();
		foreach (Guid item in enumerable)
		{
			groups[item].Update();
		}
	}

	private static QueryRuleGroup RemoveRuleFromCurrentGroup(QueryRuleGroupCollection groups, QueryRule rule, bool shouldUpdate)
	{
		if (rule.GroupId.HasValue)
		{
			QueryRuleGroup queryRuleGroup = groups[rule.GroupId.Value];
			queryRuleGroup.QueryRules.Remove(rule);
			if (shouldUpdate)
			{
				queryRuleGroup.Update();
			}
			return queryRuleGroup;
		}
		return null;
	}

	public static string SerializeBestBets(BestBetData[] bestBets)
	{
		return bestBets.ToJson();
	}

	public static BestBetData[] DeserializeBestBets(string data)
	{
		return JsonSerializer.FromJson<BestBetData[]>(data);
	}

	public static string SerializeIdName(IdNameData[] blocks)
	{
		return blocks.ToJson();
	}

	public static IdNameData[] DeserializeIdName(string data)
	{
		return JsonSerializer.FromJson<IdNameData[]>(data);
	}

	public static string SerializeResultBlock(ResultBlockData[] resultBlock)
	{
		return resultBlock.ToJson(QueryTransform.GetQueryTransformPropertiesKnownTypes());
	}

	public static ResultBlockData[] DeserializeResultBlock(string data)
	{
		return JsonSerializer.FromJson<ResultBlockData[]>(data, QueryTransform.GetQueryTransformPropertiesKnownTypes());
	}

	public static string SerializeQueryBuilderState(QueryBuilderState qbState)
	{
		if (qbState != null)
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Serialize(qbState);
		}
		return string.Empty;
	}

	public static QueryBuilderState DeserializeQueryBuilderState(string data)
	{
		if (!string.IsNullOrWhiteSpace(data))
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Deserialize<QueryBuilderState>(data);
		}
		return null;
	}

	public static string GetTableScripts(EditQueryRule.PageMode mode)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script type='text/javascript'>\r\n                function RemoveFromUITable(tableId, itemId)\r\n                {\r\n                    // get table page table\r\n                    var dataTable = document.getElementById(tableId);\r\n\r\n                    // get row where itemId exist in the 0 column\r\n                    var rownum = GetRowByHiddenId(dataTable, itemId);\r\n\r\n                    if (rownum >= 0)\r\n                    {\r\n                        dataTable.deleteRow(rownum);\r\n                    }\r\n\r\n                    return dataTable.rows.length;\r\n                }\r\n\r\n                function RemoveFromPersistedData(controlId, itemId)\r\n                {\r\n                    // get control where persited data are located\r\n                    var dataCtrl = document.getElementById(controlId);\r\n\r\n                    // parse persisted data\r\n                    var data = SP.ClientContext.get_current().parseObjectFromJsonString(dataCtrl.value, true);\r\n                    for (var i = 0; i < data.length; i++)\r\n                    {\r\n                        // find object with Id field equal to itemId\r\n                        if (data[i].Id == itemId)\r\n                        {\r\n                            data.splice(i, 1);\r\n\r\n                            // serialize data back\r\n                            dataCtrl.value = System.Serialization.JavaScriptSerializer.serialize(data)\r\n                            break;\r\n                        }\r\n                    }\r\n                }\r\n\r\n                function OnRemoveIdName(tableId, itemId, persistControlId, focusCtrlId)\r\n                {\r\n                    // remove from table of names\r\n                    RemoveFromUITable(tableId, itemId)\r\n\r\n                    // persist data\r\n                    RemoveFromPersistedData(persistControlId, itemId)\r\n\r\n                    // set focus\r\n                    if (focusCtrlId != undefined && focusCtrlId != '')\r\n                    {\r\n                        var ctrl = document.getElementById(focusCtrlId);\r\n                        if (ctrl != undefined)\r\n                        {\r\n                            ctrl.focus();\r\n                        }\r\n                    }\r\n                }\r\n\r\n\r\n            // return row index of a table which has a customId set in row 0\r\n                function GetRowByHiddenId(table, customId)\r\n                {\r\n                    // search for corresponding source\r\n                    for (var row = 0; row < table.rows.length; row++)\r\n                    {\r\n                        var curRow = table.rows[row];\r\n                        if (curRow.cells.length > 0)\r\n                        {\r\n                            var curCell = curRow.cells[0];\r\n                            if (curCell.childNodes[0].nodeValue == customId)\r\n                            {\r\n                                return row;\r\n                            }\r\n                        }\r\n                    }\r\n\r\n                    return -1;\r\n                }\r\n            \r\n                function AddIdNameItem(tableId, name, id, persistId, addLinkId)\r\n                {\r\n                // get table of current source.\r\n                var table = document.getElementById(tableId);\r\n\r\n                var rownum = GetRowByHiddenId(table, id);\r\n\r\n                if (rownum >= 0)\r\n                {\r\n                    // entry with same id is already in the table\r\n                    return;\r\n                }\r\n\r\n                // add info to persistent data so it is not lost on postback\r\n                var persist = document.getElementById(persistId);\r\n                var data = SP.ClientContext.get_current().parseObjectFromJsonString(persist.value, true);\r\n                var newItem = new Object();\r\n                newItem.Id = id;\r\n                newItem.Name = name;\r\n\r\n                if (data == null)\r\n                {\r\n                    data = new Array();\r\n                }\r\n\r\n                data[data.length] = newItem;\r\n\r\n                persist.value = System.Serialization.JavaScriptSerializer.serialize(data);\r\n\r\n                tr=document.createElement('tr');\r\n\r\n                tdName=document.createElement('td');\r\n                \r\n                nameTxt=document.createTextNode(name);\r\n                tdName.appendChild(nameTxt);");
		if (mode != EditQueryRule.PageMode.ViewRuleMode)
		{
			stringBuilder.Append("\r\n                        tdRemove=document.createElement('td');\r\n                        remove=document.createElement('A');\r\n                        remove.innerHTML='");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_Remove_Link)));
			stringBuilder.Append("';\r\n                        remove.setAttribute('onclick', 'javascript:OnRemoveIdName(\\'' + tableId + '\\', \\'' + id + '\\', \\'' + persistId + '\\', \\'' + addLinkId + '\\'); return false;');\r\n                        remove.href='#'\r\n                        tdRemove.appendChild(remove);\r\n\r\n                        tdId=document.createElement('td');\r\n                        tdId.style.display='none'\r\n                        idTxt=document.createTextNode(id);\r\n                        tdId.appendChild(idTxt);\r\n\r\n                        tr.appendChild(tdId);\r\n                        tr.appendChild(tdName);\r\n                        tr.appendChild(tdRemove);\r\n                        ");
		}
		stringBuilder.Append("\r\n                    table.appendChild(tr);\r\n                    }\r\n                    </script>");
		return stringBuilder.ToString();
	}

	public static QueryBuilderState CreateQueryBuilderState(QueryTransform transform, string queryType)
	{
		QueryBuilderState queryBuilderState = new QueryBuilderState();
		if (transform == null)
		{
			return null;
		}
		queryBuilderState = new QueryBuilderState();
		queryBuilderState.QueryTemplate = transform.QueryTemplate;
		queryBuilderState.SourceId = (transform.SourceId.HasValue ? transform.SourceId.ToString() : "0");
		queryBuilderState.Properties = new Hashtable();
		if (transform.OverrideProperties != null)
		{
			foreach (KeyValuePair<string, object> overrideProperty in transform.OverrideProperties)
			{
				if (overrideProperty.Key != null && !IgnoredQueryBuilderProperties.Contains(overrideProperty.Key))
				{
					if (queryBuilderState.Properties == null)
					{
						queryBuilderState.Properties = new Hashtable();
					}
					queryBuilderState.Properties.Add(overrideProperty.Key, overrideProperty.Value);
				}
			}
		}
		if (transform.OverrideProperties != null && transform.OverrideProperties.ContainsKey("SortList"))
		{
			List<ResultSort> list = new List<ResultSort>();
			if (transform.OverrideProperties["SortList"] is SortCollection sortCollection)
			{
				foreach (Sort item in sortCollection)
				{
					if (!string.IsNullOrEmpty(item.Property))
					{
						list.Add(new ResultSort(item.Property, item.Direction));
					}
				}
				queryBuilderState.Sorts = list;
			}
		}
		if (transform.OverrideProperties != null && transform.OverrideProperties.ContainsKey("RankRules"))
		{
			List<RankRule> list2 = new List<RankRule>();
			if (transform.OverrideProperties["RankRules"] is ReorderingRuleCollection reorderingRuleCollection)
			{
				foreach (ReorderingRule item2 in reorderingRuleCollection)
				{
					list2.Add(new RankRule(item2.MatchType, item2.MatchValue, item2.Boost));
				}
				queryBuilderState.RankRules = list2;
			}
		}
		if (transform.OverrideProperties != null && transform.OverrideProperties.ContainsKey("RankingModelId"))
		{
			queryBuilderState.RankModelId = transform.OverrideProperties["RankingModelId"] as string;
		}
		return queryBuilderState;
	}

	internal static void ReadQueryBuilderState(QueryBuilderState builderState, QueryTransform transform)
	{
		ReadQueryBuilderState(builderState, transform.OverrideProperties);
	}

	private static bool IsValueObjectArray(object value)
	{
		if (value != null && value.GetType() == typeof(object[]))
		{
			return true;
		}
		return false;
	}

	private static StringCollection ConvertObjectArrayToStringCollection(object[] valueArray)
	{
		StringCollection stringCollection = new StringCollection();
		if (valueArray == null || valueArray.Count() <= 0)
		{
			return stringCollection;
		}
		foreach (object obj in valueArray)
		{
			string value = obj as string;
			if (!string.IsNullOrWhiteSpace(value))
			{
				stringCollection.Add(value);
			}
		}
		return stringCollection;
	}

	internal static void ReadQueryBuilderState(QueryBuilderState builderState, QueryTransformProperties overrideProperties)
	{
		if (builderState != null && builderState.Properties != null)
		{
			foreach (string key in builderState.Properties.Keys)
			{
				if (IgnoredQueryBuilderProperties.Contains(key))
				{
					continue;
				}
				if (!IsValueObjectArray(builderState.Properties[key]))
				{
					overrideProperties.InternalSet(key, builderState.Properties[key]);
				}
				else if (IsValueObjectArray(builderState.Properties[key]))
				{
					StringCollection stringCollection = ConvertObjectArrayToStringCollection(builderState.Properties[key] as object[]);
					if ((stringCollection == null || stringCollection.Count <= 0) && overrideProperties.ContainsKey(key))
					{
						overrideProperties.InternalStorage.Remove(key);
					}
					else
					{
						overrideProperties[key] = stringCollection;
					}
				}
			}
		}
		SortCollection sortCollection = new SortCollection();
		if (builderState != null && builderState.Sorts != null)
		{
			foreach (ResultSort sort in builderState.Sorts)
			{
				if (sort != null)
				{
					sortCollection.Add(sort.p, sort.d);
				}
			}
		}
		if (sortCollection.Count > 0)
		{
			overrideProperties["SortList"] = sortCollection;
		}
		else if (overrideProperties.ContainsKey("SortList"))
		{
			overrideProperties["SortList"] = null;
		}
		if (builderState != null && builderState.RankModelId != null)
		{
			overrideProperties["RankingModelId"] = builderState.RankModelId;
		}
		else if (overrideProperties.ContainsKey("RankingModelId"))
		{
			overrideProperties.InternalStorage.Remove("RankingModelId");
		}
		ReorderingRuleCollection reorderingRuleCollection = new ReorderingRuleCollection();
		if (builderState != null && builderState.RankRules != null)
		{
			foreach (RankRule rankRule in builderState.RankRules)
			{
				if (rankRule != null)
				{
					reorderingRuleCollection.Add(rankRule.matchType, rankRule.matchValue, rankRule.boost);
				}
			}
		}
		if (reorderingRuleCollection.Count > 0)
		{
			overrideProperties["RankRules"] = reorderingRuleCollection;
		}
		else if (overrideProperties.ContainsKey("RankRules"))
		{
			overrideProperties["RankRules"] = null;
		}
		StringCollection stringCollection2 = new StringCollection();
		if (builderState != null && builderState.Filters != null)
		{
			RefinementCategory[] filters = builderState.Filters;
			foreach (RefinementCategory refinementCategory in filters)
			{
				if (refinementCategory != null)
				{
					stringCollection2.Add(refinementCategory.ToString());
				}
			}
		}
		if (stringCollection2.Count > 0)
		{
			overrideProperties["RefinementFilters"] = stringCollection2;
		}
		else if (overrideProperties.InternalStorage.ContainsKey("RefinementFilters"))
		{
			overrideProperties.InternalStorage.Remove("RefinementFilters");
		}
	}

	internal static IEnumerable<Source> ListResultSources(FederationManager manager, SearchObjectOwner owner, bool includeInactive = false)
	{
		if (manager == null)
		{
			throw new ArgumentNullException("manager");
		}
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		SearchObjectFilter searchObjectFilter = new SearchObjectFilter(owner);
		searchObjectFilter.IncludeHigherLevel = true;
		IEnumerable<Source> source = manager.ListSources(searchObjectFilter, includeInactive);
		return source.Where((Source source2) => !IsGraphResultSource(source2));
	}

	internal static bool IsGraphResultSource(Source source)
	{
		return source.ProviderId == Microsoft.Office.Server.Search.Administration.Query.SearchProvider.GraphProviderGuid;
	}

	internal static void PopulateResultSourceDropDownList(DropDownList dropdownList, FederationManager manager, SearchObjectOwner owner, SearchObjectLevel level, bool idToUpperCase = false, bool includeInactive = false, bool excludeSourcesWithBoundVariables = false)
	{
		PopulateResultSourceDropDownList(dropdownList, ListResultSources(manager, owner, includeInactive), level, idToUpperCase, excludeSourcesWithBoundVariables);
	}

	internal static void PopulateResultSourceDropDownList(DropDownList dropdownList, IEnumerable<Source> sources, SearchObjectLevel level, bool idToUpperCase = false, bool excludeSourcesWithBoundVariables = false)
	{
		dropdownList?.Items.AddRange(GetResultSourceListItems(sources, level, idToUpperCase, excludeSourcesWithBoundVariables));
	}

	internal static ListItem[] GetResultSourceListItems(IEnumerable<Source> sources, SearchObjectLevel level, bool idToUpperCase = false, bool excludeSourcesWithBoundVariables = false)
	{
		List<ListItem> list = new List<ListItem>();
		if (sources != null)
		{
			string text = null;
			string text2 = null;
			if (level == SearchObjectLevel.SPWeb)
			{
				text = "{0}";
				text2 = StringResourceManager.GetString(LocStringId.ListResultSource_Name_SharedBySiteCollection_Text);
			}
			else
			{
				text2 = "{0}";
			}
			string text3 = StringResourceManager.GetString(LocStringId.ListResultSource_Name_SharedByTenant_Text);
			string text4 = StringResourceManager.GetString(LocStringId.ListResultSource_Name_SharedBySearchService_Text);
			string text5 = StringResourceManager.GetString(LocStringId.ListResultSource_Name_SharedBySystem_Text);
			foreach (Source item in sources.OrderBy((Source s) => s, new ListSourceComparer(CultureInfo.CurrentCulture)))
			{
				if (IsGraphResultSource(item) || (excludeSourcesWithBoundVariables && IsBoundVariablesUsed(item)))
				{
					continue;
				}
				string text6 = null;
				switch (item.Owner.Level)
				{
				case SearchObjectLevel.SPWeb:
					text6 = text;
					break;
				case SearchObjectLevel.SPSite:
					text6 = text2;
					break;
				case SearchObjectLevel.SPSiteSubscription:
					text6 = text3;
					break;
				case SearchObjectLevel.Ssa:
					text6 = (item.BuiltIn ? text5 : text4);
					break;
				}
				if (text6 != null)
				{
					string text7 = string.Format(CultureInfo.InvariantCulture, text6, new object[1] { item.Name });
					ListItem listItem = new ListItem(text7, idToUpperCase ? item.Id.ToString().ToUpperInvariant() : item.Id.ToString());
					if (!string.IsNullOrWhiteSpace(item.Description))
					{
						listItem.Attributes["title"] = item.Description;
					}
					list.Add(listItem);
				}
			}
		}
		return list.ToArray();
	}

	private static bool IsBoundVariablesUsed(Source source)
	{
		if (source.QueryTransform == null || string.IsNullOrWhiteSpace(source.QueryTransform.QueryTemplate) || source.QueryTransform.QueryTemplateParameters == null)
		{
			return false;
		}
		List<string> list = new List<string>();
		list.Add("Tag");
		list.Add("RecsURL");
		list.Add("ContentTypeId");
		list.Add("Scope");
		List<string> list2 = list;
		foreach (string item in list2)
		{
			if (source.QueryTransform.QueryTemplateParameters.Keys.Contains(item, StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true)))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsSiteTenantized(SPSite site)
	{
		if (site.WebApplication is SPAdministrationWebApplication)
		{
			return false;
		}
		if (site.SiteSubscription != null)
		{
			Guid id = site.SiteSubscription.Id.Id;
			if (id != Guid.Empty && id != SearchObjectOwner.DefaultTenantId)
			{
				return true;
			}
		}
		return false;
	}
}
