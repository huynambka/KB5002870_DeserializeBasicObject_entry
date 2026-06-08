using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[Designer(typeof(SPControlDesigner))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:SearchResultsBaseWebPart")]
public abstract class SearchResultsBaseWebPart : DataFormWebPart, IDesignerEventAccessor
{
	private const string _XslHashCacheKey = "SearchResultsBaseXslHashCacheKey";

	private short _ResultsPerPage = 10;

	private int _CharactersInUrl = 90;

	private int _CharactersInSummary = 185;

	private bool _RemoveDuplicates = true;

	private bool _EnableStemming;

	private bool _EnablePhonetic;

	private bool _EnableNicknames;

	private bool _IgnoreNoise = true;

	private string _FixedQuery;

	private string _AppendedQuery;

	private bool _ShowMoreLink;

	private string _MoreLinkLabel = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRMoreResults);

	private string _MoreLinkUrl;

	private bool _UseLocationVisualisation = true;

	private string _PropertiesToRetrieve;

	private bool _ShowMessages;

	private bool _Initialized;

	private QueryReader _QReader;

	private bool _ShouldRender = true;

	private bool _IsQueryLoggingEnabled;

	private bool _IsQueryLoggingInitialized;

	private bool _IsQueryLoggingInitSuppressed;

	private QueryInfo _QueryInfo;

	internal QueryUIError _QueryError;

	private bool _ShouldLogQuery = true;

	private bool _IsWireSRBLinksSuppressed;

	private string _MaxCharactersExceededError = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_MaxCharactersExceeded_Error);

	internal string _DataSourceIsNullError = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_DataSourceNull_Error);

	internal string _DefaultIconAltText = WebPartPlatform.Current.GetLocResourceString(LocStringId.QueryBase_ImageIconAlternateTextDocumentType_Label);

	internal string _NoQueryErrorMessage = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_NoQuery_Error);

	protected bool _IsInDesigner;

	private SearchProvider _DefaultSearchProvider = SearchProvider.SharepointSearch;

	private bool _IsSearchProviderInitialized;

	private SPDateFormat _DateFormat = (SPDateFormat)1;

	private string _XslHash;

	private bool _BeforeOnInit = true;

	private string _DefaultRankingModelID = string.Empty;

	private bool _IsLocationPeople;

	private string _WebpartID;

	private string XslHash
	{
		get
		{
			if (_BeforeOnInit)
			{
				throw new InvalidOperationException();
			}
			if (string.IsNullOrEmpty(_XslHash))
			{
				_XslHash = ((DataFormWebPart)this).DfwpCacheRead((Storage)2, "SearchResultsBaseXslHashCacheKey", false) as string;
			}
			return _XslHash;
		}
		set
		{
			if (_BeforeOnInit)
			{
				throw new InvalidOperationException();
			}
			if (string.IsNullOrEmpty(value))
			{
				_XslHash = null;
			}
			else
			{
				_XslHash = value;
			}
			((DataFormWebPart)this).DfwpCacheWrite((Storage)2, "SearchResultsBaseXslHashCacheKey", false, (object)_XslHash, ((DataFormWebPart)this).CacheXslTimeOut);
		}
	}

	public override string Xsl
	{
		get
		{
			if (((DataFormWebPart)this).Xsl != null)
			{
				return ((DataFormWebPart)this).Xsl;
			}
			return string.Empty;
		}
		set
		{
			if (HttpContext.Current == null)
			{
				((DataFormWebPart)this).Xsl = value;
				return;
			}
			string text = null;
			if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value.Trim()))
			{
				text = GetHash(value.Trim());
			}
			if (base._xsl != null && base._xsl != value && (value == null || value.Trim() != base._xsl.Trim()) && !string.Equals(text, XslHash, StringComparison.Ordinal))
			{
				((DataFormWebPart)this).ResetXslCache();
				ResetXslHashCache();
			}
			try
			{
				if (!_BeforeOnInit && string.IsNullOrEmpty(XslHash) && !string.IsNullOrEmpty(text))
				{
					XslHash = text;
				}
			}
			catch (InvalidOperationException)
			{
			}
			if (string.IsNullOrEmpty(value))
			{
				base._xsl = null;
			}
			else
			{
				base._xsl = value;
			}
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public short ResultsPerPage
	{
		get
		{
			return _ResultsPerPage;
		}
		set
		{
			_ResultsPerPage = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public int CharactersInUrl
	{
		get
		{
			return _CharactersInUrl;
		}
		set
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			if (value < 0 || value > 2048)
			{
				throw new WebPartPageUserException(string.Format(_MaxCharactersExceededError, 2048, value));
			}
			_CharactersInUrl = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public int CharactersInSummary
	{
		get
		{
			return _CharactersInSummary;
		}
		set
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			if (value < 0 || value > 10000)
			{
				throw new WebPartPageUserException(string.Format(_MaxCharactersExceededError, 10000, value));
			}
			_CharactersInSummary = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool RemoveDuplicates
	{
		get
		{
			return _RemoveDuplicates;
		}
		set
		{
			_RemoveDuplicates = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool EnableStemming
	{
		get
		{
			return _EnableStemming;
		}
		set
		{
			_EnableStemming = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool EnablePhonetic
	{
		get
		{
			return _EnablePhonetic;
		}
		set
		{
			_EnablePhonetic = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool EnableNicknames
	{
		get
		{
			return _EnableNicknames;
		}
		set
		{
			_EnableNicknames = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool IgnoreNoise
	{
		get
		{
			return _IgnoreNoise;
		}
		set
		{
			_IgnoreNoise = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string FixedQuery
	{
		get
		{
			return _FixedQuery;
		}
		set
		{
			_FixedQuery = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string AppendedQuery
	{
		get
		{
			return _AppendedQuery;
		}
		set
		{
			_AppendedQuery = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool ShowMoreLink
	{
		get
		{
			return _ShowMoreLink;
		}
		set
		{
			_ShowMoreLink = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string MoreLinkLabel
	{
		get
		{
			return _MoreLinkLabel;
		}
		set
		{
			_MoreLinkLabel = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string MoreLinkUrl
	{
		get
		{
			return _MoreLinkUrl;
		}
		set
		{
			_MoreLinkUrl = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool UseLocationVisualization
	{
		get
		{
			return _UseLocationVisualisation;
		}
		set
		{
			_UseLocationVisualisation = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string PropertiesToRetrieve
	{
		get
		{
			return _PropertiesToRetrieve;
		}
		set
		{
			_PropertiesToRetrieve = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_ShowMessages", "", "SearchResults_ShowMessages_ToolTip")]
	[WebBrowsable(true)]
	public bool ShowMessages
	{
		get
		{
			return _ShowMessages;
		}
		set
		{
			_ShowMessages = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public SPDateFormat DateFormat
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _DateFormat;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_DateFormat = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string DefaultRankingModelID
	{
		get
		{
			return _DefaultRankingModelID;
		}
		set
		{
			_DefaultRankingModelID = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool IsLocationPeople
	{
		get
		{
			return _IsLocationPeople;
		}
		set
		{
			_IsLocationPeople = value;
		}
	}

	protected bool ShouldRender
	{
		get
		{
			return _ShouldRender;
		}
		set
		{
			_ShouldRender = value;
		}
	}

	protected bool IsLocationTriggered
	{
		get
		{
			EnsureWebpartReady();
			SearchResultsBaseDatasource searchResultsBaseDatasource = ((DataFormWebPart)this).DataSource as SearchResultsBaseDatasource;
			if (!searchResultsBaseDatasource.IsTriggered)
			{
				ShouldRender = false;
				return false;
			}
			return true;
		}
	}

	protected abstract ToolPart ToolPart { get; }

	private QueryReader QueryReader
	{
		get
		{
			return _QReader;
		}
		set
		{
			_QReader = value;
		}
	}

	protected bool IsWireSRBLinksSuppressed
	{
		get
		{
			return _IsWireSRBLinksSuppressed;
		}
		set
		{
			_IsWireSRBLinksSuppressed = value;
		}
	}

	protected bool IsQueryLoggingInitSuppressed
	{
		get
		{
			return _IsQueryLoggingInitSuppressed;
		}
		set
		{
			_IsQueryLoggingInitSuppressed = value;
		}
	}

	protected bool IsQueryLoggingEnabled
	{
		get
		{
			if (!_IsQueryLoggingInitialized)
			{
				_IsQueryLoggingEnabled = GetSearchServiceApplicationInfo()?.QueryLoggingEnabled ?? false;
				_IsQueryLoggingInitialized = true;
			}
			return _IsQueryLoggingEnabled;
		}
	}

	protected SearchProvider DefaultSearchProvider
	{
		get
		{
			if (!_IsSearchProviderInitialized)
			{
				SearchServiceApplicationInfo searchServiceApplicationInfo = GetSearchServiceApplicationInfo();
				if (searchServiceApplicationInfo != null)
				{
					_DefaultSearchProvider = searchServiceApplicationInfo.DefaultSearchProvider;
				}
				_IsSearchProviderInitialized = true;
			}
			return _DefaultSearchProvider;
		}
	}

	protected virtual string DefaultSearchLocation
	{
		get
		{
			if (DefaultSearchProvider == SearchProvider.FASTSearch)
			{
				return "FASTSearch";
			}
			return "LocalSearchIndex";
		}
	}

	protected QueryInfo QueryInfo
	{
		get
		{
			return _QueryInfo;
		}
		set
		{
			_QueryInfo = value;
		}
	}

	protected bool ShouldLogQuery
	{
		get
		{
			return _ShouldLogQuery;
		}
		set
		{
			_ShouldLogQuery = value;
		}
	}

	internal string WebpartId
	{
		get
		{
			if (!string.IsNullOrEmpty(((Control)(object)this).ID))
			{
				return ((Control)(object)this).ID;
			}
			if (string.IsNullOrEmpty(_WebpartID))
			{
				_WebpartID = Guid.NewGuid().ToString();
			}
			return _WebpartID;
		}
	}

	public SearchResultsBaseWebPart()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		((WebPart)(object)this).AllowConnect = false;
		_QueryError = WebPartPlatform.Current.CreateQueryUIErrorObject() as QueryUIError;
		if (HttpContext.Current != null)
		{
			int lCID = WebPartPlatform.Current.SiteCulture.LCID;
			if (Array.IndexOf(SearchResultsConstants.EnableStemmingLanguages, lCID) >= 0)
			{
				_EnableStemming = true;
			}
		}
	}

	private static string GetHash(string valueToHash)
	{
		string result = null;
		if (string.IsNullOrEmpty(valueToHash))
		{
			return result;
		}
		string text = valueToHash.Trim();
		if (string.IsNullOrEmpty(text))
		{
			return result;
		}
		byte[] bytes = Encoding.Unicode.GetBytes(text);
		byte[] array = null;
		try
		{
			using MD5 mD = MD5.Create();
			if (mD != null && bytes != null)
			{
				array = mD.ComputeHash(bytes);
			}
		}
		catch (ObjectDisposedException ex)
		{
			ULS.SendTraceTag(1731685493u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Error while generating the hash. Ex: {0}", ex.GetType());
		}
		catch (CryptographicException ex2)
		{
			ULS.SendTraceTag(1731685494u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Error while generating the hash. Ex: {0}", ex2.GetType());
		}
		if (array != null && array.Length > 0)
		{
			result = Convert.ToBase64String(array);
		}
		return result;
	}

	private void ResetXslHashCache()
	{
		if (HttpContext.Current != null)
		{
			_XslHash = null;
			((DataFormWebPart)this).DfwpCacheWrite((Storage)2, "SearchResultsBaseXslHashCacheKey", false, (object)string.Empty, ((DataFormWebPart)this).CacheXslTimeOut);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
	{
		_IsInDesigner = true;
		((Control)(object)this).OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
	{
		((Control)(object)this).OnPreRender(e);
	}

	protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		EnsureWebpartReady();
		argList.SetParameter("SummaryMaxLength", string.Empty, (object)CharactersInSummary);
		argList.SetParameter("UrlMaxLength", string.Empty, (object)CharactersInUrl);
		argList.SetParameter("ShowMoreLink", string.Empty, (object)ShowMoreLink);
		argList.SetParameter("IdPrefix", string.Empty, (object)("SRB_" + QueryInfo.NormalizeWebPartIdForScript(WebpartId) + "_"));
		argList.SetParameter("ResultsPerPage", string.Empty, (object)ResultsPerPage);
		argList.SetParameter("WebpartTitle", string.Empty, (object)((Part)(object)this).Title);
		argList.SetParameter("DefaultIconDescription", string.Empty, (object)_DefaultIconAltText);
		argList.SetParameter("ResponsibilitiesLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_PCRResponsibilities));
		argList.SetParameter("SkillsLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_PCRSkills));
		argList.SetParameter("InterestsLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_PCRInterests));
		argList.SetParameter("PastProjectsLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_PCRPastProjects));
		argList.SetParameter("SchoolLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_PCRSchool));
		argList.SetParameter("MembershipLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_PCRMemberships));
		argList.SetParameter("AboutMeLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_PCRAboutMe));
		argList.SetParameter("ParentOrgsLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_PCRParentOrgs));
		argList.SetParameter("ViewHiearchyLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_PCRViewReportingHiearchy));
		argList.SetParameter("ProfileViewLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_ProfileViewHeading));
		argList.SetParameter("UpdateProfileLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_UpdateProfile));
		argList.SetParameter("QueriesFoundYouLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_QueriesFoundYouHeading));
		argList.SetParameter("UpdateProfileKeywordLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_UpdateProfileKeyword));
		argList.SetParameter("SelfSearchLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_SelfSearchHeading));
		argList.SetParameter("NoKeywordLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_QueriesFoundYouNoKeyword));
		argList.SetParameter("AddToMyColleaguesText", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_AddAsColleague));
		argList.SetParameter("BaseOfficeLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_PCRBaseOfficeLocation));
		argList.SetParameter("SummaryLabel", string.Empty, (object)StringResourceManager.GetString(LocStringId.SearchResults_PCRSummary));
		argList.SetParameter("MeHeaderValue", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PCRMe));
		argList.SetParameter("CollHeaderValue", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PCRColleague));
		argList.SetParameter("CollOfCollHeaderValue", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PCRColleagueOfColleague));
		argList.SetParameter("EveryoneHeaderValue", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PCREveryone));
		argList.SetParameter("RecommendationText", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_RecommendedResult));
		SearchResultsBaseDatasource searchResultsBaseDatasource = ((DataFormWebPart)this).DataSource as SearchResultsBaseDatasource;
		if (ShowMoreLink)
		{
			argList.SetParameter("MoreLinkLabel", string.Empty, (object)MoreLinkLabel);
			if (searchResultsBaseDatasource != null)
			{
				string text = (string.IsNullOrEmpty(searchResultsBaseDatasource.GetView().MoreLink) ? string.Empty : searchResultsBaseDatasource.GetView().MoreLink);
				argList.SetParameter("MoreLink", string.Empty, (object)text);
			}
		}
		argList.SetParameter("IsDesignMode", string.Empty, (object)(((Control)this).DesignMode ? "True" : "False"));
		KeywordQueryReader keywordQueryReader = QueryReader as KeywordQueryReader;
		bool flag = true;
		if (keywordQueryReader != null)
		{
			flag = keywordQueryReader.IsFirstPage;
		}
		argList.SetParameter("IsFirstPage", string.Empty, (object)flag);
		SearchResultsBaseRuntime searchResultsBaseRuntime = new SearchResultsBaseRuntime();
		argList.AddExtensionObject("http://schemas.microsoft.com/WebParts/v3/searchresults/runtime", (object)searchResultsBaseRuntime);
		if (searchResultsBaseDatasource != null && !string.IsNullOrEmpty(searchResultsBaseDatasource.RankingModelID))
		{
			argList.SetParameter("RankingModelID", string.Empty, (object)searchResultsBaseDatasource.RankingModelID);
		}
		((DataFormWebPart)this).ModifyXsltArgumentList(argList);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((WebPart)this).OnInit(e);
		_BeforeOnInit = false;
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			EnsureWebpartReady();
			((DataFormWebPart)this).OnLoad(e);
			try
			{
				if (SPContext.Current != null && SPContext.Current.Site != null)
				{
					SearchCommon.GetScopeNameByScopeID(SPContext.Current.Site.ID, 1);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1731343160u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Error while fetching AllSites scope. {0}", ex.GetType());
			}
		}
		catch (SrhdcException ex2)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, ShowMessages));
			if (ex2.InnerException != null)
			{
				_QueryError.AddMessage(ErrorLevel.Info, ex2.ToString());
			}
		}
		catch (Exception ex3)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex3, ShowMessages));
		}
	}

	protected override bool ConnectToDataSourceControl()
	{
		return false;
	}

	protected override void OnPreRender(EventArgs e)
	{
		try
		{
			if (ShouldRender)
			{
				RegisterClickHandlers();
				if (!IsQueryLoggingInitSuppressed && IsQueryLoggingEnabled)
				{
					if (!IsWireSRBLinksSuppressed)
					{
						SetQueryInfoValues();
					}
					RegisterQueryLoggingScripts();
				}
			}
			((DataFormWebPart)this).OnPreRender(e);
		}
		catch (SrhdcException ex)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, ShowMessages));
			if (ex.InnerException != null)
			{
				_QueryError.AddMessage(ErrorLevel.Info, ex.ToString());
			}
		}
		catch (Exception ex2)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, ShowMessages));
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (ShouldRender)
		{
			((BaseXsltDataWebPart)this).Render(writer);
		}
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (!ShowMessages)
		{
			((DataFormWebPart)this).RenderWebPart(output);
		}
		else if (_QueryError.HasError && _QueryError.IsFatal)
		{
			output.Write("<div class=\"srch-wperror\" id=\"SRW_Error_" + WebpartId + "\" >");
			output.Write(_QueryError.ToHtmlString());
			output.Write("</div>");
		}
		else
		{
			output.Write(_QueryError.ToHtmlString());
			((DataFormWebPart)this).RenderWebPart(output);
		}
	}

	public override string LoadResource(string strId)
	{
		string stringByStringId = WebPartPlatform.Current.GetStringByStringId(strId);
		if (stringByStringId != null)
		{
			return stringByStringId;
		}
		return ((DataFormWebPart)this).LoadResource(strId);
	}

	public override ToolPart[] GetToolParts()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		ToolPart toolPart = ToolPart;
		if (toolPart == null)
		{
			return ((DataFormWebPart)this).GetToolParts();
		}
		WebPartToolPart val = new WebPartToolPart();
		CustomPropertyToolPart val2 = new CustomPropertyToolPart();
		return (ToolPart[])(object)new ToolPart[3]
		{
			toolPart,
			(ToolPart)val,
			(ToolPart)val2
		};
	}

	protected override void CreateChildControls()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (_QueryError.HasError)
		{
			return;
		}
		string text = ((Part)(object)this).Title + " AddAssemblyReference";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			string[] array = null;
			if (base._assemblyReferences == null)
			{
				array = new string[1];
			}
			else
			{
				array = new string[base._assemblyReferences.Length + 1];
				for (int i = 0; i < base._assemblyReferences.Length; i++)
				{
					array[i] = base._assemblyReferences[i];
				}
			}
			array[array.Length - 1] = "<%@ Register TagPrefix=\"SearchWC\" Namespace=\"Microsoft.Office.Server.Search.WebControls\" Assembly=\"Microsoft.Office.Server.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" %>";
			base._assemblyReferences = array;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		((DataFormWebPart)this).CreateChildControls();
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	protected void EnsureWebpartReady()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!_Initialized && !_QueryError.HasError)
			{
				LoadQueryReader();
				CreateDataSource();
				ConfigureDataSourceProperties();
				if (!(((DataFormWebPart)this).DataSource is SearchResultsBaseDatasource searchResultsBaseDatasource))
				{
					ULS.SendTraceTag(1684943991u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Data source is null.");
					throw new WebPartPageUserException(_DataSourceIsNullError);
				}
				searchResultsBaseDatasource.AllPropertiesSet();
				SetQueryLoggingValues();
				SetVisualization();
				CreateQueryInfo();
				_Initialized = true;
			}
		}
		catch (SrhdcException ex)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, ShowMessages));
			if (ex.InnerException != null)
			{
				_QueryError.AddMessage(ErrorLevel.Info, ex.ToString());
			}
		}
		catch (Exception ex2)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, ShowMessages));
		}
	}

	protected abstract void CreateDataSource();

	protected virtual void ConfigureDataSourceProperties()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		if (!(((DataFormWebPart)this).DataSource is SearchResultsBaseDatasource searchResultsBaseDatasource))
		{
			ULS.SendTraceTag(1684943992u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Data source is null.");
			throw new WebPartPageUserException(_DataSourceIsNullError);
		}
		KeywordQueryReader keywordQueryReader = QueryReader as KeywordQueryReader;
		if (!string.IsNullOrEmpty(FixedQuery))
		{
			searchResultsBaseDatasource.Query = FixedQuery;
		}
		else if (keywordQueryReader != null)
		{
			searchResultsBaseDatasource.Query = keywordQueryReader.Keywords;
		}
		searchResultsBaseDatasource.SupplementalQuery = AppendedQuery;
		if (!((Control)this).DesignMode && string.IsNullOrEmpty(searchResultsBaseDatasource.Query) && string.IsNullOrEmpty(searchResultsBaseDatasource.SupplementalQuery))
		{
			ULS.SendTraceTag(1684943993u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchResultsBase: Either no query has been specified or Advanced search query is being executed. This webpart doesnt support advanced search query.");
			throw new SrhdcNoKeywordException(_NoQueryErrorMessage, 0);
		}
		searchResultsBaseDatasource.ResultsPerPage = ResultsPerPage;
		searchResultsBaseDatasource.RemoveDuplicates = RemoveDuplicates;
		searchResultsBaseDatasource.EnableStemming = EnableStemming;
		searchResultsBaseDatasource.EnablePhonetic = EnablePhonetic;
		searchResultsBaseDatasource.EnableNicknames = EnableNicknames;
		searchResultsBaseDatasource.DateFormat = DateFormat;
		searchResultsBaseDatasource.IgnoreNoise = IgnoreNoise;
		searchResultsBaseDatasource.UseLocationVisualization = UseLocationVisualization;
		if (!searchResultsBaseDatasource.UseLocationVisualization)
		{
			searchResultsBaseDatasource.PropertiesToRetrieve = PropertiesToRetrieve;
		}
		if (!((Control)this).DesignMode)
		{
			searchResultsBaseDatasource.QueryLanguage = null;
			if (keywordQueryReader != null && keywordQueryReader.QueryLanguageID != -1)
			{
				try
				{
					searchResultsBaseDatasource.QueryLanguage = new CultureInfo(keywordQueryReader.QueryLanguageID);
					ULS.SendTraceTag(1701590885u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "SearchResultsBase: Set query languge to '{0}' from query reader", searchResultsBaseDatasource.QueryLanguage.LCID);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1701590886u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "SearchResultsBase: LCID '{0}' from query reader is not valid: {1}", keywordQueryReader.QueryLanguageID, ex.GetType());
					searchResultsBaseDatasource.QueryLanguage = null;
				}
			}
			if (searchResultsBaseDatasource.QueryLanguage == null)
			{
				UserPreference userPreference = UserPreference.GetUserPreference();
				if (userPreference != null && userPreference.QueryLanguages != null && userPreference.QueryLanguages.Length > 0)
				{
					try
					{
						searchResultsBaseDatasource.QueryLanguage = new CultureInfo(userPreference.QueryLanguages[0]);
						ULS.SendTraceTag(1701590887u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "SearchResultsBase: Set query languge to '{0}' from default user preference language", searchResultsBaseDatasource.QueryLanguage.LCID);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1701590888u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "SearchResultsBase: LCID '{0}' from user preference is not valid: {1}", userPreference.QueryLanguages[0], ex2.GetType());
						searchResultsBaseDatasource.QueryLanguage = null;
					}
				}
			}
			CoreResultsWebPart coreResultsWebPart = this as CoreResultsWebPart;
			if (searchResultsBaseDatasource.QueryLanguage == null && coreResultsWebPart != null)
			{
				string querySideLanguage = coreResultsWebPart.QuerySideLanguage;
				int result = -1;
				int.TryParse(querySideLanguage, out result);
				if (result > 0)
				{
					try
					{
						searchResultsBaseDatasource.QueryLanguage = new CultureInfo(result);
					}
					catch (ArgumentException ex3)
					{
						ULS.SendTraceTag(1714976368u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "SearchResultsBase: UserLanguage '{0}' from user webpart is not valid: {1}", querySideLanguage, ex3.GetType());
					}
				}
			}
			if (searchResultsBaseDatasource.QueryLanguage == null)
			{
				if (((Control)(object)this).Page.Request.UserLanguages != null && ((Control)(object)this).Page.Request.UserLanguages.Length > 0)
				{
					try
					{
						searchResultsBaseDatasource.QueryLanguage = new CultureInfo(((Control)(object)this).Page.Request.UserLanguages[0]);
						ULS.SendTraceTag(1701590889u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "SearchResultsBase: Set query languge to '{0}' from user browser", searchResultsBaseDatasource.QueryLanguage.LCID);
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(1684943994u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "SearchResultsBase: Ignoring exception in CultureInfo ctor and using the language of the thread instead.: {0}", ex4.GetType());
						searchResultsBaseDatasource.QueryLanguage = CultureInfo.CurrentCulture;
					}
				}
				else
				{
					searchResultsBaseDatasource.QueryLanguage = CultureInfo.CurrentCulture;
				}
			}
		}
		else
		{
			searchResultsBaseDatasource.QueryLanguage = CultureInfo.CurrentCulture;
		}
		if (!string.IsNullOrEmpty(DefaultRankingModelID))
		{
			searchResultsBaseDatasource.RankingModelID = DefaultRankingModelID;
		}
		searchResultsBaseDatasource.IsLocationPeople = IsLocationPeople;
	}

	protected abstract void SetVisualization();

	private void LoadQueryReader()
	{
		QueryReader = KeywordQueryReader.GetInstance(((Control)(object)this).Page);
	}

	internal string GetLocalSharePointTenantId()
	{
		if (!(((DataFormWebPart)this).DataSource is SearchResultsBaseDatasource searchResultsBaseDatasource))
		{
			return string.Empty;
		}
		SearchResultsBaseDatasourceView view = searchResultsBaseDatasource.GetView();
		if (view == null)
		{
			return string.Empty;
		}
		LocationList locationList = view.LocationList;
		if (locationList == null)
		{
			return string.Empty;
		}
		using (List<Location>.Enumerator enumerator = locationList.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				Location current = enumerator.Current;
				return GetLocalSharePointTenantId(current).ToString();
			}
		}
		return string.Empty;
	}

	internal Guid GetLocalSharePointTenantId(Location location)
	{
		if (location.LocationRuntime is SharePointSearchRuntime sharePointSearchRuntime)
		{
			return sharePointSearchRuntime.TenantId;
		}
		return Guid.Empty;
	}

	protected void CreateQueryInfo()
	{
		if (IsQueryLoggingEnabled)
		{
			_QueryInfo = new QueryInfo();
		}
	}

	protected virtual void SetQueryInfoValues()
	{
		if (!(((DataFormWebPart)this).DataSource is SearchResultsBaseDatasource searchResultsBaseDatasource) || QueryInfo == null)
		{
			ShouldLogQuery = false;
			return;
		}
		SearchResultsBaseDatasourceView view = searchResultsBaseDatasource.GetView();
		if (view == null)
		{
			ShouldLogQuery = false;
			return;
		}
		QueryInfo.LogType = QueryLogType.Click;
		LocationList locationList = view.LocationList;
		bool flag = false;
		if (locationList == null || locationList.Count == 0)
		{
			QueryInfo.QueryGuid = Guid.NewGuid().ToString();
			QueryInfo.UserName = Thread.CurrentPrincipal.Identity.Name;
			QueryInfo.QueryString = ((KeywordQueryReader)QueryReader).GetSearchedQueryString();
			QueryInfo.StartItem = ((((KeywordQueryReader)QueryReader).StartAt <= 0) ? 1 : ((KeywordQueryReader)QueryReader).StartAt);
		}
		else
		{
			QueryInfo.QueryGuid = locationList[0].QueryInfo.QueryGuid;
			QueryInfo.SiteGuid = locationList[0].QueryInfo.SiteGuid;
			QueryInfo.UserName = locationList[0].QueryInfo.UserName;
			QueryInfo.QueryString = locationList[0].QueryInfo.QueryString;
			QueryInfo.ResultsUrl = locationList[0].QueryInfo.ResultsUrl;
			QueryInfo.StartItem = locationList[0].QueryInfo.StartItem;
			flag = true;
		}
		HttpContext current = HttpContext.Current;
		if (current != null && !flag)
		{
			QueryInfo.SiteGuid = SPControl.GetContextSite(current).ID.ToString();
			QueryInfo.ResultsUrl = ((SPAlternateUrl.ContextUri != null) ? SPAlternateUrl.ContextUri.ToString() : string.Empty);
		}
		QueryInfo.SearchTime = DateTime.Now;
	}

	protected virtual void RegisterQueryLoggingScripts()
	{
		if (!ShouldLogQuery)
		{
			ULS.SendTraceTag(1684944177u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ShouldLogQuery was set to false. So not registring the query logging scripts.");
			return;
		}
		string key = "SearchResultsBase_QLog_Scripts" + WebpartId;
		if (((Control)(object)this).Page.ClientScript.IsStartupScriptRegistered(((object)this).GetType(), key))
		{
			ULS.SendTraceTag(1684944178u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Query logging script is already registered.");
			return;
		}
		string startAt = "1";
		if (((DataFormWebPart)this).DataSource is SearchResultsBaseDatasource { StartAt: var startAt2 })
		{
			startAt = startAt2.ToString();
		}
		if (_QueryInfo != null && !string.IsNullOrEmpty(WebpartId))
		{
			((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), key, _QueryInfo.GetQueryLoggingScript(((Control)(object)this).Page, startAt, WebpartId, IsWireSRBLinksSuppressed, GetQueryLoggingRegularExpression()));
		}
	}

	protected virtual void RegisterClickHandlers()
	{
		string key = "SearchResultsBase_Click_Scripts";
		if (!((Control)(object)this).Page.ClientScript.IsStartupScriptRegistered(((Control)(object)this).Page.GetType(), key))
		{
			string script = "\r\n                    function getParentByNodeName(start, name)\r\n                    {\r\n\t                    if ((start != null) && (start != undefined)) \t\t\r\n\t                    {\r\n\t\t                    if ((start.nodeType == 1) && (start.nodeName == name))\r\n\t\t                    {\r\n\t\t\t                    return start;\r\n\t\t                    }\r\n\t\t                    else \r\n\t\t                    {\r\n\t\t\t                    return getParentByNodeName(start.parentNode, name);\r\n\t\t                    }\r\n\t                    }\r\n\t                    return null;\r\n                    }\r\n\r\n                    function SearchNavigate(evt)\r\n                    {\r\n\t                    if (evt == null) return;\r\n\t \r\n\t                    try\r\n\t                    {\r\n\t                        var element = getParentByNodeName(evt.target, 'A');\r\n\t                        if (element != null && element.id != null && (/^SRB_/.exec(element.id) || /^BBR_/.exec(element.id)))\r\n\t                        {\r\n\t\t                        var url = element.href;\t\t\r\n\t\t                        // same domain check\r\n\t\t                        if ((url != null) && (location.host != null) && (element.host != null) \r\n\t\t                            && (location.protocol == element.protocol) && (location.hostname.toLowerCase() == element.hostname.toLowerCase()))\r\n\t\t                        {                \r\n\t\t\t                        var dotPos = url.lastIndexOf('.');\r\n\t\t\t                        if (dotPos > -1)\r\n\t\t\t                        {\r\n\t\t\t\t                        if (url.substring(dotPos+1, dotPos+4).toLowerCase() == 'pdf')\r\n\t\t\t\t                        {\r\n\t\t\t\t\t                        if (window.ActiveXObject)\r\n\t\t\t\t\t                        {\r\n\t\t\t\t\t\t                        var pdfObj = new ActiveXObject('PdfFile.OpenDocuments');\r\n\t\t\t\t\t\t                        if (pdfObj != null)\r\n\t\t\t\t\t\t                        {\r\n\t\t\t\t\t\t\t                        if (pdfObj.ViewDocument2(window, url))\r\n\t\t\t\t\t\t\t                        {\t\t\t\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\t\t                        evt.returnValue = false;\t\t\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\t\t                        if (evt.preventDefault) evt.preventDefault();\t\r\n\t\t\t\t\t\t\t                        }\r\n\t\t\t\t\t\t                        }\r\n\t\t\t\t\t                        }\r\n\t\t\t\t                        }\t\t\r\n\t\t\t                        }\r\n\t\t                        }\r\n\t                        }\t\t\r\n                        }\r\n                        catch(e){}\r\n                    }\r\n\r\n                    $addHandler(window.document.documentElement, 'click', function(evt){SearchEnsureSOD();SearchNavigate(evt);}); ";
			((Control)(object)this).Page.ClientScript.RegisterStartupScript(((Control)(object)this).Page.GetType(), key, script, addScriptTags: true);
		}
	}

	internal virtual void SetQueryLoggingValues()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!(((DataFormWebPart)this).DataSource is SearchResultsBaseDatasource searchResultsBaseDatasource))
		{
			ULS.SendTraceTag(1702443056u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Data source is null.");
			throw new WebPartPageUserException(_DataSourceIsNullError);
		}
		SearchResultsBaseDatasourceView view = searchResultsBaseDatasource.GetView();
		if (view.LocationList == null)
		{
			return;
		}
		KeywordQueryReader keywordQueryReader = QueryReader as KeywordQueryReader;
		foreach (Location location in view.LocationList)
		{
			if (location == null)
			{
				continue;
			}
			location.QueryInfo.Location = location.Config.InternalName;
			HttpContext current2 = HttpContext.Current;
			if (current2 != null)
			{
				location.QueryInfo.ReferrerUrl = ((current2.Request.UrlReferrer != null) ? current2.Request.UrlReferrer.GetLeftPart(UriPartial.Path) : string.Empty);
				location.QueryInfo.ResultsUrl = ((SPAlternateUrl.ContextUri != null) ? SPAlternateUrl.ContextUri.ToString() : string.Empty);
				location.QueryInfo.SiteGuid = ((SPControl.GetContextSite(current2) != null) ? SPControl.GetContextSite(current2).ID.ToString() : string.Empty);
			}
			if (location.Config.Type != LocationType.OpenSearch && keywordQueryReader != null)
			{
				location.QueryInfo.ContextualScope = keywordQueryReader.ContextualScope;
				location.QueryInfo.ContextualScopeUrl = keywordQueryReader.ContextualScopeUrl;
				string[] array = new string[1];
				if (string.IsNullOrEmpty(array[0] = keywordQueryReader.Scope) && keywordQueryReader.IsPeopleScope)
				{
					array[0] = SearchCommon.GetScopeNameByScopeID(0);
				}
				location.QueryInfo.Scopes = array;
				location.QueryInfo.ClientType = QueryLogClientType.UI;
			}
		}
	}

	internal static SearchServiceApplicationInfo GetSearchServiceApplicationInfo()
	{
		SPServiceContext current = SPServiceContext.Current;
		if (current == (SPServiceContext)null)
		{
			return null;
		}
		SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(current);
		if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
		{
			return null;
		}
		return searchServiceApplicationProxy.GetCachedSearchServiceApplicationInfo();
	}

	internal virtual string GetQueryLoggingRegularExpression()
	{
		string text = QueryInfo.NormalizeWebPartIdForScript(WebpartId);
		return "/^(SRB_" + text + "_)/";
	}

	internal void RecordFatalError(Exception ex)
	{
		_QueryError.AddMessage(ErrorLevel.Fatal, ex.Message);
	}

	internal void RecordFatalError(string message)
	{
		_QueryError.AddMessage(ErrorLevel.Fatal, message);
	}

	internal void RecordInfoMessage(string message)
	{
		_QueryError.AddMessage(ErrorLevel.Info, message);
	}

	internal void RecordDataXmlAsInfo(XPathNavigator navigator)
	{
		if (navigator != null && _QueryError.ShowMessageHistoryOnRender)
		{
			RecordInfoMessage(navigator.InnerXml);
		}
	}
}
