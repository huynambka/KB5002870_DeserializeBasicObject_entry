using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.ServiceModel;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.RefinementUtilities;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class QueryBuilder : LayoutsPageBase
{
	internal class XRankItem
	{
		internal ReorderingRuleMatchType MatchType;

		internal string MatchTypeText;

		internal string MatchTypeToolTip;

		internal string MatchValueToolTip;

		internal string ValueDefaultText;

		internal string Template;

		public XRankItem(ReorderingRuleMatchType MatchType, string MatchTypeText, string MatchTypeToolTip, string MatchValueToolTip, string ValueDefaultText, string Template)
		{
			this.MatchType = MatchType;
			this.MatchTypeText = MatchTypeText;
			this.MatchTypeToolTip = MatchTypeToolTip;
			this.MatchValueToolTip = MatchValueToolTip;
			this.ValueDefaultText = ValueDefaultText;
			this.Template = Template;
		}
	}

	internal class FormatedSources
	{
		public string name;

		public Source source;

		public FormatedSources(string name, Source source)
		{
			this.name = name;
			this.source = source;
		}
	}

	internal const string IncludeHigherLevel = "includeHigherLevel";

	internal const string Level = "level";

	private const string QueryBuilderRefinementItemTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/System/Item_QueryBuilderRefinement.js";

	private const string QueryBuilderRefinementControlTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/System/Control_QueryBuilderRefinement.js";

	protected PageLevelError pageLevelError;

	protected ResultScriptWebPart previewResult;

	protected RefinementScriptWebPart filter;

	protected DropDownList searchSourceDropDown;

	protected DropDownList queryRulesSearchSourceDropDown;

	protected DropDownList resultSourceWithQTDropDown;

	protected DropDownList fillInSourceDropDown;

	protected DropDownList rankModelDropDown;

	protected DropDownList numCollapsableResultsDropDown1;

	protected DropDownList numCollapsableResultsDropDown2;

	protected DropDownList propertyValueId;

	protected DropDownList CommonContentTypesSelect;

	protected DropDownList AllContentTypesSelect;

	protected DropDownList PropertyAllContentTypeList;

	protected DropDownList PropertyCommonContentTypeList;

	protected DropDownList XRankCommonContentTypeList;

	protected DropDownList XRankAllContentTypeList;

	protected EncodedLiteral searchLoadDescription2;

	protected RadioButton queryRuleUse;

	protected RadioButton queryRuleNotUse;

	protected RadioButton displaySync;

	protected RadioButton displayAsync;

	protected HtmlGenericControl RestrictToGroupsDiv;

	protected RadioButton RestrictToGroupsEveryone;

	protected RadioButton RestrictToGroupsCustom;

	protected DropDownList sortDirection;

	protected HiddenField QBConfigData;

	protected HtmlGenericControl InnerContainer;

	protected ManagedPropertyControl searchSortProperties;

	private QueryBuilderConfigData configData;

	protected TaxonomyWebTaggingControl taxonomyPicker;

	private readonly List<string> BoundVariables = new List<string> { "Tag", "RecsURL", "ContentTypeId", "Scope" };

	private static readonly List<string> CommonManagedProperties = new List<string> { "Author", "contentclass", "ContentType", "FileType", "LastModifiedTime", "owstaxidmetadataalltagsinfo", "Path", "Title" };

	private static readonly List<SPContentTypeId> CommonContentTypes = new List<SPContentTypeId>
	{
		ContentTypeId.ArticlePage,
		ContentTypeId.Audio,
		ContentTypeId.Page,
		ContentTypeId.EnterpriseWikiPage,
		WssContentTypeId.Task,
		ContentTypeIds.DocumentSet,
		new SPContentTypeId("0x01010058DDEB47312E4967BFC1576B96E8C3D4")
	};

	internal XRankItem[] XRankData;

	protected System.Web.UI.WebControls.Label boostOR;

	protected DropDownList matchTypeList;

	protected TextBox matchValueEdit;

	protected HiddenField matchValueEditDefault;

	protected DropDownList boostList;

	protected LinkButton addXRankButton;

	private JavaScriptSerializer jsSerializer;

	private static SearchServiceApplicationProxy searchAppProxy = null;

	private SearchObjectLevel? _level = null;

	private JavaScriptSerializer JSSerializer
	{
		get
		{
			if (jsSerializer == null)
			{
				jsSerializer = new JavaScriptSerializer();
			}
			return jsSerializer;
		}
	}

	private SearchServiceApplicationProxy SearchApplicationProxy
	{
		get
		{
			if ((SPPersistedObject)(object)searchAppProxy != (SPPersistedObject)null)
			{
				return searchAppProxy;
			}
			if (SPContext.Current == null || SPContext.Current.Site == null)
			{
				ULS.SendTraceTag(2381525u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Query Builder : SPContext.Current || SPContext.Current.Site == null");
				return null;
			}
			SPSite site = SPContext.Current.Site;
			SPServiceContext context = SPServiceContext.GetContext(site);
			if (context == (SPServiceContext)null)
			{
				ULS.SendTraceTag(2381526u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Query Builder : serviceContext == null");
				return null;
			}
			searchAppProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
			return searchAppProxy;
		}
	}

	internal SearchObjectLevel PageLevel
	{
		get
		{
			if (!_level.HasValue)
			{
				_level = SearchObjectLevel.SPWeb;
				string text = ((Page)this).Request.QueryString["level"];
				if (!string.IsNullOrEmpty(text))
				{
					if (text.Equals(SearchObjectAdminPageBase.LevelParameterValues[SearchObjectLevel.SPSite], StringComparison.OrdinalIgnoreCase))
					{
						_level = SearchObjectLevel.SPSite;
					}
					else if (text.Equals(SearchObjectAdminPageBase.LevelParameterValues[SearchObjectLevel.SPSiteSubscription], StringComparison.OrdinalIgnoreCase))
					{
						_level = SearchObjectLevel.SPSiteSubscription;
					}
					else if (text.Equals(SearchObjectAdminPageBase.LevelParameterValues[SearchObjectLevel.Ssa], StringComparison.OrdinalIgnoreCase))
					{
						_level = SearchObjectLevel.Ssa;
					}
				}
			}
			return _level ?? SearchObjectLevel.SPWeb;
		}
	}

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)65536;

	public QueryBuilder()
	{
		((Control)this).Init += Page_Init;
	}

	private void Page_Init(object sender, EventArgs e)
	{
	}

	protected override void EnsureChildControls()
	{
		try
		{
			((Control)this).EnsureChildControls();
		}
		catch (SearchServiceNotFoundException ex)
		{
			ULS.SendTraceTag(2208065u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Exception in Query Builder EnsureChildControls: {0}", ex.GetType());
			DisplayError(HttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.QueryBuilder_SearchServiceNotFound)));
		}
		catch (CommunicationException ex2)
		{
			ULS.SendTraceTag(2208066u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Exception in Query Builder EnsureChildControls: {0}", ex2.GetType());
			DisplayError(HttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.QueryBuilder_SearchServiceNotFound)));
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(2208067u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Exception in Query Builder EnsureChildControls: {0}", ex3.GetType());
			DisplayError(HttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.Schema_UnknownError)));
		}
	}

	protected override void OnInit(EventArgs e)
	{
		ULS.SendTraceTag(2381527u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryBuilder: OnInit start");
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		try
		{
			ManagedPropertyInfoCollection managedPropertyInfoCollection = null;
			if ((SPPersistedObject)(object)SearchApplicationProxy != (SPPersistedObject)null)
			{
				SchemaManager schemaManager = new SchemaManager(SearchApplicationProxy, new SearchObjectAccessChecker(), GetOwner());
				managedPropertyInfoCollection = schemaManager.QueryManagedProperties(null, int.MaxValue, null, forward: true, 0, useFilterOnAliases: false);
			}
			string text = StringResourceManager.GetString(LocStringId.QueryBuilder_Default_Select);
			propertyValueId.Items.Add(new ListItem(text, text));
			List<Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration> list = new List<Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration>();
			if (managedPropertyInfoCollection != null)
			{
				foreach (ManagedPropertyInfo item2 in managedPropertyInfoCollection)
				{
					if (item2.Refinable && item2.Name != "recommendedfor" && item2.ManagedType == ManagedDataType.Text)
					{
						Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration refinerConfiguration = new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration();
						refinerConfiguration.propertyName = item2.Name;
						refinerConfiguration.maxNumberRefinementOptions = 7;
						refinerConfiguration.displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/System/Item_QueryBuilderRefinement.js";
						Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration item = refinerConfiguration;
						list.Add(item);
					}
					if (CommonManagedProperties.Contains(item2.Name))
					{
						propertyValueId.Items.Add(new ListItem(item2.Name, item2.Name));
					}
				}
				filter.RenderTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/System/Control_QueryBuilderRefinement.js";
				filter.RefinementConfiguration = new RefinementConfiguration(list.ToArray());
			}
		}
		catch (SearchServiceNotFoundException ex)
		{
			ULS.SendTraceTag(2208068u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Exception in Query Builder OnInit: {0}", ex.GetType());
			DisplayError(HttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.QueryBuilder_SearchServiceNotFound)));
		}
		catch (CommunicationException ex2)
		{
			ULS.SendTraceTag(2208069u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Exception in Query Builder OnInit: {0}", ex2.GetType());
			DisplayError(HttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.QueryBuilder_SearchServiceNotFound)));
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(2208070u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Exception in Query Builder OnInit: {0}", ex3.GetType());
			DisplayError(HttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.Schema_UnknownError)));
		}
		ULS.SendTraceTag(2381528u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryBuilder: OnInit end");
	}

	protected override void OnLoad(EventArgs e)
	{
		ULS.SendTraceTag(2381529u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryBuilder: OnLoad start");
		try
		{
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
			if (!SearchAdminUtils.IsSPFSKU())
			{
				CssRegistration.Register("WebTaggingUI.css");
				ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "ScriptResources.resx", false, true);
				ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "ScriptForWebTaggingUI.js", false);
			}
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.js", false);
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.core.js", false);
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Rte.js", false);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "Srch.Resources.resx", false, true);
			CssRegistration.Register("searchv15.css");
			previewResult.DataProvider.QueryTemplate = string.Empty;
			previewResult.SelectedPropertiesJson = "['Path','Title']";
			previewResult.ResultsPerPage = 10;
			previewResult.RenderTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/System/Control_QueryBuilderPreview.js";
			previewResult.GroupTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/System/Group_QueryBuilderPreview.js";
			previewResult.ItemTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/System/Item_QueryBuilderPreview.js";
			((Part)(object)previewResult).ChromeType = PartChromeType.None;
			previewResult.DataProvider.ClientType = "SearchWebPartConfiguration";
			previewResult.DataProvider.QueryTemplate = string.Empty;
			previewResult.DataProvider.AsynchronousResultRetrieval = true;
			previewResult.DataProvider.EnableQueryRules = true;
			if (configData == null)
			{
				configData = new QueryBuilderConfigData();
			}
			configData.UserHasAdminRights = false;
			if (SPContext.Current != null && SPContext.Current.Web != null && ((UnsecuredLayoutsPageBase)this).Web.DoesUserHavePermissions(((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName, (SPBasePermissions)4096) && (UserVerification.IsSiteAuditor(SPContext.Current.Site) || ((UnsecuredLayoutsPageBase)this).Web.DoesUserHavePermissions(((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName, (SPBasePermissions)256)))
			{
				configData.UserHasAdminRights = true;
			}
			if (searchLoadDescription2 != null)
			{
				((Literal)(object)searchLoadDescription2).Text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchWebPartLoadBehaviour_Description_2), new object[1] { "https://go.microsoft.com/fwlink/?linkid=852284" });
			}
			configData.QueryRules = GetQueryRules();
			configData.DefaultResultSourceId = SourceIdentifier.CreateDefaultForCurrentContext().Id;
			configData.IsSPFSKU = SearchAdminUtils.IsSPFSKU();
			configData.TokenExpansionData = GetTokenExpansionData();
			PopulateSearchSourceDropDown();
			PopulateRankModelDropDown();
			PopulateContentTypesDropDown();
			queryRuleUse.Checked = true;
			displaySync.Checked = true;
			sortDirection.Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.QueryBuilder_SortAscending), 0.ToString()));
			sortDirection.Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.QueryBuilder_SortDescending), 1.ToString()));
			for (int i = 1; i <= 10; i++)
			{
				numCollapsableResultsDropDown1.Items.Add(new ListItem(i.ToString(), i.ToString()));
				numCollapsableResultsDropDown2.Items.Add(new ListItem(i.ToString(), i.ToString()));
			}
			((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), "ClientIdPrefix", "var ClientIdPrefix = '" + searchSourceDropDown.ClientID.Substring(0, searchSourceDropDown.ClientID.IndexOf(searchSourceDropDown.ID)) + "';function GetClientIdPrefix() {return ClientIdPrefix;}", addScriptTags: true);
			QBConfigData.Value = GetConfigDataJSON();
			ConfigureXRank();
			ConfigureRestrictToGroups();
		}
		catch (SearchServiceNotFoundException ex)
		{
			ULS.SendTraceTag(2208071u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Exception in Query Builder OnLoad: {0}", ex.GetType());
			DisplayError(HttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.QueryBuilder_SearchServiceNotFound)));
		}
		catch (CommunicationException ex2)
		{
			ULS.SendTraceTag(2208072u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Exception in Query Builder OnLoad: {0}", ex2.GetType());
			DisplayError(HttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.QueryBuilder_SearchServiceNotFound)));
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(2208073u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Exception in Query Builder OnLoad: {0}", ex3.GetType());
			DisplayError(HttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.Schema_UnknownError)));
		}
		((LayoutsPageBase)this).OnLoad(e);
		ULS.SendTraceTag(2381530u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryBuilder: OnLoad end");
	}

	private void PopulateContentTypesDropDown()
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		if (((UnsecuredLayoutsPageBase)this).Web == null)
		{
			return;
		}
		ListItem item = new ListItem(StringResourceManager.GetString(LocStringId.qb_ContentType_Do_Not_Limit), string.Empty);
		ListItem item2 = new ListItem(StringResourceManager.GetString(LocStringId.qb_UserQuery_SelectValue), string.Empty);
		ListItem item3 = new ListItem(StringResourceManager.GetString(LocStringId.qb_UserQuery_ManualValue), string.Empty);
		CommonContentTypesSelect.Items.Add(item);
		AllContentTypesSelect.Items.Add(item);
		PropertyCommonContentTypeList.Items.Add(item2);
		PropertyAllContentTypeList.Items.Add(item2);
		PropertyCommonContentTypeList.Items.Add(item3);
		PropertyAllContentTypeList.Items.Add(item3);
		SortedList<string, SPContentType> sortedList = new SortedList<string, SPContentType>();
		foreach (SPContentType item7 in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.AvailableContentTypes)
		{
			SPContentType val = item7;
			if (!sortedList.ContainsKey(val.Name))
			{
				sortedList.Add(val.Name, val);
				continue;
			}
			ULS.SendTraceTag(6628309u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryBuilder: Skipped content type:{0}", val.Name);
		}
		foreach (SPContentType value in sortedList.Values)
		{
			if (!value.Group.Equals("_Hidden", StringComparison.OrdinalIgnoreCase))
			{
				ListItem item4 = new ListItem(value.Name, ((object)value.Id/*cast due to .constrained prefix*/).ToString() + "*");
				ListItem item5 = new ListItem(value.Name, ((object)value.Id/*cast due to .constrained prefix*/).ToString());
				AllContentTypesSelect.Items.Add(item4);
				PropertyAllContentTypeList.Items.Add(item4);
				XRankAllContentTypeList.Items.Add(item5);
				if (CommonContentTypes.Contains(value.Id))
				{
					CommonContentTypesSelect.Items.Add(item4);
					PropertyCommonContentTypeList.Items.Add(item4);
					XRankCommonContentTypeList.Items.Add(item5);
				}
			}
		}
		ListItem item6 = new ListItem(StringResourceManager.GetString(LocStringId.qb_ContenTypes_ShowAll), string.Empty);
		CommonContentTypesSelect.Items.Add(item6);
		PropertyCommonContentTypeList.Items.Add(item6);
		XRankCommonContentTypeList.Items.Add(item6);
	}

	[WebMethod]
	public static List<TemplateVariable> GetTemplateParameters(string template)
	{
		Dictionary<string, bool> templateParameters = QueryTemplateHelper.GetTemplateParameters(template);
		SearchTokenExpansionContext tokenExpansionContext = GetTokenExpansionContext();
		try
		{
			Dictionary<string, object> tokenValues = SearchTokenExpansion.GetTokenValues((IEnumerable<string>)templateParameters.Keys, tokenExpansionContext);
			List<TemplateVariable> list = new List<TemplateVariable>();
			foreach (KeyValuePair<string, object> item in tokenValues)
			{
				string value = string.Empty;
				bool isComplex = false;
				if (item.Value != null)
				{
					value = item.Value.ToString();
					isComplex = !(item.Value is string);
				}
				list.Add(new TemplateVariable(item.Key, value)
				{
					IsComplex = isComplex
				});
			}
			return list;
		}
		finally
		{
			((IDisposable)tokenExpansionContext)?.Dispose();
		}
	}

	[WebMethod]
	public static Dictionary<string, object> ExpandTokens(Dictionary<string, object> tokens)
	{
		SearchTokenExpansionContext tokenExpansionContext = GetTokenExpansionContext();
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (KeyValuePair<string, object> token in tokens)
			{
				string text = token.Value as string;
				if (!string.IsNullOrWhiteSpace(text) && text.StartsWith("{", StringComparison.Ordinal) && text.EndsWith("}", StringComparison.Ordinal))
				{
					text = text.Substring(1, text.Length - 2);
					dictionary.Add(token.Key, SearchTokenExpansion.GetTokenValue(text, tokenExpansionContext));
				}
				else
				{
					dictionary.Add(token.Key, token.Value);
				}
			}
			return dictionary;
		}
		finally
		{
			((IDisposable)tokenExpansionContext)?.Dispose();
		}
	}

	private static SearchTokenExpansionContext GetTokenExpansionContext()
	{
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		if (!Guid.TryParse(HttpContext.Current.Request.QueryString["ListId"], out var result) && SPContext.Current != null && SPContext.Current.List != null)
		{
			result = SPContext.Current.List.ID;
		}
		if (!int.TryParse(HttpContext.Current.Request.QueryString["ID"], out var result2) && SPContext.Current != null && SPContext.Current.ListItem != null)
		{
			result2 = ((SPItem)SPContext.Current.ListItem).ID;
		}
		string text = HttpContext.Current.Request.QueryString["RawUrl"] ?? HttpContext.Current.Request.Url.ToString();
		if (!Guid.TryParse(HttpContext.Current.Request.QueryString["termId"], out var result3))
		{
			result3 = Guid.Empty;
		}
		if (!Guid.TryParse(HttpContext.Current.Request.QueryString["termSetId"], out var result4))
		{
			result4 = Guid.Empty;
		}
		if (!Guid.TryParse(HttpContext.Current.Request.QueryString["termStoreId"], out var result5))
		{
			result5 = Guid.Empty;
		}
		return new SearchTokenExpansionContext(result, result2, text, result3, result4, result5, -1);
	}

	private static TokenExpansionData GetTokenExpansionData()
	{
		TokenExpansionData tokenExpansionData = new TokenExpansionData();
		if (Guid.TryParse(HttpContext.Current.Request.QueryString["ListId"], out var result))
		{
			tokenExpansionData.ListId = result.ToString();
		}
		if (int.TryParse(HttpContext.Current.Request.QueryString["ID"], out var result2))
		{
			tokenExpansionData.ListItemId = result2;
		}
		if (Guid.TryParse(HttpContext.Current.Request.QueryString["termId"], out var result3))
		{
			tokenExpansionData.TermId = result3.ToString();
		}
		if (Guid.TryParse(HttpContext.Current.Request.QueryString["termSetId"], out var result4))
		{
			tokenExpansionData.TermSetId = result4.ToString();
		}
		if (Guid.TryParse(HttpContext.Current.Request.QueryString["termStoreId"], out var result5))
		{
			tokenExpansionData.TermStoreId = result5.ToString();
		}
		tokenExpansionData.Url = HttpContext.Current.Request.QueryString["RawUrl"];
		return tokenExpansionData;
	}

	private Dictionary<string, string> GetQueryRules()
	{
		if ((SPPersistedObject)(object)SearchApplicationProxy == (SPPersistedObject)null)
		{
			return null;
		}
		QueryRuleCollection queryRules = SearchApplicationProxy.GetQueryRules(new SearchObjectFilter(SearchObjectLevel.SPWeb));
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (QueryRule item in queryRules)
		{
			dictionary.Add(item.Id.ToString(), item.DisplayName);
		}
		return dictionary;
	}

	private SearchObjectOwner GetOwner()
	{
		return new SearchObjectOwner(PageLevel);
	}

	private void PopulateRankModelDropDown()
	{
		if (!((SPPersistedObject)(object)SearchApplicationProxy != (SPPersistedObject)null))
		{
			return;
		}
		rankModelDropDown.Items.Clear();
		string text = StringResourceManager.GetString(LocStringId.QueryBuilder_DefaultModel_Select);
		rankModelDropDown.Items.Add(new ListItem(text, text));
		RemoteRanking remoteRanking = new RemoteRanking(SearchApplicationProxy, GetOwner(), RankingFilter.Query);
		RankingModelCollection rankingModels = remoteRanking.RankingModels;
		foreach (Microsoft.Office.Server.Search.Administration.RankingModel item in rankingModels)
		{
			string text2 = item.ID.ToString();
			if (!"0C77DED8-C3EF-466D-929D-905670EA1D72".Equals(text2, StringComparison.OrdinalIgnoreCase))
			{
				string text3 = item.Name ?? text2;
				rankModelDropDown.Items.Add(new ListItem(text3, text2));
			}
		}
	}

	private void PopulateSearchSourceDropDown()
	{
		searchSourceDropDown.Items.Clear();
		queryRulesSearchSourceDropDown.Items.Clear();
		fillInSourceDropDown.Items.Clear();
		resultSourceWithQTDropDown.Items.Clear();
		searchSourceDropDown.Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.ManageResultBlock_QuerysOriginalSource_Text), "0"));
		queryRulesSearchSourceDropDown.Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.ManageResultBlock_QuerysOriginalSource_Text), "0"));
		if (!((SPPersistedObject)(object)SearchApplicationProxy != (SPPersistedObject)null))
		{
			return;
		}
		SearchObjectOwner owner = GetOwner();
		SearchObjectFilter searchObjectFilter = new SearchObjectFilter(owner);
		if (string.IsNullOrEmpty(((Page)this).Request.QueryString["level"]) && string.IsNullOrEmpty(((Page)this).Request.QueryString["includeHigherLevel"]))
		{
			searchObjectFilter.IncludeHigherLevel = true;
		}
		if (!string.IsNullOrEmpty(((Page)this).Request.QueryString["includeHigherLevel"]) && bool.TryParse(((Page)this).Request.QueryString["includeHigherLevel"], out var result))
		{
			searchObjectFilter.IncludeHigherLevel = result;
		}
		FederationManager federationManager = new FederationManager(SearchApplicationProxy);
		IEnumerable<Source> sources = from source2 in federationManager.ListSources(searchObjectFilter, includeInactive: false)
			where !QueryRulesUtilities.IsGraphResultSource(source2)
			select source2;
		List<FormatedSources> list = FormatAndSortedSources(sources, owner.Level);
		List<QueryBuilderResultSourceData> list2 = new List<QueryBuilderResultSourceData>();
		foreach (FormatedSources item in list)
		{
			Source source = item.source;
			string text = source.Id.ToString().ToLowerInvariant();
			string name = item.name;
			fillInSourceDropDown.Items.Add(new ListItem(name, text));
			queryRulesSearchSourceDropDown.Items.Add(new ListItem(name, text));
			if (IsBoundVariablesUsed(source))
			{
				resultSourceWithQTDropDown.Items.Add(new ListItem(name, text));
			}
			else
			{
				searchSourceDropDown.Items.Add(new ListItem(name, text));
			}
			QueryBuilderResultSourceData queryBuilderResultSourceData = new QueryBuilderResultSourceData();
			queryBuilderResultSourceData.Id = text;
			queryBuilderResultSourceData.Name = source.Name;
			queryBuilderResultSourceData.Level = source.Owner.Level.ToString();
			QueryBuilderResultSourceData queryBuilderResultSourceData2 = queryBuilderResultSourceData;
			if (source.QueryTransform != null)
			{
				ULS.SendTraceTag(2381531u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryBuilder: Search Source has QueryTransform");
				queryBuilderResultSourceData2.QueryTemplate = source.QueryTransform.QueryTemplate;
				queryBuilderResultSourceData2.QueryTemplateProperties = new List<TemplateVariable>(source.QueryTransform.QueryTemplateParameters.Keys.Count);
				SearchTokenExpansionContext tokenExpansionContext = GetTokenExpansionContext();
				try
				{
					Dictionary<string, object> tokenValues = SearchTokenExpansion.GetTokenValues((IEnumerable<string>)source.QueryTransform.QueryTemplateParameters.Keys, tokenExpansionContext);
					foreach (KeyValuePair<string, bool> queryTemplateParameter in source.QueryTransform.QueryTemplateParameters)
					{
						string value = ((tokenValues.ContainsKey(queryTemplateParameter.Key) && tokenValues[queryTemplateParameter.Key] != null) ? tokenValues[queryTemplateParameter.Key].ToString() : null);
						queryBuilderResultSourceData2.QueryTemplateProperties.Add(new TemplateVariable(queryTemplateParameter.Key, value));
					}
				}
				finally
				{
					((IDisposable)tokenExpansionContext)?.Dispose();
				}
			}
			list2.Add(queryBuilderResultSourceData2);
			if (text.Equals("8413CD39-2156-4E00-B54D-11EFD9ABDB89", StringComparison.OrdinalIgnoreCase))
			{
				searchSourceDropDown.SelectedValue = text;
			}
		}
		configData.ResultSourceData = list2.ToArray();
	}

	private bool IsBoundVariablesUsed(Source searchSource)
	{
		if (searchSource.QueryTransform == null || string.IsNullOrWhiteSpace(searchSource.QueryTransform.QueryTemplate))
		{
			return false;
		}
		Dictionary<string, bool> queryTemplateParameters = searchSource.QueryTransform.QueryTemplateParameters;
		foreach (string boundVariable in BoundVariables)
		{
			if (queryTemplateParameters.Keys.Contains(boundVariable, StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true)))
			{
				return true;
			}
		}
		return false;
	}

	private void ConfigureXRank()
	{
		addXRankButton.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_AddBoost_Button));
		XRankData = new XRankItem[9]
		{
			new XRankItem(ReorderingRuleMatchType.ResultContainsKeyword, SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_ResultContainsKeyword)), HttpUtility.JavaScriptStringEncode(StringResourceManager.GetString(LocStringId.XRank_ResultContainsKeyword_ToolTip)), HttpUtility.JavaScriptStringEncode(StringResourceManager.GetString(LocStringId.XRank_ResultContainsKeyword_EditToolTip)), SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_ResultContainsKeyword_EditDefault)), "\"{0}\""),
			new XRankItem(ReorderingRuleMatchType.TitleContainsKeyword, SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_TitleContainsKeyword)), HttpUtility.JavaScriptStringEncode(StringResourceManager.GetString(LocStringId.XRank_TitleContainsKeyword_ToolTip)), HttpUtility.JavaScriptStringEncode(StringResourceManager.GetString(LocStringId.XRank_TitleContainsKeyword_EditToolTip)), SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_TitleContainsKeyword_EditDefault)), "\"{0}\""),
			new XRankItem(ReorderingRuleMatchType.TitleMatchesKeyword, SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_TitleMatchesKeyword)), HttpUtility.JavaScriptStringEncode(StringResourceManager.GetString(LocStringId.XRank_TitleMatchesKeyword_ToolTip)), HttpUtility.JavaScriptStringEncode(StringResourceManager.GetString(LocStringId.XRank_TitleMatchesKeyword_EditToolTip)), SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_TitleMatchesKeyword_EditDefault)), "\"{0}\""),
			new XRankItem(ReorderingRuleMatchType.UrlStartsWith, SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_UrlStartsWith)), HttpUtility.JavaScriptStringEncode(StringResourceManager.GetString(LocStringId.XRank_UrlStartsWith_ToolTip)), HttpUtility.JavaScriptStringEncode(StringResourceManager.GetString(LocStringId.XRank_UrlStartsWith_EditToolTip)), SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_UrlStartsWith_EditDefault)), "\"{0}\""),
			new XRankItem(ReorderingRuleMatchType.UrlExactlyMatches, SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_UrlExactlyMatches)), HttpUtility.JavaScriptStringEncode(StringResourceManager.GetString(LocStringId.XRank_UrlExactlyMatches_ToolTip)), HttpUtility.JavaScriptStringEncode(StringResourceManager.GetString(LocStringId.XRank_UrlExactlyMatches_EditToolTip)), SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_UrlExactlyMatches_EditDefault)), "\"{0}\""),
			new XRankItem(ReorderingRuleMatchType.ContentTypeIs, SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_ContentTypeIs)), HttpUtility.JavaScriptStringEncode(StringResourceManager.GetString(LocStringId.XRank_ContentTypeIs_ToolTip)), HttpUtility.JavaScriptStringEncode(StringResourceManager.GetString(LocStringId.XRank_ContentTypeIs_EditToolTip)), "", "\"{0}\""),
			new XRankItem(ReorderingRuleMatchType.FileExtensionMatches, SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_FileExtensionMatches)), HttpUtility.JavaScriptStringEncode(StringResourceManager.GetString(LocStringId.XRank_FileExtensionMatches_ToolTip)), HttpUtility.JavaScriptStringEncode(StringResourceManager.GetString(LocStringId.XRank_FileExtensionMatches_EditToolTip)), SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_FileExtensionMatches_EditDefault)), "\"{0}\""),
			new XRankItem(ReorderingRuleMatchType.ResultHasTag, SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_ResultHasTag)), HttpUtility.JavaScriptStringEncode(StringResourceManager.GetString(LocStringId.XRank_ResultHasTag_ToolTip)), HttpUtility.JavaScriptStringEncode(StringResourceManager.GetString(LocStringId.XRank_ResultHasTag_EditToolTip)), "", "\"{0}\""),
			new XRankItem(ReorderingRuleMatchType.ManualCondition, SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_ManualCondition)), HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString(LocStringId.XRank_ManualCondition_ToolTip)), HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString(LocStringId.XRank_ManualCondition_EditToolTip)), SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.XRank_ManualCondition_EditDefault)), "\"{0}\"")
		};
		for (int i = 0; i < XRankData.Length; i++)
		{
			XRankItem xRankItem = XRankData[i];
			ListItemCollection items = matchTypeList.Items;
			string matchTypeText = xRankItem.MatchTypeText;
			int matchType = (int)xRankItem.MatchType;
			items.Add(new ListItem(matchTypeText, matchType.ToString(CultureInfo.InvariantCulture)));
			matchTypeList.Items[i].Attributes.Add("title", xRankItem.MatchTypeToolTip);
		}
		matchTypeList.SelectedIndex = 0;
		matchTypeList.ToolTip = XRankData[0].MatchTypeToolTip;
		matchValueEdit.ToolTip = XRankData[0].MatchValueToolTip;
		matchValueEditDefault.Value = XRankData[0].ValueDefaultText;
		boostList.Items.Add(new ListItem(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.qb_SortTab_PromoteToTop)), "100"));
		string format = StringResourceManager.GetString(LocStringId.qb_SortTab_DemoteBy);
		string format2 = StringResourceManager.GetString(LocStringId.qb_SortTab_PromoteBy);
		string text = StringResourceManager.GetString(LocStringId.qb_SortTab_NoChange);
		for (int num = 10; num > -11; num--)
		{
			string text2 = ((num >= 0) ? ((num != 0) ? string.Format(format2, num) : text) : string.Format(format, Math.Abs(num)));
			boostList.Items.Add(new ListItem(text2, num.ToString(CultureInfo.InvariantCulture)));
		}
		boostList.Items.Add(new ListItem(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.qb_SortTab_DemoteToBottom)), "-100"));
		boostList.SelectedIndex = 0;
		string text3 = "__QueryBuildXRankBoost__";
		if (SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, text3))
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("function OnChangeMatchType(ctrl)\r\n{\r\n  var matchType = ctrl.options[ctrl.selectedIndex].value;\r\n  var matchValueCtrl = ctrl.nextSibling.nextSibling;\r\n");
		bool flag = true;
		XRankItem[] xRankData = XRankData;
		foreach (XRankItem xRankItem2 in xRankData)
		{
			if (flag)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "  if (matchType == {0})\n", new object[1] { (int)xRankItem2.MatchType });
				flag = false;
			}
			else
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "  else if (matchType == {0})\n", new object[1] { (int)xRankItem2.MatchType });
			}
			stringBuilder.Append("  {\n");
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "  ctrl.title = '{0}';\n", new object[1] { xRankItem2.MatchTypeToolTip });
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "  matchValueCtrl.title = '{0}';\n", new object[1] { xRankItem2.MatchValueToolTip });
			stringBuilder.Append("  }\n");
		}
		stringBuilder.Append("}\n");
		SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), text3, stringBuilder.ToString());
	}

	private void ConfigureRestrictToGroups()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		SPSite site = SPContext.Current.Site;
		if (!site.WebApplication.UseClaimsAuthentication)
		{
			((Control)(object)this).Controls.Remove(RestrictToGroupsDiv);
			return;
		}
		Uri uri = new Uri(site.Url);
		SPClaimProviderOperationOptions val = (SPClaimProviderOperationOptions)0;
		SPAllUsersClaimArguments val2 = new SPAllUsersClaimArguments(uri, true, false);
		SPClaim val3 = SPClaimProviderOperations.CreateClaim(uri, val, (string[])null, (SPClaimArguments)(object)val2);
		if (val3 == null)
		{
			ULS.SendTraceTag(4763663u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Query Builder : Had to fallback to the authenticated user claim (likely for on-prem installs)");
			val3 = SPAllUserClaimProvider.CreateAuthenticatedUserClaim(true);
		}
		RestrictToGroupsEveryone.Attributes["EveryoneKey"] = val3.ToEncodedString();
		RadioButton restrictToGroupsEveryone = RestrictToGroupsEveryone;
		string text = (RestrictToGroupsEveryone.ToolTip = string.Format(StringResourceManager.GetString(LocStringId.QueryBuilder_RestrictToGroups_Everyone), SPResource.GetString("AllUsersExceptExternalClaimValue", new object[0])));
		restrictToGroupsEveryone.Text = text;
	}

	private void DisplayError(string error)
	{
		((Control)(object)pageLevelError).Visible = true;
		pageLevelError.ErrorText = error;
		InnerContainer.Visible = false;
		if (configData == null)
		{
			configData = new QueryBuilderConfigData();
		}
		configData.Error = true;
		QBConfigData.Value = GetConfigDataJSON();
	}

	private string GetConfigDataJSON()
	{
		if (configData == null)
		{
			return string.Empty;
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Serialize(configData);
	}

	private List<FormatedSources> FormatAndSortedSources(IEnumerable<Source> sources, SearchObjectLevel level)
	{
		List<FormatedSources> list = new List<FormatedSources>();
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
					string name = string.Format(CultureInfo.InvariantCulture, text6, new object[1] { item.Name });
					list.Add(new FormatedSources(name, item));
				}
			}
		}
		return list;
	}
}
