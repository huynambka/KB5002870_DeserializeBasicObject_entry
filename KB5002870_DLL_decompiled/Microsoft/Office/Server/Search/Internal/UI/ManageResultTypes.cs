using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ManageResultTypes : SearchObjectAdminPageBase, IPostBackEventHandler
{
	private const string priorityListColumnName = "PriorityList";

	private const string nameColumnName = "Name";

	private const string encodedNameColumnName = "ScriptEncodedName";

	private const string modifiedDateColumnName = "ModifiedDate";

	private const string ruleColumnName = "Rule";

	private const string displayTemplateUrlColumnName = "DisplayTemplateUrl";

	private const string levelGroupColumnName = "LevelGroup";

	private const string idColumnName = "ID";

	private const string hiddenMenuItemsColumnName = "HiddenMenuItems";

	private const string pageLevelNameColumnName = "PageLevelName";

	private const int maxConditionSections = 2;

	private const int maxDisplayNameLength = 32;

	protected Literal pageTitle;

	protected Literal pageHeader;

	protected Literal pageDescription;

	protected SPGridView gridView;

	protected ToolBarButton newResultTypeButton;

	protected ToolBarButton manageSiteCollectionButton;

	protected SPPageStatusSetter pageStatus;

	private ResultItemTypeManager resultTypeManager;

	private FederationManager federationManager;

	private Dictionary<string, SPListItem> displayTemplates;

	private DataTable table;

	private bool needsSyncStatusSet;

	private bool syncedStatusSet;

	internal static readonly string pageUrl = "ManageResultTypes.aspx";

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		pageTitle.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ManageResultTypes_PageTitle_Text));
		pageHeader.Text = pageTitle.Text;
		string text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ManageResultTypes_DisplayTemplateLink));
		string text2 = "javascript:HelpWindowKey(\"WSSEndUser_ConfigureResultTypes\")";
		string arg = "<a href='" + text2 + "'>" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ManageResultTypes_PageDescription_LearnMoreLink)) + "</a>";
		if (SPContext.Current != null && SPContext.Current.Site != null)
		{
			string text3 = ((!SearchAdminUtils.IsSPFSKU()) ? (SPUtility.GetWebLayoutsFolder(SPContext.Current.Site.RootWeb) + SearchAdminUtils.Pages.DisplayTemplatesView) : (SPContext.Current.Site.GetCatalog((SPListTemplateType)116).RootFolder.ServerRelativeUrl + SearchAdminUtils.Pages.DisplayTemplatesCatalog));
			string text4 = "<a href='" + SPHttpUtility.UrlPathEncode(text3, true) + "' target='_blank'>" + text + "</a>";
			text = text4;
		}
		pageDescription.Text = string.Format(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ManageResultTypes_PageDescription_Text)), text, arg);
		RegisterScripts();
		InitializeManagers();
		table = new DataTable();
		table.Locale = CultureInfo.InvariantCulture;
		ICollection<DataColumn> dataColumns = GetDataColumns();
		foreach (DataColumn item in dataColumns)
		{
			table.Columns.Add(item);
		}
		if (!((Page)(object)this).IsPostBack)
		{
			InitializeGridView();
		}
		SetActionLinks();
		if (((UnsecuredLayoutsPageBase)this).Site.ReadOnly)
		{
			pageStatus.AddStatus(StringResourceManager.GetString(LocStringId.ConfigureResultType_StatusTitle), StringResourceManager.GetString(LocStringId.ConfigureResultType_ReadOnlyMode), (SPPageStatusColor)2);
		}
	}

	protected void InitializeGridView()
	{
		table.Clear();
		((GridView)(object)gridView).AutoGenerateColumns = false;
		((GridView)(object)gridView).AllowSorting = false;
		gridView.AllowGrouping = true;
		((Control)(object)gridView).EnableViewState = false;
		ICollection<ResultItemType> resultItemTypes = resultTypeManager.GetResultItemTypes(_PageOwner, includeHigherLevel: true);
		PopulateDataTable(table, resultItemTypes);
		((BaseDataBoundControl)(object)gridView).DataSource = table;
		((Control)(object)gridView).DataBind();
		((GridView)(object)gridView).HeaderStyle.HorizontalAlign = ((!CultureInfo.CurrentCulture.TextInfo.IsRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
		gridView.DataBoundHasBeenRaised = true;
	}

	private void InitializeManagers()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		if (resultTypeManager == null)
		{
			resultTypeManager = new ResultItemTypeManager(_SearchApplication);
		}
		if (federationManager == null)
		{
			if (_SearchApplication is SearchServiceApplication)
			{
				federationManager = new FederationManager(_SearchApplication as SearchServiceApplication);
			}
			else if (_SearchApplication is SearchServiceApplicationProxy)
			{
				federationManager = new FederationManager(_SearchApplication as SearchServiceApplicationProxy);
			}
		}
		if (displayTemplates != null)
		{
			return;
		}
		displayTemplates = new Dictionary<string, SPListItem>();
		SPListItemCollection applicableDisplayTemplates = DisplayTemplateDropDown.GetApplicableDisplayTemplates("SearchResults", "Item");
		foreach (SPListItem item in (SPBaseCollection)applicableDisplayTemplates)
		{
			SPListItem val = item;
			if (!string.IsNullOrEmpty(val.Url))
			{
				string key = SPUtility.SiteRelativeUrlPrefix + val.Url;
				displayTemplates.Add(key, val);
			}
		}
	}

	protected void GridView_RowDataBound(object sender, GridViewRowEventArgs e)
	{
		if (e.Row.RowType == DataControlRowType.DataRow)
		{
			e.Row.Cells[4].CssClass += " ms-srch-admin-conditions-active";
			e.Row.Cells[5].CssClass += " ms-srch-admin-actions-active";
		}
	}

	private void PopulateDataTable(DataTable table, ICollection<ResultItemType> dataCollection)
	{
		Dictionary<SearchObjectLevel, int> dictionary = new Dictionary<SearchObjectLevel, int>();
		Dictionary<SearchObjectLevel, DropDownList> dictionary2 = new Dictionary<SearchObjectLevel, DropDownList>();
		foreach (ResultItemType item2 in dataCollection)
		{
			if (dictionary.ContainsKey(item2.Owner.Level))
			{
				dictionary[item2.Owner.Level] = dictionary[item2.Owner.Level] + 1;
			}
			else
			{
				dictionary.Add(item2.Owner.Level, 1);
			}
		}
		Dictionary<SearchObjectLevel, string> dictionary3 = new Dictionary<SearchObjectLevel, string>();
		foreach (KeyValuePair<SearchObjectLevel, int> item3 in dictionary)
		{
			string format = StringResourceManager.GetString(SearchObjectAdminPageBase.LevelGroupLSIDs[item3.Key]);
			if (_PageLevel == item3.Key)
			{
				format = StringResourceManager.GetString(SearchObjectAdminPageBase.CurrentLevelGroupLSIDs[item3.Key]);
			}
			dictionary3.Add(item3.Key, string.Format(CultureInfo.InvariantCulture, format, new object[1] { item3.Value }));
			dictionary2.Add(item3.Key, new DropDownList());
		}
		Dictionary<int, int> dictionary4 = new Dictionary<int, int>();
		SearchObjectLevel searchObjectLevel = SearchObjectLevel.SPWeb;
		int num = 1;
		foreach (ResultItemType item4 in dataCollection)
		{
			if (item4.Owner.Level != searchObjectLevel)
			{
				searchObjectLevel = item4.Owner.Level;
				num = 1;
			}
			dictionary4.Add(item4.ID, num);
			ListItem item = new ListItem(num.ToString(), item4.ID.ToString());
			dictionary2[searchObjectLevel].Items.Add(item);
			num++;
		}
		foreach (ResultItemType item5 in dataCollection)
		{
			DataRow dataRow = table.NewRow();
			if (item5.Owner.Level == _PageLevel)
			{
				CheckProperties(item5);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<select onchange='OnChangeDropDown(this, ");
			stringBuilder.Append(item5.ID.ToString());
			stringBuilder.Append(")'");
			if (item5.BuiltIn || item5.Owner.Level > _PageLevel || ((UnsecuredLayoutsPageBase)this).Site.ReadOnly)
			{
				stringBuilder.Append(" disabled");
			}
			else
			{
				stringBuilder.AppendFormat(" title='{0}'", SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ManageResultTypes_PriorityDropDown_Tooltip)));
			}
			stringBuilder.Append(">");
			foreach (ListItem item6 in dictionary2[item5.Owner.Level].Items)
			{
				stringBuilder.Append("<option value=\"");
				stringBuilder.Append(item6.Value);
				stringBuilder.Append("\"");
				if (item6.Text == dictionary4[item5.ID].ToString())
				{
					stringBuilder.Append(" selected");
				}
				stringBuilder.Append(">");
				stringBuilder.Append(item6.Text);
				stringBuilder.Append("</option>");
			}
			stringBuilder.Append("</select>");
			dataRow["PriorityList"] = stringBuilder.ToString();
			dataRow["Name"] = TrimName(item5.Name);
			dataRow["ScriptEncodedName"] = SPHttpUtility.EcmaScriptStringLiteralEncode(dataRow["Name"] as string);
			dataRow["ModifiedDate"] = item5.LastModifiedDate.ToShortDateString();
			dataRow["Rule"] = GetFormattedConditionsSection(item5.SourceID, item5.Rules);
			dataRow["DisplayTemplateUrl"] = GetFormattedActionsSection(item5.DisplayTemplateUrl);
			dataRow["LevelGroup"] = dictionary3[item5.Owner.Level];
			dataRow["ID"] = item5.ID;
			dataRow["PageLevelName"] = SearchObjectAdminPageBase.LevelParameterValues[_PageLevel.Value];
			if (item5.Owner.Level > _PageLevel || item5.BuiltIn || ((UnsecuredLayoutsPageBase)this).Site.ReadOnly)
			{
				dataRow["HiddenMenuItems"] = "DeleteResultType,EditResultType";
			}
			else
			{
				dataRow["HiddenMenuItems"] = string.Empty;
			}
			table.Rows.Add(dataRow);
		}
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		if (string.IsNullOrEmpty(eventArgument))
		{
			return;
		}
		string[] array = eventArgument.Split(';');
		if (array.Length == 0)
		{
			return;
		}
		if (array[0] == "listchange")
		{
			if (array.Length != 3)
			{
				return;
			}
			int id = int.Parse(array[1], CultureInfo.InvariantCulture);
			int id2 = int.Parse(array[2], CultureInfo.InvariantCulture);
			if (resultTypeManager != null)
			{
				ResultItemType resultItemTypeByID = resultTypeManager.GetResultItemTypeByID(id, _PageOwner);
				ResultItemType resultItemTypeByID2 = resultTypeManager.GetResultItemTypeByID(id2, _PageOwner);
				if (resultItemTypeByID != null && resultItemTypeByID2 != null)
				{
					if (resultItemTypeByID.RulePriority < resultItemTypeByID2.RulePriority)
					{
						resultItemTypeByID.RulePriority = resultItemTypeByID2.RulePriority + 1;
					}
					else
					{
						resultItemTypeByID.RulePriority = resultItemTypeByID2.RulePriority;
					}
					resultTypeManager.UpdateResultItemType(resultItemTypeByID);
				}
			}
		}
		else if (array[0] == "sync")
		{
			SyncProperties();
		}
		else if (resultTypeManager != null)
		{
			ResultItemType resultItemTypeByID3 = resultTypeManager.GetResultItemTypeByID(Convert.ToInt32(eventArgument), _PageOwner);
			if (resultItemTypeByID3 != null)
			{
				resultTypeManager.DeleteResultItemType(resultItemTypeByID3);
			}
		}
		InitializeGridView();
	}

	private ICollection<DataColumn> GetDataColumns()
	{
		List<DataColumn> list = new List<DataColumn>();
		list.Add(new DataColumn("PriorityList", typeof(string)));
		list.Add(new DataColumn("Name", typeof(string)));
		list.Add(new DataColumn("ScriptEncodedName", typeof(string)));
		list.Add(new DataColumn("ModifiedDate", typeof(string)));
		list.Add(new DataColumn("Rule", typeof(string)));
		list.Add(new DataColumn("DisplayTemplateUrl", typeof(string)));
		list.Add(new DataColumn("LevelGroup", typeof(string)));
		list.Add(new DataColumn("ID", typeof(int)));
		list.Add(new DataColumn("HiddenMenuItems", typeof(string)));
		list.Add(new DataColumn("PageLevelName", typeof(string)));
		return list;
	}

	private string TrimName(string name)
	{
		if (!string.IsNullOrEmpty(name) && name.Length > 32)
		{
			name = name.Substring(0, 32) + "...";
		}
		return name;
	}

	private string GetFormattedConditionsSection(Guid sourceId, PropertyRuleCollection rules)
	{
		string empty = string.Empty;
		empty += "<div class='ms-srch-admin-rt-gridSection'>";
		int num = 0;
		if (!sourceId.Equals(Guid.Empty))
		{
			Source source = federationManager.GetSource(sourceId, _PageOwner);
			if (source != null)
			{
				empty = empty + "<div class='ms-textLarge'>" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ManageResultTypes_Conditions_Source)) + "</div>";
				empty = empty + "<div class='ms-textSmall ms-srch-admin-ellipsis'>" + SPHttpUtility.HtmlEncode(source.Name) + "</div>";
				num++;
				if (rules.PropertyRules.Count == 0)
				{
					empty += "<br/>";
					return empty + "<div class='ms-textLarge'>" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ManageResultTypes_Conditions_AlwaysMatchesThisSource)) + "</div>";
				}
			}
		}
		else if (rules.PropertyRules.Count == 0)
		{
			return empty + "<div class='ms-textLarge'>" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ManageResultTypes_Conditions_AlwaysMatches)) + "</div>";
		}
		List<string> list = new List<string>();
		Dictionary<string, IDictionary<PropertyRuleOperator, ICollection<string>>> dictionary = new Dictionary<string, IDictionary<PropertyRuleOperator, ICollection<string>>>();
		foreach (PropertyRule propertyRule in rules.PropertyRules)
		{
			if (propertyRule.RuleNameLSID.HasValue)
			{
				list.Add(StringResourceManager.GetString(propertyRule.RuleNameLSID.Value));
				continue;
			}
			if (!dictionary.ContainsKey(propertyRule.PropertyName))
			{
				dictionary.Add(propertyRule.PropertyName, new Dictionary<PropertyRuleOperator, ICollection<string>>());
			}
			foreach (string propertyValue in propertyRule.PropertyValues)
			{
				if (!dictionary[propertyRule.PropertyName].ContainsKey(propertyRule.PropertyOperator))
				{
					dictionary[propertyRule.PropertyName].Add(propertyRule.PropertyOperator, new List<string>());
				}
				dictionary[propertyRule.PropertyName][propertyRule.PropertyOperator].Add(propertyValue);
			}
		}
		if (list.Count > 0)
		{
			if (num > 0)
			{
				empty += "<br/>";
			}
			empty += GetConditionsSubsection(StringResourceManager.GetString(LocStringId.ManageResultTypes_Conditions_CommonType), list);
			num++;
		}
		foreach (string key in dictionary.Keys)
		{
			foreach (PropertyRuleOperator key2 in dictionary[key].Keys)
			{
				if (num >= 2)
				{
					empty += "<br/>";
					empty = empty + "<div class='ms-textSmall'>" + StringResourceManager.GetString(LocStringId.ManageResultTypes_MoreConditions) + "</div>";
					return empty;
				}
				if (num > 0)
				{
					empty += "<br/>";
				}
				empty += GetConditionsSubsection(string.Format(key2.GetDescription(), key), dictionary[key][key2]);
				num++;
			}
		}
		return empty;
	}

	private string GetConditionsSubsection(string title, ICollection<string> values)
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(title))
		{
			text = text + "<div class='ms-textLarge'>" + SPHttpUtility.HtmlEncode(title) + "</div>";
		}
		text += "<div class='ms-textSmall ms-srch-admin-ellipsis'>";
		bool flag = true;
		foreach (string value in values)
		{
			if (flag)
			{
				text += SPHttpUtility.HtmlEncode(value);
				flag = false;
			}
			else
			{
				text = text + "; " + value;
			}
		}
		return text + "</div>";
	}

	private string GetFormattedActionsSection(string templateUrl)
	{
		string empty = string.Empty;
		empty += "<div class='ms-srch-admin-rt-gridSection'>";
		string text = templateUrl;
		if (displayTemplates.ContainsKey(templateUrl))
		{
			text = displayTemplates[templateUrl].Title;
		}
		empty = empty + "<div class='ms-textLarge'>" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ManageResultTypes_Actions_Template)) + "</div>";
		return empty + "<div class='ms-textSmall ms-srch-admin-ellipsis'>" + SPHttpUtility.HtmlEncode(text) + "</div>";
	}

	private void CheckProperties(ResultItemType resultType)
	{
		if (displayTemplates.ContainsKey(resultType.DisplayTemplateUrl))
		{
			string text = RichResultsUtils.ParseManagePropertyMappings(DisplayTemplateDropDown.GetPropertyMappings(displayTemplates[resultType.DisplayTemplateUrl]));
			if (((text == null && resultType.DisplayProperties != null) || (text != null && resultType.DisplayProperties == null) || !resultType.DisplayProperties.Equals(text)) && !needsSyncStatusSet)
			{
				string text2 = "<a href='javascript:SyncProperties()'>" + StringResourceManager.GetString(LocStringId.ConfigureResultType_SyncPropertiesLink) + "</a>";
				pageStatus.AddStatus(StringResourceManager.GetString(LocStringId.ConfigureResultType_PropertySyncTitle), string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ConfigureResultType_PropertySyncStatusMessage), new object[1] { text2 }), (SPPageStatusColor)2);
				needsSyncStatusSet = true;
			}
		}
	}

	private void SyncProperties()
	{
		ICollection<ResultItemType> resultItemTypes = resultTypeManager.GetResultItemTypes(_PageOwner, includeHigherLevel: false);
		foreach (ResultItemType item in resultItemTypes)
		{
			if (!displayTemplates.ContainsKey(item.DisplayTemplateUrl))
			{
				continue;
			}
			string text = RichResultsUtils.ParseManagePropertyMappings(DisplayTemplateDropDown.GetPropertyMappings(displayTemplates[item.DisplayTemplateUrl]));
			if ((text == null && item.DisplayProperties != null) || (text != null && item.DisplayProperties == null) || !item.DisplayProperties.Equals(text))
			{
				item.DisplayProperties = text;
				resultTypeManager.UpdateResultItemType(item);
				if (!syncedStatusSet)
				{
					pageStatus.AddStatus(StringResourceManager.GetString(LocStringId.ConfigureResultType_StatusTitle), StringResourceManager.GetString(LocStringId.ConfigureResultType_PropertySyncSuccessStatusMessage), (SPPageStatusColor)1);
					syncedStatusSet = true;
				}
			}
		}
	}

	private void SetActionLinks()
	{
		newResultTypeButton.NavigateUrl = ConfigureResultType.pageUrl + "?action=new&" + base.PageLevelParam;
		SPSite site = SPContext.Current.Site;
		if (site != null && UserVerification.IsSiteAuditor(site) && _PageLevel != SearchObjectLevel.SPSite)
		{
			string text = site.Url;
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
			string text2 = text;
			text = text2 + SPUtility.GetLayoutsFolder(site) + "/" + pageUrl + "?level=" + SearchObjectAdminPageBase.LevelParameterValues[SearchObjectLevel.SPSite];
			((Control)(object)manageSiteCollectionButton).Visible = true;
			manageSiteCollectionButton.NavigateUrl = text;
		}
	}

	private void RegisterScripts()
	{
		string postBackEventReference = ((Page)(object)this).ClientScript.GetPostBackEventReference((Control)(object)this, "%1");
		string text = "\r\n                    \r\n                    //\r\n                    // called when a ordering dropdown has been changed.  \r\n                    //\r\n                    function OnChangeDropDown(list, id)\r\n                    {\r\n                        var params = 'listchange;' + id + ';' + list.options[list.selectedIndex].value;\r\n                        " + postBackEventReference.Replace("'%1'", "params") + ";\r\n                    }\r\n\r\n                    function SyncProperties()\r\n                    {\r\n                        removeAllStatus(true);\r\n                        var params = 'sync;';\r\n                        " + postBackEventReference.Replace("'%1'", "params") + ";\r\n                    }\r\n            ";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__AddManageResultTypeScripts__", text);
	}
}
