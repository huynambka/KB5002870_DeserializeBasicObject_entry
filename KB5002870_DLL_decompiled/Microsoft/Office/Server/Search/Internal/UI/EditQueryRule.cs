using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Internal.UI.WebControls;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditQueryRule : SearchObjectAdminPageBase
{
	public enum PageMode
	{
		AddRuleMode,
		EditRuleMode,
		CopyRuleMode,
		ViewRuleMode
	}

	internal const string ErrorMessageSeparator = "<br/>";

	internal const string PageReferer = "source";

	internal const string ReferFromCatalogConfig = "catalogs";

	internal const string CatalogConfigPage = "ManageCatalogSources.aspx";

	internal const string PageUrl = "EditQueryRule.aspx";

	internal const string QueryIdParam = "id";

	internal const string CopyModeParam = "copyrule";

	internal const string ViewModeParam = "view";

	internal const string ResultSourceContextType = "resultsource";

	internal const string CategoryContextType = "category";

	internal const string UserSegmentContextType = "usersegment";

	protected Literal pageTitle;

	protected Literal pageHeader;

	protected PageMode mode;

	private QueryRuleManager ruleManager;

	private FederationManager sourceManager;

	private ResultItemTypeManager resultItemTypeManager;

	private string deletedConditions;

	private int maxCondition;

	protected ToolBar toolBar;

	protected ToolBarButton copyQueryRuleButton;

	protected ToolBarButton editQueryRuleButton;

	protected InputFormTextBox ruleNameTextBox;

	protected System.Web.UI.WebControls.Label pageLevelError;

	protected System.Web.UI.WebControls.Label taxonomyNotAvailable;

	protected SPPageStatusSetter pageStatus;

	protected HtmlGenericControl fireOnSourcesContextSec;

	protected System.Web.UI.WebControls.Label fireOnSources;

	protected HtmlGenericControl fireOnCategoriesContextSec;

	protected System.Web.UI.WebControls.Label fireOnCategories;

	protected HtmlGenericControl fireOnUserSegmentsContextSec;

	protected System.Web.UI.WebControls.Label fireOnUserSegments;

	protected System.Web.UI.WebControls.Label ruleAlwaysFires;

	protected PlaceHolder queryConditions;

	protected LinkButton addCondition;

	protected InputFormSection moreConditionSec;

	protected RadioButtonWithChildren allSources;

	protected RadioButtonWithChildren selectedSources;

	protected Table sourcesTable;

	protected System.Web.UI.WebControls.Label invalidSourceError;

	protected LinkButton addSource;

	protected HtmlGenericControl categoriesContextSec;

	protected RadioButtonWithChildren allCategories;

	protected RadioButtonWithChildren selectedCategories;

	protected Table categoriesTable;

	protected System.Web.UI.WebControls.Label invalidCategoryError;

	protected LinkButton addCategories;

	protected HtmlGenericControl userSegmentsContextSec;

	protected RadioButtonWithChildren allUserSegments;

	protected RadioButtonWithChildren selectedUserSegments;

	protected Table userSegmentsTable;

	protected System.Web.UI.WebControls.Label invalidUserSegmentError;

	protected LinkButton addUserSegment;

	protected Table bestBetsTable;

	protected System.Web.UI.WebControls.Label invalidPromotedResultError;

	protected LinkButton addBestBets;

	protected HtmlGenericControl promotedResultBlocksSec;

	protected Table promotedBlocksTable;

	protected HtmlGenericControl rankedResultBlocksSec;

	protected Table rankedBlocksTable;

	protected LinkButton addResultBlocks;

	protected LinkButton changeQueryLink;

	protected System.Web.UI.WebControls.Label queryTemplateDescriptionLabel;

	protected System.Web.UI.WebControls.Label queryTemplate;

	protected LinkButton changeQueryRemove;

	protected System.Web.UI.WebControls.Label sortWarning;

	protected InputFormSection publishingSec;

	protected InputFormCheckBox publishingIsActive;

	protected DateTimeControl dtcStartDate;

	protected DateTimeControl dtcEndDate;

	protected InputFormCustomValidator endDateVal;

	protected DateTimeControl dtcReviewDate;

	protected PeopleEditor contactPicker;

	protected TextBox dtcStartDateReadOnlyLiteral;

	protected TextBox dtcEndDateReadOnlyLiteral;

	protected TextBox dtcReviewDateReadOnlyLiteral;

	protected TextBox dtcPeoplePickerReadOnlyLiteral;

	protected HiddenField editRuleIdHidden;

	protected HiddenField editConditionCountHidden;

	protected HiddenField editDeletedConditionsHidden;

	protected HiddenField sourcesHidden;

	protected HiddenField categoriesHidden;

	protected HiddenField bestBetsHidden;

	protected HiddenField modifiedBestBetIdHidden;

	protected HiddenField updatedBestBetHidden;

	protected HiddenField updatedResultBlockHidden;

	protected HiddenField promotedBlocksHidden;

	protected HiddenField userSegmentsHidden;

	protected HiddenField rankedBlocksHidden;

	protected HiddenField builderReturnDataHidden;

	protected HiddenField queryTemplateHidden;

	protected HiddenField pageLevel;

	protected Button TopBtnOk;

	protected Button BottomBtnCancel;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	private IdNameData[] sourcesContext;

	private IdNameData[] categoriesContext;

	private IdNameData[] userSegmentsContext;

	internal Guid ruleId { get; set; }

	private QueryRuleManager RuleManager
	{
		get
		{
			if (ruleManager == null)
			{
				if (_PageLevel == SearchObjectLevel.Ssa)
				{
					ruleManager = new QueryRuleManager(_SearchApplication as SearchServiceApplication);
				}
				else
				{
					ruleManager = new QueryRuleManager(_SearchApplication as SearchServiceApplicationProxy);
				}
			}
			return ruleManager;
		}
	}

	private FederationManager SourceManager
	{
		get
		{
			if (sourceManager == null)
			{
				if (_PageLevel == SearchObjectLevel.Ssa)
				{
					sourceManager = new FederationManager(_SearchApplication as SearchServiceApplication);
				}
				else
				{
					sourceManager = new FederationManager(_SearchApplication as SearchServiceApplicationProxy);
				}
			}
			return sourceManager;
		}
	}

	private ResultItemTypeManager ItemTypeManager
	{
		get
		{
			if (resultItemTypeManager == null)
			{
				if (_PageLevel == SearchObjectLevel.Ssa)
				{
					resultItemTypeManager = new ResultItemTypeManager(_SearchApplication as SearchServiceApplication);
				}
				else
				{
					resultItemTypeManager = new ResultItemTypeManager(_SearchApplication as SearchServiceApplicationProxy);
				}
			}
			return resultItemTypeManager;
		}
	}

	private QueryRule Rule { get; set; }

	private QueryRule SourceRule { get; set; }

	private Microsoft.Office.Server.Search.Administration.QueryBuilderState QueryBuilderState { get; set; }

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		((Control)(object)this).Page.RegisterHiddenField(((Control)(object)this).ClientID + "deletedConditions", deletedConditions);
		((Control)(object)this).Page.RegisterHiddenField(((Control)(object)this).ClientID + "maxCondition", maxCondition.ToString());
		RegisterScripts();
		if (!string.IsNullOrEmpty(((Control)(object)this).Page.Request["__EVENTARGUMENT"]) && string.Equals(((Control)(object)this).Page.Request["__EVENTARGUMENT"], "querybuilder", StringComparison.OrdinalIgnoreCase))
		{
			RegisterLaunchQueryBuilderScripts();
		}
		string text = "changeresultblock=";
		if (!string.IsNullOrEmpty(((Control)(object)this).Page.Request["__EVENTARGUMENT"]) && ((Control)(object)this).Page.Request["__EVENTARGUMENT"].StartsWith(text, StringComparison.OrdinalIgnoreCase))
		{
			string text2 = ((Control)(object)this).Page.Request["__EVENTARGUMENT"];
			text2 = text2.Substring(text.Length);
			int num = text2.LastIndexOf(";", StringComparison.OrdinalIgnoreCase);
			string blockId = text2.Substring(0, num);
			string persistId = text2.Substring(num + 1);
			RegisterLaunchChangeResultBlockScripts(blockId, persistId);
		}
		string text3 = "viewresultblock=";
		if (!string.IsNullOrEmpty(((Control)(object)this).Page.Request["__EVENTARGUMENT"]) && ((Control)(object)this).Page.Request["__EVENTARGUMENT"].StartsWith(text3, StringComparison.OrdinalIgnoreCase))
		{
			string text4 = ((Control)(object)this).Page.Request["__EVENTARGUMENT"];
			text4 = text4.Substring(text3.Length);
			int num2 = text4.LastIndexOf(";", StringComparison.OrdinalIgnoreCase);
			string blockId2 = text4.Substring(0, num2);
			string persistId2 = text4.Substring(num2 + 1);
			RegisterLaunchViewResultBlockScripts(blockId2, persistId2);
		}
		bool flag = false;
		HashSet<int> hashSet = GetDeletedConditions();
		for (int i = 0; i < queryConditions.Controls.Count; i++)
		{
			if (!hashSet.Contains(i))
			{
				EditQueryConditionControl editQueryConditionControl = queryConditions.Controls[i] as EditQueryConditionControl;
				flag |= editQueryConditionControl.DependencyFailedWithNoTaxonomy;
			}
		}
		if (flag)
		{
			taxonomyNotAvailable.Visible = true;
		}
	}

	protected override void OnPreRenderComplete(EventArgs e)
	{
		((Page)(object)this).OnPreRenderComplete(e);
		if (mode != PageMode.ViewRuleMode)
		{
			return;
		}
		DisableControls();
		int count = queryConditions.Controls.Count;
		for (int i = 0; i < count; i++)
		{
			if (queryConditions.Controls[i] is EditQueryConditionControl editQueryConditionControl)
			{
				editQueryConditionControl.DisableControls();
			}
		}
	}

	protected override bool IsSiteSettingsUpgradeRequired()
	{
		return true;
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		DataVerification.ThrowIfNull(((Control)(object)this).Page.Request, "request");
		maxCondition = 1;
		if (!string.IsNullOrEmpty(((Control)(object)this).Page.Request.Form[((Control)(object)this).ClientID + "maxCondition"]))
		{
			maxCondition = int.Parse(((Control)(object)this).Page.Request.Form[((Control)(object)this).ClientID + "maxCondition"]);
		}
		string text = ((Page)(object)this).Request.QueryString["id"];
		string value = ((Page)(object)this).Request.QueryString["copyrule"];
		string value2 = ((Page)(object)this).Request.QueryString["view"];
		ruleId = Guid.Empty;
		if (!string.IsNullOrEmpty(text))
		{
			ruleId = new Guid(text);
			if (!string.IsNullOrEmpty(value))
			{
				mode = PageMode.CopyRuleMode;
			}
			else if (!string.IsNullOrEmpty(value2))
			{
				mode = PageMode.ViewRuleMode;
			}
			else
			{
				mode = PageMode.EditRuleMode;
			}
		}
		else
		{
			mode = PageMode.AddRuleMode;
		}
		if (ruleId != Guid.Empty)
		{
			SearchObjectFilter filter = new SearchObjectFilter(_PageOwner);
			QueryRuleCollection queryRules = RuleManager.GetQueryRules(filter);
			if (mode == PageMode.CopyRuleMode && queryRules.Contains(ruleId))
			{
				SourceRule = queryRules[ruleId];
			}
			if (!((Page)(object)this).IsPostBack)
			{
				if (!queryRules.Contains(ruleId))
				{
					throw new InvalidOperationException("Rule not found");
				}
				if (mode == PageMode.CopyRuleMode)
				{
					Rule = new QueryRule(SourceRule);
					Rule.Owner = _PageOwner;
					Rule.Consumer = _PageOwner;
				}
				else
				{
					Rule = queryRules[ruleId];
				}
				maxCondition = Rule.QueryConditions.Count;
			}
		}
		SetCalendarLocale();
		SetPageTitle();
		SetPageStatus();
		int deletedId = -1;
		string text2 = "removecondition=";
		if (!string.IsNullOrEmpty(((Control)(object)this).Page.Request["__EVENTARGUMENT"]) && ((Control)(object)this).Page.Request["__EVENTARGUMENT"].StartsWith(text2, StringComparison.OrdinalIgnoreCase))
		{
			string text3 = ((Control)(object)this).Page.Request["__EVENTARGUMENT"];
			string text4 = text3.Substring(text2.Length);
			int num = text4.LastIndexOf("_", StringComparison.OrdinalIgnoreCase);
			string s = text4.Substring(num + 1);
			deletedId = int.Parse(s);
		}
		bool newCondition = false;
		if (((Page)(object)this).IsPostBack)
		{
			if (!string.IsNullOrEmpty(((Control)(object)this).Page.Request["__EVENTARGUMENT"]) && string.Equals(((Control)(object)this).Page.Request["__EVENTARGUMENT"], "addcondition", StringComparison.OrdinalIgnoreCase))
			{
				maxCondition++;
				newCondition = true;
			}
		}
		else if (ruleId == Guid.Empty)
		{
			newCondition = true;
		}
		CreateConditionControls(deletedId, maxCondition, newCondition);
	}

	private void SetCalendarLocale()
	{
		dtcReviewDate.LocaleId = ((UnsecuredLayoutsPageBase)this).Web.Locale.LCID;
		dtcStartDate.LocaleId = ((UnsecuredLayoutsPageBase)this).Web.Locale.LCID;
		dtcEndDate.LocaleId = ((UnsecuredLayoutsPageBase)this).Web.Locale.LCID;
	}

	private void SetPageTitle()
	{
		if (mode == PageMode.EditRuleMode)
		{
			if (_PageLevel == SearchObjectLevel.Ssa)
			{
				string text = SPHttpUtility.HtmlEncode(string.Format(StringResourceManager.GetString(LocStringId.EditQueryRule_EditSSA_Text), _SearchApplication.GetSearchApplicationDisplayName()));
				pageTitle.Text = text;
				pageHeader.Text = text;
			}
			else
			{
				string text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_Edit_Text));
				pageTitle.Text = text;
				pageHeader.Text = text;
			}
		}
		else if (mode == PageMode.ViewRuleMode)
		{
			if (_PageLevel == SearchObjectLevel.Ssa)
			{
				string text = SPHttpUtility.HtmlEncode(string.Format(StringResourceManager.GetString(LocStringId.EditQueryRule_ViewSSA_Text), _SearchApplication.GetSearchApplicationDisplayName()));
				pageTitle.Text = text;
				pageHeader.Text = text;
			}
			else
			{
				string text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_View_Text));
				pageTitle.Text = text;
				pageHeader.Text = text;
			}
		}
		else if (_PageLevel == SearchObjectLevel.Ssa)
		{
			string text = SPHttpUtility.HtmlEncode(string.Format(StringResourceManager.GetString(LocStringId.EditQueryRule_AddSSA_Text), _SearchApplication.GetSearchApplicationDisplayName()));
			pageTitle.Text = text;
			pageHeader.Text = text;
		}
		else
		{
			string text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_Add_Text));
			pageTitle.Text = text;
			pageHeader.Text = text;
		}
	}

	private void SetPageStatus()
	{
		if (mode == PageMode.AddRuleMode || mode == PageMode.CopyRuleMode)
		{
			if (_PageLevel == SearchObjectLevel.SPSite)
			{
				string text = ((SPAlternateUrl.ContextUri != null) ? SPAlternateUrl.ContextUri.ToString() : string.Empty);
				string pageLevelParam = SearchObjectAdminPageBase.GetPageLevelParam(SearchObjectLevel.SPSite);
				string pageLevelParam2 = SearchObjectAdminPageBase.GetPageLevelParam(SearchObjectLevel.SPWeb);
				text = text.Replace(pageLevelParam, pageLevelParam2);
				string text2 = "<a href='" + HttpEncodingUtility.UrlPathEncode(text) + "'>" + StringResourceManager.GetString(LocStringId.EditQueryRule_SiteLevel_WarningLink) + "</a>";
				string text3 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.EditQueryRule_SiteLevel_Warning), new object[1] { text2 });
				pageStatus.AddStatus(StringResourceManager.GetString(LocStringId.EditQueryRule_StatusTitle), text3, (SPPageStatusColor)0);
			}
			else if (_PageLevel == SearchObjectLevel.SPSiteSubscription)
			{
				pageStatus.AddStatus(StringResourceManager.GetString(LocStringId.EditQueryRule_StatusTitle), StringResourceManager.GetString(LocStringId.EditQueryRule_TenantLevel_Warning), (SPPageStatusColor)0);
			}
			else if (_PageLevel == SearchObjectLevel.Ssa)
			{
				pageStatus.AddStatus(StringResourceManager.GetString(LocStringId.EditQueryRule_StatusTitle), StringResourceManager.GetString(LocStringId.EditQueryRule_SSALevel_Warning), (SPPageStatusColor)0);
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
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
		if (Rule != null && (!Rule.IsUIModifiable() || (Rule.IsReadOnly && mode == PageMode.EditRuleMode)))
		{
			SPUtility.TransferToErrorPage(StringResourceManager.GetString(LocStringId.EditQueryRule_NoEdit_Text));
		}
		if (!((Page)(object)this).IsPostBack)
		{
			if (_PageLevel != SearchObjectLevel.SPSite)
			{
				SearchObjectLevel? searchObjectLevel = _PageLevel;
				if (searchObjectLevel.GetValueOrDefault() != SearchObjectLevel.SPWeb || !searchObjectLevel.HasValue)
				{
					goto IL_0216;
				}
			}
			SPSite site = SPContext.Current.Site;
			SiteSettings siteSettings = new SiteSettings(site);
			if (siteSettings.GetUpgradeStatus() != SiteSettingsUpgradeStatus.UpgradeComplete)
			{
				RedirectToListRulesPage();
			}
		}
		goto IL_0216;
		IL_0216:
		pageLevelError.Visible = false;
		pageLevelError.Text = SPHttpUtility.HtmlEncode(string.Empty);
		taxonomyNotAvailable.Visible = false;
		((BaseValidator)(object)endDateVal).IsValid = true;
		((BaseValidator)(object)endDateVal).ErrorMessage = SPHttpUtility.HtmlEncode(string.Empty);
		pageLevel.Value = SearchObjectAdminPageBase.LevelParameterValues[_PageLevel ?? SearchObjectLevel.Ssa];
		if (SearchAdminUtils.IsSPFSKU())
		{
			categoriesContextSec.Visible = false;
			userSegmentsContextSec.Visible = false;
		}
		SetAddConditionLabel();
		if (((Page)(object)this).IsPostBack)
		{
			if (!string.IsNullOrEmpty(((Control)(object)this).Page.Request["__EVENTARGUMENT"]) && string.Equals(((Control)(object)this).Page.Request["__EVENTARGUMENT"], "updatebestbets", StringComparison.OrdinalIgnoreCase))
			{
				UpdateBestBets();
			}
			string text = "movebestbet=";
			if (!string.IsNullOrEmpty(((Control)(object)this).Page.Request["__EVENTARGUMENT"]) && ((Control)(object)this).Page.Request["__EVENTARGUMENT"].StartsWith(text, StringComparison.OrdinalIgnoreCase))
			{
				string text2 = ((Control)(object)this).Page.Request["__EVENTARGUMENT"];
				text2 = text2.Substring(text.Length);
				int num = text2.LastIndexOf(";", StringComparison.OrdinalIgnoreCase);
				string id = text2.Substring(0, num);
				int newPos = int.Parse(text2.Substring(num + 1));
				MoveBestBets(id, newPos);
			}
			if (!string.IsNullOrEmpty(((Control)(object)this).Page.Request["__EVENTARGUMENT"]) && string.Equals(((Control)(object)this).Page.Request["__EVENTARGUMENT"], "updateresultblocks", StringComparison.OrdinalIgnoreCase))
			{
				UpdateResultBlocks();
			}
			sourcesContext = QueryRulesUtilities.DeserializeIdName(sourcesHidden.Value);
			LoadIdNames(sourcesContext, sourcesTable, sourcesHidden, addSource, _PageLevel ?? SearchObjectLevel.Ssa, addEditLink: false, base.SearchApplicationId, LocStringId.EditQueryRule_RemoveResultSource_Tooltip, "resultsource");
			categoriesContext = QueryRulesUtilities.DeserializeIdName(categoriesHidden.Value);
			LoadIdNames(categoriesContext, categoriesTable, categoriesHidden, addCategories, _PageLevel ?? SearchObjectLevel.Ssa, addEditLink: false, base.SearchApplicationId, LocStringId.EditQueryRule_RemoveCategory_Tooltip, "category");
			userSegmentsContext = QueryRulesUtilities.DeserializeIdName(userSegmentsHidden.Value);
			LoadIdNames(userSegmentsContext, userSegmentsTable, userSegmentsHidden, addUserSegment, _PageLevel ?? SearchObjectLevel.Ssa, addEditLink: true, base.SearchApplicationId, LocStringId.EditQueryRule_RemoveUserSegment_Tooltip, "usersegment");
			BestBetData[] array = null;
			array = QueryRulesUtilities.DeserializeBestBets(bestBetsHidden.Value);
			LoadBestBetTable(array);
			ResultBlockData[] array2 = null;
			array2 = QueryRulesUtilities.DeserializeResultBlock(promotedBlocksHidden.Value);
			LoadResultBlockTable(array2, promotedResultBlocksSec, promotedBlocksTable, promotedBlocksHidden);
			array2 = QueryRulesUtilities.DeserializeResultBlock(rankedBlocksHidden.Value);
			LoadResultBlockTable(array2, rankedResultBlocksSec, rankedBlocksTable, rankedBlocksHidden);
			if (builderReturnDataHidden != null && !string.IsNullOrEmpty(builderReturnDataHidden.Value))
			{
				QueryBuilderState = QueryRulesUtilities.DeserializeQueryBuilderState(builderReturnDataHidden.Value);
				ShowSortWarning(QueryBuilderState);
				changeQueryRemove.Style["display"] = "block";
			}
			else
			{
				ShowSortWarning(null);
			}
			queryTemplate.Text = SPHttpUtility.HtmlEncode(queryTemplateHidden.Value);
			InitFireOnContext();
			return;
		}
		if (mode == PageMode.ViewRuleMode)
		{
			editQueryRuleButton.NavigateUrl = string.Concat("EditQueryRule.aspx?edit=1&id=", Rule.Id, "&", base.PageLevelParam);
			copyQueryRuleButton.NavigateUrl = string.Concat("EditQueryRule.aspx?copy=1&id=", Rule.Id, "&", base.PageLevelParam);
			if (_PageLevel == SearchObjectLevel.Ssa)
			{
				ToolBarButton obj = editQueryRuleButton;
				obj.NavigateUrl = obj.NavigateUrl + "&appid=" + base.SearchApplicationId;
				ToolBarButton obj2 = copyQueryRuleButton;
				obj2.NavigateUrl = obj2.NavigateUrl + "&appid=" + base.SearchApplicationId;
			}
			if (Rule.Owner.Level > _PageLevel || Rule.IsReadOnly || !Rule.IsUIModifiable())
			{
				((Control)(object)editQueryRuleButton).Visible = false;
			}
		}
		else
		{
			((Control)(object)toolBar).Visible = false;
		}
		((Control)(object)ruleNameTextBox).Focus();
		LoadRule();
		if (QueryBuilderState == null)
		{
			QueryBuilderState = new Microsoft.Office.Server.Search.Administration.QueryBuilderState();
		}
		Guid searchApplicationId = base.SearchApplicationId;
		if (mode != PageMode.ViewRuleMode)
		{
			((WebControl)(object)allSources).Attributes.Add("onclick", "javascript:UpdateFireOnSources(); return true;");
			((WebControl)(object)selectedSources).Attributes.Add("onclick", "javascript:UpdateFireOnSources(); return true;");
			addSource.Attributes.Add("onclick", "javascript:OnAddSource('" + SPHttpUtility.EcmaScriptStringLiteralEncode(sourcesTable.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(sourcesHidden.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(SearchObjectAdminPageBase.LevelParameterValues[_PageLevel ?? SearchObjectLevel.Ssa]) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(searchApplicationId.ToString()) + "'); return false;");
			((WebControl)(object)allCategories).Attributes.Add("onclick", "javascript:UpdateFireOnCategories(); return true;");
			((WebControl)(object)selectedCategories).Attributes.Add("onclick", "javascript:UpdateFireOnCategories(); return true;");
			addCategories.Attributes.Add("onclick", "javascript:OnAddCategory('" + SPHttpUtility.EcmaScriptStringLiteralEncode(categoriesTable.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(categoriesHidden.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(SearchObjectAdminPageBase.LevelParameterValues[_PageLevel ?? SearchObjectLevel.Ssa]) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(searchApplicationId.ToString()) + "'); return false;");
			_ = Guid.Empty;
			if (ruleId != Guid.Empty && mode != PageMode.CopyRuleMode)
			{
				_ = ruleId;
			}
			addBestBets.Attributes.Add("onclick", "javascript:OnEditBestBet('" + SPHttpUtility.EcmaScriptStringLiteralEncode(bestBetsTable.ClientID) + "','', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(modifiedBestBetIdHidden.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(SearchObjectAdminPageBase.LevelParameterValues[_PageLevel ?? SearchObjectLevel.Ssa]) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(searchApplicationId.ToString()) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(bestBetsHidden.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(updatedBestBetHidden.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(ruleId.ToString()) + "'); return false;");
			addResultBlocks.Attributes.Add("onclick", "javascript:OpenChangeResultBlock('', ''); return false;");
			((WebControl)(object)allUserSegments).Attributes.Add("onclick", "javascript:UpdateFireOnUserSegments(); return true;");
			((WebControl)(object)selectedUserSegments).Attributes.Add("onclick", "javascript:UpdateFireOnUserSegments(); return true;");
			addUserSegment.Attributes.Add("onclick", "javascript:OnAddUserSegment('" + SPHttpUtility.EcmaScriptStringLiteralEncode(userSegmentsTable.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(userSegmentsHidden.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(SearchObjectAdminPageBase.LevelParameterValues[_PageLevel ?? SearchObjectLevel.Ssa]) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.SearchApplicationId.ToString()) + "'); return false;");
		}
		InitFireOnContext();
	}

	private void SetAddConditionLabel()
	{
		bool flag = false;
		for (int i = 0; i < queryConditions.Controls.Count; i++)
		{
			if (queryConditions.Controls[i].Visible)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			ruleAlwaysFires.Style["display"] = "none";
			addCondition.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_AddAlternateCondition_Link));
			string toolTip = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_AddAlternateCondition_Link));
			addCondition.ToolTip = toolTip;
		}
		else
		{
			ruleAlwaysFires.Style["display"] = "block";
			addCondition.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_AddCondition_Link));
			string toolTip2 = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_AddCondition_Link));
			addCondition.ToolTip = toolTip2;
		}
	}

	private void InitFireOnContext()
	{
		SetFireOnList(sourcesContext, allSources, StringResourceManager.GetString(LocStringId.EditQueryRule_FireOnOneSource_Label), StringResourceManager.GetString(LocStringId.EditQueryRule_FireOnManySources_Label), fireOnSourcesContextSec, fireOnSources);
		SetFireOnList(categoriesContext, allCategories, StringResourceManager.GetString(LocStringId.EditQueryRule_FireOnOneCategory_Label), StringResourceManager.GetString(LocStringId.EditQueryRule_FireOnManyCategories_Label), fireOnCategoriesContextSec, fireOnCategories);
		SetFireOnList(userSegmentsContext, allUserSegments, StringResourceManager.GetString(LocStringId.EditQueryRule_FireOnOneUserSegment_Label), StringResourceManager.GetString(LocStringId.EditQueryRule_FireOnManyUserSegments_Label), fireOnUserSegmentsContextSec, fireOnUserSegments);
	}

	private static void SetFireOnList(IdNameData[] data, RadioButtonWithChildren allSelected, string oneItem, string manyItems, HtmlGenericControl fireOnSec, System.Web.UI.WebControls.Label fireOnLabel)
	{
		if (((CheckBox)(object)allSelected).Checked || data == null || data.Length == 0)
		{
			fireOnSec.Attributes.Add("style", "display:none");
		}
		else if (data.Length == 1)
		{
			fireOnLabel.Text = string.Format(CultureInfo.CurrentUICulture, oneItem, new object[1] { SPHttpUtility.HtmlEncode(data[0].Name) });
			fireOnSec.Attributes.Add("style", "display:display");
		}
		else if (data.Length > 1)
		{
			fireOnLabel.Text = string.Format(CultureInfo.CurrentUICulture, manyItems, new object[1] { SPHttpUtility.HtmlEncode(GetNamesList(data)) });
			fireOnSec.Attributes.Add("style", "display:display");
		}
	}

	private static string GetNamesList(IdNameData[] data)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (data != null && data.Length > 0)
		{
			for (int i = 0; i < data.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(StringResourceManager.GetString(LocStringId.EditQueryRule_NamesDelimiter));
				}
				stringBuilder.Append(data[i].Name);
			}
		}
		return stringBuilder.ToString();
	}

	private void DisableControls()
	{
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Expected O, but got Unknown
		pageLevelError.Enabled = false;
		ruleAlwaysFires.Enabled = false;
		queryTemplate.Enabled = false;
		addCategories.Visible = false;
		addResultBlocks.Visible = false;
		addBestBets.Visible = false;
		addSource.Visible = false;
		changeQueryLink.Visible = false;
		if (!string.IsNullOrWhiteSpace(queryTemplate.Text))
		{
			queryTemplateDescriptionLabel.Visible = true;
			queryTemplateDescriptionLabel.Text = changeQueryLink.Text;
		}
		changeQueryRemove.Visible = false;
		addCondition.Visible = false;
		addUserSegment.Visible = false;
		((WebControl)(object)allSources).Enabled = false;
		((WebControl)(object)selectedSources).Enabled = false;
		((WebControl)(object)allCategories).Enabled = false;
		((WebControl)(object)selectedCategories).Enabled = false;
		((WebControl)(object)publishingIsActive).Enabled = false;
		((WebControl)(object)ruleNameTextBox).Enabled = false;
		((WebControl)(object)allUserSegments).Enabled = false;
		((WebControl)(object)selectedUserSegments).Enabled = false;
		if (!dtcStartDate.IsDateEmpty)
		{
			dtcStartDateReadOnlyLiteral.Text = dtcStartDate.SelectedDate.ToString("d", CultureInfo.CurrentUICulture);
		}
		dtcStartDateReadOnlyLiteral.Visible = true;
		dtcStartDateReadOnlyLiteral.Enabled = false;
		((Control)(object)dtcStartDate).Visible = false;
		if (!dtcEndDate.IsDateEmpty)
		{
			dtcEndDateReadOnlyLiteral.Text = dtcEndDate.SelectedDate.ToString("d", CultureInfo.CurrentUICulture);
		}
		dtcEndDateReadOnlyLiteral.Visible = true;
		dtcEndDateReadOnlyLiteral.Enabled = false;
		((Control)(object)dtcEndDate).Visible = false;
		if (!dtcReviewDate.IsDateEmpty)
		{
			dtcReviewDateReadOnlyLiteral.Text = dtcReviewDate.SelectedDate.ToString("d", CultureInfo.CurrentUICulture);
		}
		dtcReviewDateReadOnlyLiteral.Visible = true;
		dtcReviewDateReadOnlyLiteral.Enabled = false;
		((Control)(object)dtcReviewDate).Visible = false;
		((Control)(object)contactPicker).Visible = false;
		dtcPeoplePickerReadOnlyLiteral.Visible = true;
		dtcPeoplePickerReadOnlyLiteral.Enabled = false;
		foreach (PickerEntity resolvedEntity in ((EntityEditor)contactPicker).ResolvedEntities)
		{
			PickerEntity val = resolvedEntity;
			if (!string.IsNullOrEmpty(dtcPeoplePickerReadOnlyLiteral.Text))
			{
				dtcPeoplePickerReadOnlyLiteral.Text += "; ";
			}
			dtcPeoplePickerReadOnlyLiteral.Text += val.DisplayText;
		}
		BottomBtnCancel.Text = StringResourceManager.GetString(LocStringId.ManageResultSources_OK_ButtonText);
		TopBtnOk.Visible = false;
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid)
		{
			if (SaveRule())
			{
				RedirectToListRulesPage();
			}
		}
		else if (!dtcStartDate.IsValid || !dtcEndDate.IsValid || !dtcReviewDate.IsValid)
		{
			publishingSec.Collapsed = false;
		}
	}

	private void RedirectToListRulesPage()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		SPRedirectFlags val = (SPRedirectFlags)5;
		UrlBuilder urlBuilder = null;
		bool flag = true;
		if (!string.Equals(((Page)(object)this).Request.QueryString["source"], "catalogs"))
		{
			urlBuilder = ((_PageLevel != SearchObjectLevel.SPSiteSubscription) ? new UrlBuilder("listqueryrules.aspx") : new UrlBuilder("SearchAdmin/listqueryrules.aspx"));
		}
		else
		{
			urlBuilder = new UrlBuilder("ManageCatalogSources.aspx");
			flag = false;
		}
		if (flag)
		{
			urlBuilder.SetParam("level", SearchObjectAdminPageBase.LevelParameterValues[_PageLevel.Value]);
		}
		if (_PageLevel == SearchObjectLevel.Ssa)
		{
			urlBuilder.SetParam("appid", base.SearchApplicationId.ToString());
			val = (SPRedirectFlags)0;
		}
		if (flag)
		{
			string value = ((Page)(object)this).Request.QueryString["SourceId"];
			if (!string.IsNullOrEmpty(value))
			{
				urlBuilder.SetParam("SourceId", value);
			}
			string value2 = ((Page)(object)this).Request.QueryString["Category"];
			if (!string.IsNullOrEmpty(value2))
			{
				urlBuilder.SetParam("Category", value2);
			}
			string value3 = ((Page)(object)this).Request.QueryString["CategoryTermSet"];
			if (!string.IsNullOrEmpty(value3))
			{
				urlBuilder.SetParam("CategoryTermSet", value3);
			}
			string value4 = ((Page)(object)this).Request.QueryString["UserSegment"];
			if (!string.IsNullOrEmpty(value4))
			{
				urlBuilder.SetParam("UserSegment", value4);
			}
		}
		SPUtility.Redirect(urlBuilder.URL, val, HttpContext.Current);
	}

	protected bool SaveRule()
	{
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected O, but got Unknown
		bool flag = false;
		QueryRuleCollection queryRuleCollection = null;
		QueryRule queryRule = null;
		bool flag2 = true;
		try
		{
			ruleId = Guid.Empty;
			SearchObjectFilter filter = new SearchObjectFilter(_PageOwner);
			queryRuleCollection = RuleManager.GetQueryRules(filter);
			string text = ((TextBox)(object)ruleNameTextBox).Text;
			bool flag3 = ((CheckBox)(object)publishingIsActive).Checked;
			DateTime? dateTime = null;
			if (!dtcStartDate.IsDateEmpty)
			{
				dateTime = dtcStartDate.SelectedDate.ToUniversalTime();
			}
			DateTime? dateTime2 = null;
			if (!dtcEndDate.IsDateEmpty)
			{
				dateTime2 = dtcEndDate.SelectedDate.ToUniversalTime();
			}
			if (dateTime.HasValue && dateTime2.HasValue && dateTime > dateTime2)
			{
				((BaseValidator)(object)endDateVal).IsValid = false;
				((BaseValidator)(object)endDateVal).ErrorMessage = StringResourceManager.GetString(LocStringId.EditQueryRule_PublishingEndDate_Validation_Msg);
				publishingSec.Collapsed = false;
				((Control)(object)dtcEndDate).Focus();
				return false;
			}
			DateTime? reviewDate = null;
			if (!dtcReviewDate.IsDateEmpty)
			{
				reviewDate = dtcReviewDate.SelectedDate.ToUniversalTime();
			}
			string contact = string.Empty;
			((EntityEditor)contactPicker).Validate();
			foreach (PickerEntity resolvedEntity in ((EntityEditor)contactPicker).ResolvedEntities)
			{
				PickerEntity val = resolvedEntity;
				contact = val.DisplayText;
			}
			if (mode == PageMode.EditRuleMode)
			{
				ruleId = new Guid(editRuleIdHidden.Value);
				queryRule = queryRuleCollection[ruleId];
			}
			else
			{
				queryRule = queryRuleCollection.CreateQueryRule(text, dateTime, dateTime2, flag3);
				ruleId = queryRule.Id;
				flag = true;
			}
			queryRule.DisplayName = text;
			queryRule.StartDate = dateTime;
			queryRule.EndDate = dateTime2;
			queryRule.ReviewDate = reviewDate;
			queryRule.Contact = contact;
			queryRule.IsActive = flag3;
			HashSet<int> hashSet = GetDeletedConditions();
			QueryConditionCollection queryConditionCollection = queryRule.QueryConditions;
			bool flag4 = false;
			for (int i = 0; i < queryConditions.Controls.Count; i++)
			{
				if (!hashSet.Contains(i))
				{
					EditQueryConditionControl editQueryConditionControl = queryConditions.Controls[i] as EditQueryConditionControl;
					flag2 &= editQueryConditionControl.ValidateDependencies();
					flag4 |= editQueryConditionControl.DependencyFailedWithNoTaxonomy;
				}
			}
			if (flag4)
			{
				taxonomyNotAvailable.Visible = true;
			}
			flag2 &= SaveMoreConditions(null, validateOnly: true);
			if (flag2)
			{
				int num = 0;
				for (int j = 0; j < queryConditions.Controls.Count; j++)
				{
					if (!hashSet.Contains(j))
					{
						EditQueryConditionControl editQueryConditionControl2 = queryConditions.Controls[j] as EditQueryConditionControl;
						editQueryConditionControl2.ProcessRuleCondition(num, queryConditionCollection);
						num++;
					}
				}
				int num2 = num;
				while (queryConditionCollection.Count > num2)
				{
					queryConditionCollection.Remove(queryConditionCollection[num2]);
				}
			}
			if (flag2 && !SaveMoreConditions(queryRule, validateOnly: false))
			{
				flag2 = false;
			}
			if (flag2 && !SavePromotedResults(queryRuleCollection, queryRule))
			{
				flag2 = false;
			}
			if (flag2 && !SaveResultBlocks(queryRule))
			{
				flag2 = false;
			}
			if (flag2 && !SaveChangeQuery(queryRule))
			{
				flag2 = false;
			}
			if (flag2)
			{
				queryRule.Update();
			}
		}
		catch (Exception ex)
		{
			pageLevelError.Text = SPHttpUtility.HtmlEncode(ex.Message);
			pageLevelError.Visible = true;
			flag2 = false;
		}
		if (!flag2)
		{
			if (flag && queryRuleCollection != null && queryRule != null)
			{
				queryRuleCollection.RemoveQueryRule(queryRule);
			}
			return false;
		}
		return true;
	}

	private bool SaveMoreConditions(QueryRule rule, bool validateOnly)
	{
		bool flag = true;
		if (validateOnly)
		{
			invalidSourceError.Style["display"] = "none";
			invalidCategoryError.Style["display"] = "none";
			invalidUserSegmentError.Style["display"] = "none";
			invalidUserSegmentError.Text = "";
		}
		ContextConditionCollection contextConditionCollection = null;
		if (!validateOnly)
		{
			contextConditionCollection = rule.ContextConditions;
		}
		HashSet<Guid> hashSet = new HashSet<Guid>();
		flag &= ProcessMoreSourcesConditions(rule, contextConditionCollection, hashSet, validateOnly);
		flag &= ProcessMoreCategoriesConditions(rule, contextConditionCollection, hashSet, validateOnly);
		flag &= ProcessMoreUserSegmentsConditions(rule, hashSet, validateOnly);
		if (!validateOnly)
		{
			for (int num = contextConditionCollection.Count - 1; num >= 0; num--)
			{
				ContextCondition contextCondition = contextConditionCollection[num];
				if (!hashSet.Contains(contextCondition.Id))
				{
					contextConditionCollection.Remove(contextCondition);
				}
			}
		}
		return flag;
	}

	private bool ProcessMoreSourcesConditions(QueryRule rule, ContextConditionCollection contextConditions, HashSet<Guid> usedConds, bool validateOnly)
	{
		bool result = true;
		if (((CheckBox)(object)selectedSources).Checked)
		{
			IdNameData[] array = null;
			for (int i = 0; i < sourcesTable.Rows.Count; i++)
			{
				Guid guid = new Guid(sourcesTable.Rows[i].Cells[0].Text);
				bool flag = false;
				if (!validateOnly)
				{
					for (int j = 0; j < contextConditions.Count; j++)
					{
						if (contextConditions[j] is SourceContextCondition sourceContextCondition && sourceContextCondition.SourceId == guid)
						{
							usedConds.Add(contextConditions[j].Id);
							flag = true;
						}
					}
				}
				if (flag)
				{
					continue;
				}
				Source source = SourceManager.GetSource(guid, _PageOwner);
				if (source != null)
				{
					if (!validateOnly)
					{
						SourceContextCondition sourceContextCondition2 = rule.CreateSourceContextCondition(source);
						usedConds.Add(sourceContextCondition2.Id);
					}
					continue;
				}
				result = false;
				string text = StringResourceManager.GetString(LocStringId.EditQueryRule_ResultSourceMissingError);
				sourcesTable.Rows[i].Cells[1].Text = SPHttpUtility.HtmlEncode(text);
				invalidSourceError.Style["display"] = "block";
				if (array == null)
				{
					array = QueryRulesUtilities.DeserializeIdName(sourcesHidden.Value);
				}
				array[i].Name = text;
			}
			if (array != null)
			{
				sourcesHidden.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeIdName(array));
			}
		}
		return result;
	}

	private bool ProcessMoreCategoriesConditions(QueryRule rule, ContextConditionCollection contextConditions, HashSet<Guid> usedConds, bool validateOnly)
	{
		bool result = true;
		if (((CheckBox)(object)selectedCategories).Checked)
		{
			IdNameData[] array = null;
			for (int i = 0; i < categoriesTable.Rows.Count; i++)
			{
				string text = categoriesTable.Rows[i].Cells[0].Text;
				string[] array2 = text.Split(';');
				Guid guid = new Guid(array2[0]);
				Guid guid2 = new Guid(array2[1]);
				Guid guid3 = new Guid(array2[2]);
				bool flag = false;
				if (!validateOnly)
				{
					for (int j = 0; j < contextConditions.Count; j++)
					{
						if (contextConditions[j] is CategoryContextCondition categoryContextCondition && categoryContextCondition.TermStoreId == guid && categoryContextCondition.TermSetId == guid2 && categoryContextCondition.TermId == guid3)
						{
							usedConds.Add(contextConditions[j].Id);
							flag = true;
						}
					}
				}
				if (flag)
				{
					continue;
				}
				TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
				bool flag2 = true;
				if (taxonomySession != null)
				{
					Microsoft.SharePoint.Taxonomy.TermStore termStore = taxonomySession.TermStores[guid];
					if (termStore != null)
					{
						TermSet termSet = termStore.GetTermSet(guid2);
						if (termSet != null)
						{
							if (guid3 != Guid.Empty)
							{
								Term term = termSet.GetTerm(guid3);
								if (term != null)
								{
									if (!validateOnly)
									{
										CategoryContextCondition categoryContextCondition2 = rule.CreateCategoryContextCondition(term);
										usedConds.Add(categoryContextCondition2.Id);
									}
								}
								else
								{
									flag2 = false;
								}
							}
							else if (!validateOnly)
							{
								CategoryContextCondition categoryContextCondition3 = rule.CreateCategoryContextCondition(termSet);
								usedConds.Add(categoryContextCondition3.Id);
							}
						}
						else
						{
							flag2 = false;
						}
					}
					else
					{
						flag2 = false;
						taxonomyNotAvailable.Visible = true;
					}
				}
				else
				{
					flag2 = false;
					taxonomyNotAvailable.Visible = true;
				}
				if (!flag2)
				{
					result = false;
					string text2 = StringResourceManager.GetString(LocStringId.EditQueryRule_TaxonomyEntryMissingError);
					categoriesTable.Rows[i].Cells[1].Text = SPHttpUtility.HtmlEncode(text2);
					invalidCategoryError.Style["display"] = "block";
					if (array == null)
					{
						array = QueryRulesUtilities.DeserializeIdName(categoriesHidden.Value);
					}
					array[i].Name = text2;
				}
			}
			if (array != null)
			{
				categoriesHidden.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeIdName(array));
			}
		}
		return result;
	}

	private bool ProcessMoreUserSegmentsConditions(QueryRule rule, HashSet<Guid> usedConds, bool validateOnly)
	{
		bool result = true;
		if (((CheckBox)(object)selectedUserSegments).Checked)
		{
			bool flag = true;
			bool flag2 = false;
			StringBuilder stringBuilder = new StringBuilder();
			TaxonomySession taxonomySession = null;
			IdNameData[] array = null;
			UserSegmentCollection userSegments = RuleManager.GetUserSegments(new SearchObjectFilter(_PageOwner));
			for (int i = 0; i < userSegmentsTable.Rows.Count; i++)
			{
				bool flag3 = false;
				string text = userSegmentsTable.Rows[i].Cells[0].Text;
				if (Guid.TryParse(text, out var result2))
				{
					if (userSegments.Contains(result2))
					{
						if (!validateOnly)
						{
							UserSegmentContextCondition userSegmentContextCondition = rule.CreateUserSegmentContextCondition(userSegments[result2]);
							usedConds.Add(userSegmentContextCondition.Id);
						}
						if (taxonomySession == null)
						{
							taxonomySession = new TaxonomySession(SPContext.Current.Site);
						}
						flag &= ValidateUserSegmentTokens(stringBuilder, taxonomySession, userSegments[result2]);
					}
					else if (SourceRule != null && SourceRule.Owner != null)
					{
						UserSegmentCollection userSegments2 = RuleManager.GetUserSegments(new SearchObjectFilter(SourceRule.Owner));
						if (userSegments2.Contains(result2))
						{
							UserSegment userSegment = userSegments2[result2];
							if (userSegment != null)
							{
								string displayName = userSegment.DisplayName;
								if (!userSegments.Contains(displayName))
								{
									UserSegment userSegment2 = userSegments.CreateUserSegment(displayName, "", deleteIfUnused: true);
									userSegment2.Terms = userSegment.Terms;
									userSegment2.Update();
								}
								if (userSegments.Contains(displayName))
								{
									if (!validateOnly)
									{
										UserSegmentContextCondition userSegmentContextCondition2 = rule.CreateUserSegmentContextCondition(userSegments[displayName]);
										usedConds.Add(userSegmentContextCondition2.Id);
									}
									if (taxonomySession == null)
									{
										taxonomySession = new TaxonomySession(SPContext.Current.Site);
									}
									flag &= ValidateUserSegmentTokens(stringBuilder, taxonomySession, userSegments[displayName]);
								}
							}
						}
					}
					else
					{
						result = false;
						flag3 = true;
						flag2 = true;
					}
				}
				else
				{
					result = false;
					flag3 = true;
					flag2 = true;
				}
				if (flag3)
				{
					string text2 = StringResourceManager.GetString(LocStringId.EditQueryRule_UserSegmentMissingError);
					userSegmentsTable.Rows[i].Cells[1].Text = SPHttpUtility.HtmlEncode(text2);
					invalidUserSegmentError.Style["display"] = "block";
					if (array == null)
					{
						array = QueryRulesUtilities.DeserializeIdName(userSegmentsHidden.Value);
					}
					array[i].Name = text2;
					flag = false;
				}
			}
			if (!flag)
			{
				result = false;
				StringBuilder stringBuilder2 = new StringBuilder();
				if (flag2)
				{
					stringBuilder2.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_ChooseUserSegmentMessage)));
				}
				if (stringBuilder.Length > 0)
				{
					if (stringBuilder2.Length > 0)
					{
						stringBuilder2.Append(SPHttpUtility.NoEncode("<br/>"));
					}
					stringBuilder2.Append(SPHttpUtility.NoEncode((object)stringBuilder));
				}
				invalidUserSegmentError.Style["display"] = "block";
				invalidUserSegmentError.Text = stringBuilder2.ToString();
				if (array != null)
				{
					userSegmentsHidden.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeIdName(array));
				}
			}
		}
		return result;
	}

	private bool SavePromotedResults(QueryRuleCollection rules, QueryRule rule)
	{
		AssignBestBetsAction assignBestBetsAction = rule.AssignBestBetsAction;
		Microsoft.Office.Server.Search.Query.Rules.BestBetCollection bestBets = RuleManager.GetBestBets(new SearchObjectFilter(_PageOwner));
		if (bestBetsTable.Rows.Count > 0 && assignBestBetsAction == null)
		{
			assignBestBetsAction = rule.CreateQueryAction(QueryActionType.AssignBestBet) as AssignBestBetsAction;
		}
		BestBetData[] array = QueryRulesUtilities.DeserializeBestBets(bestBetsHidden.Value);
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				Guid guid = new Guid(array[i].Id);
				if (assignBestBetsAction.BestBetIds.Contains(guid))
				{
					_ = bestBets[guid];
					assignBestBetsAction.BestBetIds.MoveTo(i, guid);
					continue;
				}
				if (!bestBets.Contains(guid))
				{
					string title = array[i].Title;
					Uri uri = ((!string.IsNullOrEmpty(array[i].Url)) ? new Uri(array[i].Url) : null);
					string description = array[i].Description;
					bool isVisual = array[i].IsVisual;
					SearchObjectFilter filter = new SearchObjectFilter(_PageOwner);
					Microsoft.Office.Server.Search.Query.Rules.BestBetCollection bestBets2 = RuleManager.GetBestBets(filter);
					if (uri != null && bestBets2.Contains(uri))
					{
						Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet = bestBets2[uri];
						QueryRuleEditBestBet.UpdateBestBet(bestBet, uri, title, description, isVisual);
						guid = bestBet.Id;
					}
					else
					{
						Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet2 = null;
						bestBet2 = bestBets.CreateBestBet(title, uri, description, isVisual, deleteIfUnused: true);
						guid = bestBet2.Id;
					}
				}
				assignBestBetsAction.BestBetIds.Add(guid);
				assignBestBetsAction.BestBetIds.MoveTo(i, guid);
			}
		}
		if (assignBestBetsAction != null)
		{
			while (assignBestBetsAction.BestBetIds.Count > bestBetsTable.Rows.Count)
			{
				Guid item = assignBestBetsAction.BestBetIds[assignBestBetsAction.BestBetIds.Count - 1];
				assignBestBetsAction.BestBetIds.Remove(item);
			}
		}
		return true;
	}

	private static void SaveResultBlock(QueryRule rule, QueryActionCollection<CreateResultBlockAction> resultBlocksFromRule, int ruleBlockIndex, ResultBlockData pageBlock)
	{
		CreateResultBlockAction createResultBlockAction = null;
		createResultBlockAction = ((!resultBlocksFromRule.Contains(pageBlock.Id)) ? (rule.CreateQueryAction(QueryActionType.CreateResultBlock) as CreateResultBlockAction) : resultBlocksFromRule[pageBlock.Id]);
		int num = resultBlocksFromRule.IndexOf(createResultBlockAction);
		pageBlock.CopyDataTo(createResultBlockAction);
		if (num != ruleBlockIndex)
		{
			resultBlocksFromRule.MoveTo(ruleBlockIndex, createResultBlockAction);
		}
	}

	private bool SaveResultBlocks(QueryRule rule)
	{
		QueryActionCollection<CreateResultBlockAction> createResultBlockActions = rule.CreateResultBlockActions;
		int num = 0;
		ResultBlockData[] array = QueryRulesUtilities.DeserializeResultBlock(promotedBlocksHidden.Value);
		if (array != null)
		{
			for (int i = 0; i < array.Count(); i++)
			{
				ResultBlockData pageBlock = array[i];
				SaveResultBlock(rule, createResultBlockActions, num, pageBlock);
				num++;
			}
		}
		array = QueryRulesUtilities.DeserializeResultBlock(rankedBlocksHidden.Value);
		if (array != null)
		{
			for (int j = 0; j < array.Count(); j++)
			{
				ResultBlockData pageBlock2 = array[j];
				SaveResultBlock(rule, createResultBlockActions, num, pageBlock2);
				num++;
			}
		}
		while (createResultBlockActions.Count > num)
		{
			CreateResultBlockAction item = createResultBlockActions[createResultBlockActions.Count - 1];
			createResultBlockActions.Remove(item);
		}
		return true;
	}

	private bool SaveChangeQuery(QueryRule rule)
	{
		if (!string.IsNullOrEmpty(queryTemplateHidden.Value) || !string.IsNullOrEmpty(builderReturnDataHidden.Value))
		{
			ChangeQueryAction changeQueryAction = null;
			changeQueryAction = ((rule.ChangeQueryAction == null) ? (rule.CreateQueryAction(QueryActionType.ChangeQuery) as ChangeQueryAction) : rule.ChangeQueryAction);
			if (changeQueryAction.QueryTransform == null)
			{
				changeQueryAction.QueryTransform = new QueryTransform(changeQueryAction);
			}
			changeQueryAction.QueryTransform.QueryTemplate = queryTemplateHidden.Value;
			if (changeQueryAction.QueryTransform.OverrideProperties == null)
			{
				changeQueryAction.QueryTransform.OverrideProperties = new QueryTransformProperties();
			}
			QueryRulesUtilities.ReadQueryBuilderState(QueryBuilderState, changeQueryAction.QueryTransform);
			if (!Guid.TryParse(QueryBuilderState.SourceId, out var result))
			{
				changeQueryAction.QueryTransform.SourceId = null;
			}
			else
			{
				changeQueryAction.QueryTransform.SourceId = result;
			}
		}
		else if (rule.ChangeQueryAction != null)
		{
			rule.RemoveQueryAction(rule.ChangeQueryAction);
		}
		return true;
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		RedirectToListRulesPage();
	}

	private void RegisterScripts()
	{
		string text = "__EditQueryRuleScripts__";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, text))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n                function AddHelpTemplate(templateName, NoExample, WithExample)\r\n                {\r\n                    var template = new Object();\r\n                    template.NoExample = NoExample;\r\n                    template.WithExample = WithExample;\r\n\r\n                    window.helpTemplates[templateName] = template;\r\n                }\r\n\r\n                if (window.helpTemplates == undefined)\r\n                {\r\n                    // helpTemplates item:\r\n                    // WithExample - help test with example place holder\r\n                    // NoExample - help text without example\r\n\r\n                    window.helpTemplates = new Array();\r\n\r\n                    AddHelpTemplate('SearchTermsEntireQuery', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_SearchTermsEntireQuery)));
			stringBuilder.Append("', undefined);\r\n                    AddHelpTemplate('SubjectTermsEntireQuery', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_SubjectTermsEntireQuery)));
			stringBuilder.Append("', undefined);\r\n                    AddHelpTemplate('SubjectTermsMatchedPhrase', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_SubjectTermsMatchedPhrase)));
			stringBuilder.Append("', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_SubjectTermsMatchedPhraseEx)));
			stringBuilder.Append("');\r\n                    AddHelpTemplate('SubjectTermsDict', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_SubjectTermsDict)));
			stringBuilder.Append("', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_SubjectTermsDictEx)));
			stringBuilder.Append("');\r\n                    AddHelpTemplate('SubjectTermsDictTermId', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_SubjectTermsDict_TermId)));
			stringBuilder.Append("', undefined);\r\n                    AddHelpTemplate('SubjectTermsRemaining', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_SubjectTermsRemaining)));
			stringBuilder.Append("', undefined);\r\n\r\n                    AddHelpTemplate('ActionTermsEntireQuery', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ActionTermsEntireQuery)));
			stringBuilder.Append("', undefined);\r\n                    AddHelpTemplate('ActionTermsMatchedTerm', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ActionTermsMatchedTerm)));
			stringBuilder.Append("', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ActionTermsMatchedTermEx)));
			stringBuilder.Append("');\r\n                    AddHelpTemplate('ActionTermsMatchedKeyword', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ActionTermsMatchedKeyword)));
			stringBuilder.Append("', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ActionTermsMatchedKeywordEx)));
			stringBuilder.Append("');\r\n                    AddHelpTemplate('ActionTermsDictTerm', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ActionTermsDictTerm)));
			stringBuilder.Append("', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ActionTermsDictTermEx)));
			stringBuilder.Append("');\r\n                    AddHelpTemplate('ActionTermsDict', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ActionTermsDict)));
			stringBuilder.Append("', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ActionTermsDictEx)));
			stringBuilder.Append("');\r\n                    AddHelpTemplate('ActionTermsDictTermId', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ActionTermsDict_TermId)));
			stringBuilder.Append("', undefined);\r\n                    AddHelpTemplate('ActionTermsRemaining', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ActionTermsRemaining)));
			stringBuilder.Append("', undefined);\r\n\r\n                    AddHelpTemplate('CaptureGroup', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_CaptureGroup)));
			stringBuilder.Append("', undefined);\r\n\r\n                    AddHelpTemplate('DefaultSubjectTerms', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_DefaultSubjectTerms)));
			stringBuilder.Append("', undefined);\r\n\r\n                    AddHelpTemplate('DefaultActionTerms', '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_DefaultActionTerms)));
			stringBuilder.Append("', undefined);\r\n                }\r\n\r\n                function AddIdNameItem(tableId, name, id, persistId, addLinkId, addEditLink, itemType, updatedId)\r\n                {\r\n                    // get table of current source.\r\n                    var table = document.getElementById(tableId);\r\n\r\n                    var rownum = GetRowByHiddenId(table, id);\r\n                \r\n                    ");
			stringBuilder.Append("var level = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SearchObjectAdminPageBase.LevelParameterValues[_PageLevel ?? SearchObjectLevel.Ssa]) + "';");
			stringBuilder.Append("var ssaId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.SearchApplicationId.ToString()) + "';");
			stringBuilder.Append("\r\n\r\n                    if (rownum >= 0)\r\n                    {\r\n                        // entry with same id is already in the table\r\n                        // the display name might have changed\r\n                        var cell = table.rows[rownum].cells[1];\r\n                        if (name !== cell.firstChild.nodeValue)\r\n                        {\r\n                            var newname = document.createTextNode(name);\r\n                            cell.removeChild(cell.firstChild);\r\n                            cell.appendChild(newname);\r\n                        }\r\n\r\n                        if (updatedId != undefined)\r\n                        {\r\n                            table.rows[rownum].cells[0].childNodes[0].nodeValue = updatedId;\r\n                            UpdateLink(table.rows[rownum].cells[2].firstChild, id, updatedId);\r\n                            UpdateLink(table.rows[rownum].cells[3].firstChild, id, updatedId);\r\n                        }\r\n\r\n                        if (persistId != undefined)\r\n                        {\r\n                            var persist = document.getElementById(persistId);\r\n                            var data = SP.ClientContext.get_current().parseObjectFromJsonString(persist.value, true);\r\n                            if (data == null)\r\n                            {\r\n                                data = new Array();\r\n                            }\r\n                            if (data.length > rownum)\r\n                            {\r\n                                if (updatedId != undefined)\r\n                                {\r\n                                    data[rownum].Id = updatedId;\r\n                                }\r\n                                data[rownum].Name = name;\r\n                                persist.value = Sys.Serialization.JavaScriptSerializer.serialize(data);\r\n                           }\r\n                        }\r\n                        return;\r\n                    }\r\n\r\n                    // add info to persistent data so it is not lost on postback\r\n                    var persist = document.getElementById(persistId);\r\n                    var data = SP.ClientContext.get_current().parseObjectFromJsonString(persist.value, true);\r\n                    var newItem = new Object();\r\n                    newItem.Id = id;\r\n                    newItem.Name = name;\r\n\r\n                    if (data == null)\r\n                    {\r\n                        data = new Array();\r\n                    }\r\n\r\n                    data[data.length] = newItem;\r\n\r\n                    persist.value = Sys.Serialization.JavaScriptSerializer.serialize(data);\r\n\r\n                    row = table.insertRow(table.rows.length);\r\n\r\n                    tdName=document.createElement('td');\r\n                    nameTxt=document.createTextNode(name);\r\n                    tdName.appendChild(nameTxt);\r\n                    ");
			if (mode != PageMode.ViewRuleMode)
			{
				stringBuilder.Append("\r\n                            if (addEditLink)\r\n                            {\r\n                                tdEdit=document.createElement('td');\r\n                                edit=document.createElement('A');\r\n                                edit.innerHTML='");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_Edit_Link)));
				stringBuilder.Append("';\r\n                                edit.setAttribute('onclick', 'javascript:OnEditUserSegment(\\'' + level + '\\', \\'' + ssaId + '\\', \\'' + id + '\\', \\'" + SPHttpUtility.EcmaScriptStringLiteralEncode(userSegmentsTable.ClientID) + "\\',\\'\\'); return false;');\r\n                                var title = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_EditUserSegment_Tooltip)) + "'\r\n                                title = title.replace('{0}', name);\r\n                                edit.title = title;\r\n                                edit.href='#'\r\n                                tdEdit.appendChild(edit);\r\n                            }");
				stringBuilder.Append("\r\n                    tdRemove=document.createElement('td');\r\n                    remove=document.createElement('A');\r\n                    remove.innerHTML='");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_Remove_Link)));
				stringBuilder.Append("';\r\n                    var removeTitle = ''\r\n                    if (itemType == 'resultsource')\r\n                    {\r\n                        removeTitle = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_RemoveResultSource_Tooltip)) + "'\r\n                    }\r\n                    else if (itemType == 'category')\r\n                    {\r\n                        removeTitle = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_RemoveCategory_Tooltip)) + "'\r\n                    }\r\n                    else if (itemType == 'usersegment')\r\n                    {\r\n                        removeTitle = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_RemoveUserSegment_Tooltip)) + "'\r\n                    }\r\n                    removeTitle = removeTitle.replace('{0}', name);\r\n                    remove.title = removeTitle;\r\n\r\n                    remove.setAttribute('onclick', 'javascript:OnRemoveIdName(\\'' + tableId + '\\', \\'' + id + '\\', \\'' + persistId + '\\', \\'' + addLinkId + '\\', \\'' + itemType + '\\'); return false;');\r\n                    remove.href='#'\r\n                    tdRemove.appendChild(remove);\r\n                            ");
				stringBuilder.Append("\r\n                    tdId=document.createElement('td');\r\n                    tdId.style.display='none';\r\n                    idTxt=document.createTextNode(id);\r\n                    tdId.appendChild(idTxt);\r\n\r\n\r\n                    row.appendChild(tdId);\r\n                    row.appendChild(tdName);\r\n                        \r\n                    if (addEditLink != undefined)\r\n                    {\r\n                        row.appendChild(tdEdit);\r\n                    }\r\n\r\n                    row.appendChild(tdRemove);\r\n                    ");
			}
			stringBuilder.Append("\r\n                }\r\n\r\n                function UpdateLink(ctrl, oldId, newId)\r\n                {\r\n                    if (ctrl != undefined && ctrl != '')\r\n                    {\r\n                        var link = ctrl.attributes['onclick'];\r\n                        if (link != undefined && link != '')\r\n                        {\r\n                            var updatedLink = link.nodeValue.replace(oldId, newId);\r\n                            ctrl.setAttribute('onclick', updatedLink);\r\n                        }\r\n                    }\r\n                }\r\n\r\n                function UpdateFireOnSources()\r\n                {\r\n                    SetFireOnList('" + SPHttpUtility.EcmaScriptStringLiteralEncode(sourcesHidden.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)allSources).ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_FireOnOneSource_Label)) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_FireOnManySources_Label)) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(fireOnSourcesContextSec.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(fireOnSources.ClientID) + "');\r\n                }\r\n\r\n                function UpdateFireOnCategories()\r\n                {\r\n                    SetFireOnList('" + SPHttpUtility.EcmaScriptStringLiteralEncode(categoriesHidden.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)allCategories).ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_FireOnOneCategory_Label)) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_FireOnManyCategories_Label)) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(fireOnCategoriesContextSec.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(fireOnCategories.ClientID) + "');\r\n                }\r\n\r\n                function UpdateFireOnUserSegments()\r\n                {\r\n                    SetFireOnList('" + SPHttpUtility.EcmaScriptStringLiteralEncode(userSegmentsHidden.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)allUserSegments).ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_FireOnOneUserSegment_Label)) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_FireOnManyUserSegments_Label)) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(fireOnUserSegmentsContextSec.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(fireOnUserSegments.ClientID) + "');\r\n                }\r\n\r\n                function SetFireOnList(persistId, allSelectedId, oneItemTemplate, manyItemsTemplate, fireOnSecId, fireOnLabelId)\r\n                {\r\n                    var persist = document.getElementById(persistId);\r\n                    var allSelected = document.getElementById(allSelectedId);\r\n                    var data = SP.ClientContext.get_current().parseObjectFromJsonString(persist.value, true);\r\n                    var fireOnSec = document.getElementById(fireOnSecId);\r\n                    var fireOnLabel = document.getElementById(fireOnLabelId);\r\n                    if (allSelected.checked || data == null || data.length == 0)\r\n                    {\r\n                        fireOnSec.style.display = 'none';\r\n                    }\r\n                    else if (data.length == 1)\r\n                    {\r\n                        oneItemTemplate = oneItemTemplate.replace('{0}', data[0].Name);\r\n                        fireOnLabel.firstChild.nodeValue = oneItemTemplate;\r\n                        fireOnSec.style.display = 'block';\r\n                    }\r\n                    else if (data.length > 1)\r\n                    {\r\n                        manyItemsTemplate = manyItemsTemplate.replace('{0}', GetNameList(data));\r\n                        fireOnLabel.firstChild.nodeValue = manyItemsTemplate;\r\n                        fireOnSec.style.display = 'block';\r\n                    }\r\n                }\r\n\r\n                function GetNameList(data)\r\n                {\r\n                    var nameList = '';\r\n                    for (var i = 0; i < data.length; i++)\r\n                    {\r\n                        if (i > 0)\r\n                        {\r\n                            nameList += '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_NamesDelimiter)) + "';\r\n                        }\r\n\r\n                        nameList += data[i].Name;\r\n                    }\r\n                    return nameList;\r\n                }");
			SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), text, stringBuilder.ToString());
		}
	}

	private void RegisterLaunchQueryBuilderScripts()
	{
		string text = "__EditQueryRuleRunQueryBuilderScripts__";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, text))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n                if (_spBodyOnLoadFunctionNames != null)\r\n                {\r\n                    _spBodyOnLoadFunctionNames.push('RunQueryBuilder');\r\n                }\r\n\r\n                function RunQueryBuilder()\r\n                {\r\n                    EnsureScript('sp.search.js', TypeofFullName('sp.search.js'), null); \r\n                    ExecuteOrDelayUntilScriptLoaded(LoadQueryBuilderScripts, 'sp.search.js');\r\n                }");
			SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), text, stringBuilder.ToString());
		}
	}

	private void RegisterLaunchChangeResultBlockScripts(string blockId, string persistId)
	{
		string text = "__EditQueryRuleRunChangeResultBlockScripts__";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, text))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n                if (_spBodyOnLoadFunctionNames != null)\r\n                {\r\n                    _spBodyOnLoadFunctionNames.push('RunChangeResultBlock');\r\n                }\r\n\r\n                function RunChangeResultBlock()\r\n                {\r\n                    OnChangeResultBlock('" + blockId + "','" + persistId + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(updatedResultBlockHidden.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(SearchObjectAdminPageBase.LevelParameterValues[_PageLevel ?? SearchObjectLevel.Ssa]) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.SearchApplicationId.ToString()) + "');                \r\n                }");
			SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), text, stringBuilder.ToString());
		}
	}

	private void RegisterLaunchViewResultBlockScripts(string blockId, string persistId)
	{
		string text = "__EditQueryRuleRunViewResultBlockScripts__";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, text))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n                if (_spBodyOnLoadFunctionNames != null)\r\n                {\r\n                    _spBodyOnLoadFunctionNames.push('RunViewResultBlock');\r\n                }\r\n\r\n                function RunViewResultBlock()\r\n                {\r\n                    OnViewResultBlock('" + blockId + "','" + persistId + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(SearchObjectAdminPageBase.LevelParameterValues[_PageLevel ?? SearchObjectLevel.Ssa]) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.SearchApplicationId.ToString()) + "');                \r\n                }");
			SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), text, stringBuilder.ToString());
		}
	}

	private void MoveBestBets(string id, int newPos)
	{
		BestBetData[] array = QueryRulesUtilities.DeserializeBestBets(bestBetsHidden.Value);
		int num = -1;
		for (int i = 0; i < array.Length; i++)
		{
			if (string.Equals(array[i].Id, id, StringComparison.InvariantCultureIgnoreCase))
			{
				num = i;
				break;
			}
		}
		if (num != newPos && num >= 0 && newPos >= 0)
		{
			int num2 = 1;
			if (newPos < num)
			{
				num2 = -1;
			}
			BestBetData bestBetData = array[num];
			for (int j = num; j != newPos; j += num2)
			{
				ref BestBetData reference = ref array[j];
				reference = array[j + num2];
			}
			array[newPos] = bestBetData;
		}
		bestBetsHidden.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeBestBets(array));
	}

	private static void DeleteResultBlockById(List<ResultBlockData> currentBlocks, Guid Id)
	{
		for (int i = 0; i < currentBlocks.Count; i++)
		{
			if (currentBlocks[i].Id == Id)
			{
				currentBlocks.RemoveAt(i);
				break;
			}
		}
	}

	private void UpdateResultBlocks()
	{
		ResultBlockData[] array = QueryRulesUtilities.DeserializeResultBlock(promotedBlocksHidden.Value);
		ResultBlockData[] array2 = QueryRulesUtilities.DeserializeResultBlock(rankedBlocksHidden.Value);
		ResultBlockData[] array3 = QueryRulesUtilities.DeserializeResultBlock(updatedResultBlockHidden.Value);
		List<ResultBlockData> list = null;
		list = ((array == null) ? new List<ResultBlockData>() : new List<ResultBlockData>(array));
		List<ResultBlockData> list2 = null;
		list2 = ((array2 == null) ? new List<ResultBlockData>() : new List<ResultBlockData>(array2));
		List<ResultBlockData> list3 = null;
		if (array3 != null)
		{
			ResultBlockData[] array4 = array3;
			foreach (ResultBlockData rb in array4)
			{
				if (rb.PromotedBlock)
				{
					DeleteResultBlockById(list2, rb.Id);
					list3 = list;
				}
				else
				{
					DeleteResultBlockById(list, rb.Id);
					list3 = list2;
				}
				ResultBlockData resultBlockData = list3.Where((ResultBlockData block) => block.Id == rb.Id).FirstOrDefault();
				if (resultBlockData != null)
				{
					resultBlockData.CopyDataFrom(rb);
					resultBlockData.QueryBuilderState = QueryRulesUtilities.CreateQueryBuilderState(resultBlockData.QueryTransform, QueryRulesUtilities.ResultBlockQuery);
				}
				else
				{
					list3.Add(rb);
					rb.QueryBuilderState = QueryRulesUtilities.CreateQueryBuilderState(rb.QueryTransform, QueryRulesUtilities.ResultBlockQuery);
				}
			}
		}
		promotedBlocksHidden.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeResultBlock(list.ToArray()));
		if (list.Count == 0)
		{
			promotedResultBlocksSec.Attributes.Add("style", "display:none");
		}
		else
		{
			promotedResultBlocksSec.Attributes.Add("style", "display:block");
		}
		rankedBlocksHidden.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeResultBlock(list2.ToArray()));
		if (list2.Count == 0)
		{
			rankedResultBlocksSec.Attributes.Add("style", "display:none");
		}
		else
		{
			rankedResultBlocksSec.Attributes.Add("style", "display:block");
		}
		updatedResultBlockHidden.Value = SPHttpUtility.HtmlEncode("");
	}

	private void UpdateBestBets()
	{
		BestBetData[] array = QueryRulesUtilities.DeserializeBestBets(bestBetsHidden.Value);
		List<BestBetData> list = null;
		list = ((array == null) ? new List<BestBetData>() : new List<BestBetData>(array));
		string value = modifiedBestBetIdHidden.Value;
		BestBetData[] array2 = QueryRulesUtilities.DeserializeBestBets(updatedBestBetHidden.Value);
		if (array2 != null)
		{
			BestBetData[] array3 = array2;
			for (int i = 0; i < array3.Length; i++)
			{
				BestBetData bestBetData = array3[i];
				bool flag = false;
				for (int j = 0; j < list.Count; j++)
				{
					BestBetData value2 = list[j];
					if (string.Equals(bestBetData.Id, value2.Id, StringComparison.InvariantCultureIgnoreCase) || string.Equals(value2.Id, value, StringComparison.InvariantCultureIgnoreCase))
					{
						value2.Id = bestBetData.Id;
						value2.Title = bestBetData.Title;
						value2.Description = bestBetData.Description;
						value2.IsVisual = bestBetData.IsVisual;
						value2.Url = bestBetData.Url;
						list[j] = value2;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(new BestBetData
					{
						Id = bestBetData.Id,
						Title = bestBetData.Title,
						Description = bestBetData.Description,
						IsVisual = bestBetData.IsVisual,
						Url = bestBetData.Url
					});
				}
			}
		}
		bestBetsHidden.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeBestBets(list.ToArray()));
		updatedBestBetHidden.Value = SPHttpUtility.NoEncode("");
		modifiedBestBetIdHidden.Value = SPHttpUtility.NoEncode("");
	}

	internal void LoadBestBetTable(BestBetData[] bestBets)
	{
		if (bestBets == null)
		{
			return;
		}
		int num = 0;
		int num2 = bestBets.Length;
		for (int i = 0; i < bestBets.Length; i++)
		{
			BestBetData bestBetData = bestBets[i];
			TableRow tableRow = new TableRow();
			tableRow.ID = bestBetsTable.ID + "_r" + num;
			TableCell tableCell = new TableCell();
			tableCell.ID = tableRow.ID + "_bestbetHidden";
			tableCell.Text = SPHttpUtility.NoEncode(bestBetData.Id);
			tableCell.Style["display"] = "none";
			tableRow.Cells.Add(tableCell);
			TableCell tableCell2 = new TableCell();
			tableCell2.ID = tableRow.ID + "_bestbetprioritycell";
			DropDownList dropDownList = new DropDownList();
			dropDownList.ID = tableRow.ID + "_bestbetpriority";
			string toolTip = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_BestbetOrder_Tooltip));
			dropDownList.ToolTip = toolTip;
			DateTime now = DateTime.Now;
			dropDownList.ID = SPHttpUtility.HtmlEncode(bestBetData.Id) + now.Ticks;
			for (int j = 0; j < num2; j++)
			{
				dropDownList.Items.Add((j + 1).ToString());
			}
			string value = string.Format(CultureInfo.CurrentCulture, "javascript:OnChangeBestBetsOrder(this, '{0}')", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(bestBetData.Id) });
			dropDownList.Attributes.Add("onchange", value);
			if (mode == PageMode.ViewRuleMode)
			{
				dropDownList.Enabled = false;
			}
			tableCell2.Controls.Add(dropDownList);
			tableRow.Cells.Add(tableCell2);
			TableCell tableCell3 = new TableCell();
			tableCell3.ID = tableRow.ID + "_bestbettitle";
			tableCell3.Text = SPHttpUtility.HtmlEncode(bestBetData.Title);
			tableRow.Cells.Add(tableCell3);
			Guid searchApplicationId = base.SearchApplicationId;
			if (mode == PageMode.ViewRuleMode)
			{
				TableCell tableCell4 = new TableCell();
				tableCell4.ID = tableRow.ID + "_bestbetviewcell";
				LinkButton linkButton = new LinkButton();
				linkButton.ID = tableRow.ID + "_bestbetviewlink";
				string toolTip2 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.EditQueryRule_ViewPromotedResult_Tooltip), new object[1] { bestBetData.Title }));
				linkButton.ToolTip = toolTip2;
				string value2 = string.Format(CultureInfo.InvariantCulture, "javascript:OnViewBestBet('{0}','{1}','{2}','{3}','{4}', '{5}'); return false;", SPHttpUtility.EcmaScriptStringLiteralEncode(bestBetsTable.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(bestBetData.Id), SPHttpUtility.EcmaScriptStringLiteralEncode(SearchObjectAdminPageBase.LevelParameterValues[_PageLevel ?? SearchObjectLevel.Ssa]), SPHttpUtility.EcmaScriptStringLiteralEncode(searchApplicationId.ToString()), SPHttpUtility.EcmaScriptStringLiteralEncode(bestBetsHidden.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(ruleId.ToString()));
				linkButton.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_View_Link));
				linkButton.Attributes.Add("onclick", value2);
				tableCell4.Controls.Add(linkButton);
				tableRow.Cells.Add(tableCell4);
			}
			else
			{
				TableCell tableCell5 = new TableCell();
				tableCell5.ID = tableRow.ID + "_bestbeteditcell";
				LinkButton linkButton2 = new LinkButton();
				linkButton2.ID = tableRow.ID + "_bestbeteditlink";
				string toolTip3 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.EditQueryRule_EditPromotedResult_Tooltip), new object[1] { bestBetData.Title }));
				linkButton2.ToolTip = toolTip3;
				string value3 = string.Format(CultureInfo.InvariantCulture, "javascript:OnEditBestBet('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}'); return false;", SPHttpUtility.EcmaScriptStringLiteralEncode(bestBetsTable.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(bestBetData.Id), SPHttpUtility.EcmaScriptStringLiteralEncode(modifiedBestBetIdHidden.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(SearchObjectAdminPageBase.LevelParameterValues[_PageLevel ?? SearchObjectLevel.Ssa]), SPHttpUtility.EcmaScriptStringLiteralEncode(searchApplicationId.ToString()), SPHttpUtility.EcmaScriptStringLiteralEncode(bestBetsHidden.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(updatedBestBetHidden.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(ruleId.ToString()));
				linkButton2.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_Edit_Link));
				linkButton2.Attributes.Add("onclick", value3);
				tableCell5.Controls.Add(linkButton2);
				tableRow.Cells.Add(tableCell5);
				TableCell tableCell6 = new TableCell();
				tableCell6.ID = tableRow.ID + "_bestbetdeletecell";
				LinkButton linkButton3 = new LinkButton();
				linkButton3.ID = tableRow.ID + "_bestbetdeletelink";
				string toolTip4 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.EditQueryRule_RemovePromotedResult_Tooltip), new object[1] { bestBetData.Title }));
				linkButton3.ToolTip = toolTip4;
				string value4 = string.Format(CultureInfo.InvariantCulture, "javascript:OnRemoveBestBet('{0}','{1}','{2}'); return false;", new object[3]
				{
					SPHttpUtility.EcmaScriptStringLiteralEncode(bestBetsTable.ClientID),
					SPHttpUtility.EcmaScriptStringLiteralEncode(bestBetData.Id),
					SPHttpUtility.EcmaScriptStringLiteralEncode(bestBetsHidden.ClientID)
				});
				linkButton3.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_Remove_Link));
				linkButton3.Attributes.Add("onclick", value4);
				tableCell6.Controls.Add(linkButton3);
				tableRow.Cells.Add(tableCell6);
			}
			bestBetsTable.Rows.Add(tableRow);
			dropDownList.SelectedIndex = num;
			num++;
		}
	}

	internal void LoadIdNames(IdNameData[] data, Table tbl, HiddenField serializedData, LinkButton addLink, SearchObjectLevel level, bool addEditLink, Guid ssaId, LocStringId removeToolTip, string itemType)
	{
		if (data == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < data.Length; i++)
		{
			IdNameData idNameData = data[i];
			TableRow tableRow = new TableRow();
			tableRow.ID = tbl.ID + "_row" + num++;
			TableCell tableCell = new TableCell();
			tableCell.Text = SPHttpUtility.NoEncode(idNameData.Id);
			tableCell.Style["display"] = "none";
			tableRow.Cells.Add(tableCell);
			string name = idNameData.Name;
			TableCell tableCell2 = new TableCell();
			tableCell2.Text = SPHttpUtility.HtmlEncode(name);
			tableRow.Cells.Add(tableCell2);
			if (mode != PageMode.ViewRuleMode)
			{
				if (addEditLink)
				{
					TableCell tableCell3 = new TableCell();
					tableCell3.ID = tableRow.ID + "_usersegmenteditcell";
					LinkButton linkButton = new LinkButton();
					linkButton.ID = tableRow.ID + "_usersegmenteditlink";
					string value = string.Format(CultureInfo.InvariantCulture, "OnEditUserSegment('{0}','{1}','{2}','{3}','{4}'); return false;", SPHttpUtility.EcmaScriptStringLiteralEncode(SearchObjectAdminPageBase.LevelParameterValues[level]), SPHttpUtility.EcmaScriptStringLiteralEncode(ssaId.ToString()), SPHttpUtility.EcmaScriptStringLiteralEncode(idNameData.Id), SPHttpUtility.EcmaScriptStringLiteralEncode(tbl.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode((SourceRule != null) ? SourceRule.Id.ToString() : ""));
					linkButton.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_Edit_Link));
					string toolTip = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.EditQueryRule_EditUserSegment_Tooltip), new object[1] { idNameData.Name }));
					linkButton.ToolTip = toolTip;
					linkButton.Attributes.Add("onclick", value);
					tableCell3.Controls.Add(linkButton);
					tableRow.Cells.Add(tableCell3);
				}
				TableCell tableCell4 = new TableCell();
				LinkButton linkButton2 = new LinkButton();
				string value2 = string.Format(CultureInfo.InvariantCulture, "javascript:OnRemoveIdName('{0}','{1}','{2}','{3}', '{4}'); return false;", SPHttpUtility.EcmaScriptStringLiteralEncode(tbl.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(idNameData.Id), SPHttpUtility.EcmaScriptStringLiteralEncode(serializedData.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(addLink.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(itemType));
				linkButton2.Attributes.Add("onclick", value2);
				linkButton2.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_Remove_Link));
				string toolTip2 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(removeToolTip), new object[1] { idNameData.Name }));
				linkButton2.ToolTip = toolTip2;
				tableCell4.Controls.Add(linkButton2);
				tableRow.Cells.Add(tableCell4);
			}
			tbl.Rows.Add(tableRow);
		}
	}

	internal void LoadResultBlockTable(ResultBlockData[] blocks, HtmlGenericControl resultBlocksSection, Table resultBlocksTable, HiddenField blocksPersist)
	{
		if (blocks == null || blocks.Length == 0)
		{
			resultBlocksSection.Attributes.Add("style", "display:none");
			return;
		}
		int num = 0;
		foreach (ResultBlockData resultBlockData in blocks)
		{
			TableRow tableRow = new TableRow();
			tableRow.ID = resultBlocksTable.ID + "_r" + num;
			TableCell tableCell = new TableCell();
			tableCell.ID = tableRow.ID + "_resultblockhidden";
			tableCell.Text = SPHttpUtility.HtmlEncode(resultBlockData.Id.ToString());
			tableCell.Style["display"] = "none";
			tableRow.Cells.Add(tableCell);
			string defaultLanguageString = resultBlockData.Title.DefaultLanguageString;
			TableCell tableCell2 = new TableCell();
			tableCell2.ID = tableRow.ID + "_resultblocktitle";
			tableCell2.Text = SPHttpUtility.HtmlEncode(defaultLanguageString);
			tableRow.Cells.Add(tableCell2);
			if (mode == PageMode.ViewRuleMode)
			{
				TableCell tableCell3 = new TableCell();
				tableCell3.ID = tableRow.ID + "_resultblockviewcell";
				LinkButton linkButton = new LinkButton();
				linkButton.ID = tableRow.ID + "_resultblockviewlink";
				string toolTip = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.EditQueryRule_EditResultBlock_Tooltip), new object[1] { defaultLanguageString }));
				linkButton.ToolTip = toolTip;
				string value = string.Format(CultureInfo.InvariantCulture, "javascript:OpenViewResultBlock('{0}', '{1}'); return false;", new object[2]
				{
					SPHttpUtility.EcmaScriptStringLiteralEncode(resultBlockData.Id.ToString()),
					SPHttpUtility.EcmaScriptStringLiteralEncode(blocksPersist.ClientID)
				});
				linkButton.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_View_Link));
				linkButton.Attributes.Add("onclick", value);
				tableCell3.Controls.Add(linkButton);
				tableRow.Cells.Add(tableCell3);
			}
			else
			{
				TableCell tableCell4 = new TableCell();
				tableCell4.ID = tableRow.ID + "_resultblockeditcell";
				LinkButton linkButton2 = new LinkButton();
				linkButton2.ID = tableRow.ID + "_resultblockeditlink";
				string toolTip2 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.EditQueryRule_ViewResultBlock_Tooltip), new object[1] { defaultLanguageString }));
				linkButton2.ToolTip = toolTip2;
				string value2 = string.Format(CultureInfo.InvariantCulture, "javascript:OpenChangeResultBlock('{0}', '{1}'); return false;", new object[2]
				{
					SPHttpUtility.EcmaScriptStringLiteralEncode(resultBlockData.Id.ToString()),
					SPHttpUtility.EcmaScriptStringLiteralEncode(blocksPersist.ClientID)
				});
				linkButton2.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_Edit_Link));
				linkButton2.Attributes.Add("onclick", value2);
				tableCell4.Controls.Add(linkButton2);
				tableRow.Cells.Add(tableCell4);
				TableCell tableCell5 = new TableCell();
				tableCell5.ID = tableRow.ID + "_resultblockdeletecell";
				LinkButton linkButton3 = new LinkButton();
				linkButton3.ID = tableRow.ID + "_resultblockdeletelink";
				toolTip2 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.EditQueryRule_RemoveResultBlock_Tooltip), new object[1] { defaultLanguageString }));
				linkButton3.ToolTip = toolTip2;
				string value3 = string.Format(CultureInfo.InvariantCulture, "javascript:OnRemoveResultBlock('{0}','{1}','{2}','{3}'); return false;", SPHttpUtility.EcmaScriptStringLiteralEncode(resultBlocksSection.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(resultBlocksTable.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(resultBlockData.Id.ToString()), SPHttpUtility.EcmaScriptStringLiteralEncode(blocksPersist.ClientID));
				linkButton3.Attributes.Add("onclick", value3);
				linkButton3.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_Remove_Link));
				tableCell5.Controls.Add(linkButton3);
				tableRow.Cells.Add(tableCell5);
			}
			resultBlocksTable.Rows.Add(tableRow);
			num++;
		}
		resultBlocksSection.Attributes.Add("style", "display:block");
	}

	private void AddMoreConditionSource(Guid sourceId, List<IdNameData> sources)
	{
		Source source = SourceManager.GetSource(sourceId, _PageOwner);
		IdNameData item = new IdNameData
		{
			Id = sourceId.ToString()
		};
		if (source != null)
		{
			item.Name = source.Name;
		}
		else
		{
			item.Name = StringResourceManager.GetString(LocStringId.EditQueryRule_ResultSourceMissingError);
			invalidSourceError.Style["display"] = "block";
		}
		sources.Add(item);
		((CheckBox)(object)allSources).Checked = false;
		((CheckBox)(object)selectedSources).Checked = true;
	}

	private void AddMoreConditionCategory(TaxonomySession taxonomySession, Guid termStoreId, Guid termSetId, Guid termId, List<IdNameData> categories, bool filterCategory)
	{
		IdNameData item = default(IdNameData);
		if (filterCategory)
		{
			foreach (Microsoft.SharePoint.Taxonomy.TermStore termStore in taxonomySession.TermStores)
			{
				if (termId != Guid.Empty)
				{
					Term term = termStore.GetTerm(termSetId, termId);
					if (term != null)
					{
						termStoreId = term.TermStore.Id;
						termSetId = term.TermSet.Id;
						break;
					}
				}
				else
				{
					TermSet termSet = termStore.GetTermSet(termSetId);
					if (termSet != null)
					{
						termStoreId = termSet.TermStore.Id;
					}
				}
			}
		}
		if (!(termStoreId == Guid.Empty))
		{
			string id = string.Format(CultureInfo.InvariantCulture, "{0};{1};{2}", new object[3] { termStoreId, termSetId, termId });
			item.Id = id;
			string taxonomyEntryName = GetTaxonomyEntryName(taxonomySession, termStoreId, termSetId, termId);
			if (!string.IsNullOrEmpty(taxonomyEntryName))
			{
				item.Name = taxonomyEntryName;
			}
			else
			{
				item.Name = StringResourceManager.GetString(LocStringId.EditQueryRule_TaxonomyEntryMissingError);
				invalidCategoryError.Style["display"] = "block";
				moreConditionSec.Collapsed = false;
			}
			categories.Add(item);
			((CheckBox)(object)allCategories).Checked = false;
			((CheckBox)(object)selectedCategories).Checked = true;
		}
	}

	private bool AddMoreConditionUserSegment(TaxonomySession taxonomySession, Guid userSegmentId, UserSegmentCollection existingUserSegments, UserSegmentCollection sourceRuleUserSegments, List<IdNameData> userSegments, StringBuilder userSegmentErrorTokens, out bool userSegmentDenedencyError)
	{
		bool flag = true;
		userSegmentDenedencyError = false;
		if (existingUserSegments.Contains(userSegmentId))
		{
			UserSegment userSegment = existingUserSegments[userSegmentId];
			userSegments.Add(new IdNameData
			{
				Id = userSegment.Id.ToString(),
				Name = userSegment.DisplayName
			});
			flag &= ValidateUserSegmentTokens(userSegmentErrorTokens, taxonomySession, userSegment);
		}
		else if (sourceRuleUserSegments != null && sourceRuleUserSegments.Contains(userSegmentId))
		{
			UserSegment userSegment2 = sourceRuleUserSegments[userSegmentId];
			userSegments.Add(new IdNameData
			{
				Id = userSegment2.Id.ToString(),
				Name = userSegment2.DisplayName
			});
			flag &= ValidateUserSegmentTokens(userSegmentErrorTokens, taxonomySession, userSegment2);
		}
		else
		{
			flag = false;
			userSegmentDenedencyError = true;
			string name = StringResourceManager.GetString(LocStringId.EditQueryRule_UserSegmentMissingError);
			userSegments.Add(new IdNameData
			{
				Id = Guid.NewGuid().ToString(),
				Name = name
			});
		}
		((CheckBox)(object)allUserSegments).Checked = false;
		((CheckBox)(object)selectedUserSegments).Checked = true;
		return flag;
	}

	private void ProcessUserSegmentErrors(bool validUserSegments, bool userSegmentDenedencyError, StringBuilder userSegmentErrorTokens)
	{
		if (validUserSegments)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (userSegmentDenedencyError)
		{
			stringBuilder.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_ChooseUserSegmentMessage)));
		}
		if (userSegmentErrorTokens.Length > 0)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(SPHttpUtility.NoEncode("<br/>"));
			}
			stringBuilder.Append(SPHttpUtility.NoEncode((object)userSegmentErrorTokens));
		}
		invalidUserSegmentError.Style["display"] = "block";
		invalidUserSegmentError.Text = stringBuilder.ToString();
		moreConditionSec.Collapsed = false;
	}

	protected void PopulateMoreConditionsFromFilters()
	{
		if (mode != PageMode.AddRuleMode)
		{
			return;
		}
		TaxonomySession taxonomySession = null;
		UserSegmentCollection userSegmentCollection = null;
		bool flag = true;
		string text = ((Page)(object)this).Request.QueryString["SourceId"];
		if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out var result))
		{
			List<IdNameData> list = new List<IdNameData>();
			AddMoreConditionSource(result, list);
			if (list.Count > 0)
			{
				sourcesContext = list.ToArray();
				sourcesHidden.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeIdName(sourcesContext));
				LoadIdNames(sourcesContext, sourcesTable, sourcesHidden, addSource, _PageLevel ?? SearchObjectLevel.Ssa, addEditLink: false, base.SearchApplicationId, LocStringId.EditQueryRule_RemoveResultSource_Tooltip, "resultsource");
			}
		}
		else if (!string.IsNullOrEmpty(text))
		{
			SPUtility.TransferToErrorPage(StringResourceManager.GetString(LocStringId.EditQueryRule_IncorrectParameter_Text));
		}
		string text2 = ((Page)(object)this).Request.QueryString["Category"];
		string text3 = ((Page)(object)this).Request.QueryString["CategoryTermSet"];
		if (!string.IsNullOrEmpty(text2) && Guid.TryParse(text2, out var result2) && !string.IsNullOrEmpty(text3) && Guid.TryParse(text3, out var result3))
		{
			if (taxonomySession == null)
			{
				taxonomySession = new TaxonomySession(SPContext.Current.Site);
			}
			List<IdNameData> list2 = new List<IdNameData>();
			AddMoreConditionCategory(taxonomySession, Guid.Empty, result3, result2, list2, filterCategory: true);
			if (list2.Count > 0)
			{
				categoriesContext = list2.ToArray();
				categoriesHidden.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeIdName(categoriesContext));
				LoadIdNames(categoriesContext, categoriesTable, categoriesHidden, addCategories, _PageLevel ?? SearchObjectLevel.Ssa, addEditLink: false, base.SearchApplicationId, LocStringId.EditQueryRule_RemoveCategory_Tooltip, "category");
			}
		}
		else if (!string.IsNullOrEmpty(text2))
		{
			SPUtility.TransferToErrorPage(StringResourceManager.GetString(LocStringId.EditQueryRule_IncorrectParameter_Text));
		}
		string text4 = ((Page)(object)this).Request.QueryString["UserSegment"];
		if (!string.IsNullOrEmpty(text4) && Guid.TryParse(text4, out var result4))
		{
			List<IdNameData> list3 = new List<IdNameData>();
			userSegmentCollection = RuleManager.GetUserSegments(new SearchObjectFilter(_PageOwner));
			if (taxonomySession == null)
			{
				taxonomySession = new TaxonomySession(SPContext.Current.Site);
			}
			StringBuilder userSegmentErrorTokens = new StringBuilder();
			bool userSegmentDenedencyError = false;
			flag &= AddMoreConditionUserSegment(taxonomySession, result4, userSegmentCollection, null, list3, userSegmentErrorTokens, out userSegmentDenedencyError);
			ProcessUserSegmentErrors(flag, userSegmentDenedencyError, userSegmentErrorTokens);
			if (list3.Count > 0)
			{
				userSegmentsContext = list3.ToArray();
				userSegmentsHidden.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeIdName(userSegmentsContext));
				LoadIdNames(userSegmentsContext, userSegmentsTable, userSegmentsHidden, addUserSegment, _PageLevel ?? SearchObjectLevel.Ssa, addEditLink: true, base.SearchApplicationId, LocStringId.EditQueryRule_RemoveUserSegment_Tooltip, "usersegment");
			}
		}
		else if (!string.IsNullOrEmpty(text4))
		{
			SPUtility.TransferToErrorPage(StringResourceManager.GetString(LocStringId.EditQueryRule_IncorrectParameter_Text));
		}
	}

	protected void LoadRule()
	{
		//IL_09bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c2: Expected O, but got Unknown
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		if (Rule == null)
		{
			PopulateMoreConditionsFromFilters();
			return;
		}
		if (mode == PageMode.EditRuleMode || mode == PageMode.ViewRuleMode)
		{
			((TextBox)(object)ruleNameTextBox).Text = SPHttpUtility.NoEncode(Rule.DisplayName);
			editRuleIdHidden.Value = SPHttpUtility.NoEncode(Rule.Id.ToString());
		}
		else if (mode == PageMode.CopyRuleMode)
		{
			((TextBox)(object)ruleNameTextBox).Text = SPHttpUtility.NoEncode(Rule.DisplayName);
		}
		if (mode == PageMode.EditRuleMode || mode == PageMode.CopyRuleMode || mode == PageMode.ViewRuleMode)
		{
			QueryConditionCollection queryConditionCollection = Rule.QueryConditions;
			int num = 0;
			foreach (QueryCondition item2 in queryConditionCollection)
			{
				EditQueryConditionControl editQueryConditionControl = queryConditions.Controls[num] as EditQueryConditionControl;
				editQueryConditionControl.Condition = item2;
				num++;
			}
			if (queryConditionCollection.Count == 0)
			{
				ruleAlwaysFires.Style["display"] = "block";
			}
		}
		bool flag = true;
		List<IdNameData> list = new List<IdNameData>();
		List<IdNameData> list2 = new List<IdNameData>();
		List<IdNameData> list3 = new List<IdNameData>();
		ContextConditionCollection contextConditions = Rule.ContextConditions;
		TaxonomySession taxonomySession = null;
		UserSegmentCollection userSegmentCollection = null;
		UserSegmentCollection sourceRuleUserSegments = null;
		bool flag2 = true;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		StringBuilder userSegmentErrorTokens = new StringBuilder();
		for (int i = 0; i < contextConditions.Count; i++)
		{
			ContextCondition contextCondition = contextConditions[i];
			if (contextCondition.Type == ContextConditionType.Source)
			{
				SourceContextCondition sourceContextCondition = contextCondition as SourceContextCondition;
				AddMoreConditionSource(sourceContextCondition.SourceId, list);
				if (!flag3)
				{
					((CheckBox)(object)allSources).Checked = false;
					((CheckBox)(object)selectedSources).Checked = true;
					flag3 = true;
				}
			}
			else if (contextCondition.Type == ContextConditionType.Category)
			{
				CategoryContextCondition categoryContextCondition = contextCondition as CategoryContextCondition;
				if (taxonomySession == null)
				{
					taxonomySession = new TaxonomySession(SPContext.Current.Site);
				}
				AddMoreConditionCategory(taxonomySession, categoryContextCondition.TermStoreId, categoryContextCondition.TermSetId, categoryContextCondition.TermId, list2, filterCategory: false);
				if (!flag4)
				{
					((CheckBox)(object)allCategories).Checked = false;
					((CheckBox)(object)selectedCategories).Checked = true;
					flag4 = true;
				}
			}
			else if (contextCondition.Type != ContextConditionType.UserSegment)
			{
				SPUtility.TransferToErrorPage(StringResourceManager.GetString(LocStringId.EditQueryRule_NoEdit_Text));
			}
		}
		ContextConditionCollection contextConditionCollection = null;
		contextConditionCollection = ((SourceRule == null) ? Rule.ContextConditions : SourceRule.ContextConditions);
		for (int j = 0; j < contextConditionCollection.Count; j++)
		{
			ContextCondition contextCondition2 = contextConditionCollection[j];
			if (contextCondition2.Type == ContextConditionType.Source || contextCondition2.Type == ContextConditionType.Category)
			{
				continue;
			}
			if (contextCondition2.Type == ContextConditionType.UserSegment)
			{
				if (contextCondition2 is UserSegmentContextCondition userSegmentContextCondition)
				{
					if (taxonomySession == null)
					{
						taxonomySession = new TaxonomySession(SPContext.Current.Site);
					}
					if (userSegmentCollection == null)
					{
						userSegmentCollection = RuleManager.GetUserSegments(new SearchObjectFilter(Rule.Owner));
					}
					if (SourceRule != null && SourceRule.Owner != null)
					{
						sourceRuleUserSegments = RuleManager.GetUserSegments(new SearchObjectFilter(SourceRule.Owner));
					}
					bool userSegmentDenedencyError = false;
					flag2 &= AddMoreConditionUserSegment(taxonomySession, userSegmentContextCondition.UserSegmentId, userSegmentCollection, sourceRuleUserSegments, list3, userSegmentErrorTokens, out userSegmentDenedencyError);
					flag6 = flag6 && userSegmentDenedencyError;
				}
				if (!flag5)
				{
					((CheckBox)(object)allUserSegments).Checked = false;
					((CheckBox)(object)selectedUserSegments).Checked = true;
					flag5 = true;
				}
			}
			else
			{
				SPUtility.TransferToErrorPage(StringResourceManager.GetString(LocStringId.EditQueryRule_NoEdit_Text));
			}
		}
		ProcessUserSegmentErrors(flag2, flag6, userSegmentErrorTokens);
		sourcesContext = list.ToArray();
		sourcesHidden.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeIdName(sourcesContext));
		LoadIdNames(sourcesContext, sourcesTable, sourcesHidden, addSource, _PageLevel ?? SearchObjectLevel.Ssa, addEditLink: false, base.SearchApplicationId, LocStringId.EditQueryRule_RemoveResultSource_Tooltip, "resultsource");
		categoriesContext = list2.ToArray();
		categoriesHidden.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeIdName(categoriesContext));
		LoadIdNames(categoriesContext, categoriesTable, categoriesHidden, addCategories, _PageLevel ?? SearchObjectLevel.Ssa, addEditLink: false, base.SearchApplicationId, LocStringId.EditQueryRule_RemoveCategory_Tooltip, "category");
		userSegmentsContext = list3.ToArray();
		userSegmentsHidden.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeIdName(userSegmentsContext));
		LoadIdNames(userSegmentsContext, userSegmentsTable, userSegmentsHidden, addUserSegment, _PageLevel ?? SearchObjectLevel.Ssa, addEditLink: true, base.SearchApplicationId, LocStringId.EditQueryRule_RemoveUserSegment_Tooltip, "usersegment");
		if (!flag)
		{
			SPUtility.TransferToErrorPage(StringResourceManager.GetString(LocStringId.EditQueryRule_NoEdit_Text));
		}
		AssignBestBetsAction assignBestBetsAction = null;
		assignBestBetsAction = ((SourceRule == null) ? Rule.AssignBestBetsAction : SourceRule.AssignBestBetsAction);
		if (assignBestBetsAction != null)
		{
			List<BestBetData> list4 = new List<BestBetData>();
			_ = assignBestBetsAction.BestBetIds.Count;
			IEnumerable<Microsoft.Office.Server.Search.Query.Rules.BestBet> bestBetsFromIds = assignBestBetsAction.BestBetIds.GetBestBetsFromIds();
			SearchObjectFilter filter = new SearchObjectFilter(_PageOwner);
			Microsoft.Office.Server.Search.Query.Rules.BestBetCollection bestBets = RuleManager.GetBestBets(filter);
			_ = string.Empty;
			foreach (Microsoft.Office.Server.Search.Query.Rules.BestBet item3 in bestBetsFromIds)
			{
				BestBetData item = new BestBetData
				{
					Title = item3.Title,
					Url = ((item3.Url != null) ? item3.Url.ToString() : string.Empty),
					Description = item3.Description,
					IsVisual = item3.IsVisualBestBet
				};
				if (item3.Url != null && !bestBets.Contains(item3.Id) && bestBets.Contains(item3.Url))
				{
					Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet = bestBets[item3.Url];
					item.Id = bestBet.Id.ToString();
				}
				else
				{
					item.Id = item3.Id.ToString();
				}
				list4.Add(item);
			}
			updatedBestBetHidden.Value = SPHttpUtility.NoEncode("");
			BestBetData[] bestBets2 = list4.ToArray();
			bestBetsHidden.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeBestBets(bestBets2));
			LoadBestBetTable(bestBets2);
		}
		List<ResultBlockData> list5 = new List<ResultBlockData>();
		List<ResultBlockData> list6 = new List<ResultBlockData>();
		QueryActionCollection<CreateResultBlockAction> createResultBlockActions = Rule.CreateResultBlockActions;
		foreach (CreateResultBlockAction item4 in createResultBlockActions)
		{
			ResultBlockData resultBlockData = new ResultBlockData(item4);
			resultBlockData.QueryBuilderState = QueryRulesUtilities.CreateQueryBuilderState(resultBlockData.QueryTransform, QueryRulesUtilities.ResultBlockQuery);
			if (resultBlockData.PromotedBlock)
			{
				list5.Add(resultBlockData);
			}
			else
			{
				list6.Add(resultBlockData);
			}
		}
		ResultBlockData[] array = list5.ToArray();
		promotedBlocksHidden.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeResultBlock(array));
		LoadResultBlockTable(array, promotedResultBlocksSec, promotedBlocksTable, promotedBlocksHidden);
		array = list6.ToArray();
		rankedBlocksHidden.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeResultBlock(array));
		LoadResultBlockTable(array, rankedResultBlocksSec, rankedBlocksTable, rankedBlocksHidden);
		ChangeQueryAction changeQueryAction = Rule.ChangeQueryAction;
		if (changeQueryAction != null)
		{
			queryTemplate.Text = SPHttpUtility.HtmlEncode(changeQueryAction.QueryTransform.QueryTemplate);
			queryTemplateHidden.Value = changeQueryAction.QueryTransform.QueryTemplate;
			QueryBuilderState = QueryRulesUtilities.CreateQueryBuilderState(changeQueryAction.QueryTransform, QueryRulesUtilities.QueryRuleQuery);
			ShowSortWarning(QueryBuilderState);
			builderReturnDataHidden.Value = QueryRulesUtilities.SerializeQueryBuilderState(QueryBuilderState);
			changeQueryRemove.Style["display"] = "block";
		}
		((CheckBox)(object)publishingIsActive).Checked = Rule.IsActive;
		bool flag7 = false;
		if (Rule.StartDate.HasValue)
		{
			dtcStartDate.SelectedDate = SPUtility.ParseDate(SPContext.Current.Web, SPUtility.FormatDate(SPContext.Current.Web, Rule.StartDate.Value, (SPDateFormat)1), (SPDateFormat)1, false);
			flag7 = true;
		}
		if (Rule.EndDate.HasValue)
		{
			dtcEndDate.SelectedDate = SPUtility.ParseDate(SPContext.Current.Web, SPUtility.FormatDate(SPContext.Current.Web, Rule.EndDate.Value, (SPDateFormat)1), (SPDateFormat)1, false);
			flag7 = true;
		}
		if (Rule.ReviewDate.HasValue)
		{
			dtcReviewDate.SelectedDate = SPUtility.ParseDate(SPContext.Current.Web, SPUtility.FormatDate(SPContext.Current.Web, Rule.ReviewDate.Value, (SPDateFormat)1), (SPDateFormat)1, false);
			flag7 = true;
		}
		if (!Rule.IsActive)
		{
			flag7 = true;
		}
		if (!string.IsNullOrEmpty(Rule.Contact))
		{
			ArrayList arrayList = new ArrayList();
			PickerEntity val = new PickerEntity();
			val.Key = Rule.Contact;
			arrayList.Add(val);
			((EntityEditor)contactPicker).UpdateEntities(arrayList);
			flag7 = true;
		}
		if (flag7)
		{
			publishingSec.Collapsed = false;
		}
	}

	private void ShowSortWarning(Microsoft.Office.Server.Search.Administration.QueryBuilderState queryBuilderState)
	{
		if (ShouldShowSortWarningForChangeQuery(queryBuilderState))
		{
			sortWarning.Text = SPHttpUtility.NoEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_ChangeQuery_ChangingSort));
			sortWarning.Style["display"] = "block";
		}
		else
		{
			sortWarning.Style["display"] = "none";
		}
	}

	private bool ShouldShowSortWarningForChangeQuery(Microsoft.Office.Server.Search.Administration.QueryBuilderState queryBuilderState)
	{
		bool result = false;
		if (queryBuilderState == null)
		{
			return result;
		}
		if ((queryBuilderState.Sorts != null && queryBuilderState.Sorts.Count > 0) || (queryBuilderState.RankRules != null && queryBuilderState.RankRules.Count > 0) || !string.IsNullOrEmpty(queryBuilderState.RankModelId))
		{
			result = true;
		}
		return result;
	}

	private bool ValidateUserSegmentTokens(StringBuilder userSegmentErrorTokens, TaxonomySession taxonomySession, UserSegment userSegment)
	{
		if (userSegment.Terms == null || userSegment.Terms.Count == 0)
		{
			return true;
		}
		if (taxonomySession != null)
		{
			using IEnumerator<Guid> enumerator = userSegment.Terms.GetEnumerator();
			if (enumerator.MoveNext())
			{
				Guid current = enumerator.Current;
				if (current != Guid.Empty)
				{
					foreach (Microsoft.SharePoint.Taxonomy.TermStore termStore in taxonomySession.TermStores)
					{
						TermSet termSet = termStore.GetTermSet(current);
						if (termSet != null)
						{
							return true;
						}
						Term term = termStore.GetTerm(current);
						if (term != null)
						{
							return true;
						}
					}
				}
			}
		}
		else
		{
			taxonomyNotAvailable.Visible = true;
		}
		string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.EditQueryRule_UserSegmentTermsErrorMessage), new object[1] { userSegment.DisplayName });
		if (userSegmentErrorTokens.Length > 0)
		{
			userSegmentErrorTokens.Append(SPHttpUtility.NoEncode("<br/>"));
		}
		userSegmentErrorTokens.Append(SPHttpUtility.HtmlEncode(text));
		return false;
	}

	private string GetTaxonomyEntryName(TaxonomySession session, Guid termStoreId, Guid termSetId, Guid termId)
	{
		try
		{
			Microsoft.SharePoint.Taxonomy.TermStore termStore = session.TermStores[termStoreId];
			if (termStore != null)
			{
				TermSet termSet = termStore.GetTermSet(termSetId);
				if (termSet != null)
				{
					if (!(termId != Guid.Empty))
					{
						return termSet.Name;
					}
					Term term = termSet.GetTerm(termId);
					if (term != null)
					{
						return term.Name;
					}
				}
			}
		}
		catch (ArgumentOutOfRangeException)
		{
			if (session.DefaultKeywordsTermStore == null)
			{
				taxonomyNotAvailable.Visible = true;
			}
		}
		return null;
	}

	private HashSet<int> GetDeletedConditions(int currentDeletedId = -1)
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(((Control)(object)this).Page.Request.Form[((Control)(object)this).ClientID + "deletedConditions"]))
		{
			text = ((Control)(object)this).Page.Request.Form[((Control)(object)this).ClientID + "deletedConditions"];
		}
		HashSet<int> hashSet = new HashSet<int>();
		string[] array = null;
		if (!string.IsNullOrEmpty(text))
		{
			array = text.Split(';');
			string[] array2 = array;
			foreach (string s in array2)
			{
				int item = int.Parse(s);
				hashSet.Add(item);
			}
		}
		if (currentDeletedId >= 0)
		{
			hashSet.Add(currentDeletedId);
		}
		return hashSet;
	}

	private bool CreateConditionControls(int deletedId, int maxCondition, bool NewCondition)
	{
		HashSet<int> hashSet = GetDeletedConditions(deletedId);
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < maxCondition; i++)
		{
			EditQueryConditionControl editQueryConditionControl = (EditQueryConditionControl)((TemplateControl)(object)this).LoadControl("~/_controltemplates/15/EditQueryConditionControl.ascx");
			editQueryConditionControl.Mode = mode;
			editQueryConditionControl.ConditionId = i;
			editQueryConditionControl.ShowSeparator = flag;
			editQueryConditionControl.objectOwner = _PageOwner;
			editQueryConditionControl.ssaId = base.SearchApplicationId;
			editQueryConditionControl.SourceManager = SourceManager;
			editQueryConditionControl.ItemTypeManager = ItemTypeManager;
			if (i == maxCondition - 1 && NewCondition)
			{
				editQueryConditionControl.NewCondition = NewCondition;
			}
			if (hashSet.Contains(i))
			{
				editQueryConditionControl.Visible = false;
				if (i == deletedId)
				{
					flag2 = true;
				}
			}
			else
			{
				flag = true;
				if (flag2)
				{
					editQueryConditionControl.Focus();
					flag2 = false;
				}
			}
			queryConditions.Controls.Add(editQueryConditionControl);
		}
		if (flag2)
		{
			addCondition.Focus();
		}
		string text = string.Empty;
		if (hashSet.Count > 0)
		{
			text = string.Join(";", hashSet);
		}
		deletedConditions = text;
		return flag;
	}
}
