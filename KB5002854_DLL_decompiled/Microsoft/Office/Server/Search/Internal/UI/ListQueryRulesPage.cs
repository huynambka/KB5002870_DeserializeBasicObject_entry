using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ListQueryRulesPage : SearchObjectAdminPageBase, IPostBackEventHandler
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected PageLevelError pageLevelError;

	protected ToolBar PagingToolBar;

	protected SPGridViewPager Pager;

	protected ToolBarButton newQueryRuleButton;

	protected ToolBarButton orderSelectedRulesLink;

	protected DropDownList filterList;

	protected DropDownList sourceList;

	protected DropDownList userSegmentList;

	protected DropDownList categoryList;

	protected TextBox filterText;

	protected HyperLink filterLink;

	protected DateTimeControl dtcPublishDate;

	protected SPGridView gridViewListQueryRules;

	protected System.Web.UI.WebControls.Label dictionaryCompileWarnLabel;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	private QueryRuleManager queryRuleManager;

	private FederationManager federationManager;

	private QueryRuleCollection _QueryRules;

	private QueryRuleGroupCollection _QueryRuleGroups;

	internal DropDownList FilterListControl => filterList;

	internal TextBox FilterTextControl => filterText;

	internal HyperLink FilterLinkControl => filterLink;

	internal DropDownList SourceListControl => sourceList;

	internal DropDownList UserSegmentListControl => userSegmentList;

	internal DropDownList CategoryListControl => categoryList;

	private QueryRulesPageParametersReader ParmeterReader { get; set; }

	private QueryRuleManager QueryRuleManager
	{
		get
		{
			if (queryRuleManager == null)
			{
				if (_PageLevel == SearchObjectLevel.Ssa)
				{
					queryRuleManager = new QueryRuleManager(_SearchApplication as SearchServiceApplication);
				}
				else
				{
					queryRuleManager = new QueryRuleManager(_SearchApplication as SearchServiceApplicationProxy);
				}
			}
			return queryRuleManager;
		}
		set
		{
			queryRuleManager = value;
		}
	}

	private FederationManager FederationManger
	{
		get
		{
			if (federationManager == null)
			{
				if (_PageLevel == SearchObjectLevel.Ssa)
				{
					federationManager = new FederationManager(_SearchApplication as SearchServiceApplication);
				}
				else
				{
					federationManager = new FederationManager(_SearchApplication as SearchServiceApplicationProxy);
				}
			}
			return federationManager;
		}
		set
		{
			federationManager = value;
		}
	}

	private IEnumerable<Source> ResultSources { get; set; }

	private UserSegmentCollection UserSegmentCollection { get; set; }

	private QueryRuleCollection QueryRules
	{
		get
		{
			if (_QueryRules == null)
			{
				SearchObjectFilter filter = new SearchObjectFilter(_PageOwner);
				_QueryRules = QueryRuleManager.GetQueryRules(filter);
			}
			return _QueryRules;
		}
	}

	private QueryRuleGroupCollection QueryRuleGroups
	{
		get
		{
			if (_QueryRuleGroups == null)
			{
				SearchObjectFilter filter = new SearchObjectFilter(_PageOwner);
				_QueryRuleGroups = QueryRuleManager.GetQueryRuleGroups(filter);
			}
			return _QueryRuleGroups;
		}
	}

	protected override bool IsSiteSettingsUpgradeRequired()
	{
		if (!ParmeterReader.IsUpgradeValidated)
		{
			if (_PageLevel != SearchObjectLevel.SPSite)
			{
				SearchObjectLevel? pageLevel = _PageLevel;
				if (pageLevel.GetValueOrDefault() != SearchObjectLevel.SPWeb || !pageLevel.HasValue)
				{
					goto IL_0048;
				}
			}
			return true;
		}
		goto IL_0048;
		IL_0048:
		return false;
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			if (_PageLevel == SearchObjectLevel.Ssa)
			{
				string text = SPHttpUtility.HtmlEncode(string.Format(StringResourceManager.GetString(LocStringId.ManageQueryRulesSSA_PageTitle_Text), _SearchApplication.GetSearchApplicationDisplayName()));
				pageTitle.Text = text;
				pageHeader.Text = text;
			}
			ParmeterReader = new QueryRulesPageParametersReader(((Control)(object)this).Page.Request);
			ResultSources = QueryRulesUtilities.ListResultSources(FederationManger, _PageOwner);
			newQueryRuleButton.OnClientClick = "javascript:AddNewRule(); PreventDefaultNavigation(); return false;";
			newQueryRuleButton.NavigateUrl = SPUtility.OriginalServerRelativeRequestUrl + "#addnewrule";
			if (_PageLevel == SearchObjectLevel.Ssa)
			{
				orderSelectedRulesLink.OnClientClick = string.Concat("javascript:Opendialog(\"orderselectedrules.aspx?", base.PageLevelParam, "&appid=", base.SearchApplicationId, "\"); PreventDefaultNavigation(); return false;");
			}
			else
			{
				orderSelectedRulesLink.OnClientClick = "javascript:Opendialog(\"orderselectedrules.aspx?" + base.PageLevelParam + "\"); PreventDefaultNavigation(); return false;";
			}
			orderSelectedRulesLink.NavigateUrl = SPUtility.OriginalServerRelativeRequestUrl + "#orderselectedrules";
			filterText.Attributes["onfocus"] = "OnFilterValueEvent(true);";
			filterText.Attributes["onblur"] = "OnFilterValueEvent(false);";
			filterText.Attributes.Add("onkeypress", "javascript:FilterBoxKeyPress(false, true, event)");
			if (!string.IsNullOrEmpty(ParmeterReader.FilterValue))
			{
				filterText.Focus();
			}
			if (!((Page)(object)this).IsPostBack)
			{
				ListItem[] filtersList = QueryRulesUtilities.GetFiltersList();
				filterList.Items.AddRange(filtersList);
				filterList.Attributes.Add("onchange", "javascript:OnFilterChange(this)");
				if (ParmeterReader.FilterType != FilterType.None)
				{
					filterList.SelectedValue = ParmeterReader.FilterType.ToString();
				}
				dtcPublishDate.AutoPostBack = true;
				dtcPublishDate.LocaleId = ((UnsecuredLayoutsPageBase)this).Web.Locale.LCID;
				DateTime result = DateTime.UtcNow;
				if (!string.IsNullOrEmpty(ParmeterReader.PublishDate) && DateTime.TryParse(ParmeterReader.PublishDate, out result))
				{
					dtcPublishDate.SelectedDate = result;
				}
				sourceList.Attributes.Add("onchange", "javascript:OnListChange();");
				LoadResultSources();
				if (ParmeterReader.SourceId.HasValue && ParmeterReader.SourceId.Value != Guid.Empty)
				{
					sourceList.SelectedValue = ParmeterReader.SourceId.ToString();
				}
				else if (ParmeterReader.ShowAllSources)
				{
					sourceList.SelectedValue = "all";
				}
				userSegmentList.Attributes.Add("onchange", "javascript:OnListChange();");
				LoadUserSegments();
				if (Guid.TryParse(ParmeterReader.UserSegmentValue, out var _))
				{
					userSegmentList.SelectedValue = ParmeterReader.UserSegmentValue;
				}
				categoryList.Attributes.Add("onchange", "javascript:OnListChange();");
				LoadCategories();
				if (Guid.TryParse(ParmeterReader.CategoryValue, out var _) && Guid.TryParse(ParmeterReader.CategoryTermSetValue, out var _))
				{
					categoryList.SelectedValue = $"{ParmeterReader.CategoryTermSetValue},{ParmeterReader.CategoryValue}";
				}
			}
			if (!string.IsNullOrEmpty(ParmeterReader.FilterValue))
			{
				filterText.Text = SPHttpUtility.NoEncode(ParmeterReader.FilterValue);
				filterLink.ImageUrl = SPUtility.ConcatUrls(SPContext.Current.Web.ServerRelativeUrl, SPUtility.ConcatUrls(SPUtility.ContextLayoutsFolder, "images/delete.gif"));
				filterLink.NavigateUrl = "javascript:FilterQueryRules(true, false);";
			}
			dictionaryCompileWarnLabel.Visible = !string.IsNullOrWhiteSpace(ParmeterReader.FilterValue) && ParmeterReader.FilterType == FilterType.Query;
			ScriptLink.Register(((Control)(object)this).Page, "spgridview.js", false);
			if (S2LeftNav_CentralAdmin != null && S2LeftNav_Searchfarmdashboard != null && S2LeftNav_Dashboard != null && Diagnostics != null && CrawlContent != null && QueriesAndResults != null && S2LeftNav_Searchfarmdashboard_Item != null)
			{
				S2LeftNav_CentralAdmin.HRef = SearchAdminPageBase.CentralAdministrationUrl;
				S2LeftNav_Searchfarmdashboard.HRef = SearchAdminPageBase.CentralAdministrationUrl + "searchfarmdashboard.aspx";
				S2LeftNav_Dashboard.HRef = $"/searchadministration.aspx?appid={base.SearchApplicationId.ToString()}";
				Diagnostics.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Diagnostics", base.SearchApplicationId, base.IsReadOnlyMode);
				CrawlContent.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("CrawlContent", base.SearchApplicationId, base.IsReadOnlyMode);
				QueriesAndResults.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Queries", base.SearchApplicationId, base.IsReadOnlyMode);
				Diagnostics.DataBind();
				CrawlContent.DataBind();
				QueriesAndResults.DataBind();
				if (base.IsReadOnlyMode)
				{
					CrawlContent.HeaderTemplate = null;
					CrawlContent.FooterTemplate = null;
					QueriesAndResults.HeaderTemplate = null;
					QueriesAndResults.FooterTemplate = null;
				}
				S2LeftNav_Searchfarmdashboard_Item.Visible = !base.IsReadOnlyMode;
			}
			((LayoutsPageBase)this).OnLoad(e);
		}
		catch (UnauthorizedAccessException ex)
		{
			SPUtility.HandleAccessDenied((Exception)ex);
		}
		catch (SearchServiceNotFoundException ex2)
		{
			DisplayError(ex2.Message);
		}
	}

	private void DisplayError(string message)
	{
		pageLevelError.ErrorText = message;
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		QueryRulesUtilities.AddScriptToPage(this, (Control)(object)this);
		InitializeGridView(isPostBack: false);
		((WebControl)(object)gridViewListQueryRules).CssClass = "ms-qrgridview";
	}

	protected void GridView_RowDataBound(object sender, GridViewRowEventArgs e)
	{
		if (e.Row.RowType != DataControlRowType.DataRow)
		{
			return;
		}
		DataRowView dataRowView = (DataRowView)e.Row.DataItem;
		if (dataRowView == null)
		{
			return;
		}
		e.Row.CssClass = "ms-qrRow";
		if (dataRowView[QueryRulesUtilities.GroupId] != null && dataRowView[QueryRulesUtilities.GroupId] != DBNull.Value && Guid.TryParse(dataRowView[QueryRulesUtilities.GroupId].ToString(), out var result) && result != Guid.Empty)
		{
			if (dataRowView[QueryRulesUtilities.IsLastInGroup] != null && dataRowView[QueryRulesUtilities.IsLastInGroup] != DBNull.Value)
			{
				e.Row.CssClass = "ms-qrGroupRow";
				if ((bool)dataRowView[QueryRulesUtilities.IsLastInGroup])
				{
					e.Row.CssClass = "ms-qrLastGroupRow";
					AddSeperatorRow(e);
				}
			}
		}
		else
		{
			AddSeperatorRow(e);
		}
		e.Row.Cells[1].CssClass = "ms-vb-title ms-searchmenu";
		if (dataRowView[QueryRulesUtilities.IsGroupHeader] != null && dataRowView[QueryRulesUtilities.IsGroupHeader] != DBNull.Value && (bool)dataRowView[QueryRulesUtilities.IsGroupHeader])
		{
			e.Row.Cells[1].Controls.Clear();
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("h4");
			htmlGenericControl.InnerText = SPHttpUtility.HtmlEncode(dataRowView[QueryRulesUtilities.DisplayName] as string);
			e.Row.Cells[1].Controls.Add(htmlGenericControl);
		}
		if (dataRowView[QueryRulesUtilities.IsActive] != null && dataRowView[QueryRulesUtilities.IsActive] != DBNull.Value)
		{
			if ((bool)dataRowView[QueryRulesUtilities.IsActive])
			{
				e.Row.Cells[3].CssClass = "ms-qrconditions";
				e.Row.Cells[4].CssClass = "ms-qractions";
			}
			else
			{
				e.Row.Cells[3].CssClass = "ms-qrconditions-inactive";
				e.Row.Cells[4].CssClass = "ms-qractions-inactive";
			}
		}
	}

	private void AddSeperatorRow(GridViewRowEventArgs e)
	{
		Table table = ((Control)(object)gridViewListQueryRules).Controls[0] as Table;
		int rowIndex = table.Rows.GetRowIndex(e.Row);
		GridViewRow gridViewRow = new GridViewRow(rowIndex + 1, rowIndex + 1, DataControlRowType.Separator, DataControlRowState.Normal);
		gridViewRow.Height = Unit.Pixel(5);
		table.Rows.AddAt(rowIndex + 1, gridViewRow);
	}

	private void PageIndexChanging(object sender, GridViewPageEventArgs e)
	{
		((GridView)(object)gridViewListQueryRules).PageIndex = e.NewPageIndex;
		((Control)(object)gridViewListQueryRules).DataBind();
		((GridView)(object)gridViewListQueryRules).PageIndex = e.NewPageIndex;
	}

	private void LoadResultSources()
	{
		sourceList.Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.ListQueryRules_SelectASource_Text), "0"));
		QueryRulesUtilities.PopulateResultSourceDropDownList(sourceList, ResultSources, _PageLevel ?? SearchObjectLevel.Ssa);
		sourceList.Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.ListQueryRules_AllSources_Text), "all"));
		if (sourceList.Items.Count > 0)
		{
			sourceList.SelectedIndex = 0;
		}
	}

	private void LoadUserSegments()
	{
		SearchObjectFilter filter = new SearchObjectFilter(_PageOwner);
		UserSegmentCollection userSegmentCollection = (UserSegmentCollection = QueryRuleManager.GetUserSegments(filter));
		userSegmentList.Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.ListQueryRules_UserSegmentDefaultValue_Text), Guid.Empty.ToString()));
		foreach (UserSegment item in userSegmentCollection)
		{
			userSegmentList.Items.Add(new ListItem(item.DisplayName, item.Id.ToString()));
		}
	}

	private void LoadCategories()
	{
		new SearchObjectFilter(_PageOwner);
		TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
		QueryRuleCollection queryRules = QueryRules;
		categoryList.Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.ListQueryRules_CategoryDefaultValue_Text), Guid.Empty.ToString()));
		if (taxonomySession == null)
		{
			return;
		}
		foreach (QueryRule item3 in queryRules)
		{
			ContextConditionCollection contextConditions = item3.ContextConditions;
			foreach (ContextCondition item4 in contextConditions)
			{
				if (!(item4 is CategoryContextCondition categoryContextCondition))
				{
					continue;
				}
				try
				{
					Microsoft.SharePoint.Taxonomy.TermStore termStore = taxonomySession.TermStores[categoryContextCondition.TermStoreId];
					if (termStore == null)
					{
						continue;
					}
					if (categoryContextCondition.TermId != Guid.Empty)
					{
						Term term = termStore.GetTerm(categoryContextCondition.TermSetId, categoryContextCondition.TermId);
						if (term != null)
						{
							ListItem item = new ListItem(term.Name, $"{categoryContextCondition.TermSetId.ToString()},{categoryContextCondition.TermId.ToString()}");
							if (!categoryList.Items.Contains(item))
							{
								categoryList.Items.Add(item);
							}
						}
						continue;
					}
					TermSet termSet = termStore.GetTermSet(categoryContextCondition.TermSetId);
					if (termSet != null)
					{
						ListItem item2 = new ListItem(termSet.Name, $"{categoryContextCondition.TermSetId.ToString()},{categoryContextCondition.TermId.ToString()}");
						if (!categoryList.Items.Contains(item2))
						{
							categoryList.Items.Add(item2);
						}
					}
				}
				catch (ArgumentOutOfRangeException ex)
				{
					ULS.SendTraceTag(2450629u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "TaxonomyService access failed with exception: {0}", Logs.ExceptionInfo((Exception)ex));
				}
			}
		}
	}

	private void InitializeGridView(bool isPostBack)
	{
		((GridView)(object)gridViewListQueryRules).AutoGenerateColumns = false;
		((GridView)(object)gridViewListQueryRules).AllowSorting = false;
		gridViewListQueryRules.AllowGrouping = true;
		((Control)(object)gridViewListQueryRules).EnableViewState = false;
		((GridView)(object)gridViewListQueryRules).AllowPaging = false;
		((GridView)(object)gridViewListQueryRules).EmptyDataText = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ListQueryRules_EmptyDataText));
		if (isPostBack)
		{
			return;
		}
		DataTable dataSource = null;
		if (sourceList.SelectedIndex > 0)
		{
			((GridView)(object)gridViewListQueryRules).EmptyDataText = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ListQueryRules_EmptyDataText));
			SearchObjectFilter searchObjectFilter = null;
			searchObjectFilter = new SearchObjectFilter(_PageOwner);
			DateTime? publishingDate = null;
			if (!dtcPublishDate.IsDateEmpty || !string.IsNullOrEmpty(ParmeterReader.PublishDate))
			{
				publishingDate = dtcPublishDate.SelectedDate.ToUniversalTime();
			}
			Guid? sourceId = null;
			if (Guid.TryParse(sourceList.SelectedValue, out var result))
			{
				sourceId = result;
			}
			if (searchObjectFilter != null)
			{
				Guid result2 = Guid.Empty;
				if (userSegmentList.SelectedIndex > 0 && !Guid.TryParse(userSegmentList.SelectedValue, out result2))
				{
					result2 = Guid.Empty;
				}
				Guid categoryTermId = Guid.Empty;
				Guid categoryTermSetId = Guid.Empty;
				ReadSelectedCategoryInformation(out categoryTermSetId, out categoryTermId);
				try
				{
					FilterType filterType = ParmeterReader.FilterType;
					if (string.IsNullOrWhiteSpace(ParmeterReader.FilterValue) && (ParmeterReader.FilterType == FilterType.Query || ParmeterReader.FilterType == FilterType.PromotedResultContains))
					{
						filterType = FilterType.None;
					}
					dataSource = QueryRulesUtilities.GetFilteredQueryRulesDatatable(searchObjectFilter, QueryRuleManager, QueryRules, QueryRuleGroups, filterType, ParmeterReader.FilterValue, publishingDate, sourceId, result2, categoryTermSetId, categoryTermId, base.SearchApplicationId, ResultSources, UserSegmentCollection, CreateEditRulePageUrlBuilder());
				}
				catch (SearchQueryException ex)
				{
					ULS.SendTraceTag(2228835u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exception while getting query rules, Exception: {0}", Logs.ExceptionInfo((Exception)ex));
					DisplayError(ex.Message);
				}
			}
		}
		else
		{
			((GridView)(object)gridViewListQueryRules).EmptyDataText = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ListQueryRules_NoSourceListMessage_Text));
		}
		((BaseDataBoundControl)(object)gridViewListQueryRules).DataSource = dataSource;
		((Control)(object)gridViewListQueryRules).DataBind();
		gridViewListQueryRules.DataBoundHasBeenRaised = true;
	}

	private void ReadSelectedCategoryInformation(out Guid categoryTermSetId, out Guid categoryTermId)
	{
		categoryTermSetId = Guid.Empty;
		categoryTermId = Guid.Empty;
		if (categoryList.SelectedIndex > 0)
		{
			string selectedValue = categoryList.SelectedValue;
			string[] array = selectedValue.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			if (array != null && array.Length == 2)
			{
				Guid.TryParse(array[0], out categoryTermSetId);
				Guid.TryParse(array[1], out categoryTermId);
			}
		}
	}

	private void RedirectToAddNewRulePage()
	{
		UrlBuilder urlBuilder = CreateEditRulePageUrlBuilder();
		if (_PageLevel == SearchObjectLevel.Ssa)
		{
			UpgradeSiteSettingsWithRedirect(urlBuilder.URL, (SPRedirectFlags)64);
		}
		else
		{
			UpgradeSiteSettingsWithRedirect(urlBuilder.URL, (SPRedirectFlags)69);
		}
	}

	private UrlBuilder CreateEditRulePageUrlBuilder()
	{
		UrlBuilder urlBuilder = null;
		urlBuilder = ((_PageLevel == SearchObjectLevel.SPSiteSubscription) ? new UrlBuilder("SearchAdmin/editqueryrule.aspx") : new UrlBuilder("editqueryrule.aspx"));
		urlBuilder.SetParam("level", SearchObjectAdminPageBase.LevelParameterValues[_PageLevel ?? SearchObjectLevel.Ssa]);
		if (sourceList.SelectedIndex > 0)
		{
			urlBuilder.SetParam("SourceId", sourceList.SelectedItem.Value);
		}
		if (userSegmentList.SelectedIndex > 0)
		{
			urlBuilder.SetParam("UserSegment", userSegmentList.SelectedItem.Value);
		}
		if (categoryList.SelectedIndex > 0)
		{
			Guid categoryTermSetId = Guid.Empty;
			Guid categoryTermId = Guid.Empty;
			ReadSelectedCategoryInformation(out categoryTermSetId, out categoryTermId);
			urlBuilder.SetParam("Category", categoryTermId.ToString());
			urlBuilder.SetParam("CategoryTermSet", categoryTermSetId.ToString());
		}
		if (_PageLevel == SearchObjectLevel.Ssa)
		{
			urlBuilder.SetParam("appid", base.SearchApplicationId.ToString());
		}
		return urlBuilder;
	}

	private UrlBuilder CreateRedirectUrlBuilder(bool keepFilterParameter, bool keepFilterValue)
	{
		string text = SPUtility.OriginalServerRelativeRequestUrl;
		int num = text.IndexOf("?");
		if (num > -1 && text.Length > num)
		{
			text = text.Remove(num);
		}
		UrlBuilder urlBuilder = new UrlBuilder(text);
		urlBuilder.SetParam("level", SearchObjectAdminPageBase.LevelParameterValues[_PageLevel ?? SearchObjectLevel.Ssa]);
		if (_PageLevel == SearchObjectLevel.Ssa)
		{
			urlBuilder.SetParam("appid", base.SearchApplicationId.ToString());
		}
		FilterType result = FilterType.None;
		if (!Enum.TryParse<FilterType>(filterList.SelectedValue, out result))
		{
			result = FilterType.None;
		}
		string value = StringResourceManager.GetString(LocStringId.ListQueryRules_FilterTestAQueryDisabledPrompt_Text);
		string value2 = StringResourceManager.GetString(LocStringId.ListQueryRules_FilterTestAQueryEnabledPrompt_Text);
		string value3 = StringResourceManager.GetString(LocStringId.ListQueryRules_PromotedResultsContainsPrompt_Text);
		string value4 = filterText.Text.Trim();
		if (result == FilterType.Query && (filterText.Text.Equals(value, StringComparison.Ordinal) || filterText.Text.Equals(value2, StringComparison.Ordinal)))
		{
			value4 = string.Empty;
		}
		else if (result == FilterType.PromotedResultContains && filterText.Text.Equals(value3, StringComparison.Ordinal))
		{
			value4 = string.Empty;
		}
		if (keepFilterParameter && result != FilterType.None)
		{
			urlBuilder.SetParam("FilterType", result.ToString());
		}
		if (keepFilterParameter && keepFilterValue && result != FilterType.None && !string.IsNullOrEmpty(value4))
		{
			urlBuilder.SetParam("FilterValue", filterText.Text);
		}
		if (userSegmentList.SelectedIndex > 0)
		{
			urlBuilder.SetParam("UserSegment", userSegmentList.SelectedItem.Value);
		}
		if (categoryList.SelectedIndex > 0)
		{
			Guid categoryTermSetId = Guid.Empty;
			Guid categoryTermId = Guid.Empty;
			ReadSelectedCategoryInformation(out categoryTermSetId, out categoryTermId);
			urlBuilder.SetParam("Category", categoryTermId.ToString());
			urlBuilder.SetParam("CategoryTermSet", categoryTermSetId.ToString());
		}
		if (!dtcPublishDate.IsDateEmpty)
		{
			urlBuilder.SetParam("PublishDate", dtcPublishDate.SelectedDate.ToShortDateString());
		}
		if (!sourceList.SelectedValue.Equals("0"))
		{
			urlBuilder.SetParam("SourceId", sourceList.SelectedValue);
		}
		urlBuilder.SetParam("Upgraded", "1");
		return urlBuilder;
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		SearchObjectFilter searchObjectFilter = null;
		searchObjectFilter = new SearchObjectFilter(_PageOwner);
		UrlBuilder urlBuilder = null;
		if (eventArgument.StartsWith("filter"))
		{
			if (eventArgument.StartsWith("filterremove"))
			{
				urlBuilder = ((!eventArgument.StartsWith("filterremovekeepselection")) ? CreateRedirectUrlBuilder(keepFilterParameter: false, keepFilterValue: false) : CreateRedirectUrlBuilder(keepFilterParameter: true, keepFilterValue: false));
			}
			else
			{
				string[] array = eventArgument.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length > 3)
				{
					string text = array[2];
					filterText.Text = text;
				}
				urlBuilder = CreateRedirectUrlBuilder(keepFilterParameter: true, keepFilterValue: true);
			}
			if (urlBuilder != null)
			{
				UpgradeSiteSettingsWithRedirect(urlBuilder.URL, (SPRedirectFlags)64);
			}
		}
		else if (string.Equals(eventArgument, "addnewrule", StringComparison.OrdinalIgnoreCase))
		{
			RedirectToAddNewRulePage();
		}
		else
		{
			QueryRulesUtilities.ProcessCallBackEvents(eventArgument, QueryRuleManager, QueryRules, QueryRuleGroups, searchObjectFilter, base.SearchApplicationId, CreateEditRulePageUrlBuilder());
			urlBuilder = CreateRedirectUrlBuilder(keepFilterParameter: true, keepFilterValue: true);
			UpgradeSiteSettingsWithRedirect(urlBuilder.URL, (SPRedirectFlags)64);
		}
	}
}
