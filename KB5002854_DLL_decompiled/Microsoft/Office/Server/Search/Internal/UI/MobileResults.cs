using System;
using System.Collections.Specialized;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class MobileResults : SPMobilePage
{
	private const int MaxBestBets = 3;

	private const int MaxResultsPerPage = 5;

	private const int LinksPrevPage = 2;

	private const int LinksNextPage = 2;

	protected SPMobileControlContainer ResultsBody;

	protected MobileSearchControls SearchControls;

	private string _Keyword;

	public int NumberOfKeywords;

	private string _ResulTtype;

	private string _ContextualScope;

	private string _ContextualScopeUrl;

	private string _Scopes;

	private int _StartPosition;

	public string SpellingSuggestion;

	private bool IsFASTSearch;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)(((SPMobilePage)this).RightsRequired | 0x20000);

	public string Keyword
	{
		get
		{
			if (_Keyword == null)
			{
				_Keyword = GetUrlKeyValue("k");
			}
			return _Keyword;
		}
		set
		{
			_Keyword = value;
		}
	}

	public string ResultType
	{
		get
		{
			if (_ResulTtype == null)
			{
				_ResulTtype = GetUrlKeyValue("rt");
			}
			return _ResulTtype;
		}
		set
		{
			_ResulTtype = value;
		}
	}

	public string ContextualScope
	{
		get
		{
			if (_ContextualScope == null)
			{
				_ContextualScope = GetUrlKeyValue("cs");
			}
			return _ContextualScope;
		}
		set
		{
			_ContextualScope = value;
		}
	}

	public string ContextualScopeUrl
	{
		get
		{
			if (_ContextualScopeUrl == null)
			{
				_ContextualScopeUrl = GetUrlKeyValue("u");
			}
			return _ContextualScopeUrl;
		}
		set
		{
			_ContextualScopeUrl = value;
		}
	}

	public string Scopes
	{
		get
		{
			if (_Scopes == null)
			{
				_Scopes = GetUrlKeyValue("s");
			}
			return _Scopes;
		}
		set
		{
			_Scopes = value;
		}
	}

	private string SelectedScope
	{
		get
		{
			if (!string.IsNullOrEmpty(ContextualScope))
			{
				return ContextualScope;
			}
			return Scopes;
		}
	}

	public int StartPosition
	{
		get
		{
			if (1 > _StartPosition)
			{
				string urlKeyValue = GetUrlKeyValue("start");
				if (string.IsNullOrEmpty(urlKeyValue))
				{
					_StartPosition = 1;
				}
				else if (!int.TryParse(urlKeyValue, NumberStyles.None, CultureInfo.InvariantCulture, out _StartPosition))
				{
					_StartPosition = 1;
				}
			}
			return _StartPosition;
		}
		set
		{
			_StartPosition = value;
		}
	}

	private static string ReplaceLineBreaks(string str)
	{
		if (str != null)
		{
			return Regex.Replace(str, "[\\n\\r]", " ");
		}
		return null;
	}

	private string GetUrlKeyValue(string strKey)
	{
		string result = string.Empty;
		if (string.IsNullOrEmpty(strKey))
		{
			return result;
		}
		string text = ((Control)(object)this).Page.Request.QueryString[strKey];
		if (!string.IsNullOrEmpty(text))
		{
			result = SPMobileUtility.UrlKeyValueDecode(text);
		}
		return result;
	}

	private string GetUrlDidYouMean(string strKeyword)
	{
		string resultsUrl = MobileSearchCommon.GetResultsUrl(strKeyword);
		resultsUrl += MobileSearchCommon.GetUrlKeyValueResultType("&", ResultType);
		resultsUrl += MobileSearchCommon.GetUrlKeyValueContextualScope("&", ContextualScope, ContextualScopeUrl);
		return resultsUrl + MobileSearchCommon.GetUrlKeyValueScopes("&", Scopes);
	}

	private string GetUrlResultType(string strResultType)
	{
		string resultsUrl = MobileSearchCommon.GetResultsUrl(Keyword);
		resultsUrl += MobileSearchCommon.GetUrlKeyValueResultType("&", strResultType);
		resultsUrl += MobileSearchCommon.GetUrlKeyValueContextualScope("&", ContextualScope, ContextualScopeUrl);
		return resultsUrl + MobileSearchCommon.GetUrlKeyValueScopes("&", Scopes);
	}

	private string GetUrlContextualScope(string strContextualScope, string strContextualScopeUrl)
	{
		string resultsUrl = MobileSearchCommon.GetResultsUrl(Keyword);
		return resultsUrl + MobileSearchCommon.GetUrlKeyValueContextualScope("&", strContextualScope, strContextualScopeUrl);
	}

	private string GetUrlScopes(string strScopes)
	{
		string resultsUrl = MobileSearchCommon.GetResultsUrl(Keyword);
		return resultsUrl + MobileSearchCommon.GetUrlKeyValueScopes("&", strScopes);
	}

	private string GetUrlPageLink(int iPage)
	{
		string resultsUrl = MobileSearchCommon.GetResultsUrl(Keyword);
		resultsUrl += MobileSearchCommon.GetUrlKeyValueResultType("&", ResultType);
		resultsUrl += MobileSearchCommon.GetUrlKeyValueContextualScope("&", ContextualScope, ContextualScopeUrl);
		resultsUrl += MobileSearchCommon.GetUrlKeyValueScopes("&", Scopes);
		return resultsUrl + MobileSearchCommon.GetUrlKeyValueStart("&", iPage);
	}

	private static string GetStringFromDataRow(DataRow row, string prop)
	{
		string result = string.Empty;
		if (row == null)
		{
			throw new ArgumentNullException("row");
		}
		if (string.IsNullOrEmpty(prop))
		{
			throw new ArgumentException("prop");
		}
		if (row.Table != null && row.Table.Columns.Contains(prop) && row[prop] != null)
		{
			result = row[prop].ToString();
		}
		return result;
	}

	private static string GetSizeStringFromDataRow(DataRow row, string prop)
	{
		string result = string.Empty;
		if (row == null)
		{
			throw new ArgumentNullException("row");
		}
		if (string.IsNullOrEmpty(prop))
		{
			throw new ArgumentException("prop");
		}
		if (row.Table != null && row.Table.Columns.Contains(prop) && row[prop] != null && row[prop].GetType() == typeof(long))
		{
			long num = (long)row[prop];
			if (num > 0)
			{
				if (Math.Round((decimal)num / 1024m) < 1m)
				{
					result = string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.MobileSearch_SizeByte), new object[1] { num.ToString(CultureInfo.CurrentUICulture) });
				}
				else if (Math.Round((decimal)num / 1048576m) < 1m)
				{
					decimal num2 = Math.Round((decimal)num / 1024m);
					result = string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.MobileSearch_SizeKB), new object[1] { num2.ToString(CultureInfo.CurrentUICulture) });
				}
				else
				{
					decimal num3 = Math.Round((decimal)num / 1048576m);
					result = string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.MobileSearch_SizeMB), new object[1] { num3.ToString(CultureInfo.CurrentUICulture) });
				}
			}
		}
		return result;
	}

	private static string GetDateStringFromDataRow(DataRow row, string prop)
	{
		string result = string.Empty;
		if (row == null)
		{
			throw new ArgumentNullException("row");
		}
		if (string.IsNullOrEmpty(prop))
		{
			throw new ArgumentException("prop");
		}
		if (row.Table != null && row.Table.Columns.Contains(prop) && row[prop] != null && row[prop].GetType() == typeof(DateTime))
		{
			DateTime dateTime = (DateTime)row[prop];
			if (dateTime != DateTime.MinValue)
			{
				SPWeb web = SPContext.Current.Web;
				result = SPUtility.FormatDate(web, web.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime), (SPDateFormat)1);
			}
		}
		return result;
	}

	private string GetPathFromDataRow(DataRow row, string prop)
	{
		if (row == null)
		{
			throw new ArgumentNullException("row");
		}
		if (string.IsNullOrEmpty(prop))
		{
			throw new ArgumentException("prop");
		}
		string stringFromDataRow = GetStringFromDataRow(row, prop);
		if (string.IsNullOrEmpty(stringFromDataRow))
		{
			return string.Empty;
		}
		if (stringFromDataRow.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || stringFromDataRow.StartsWith("https://", StringComparison.OrdinalIgnoreCase) || stringFromDataRow.StartsWith("ftp://", StringComparison.OrdinalIgnoreCase))
		{
			if (SPUtility.RedirectValidate(stringFromDataRow, HttpContext.Current))
			{
				stringFromDataRow = SPHttpUtility.UrlPathEncode(stringFromDataRow, true, true);
				stringFromDataRow = EncodeQueryStrings(stringFromDataRow);
				stringFromDataRow = SPMobileUtility.AppendMobileQueryString(stringFromDataRow, true);
				string stringFromDataRow2 = GetStringFromDataRow(row, "ContentClass");
				if (stringFromDataRow2.Equals("STS_ListItem_DocumentLibrary"))
				{
					stringFromDataRow = SPMobileUtility.AppendSourceQueryString(stringFromDataRow, ((Control)(object)this).Page.Request.RawUrl);
				}
				Uri uri = new Uri(stringFromDataRow);
				if (uri.IsDefaultPort)
				{
					stringFromDataRow = Regex.Replace(stringFromDataRow, "^(?<authority>https?://[^/]+):\\d*(?<endslash>(/|$))", "${authority}${endslash}");
				}
			}
			else
			{
				stringFromDataRow = EncodeQueryStrings(stringFromDataRow);
			}
		}
		else
		{
			stringFromDataRow = HttpEncodingUtility.HtmlAttributeEncode(stringFromDataRow);
		}
		return stringFromDataRow;
	}

	private static string EncodeQueryStrings(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		int num = url.IndexOf("?", StringComparison.Ordinal);
		if (num == -1)
		{
			return url;
		}
		string text = url.Substring(0, num);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(url.Substring(num));
		if (nameValueCollection != null)
		{
			string[] allKeys = nameValueCollection.AllKeys;
			foreach (string text2 in allKeys)
			{
				text = AppendQueryString(text, text2, nameValueCollection[text2]);
			}
		}
		return text;
	}

	private static string AppendQueryString(string url, string key, string keyValue)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentException("url");
		}
		if (string.IsNullOrEmpty(keyValue))
		{
			return url;
		}
		string urlAppendSymbol = GetUrlAppendSymbol(url);
		return url + urlAppendSymbol + SPMobileUtility.UrlKeyValueEncode(key) + "=" + SPMobileUtility.UrlKeyValueEncode(keyValue);
	}

	private static string GetUrlAppendSymbol(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return string.Empty;
		}
		string text = "?";
		if (url.IndexOf(text, StringComparison.Ordinal) != -1)
		{
			text = "&";
		}
		return text;
	}

	private static bool GetBoolFromDataRow(DataRow row, string prop)
	{
		bool result = false;
		if (row == null)
		{
			throw new ArgumentNullException("row");
		}
		if (string.IsNullOrEmpty(prop))
		{
			throw new ArgumentException("prop");
		}
		if (row.Table != null && row.Table.Columns.Contains(prop) && row[prop] != null && row[prop].GetType() == typeof(bool))
		{
			result = (bool)row[prop];
		}
		return result;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		((MobilePage)this).OnLoad(e);
		ControlCollection controls = ((Control)(object)ResultsBody).Controls;
		if (string.IsNullOrEmpty(Keyword))
		{
			ULS.SendTraceTag(1698062957u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "MobileSearch: No Keyword was specified.");
			CreateLabel(controls, StringResourceManager.GetString(LocStringId.Search_Missing_Keywords), fBreakAfter: true);
			CreateBreak(controls);
			CreateSearchControls(controls, string.Empty, string.Empty);
			return;
		}
		bool flag = Keyword.StartsWith("duplicates:", StringComparison.OrdinalIgnoreCase);
		((MobilePage)this).ActiveForm.Title = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.MobileSearch_ResultsTitle), new object[1] { Keyword }));
		ResultTable resultTable;
		ResultTable resultTable2;
		try
		{
			ResultTableCollection resultTableCollection = ExecuteQuery();
			resultTable = resultTableCollection[Microsoft.Office.Server.Search.Query.ResultType.RelevantResults];
			resultTable2 = resultTableCollection[Microsoft.Office.Server.Search.Query.ResultType.SpecialTermResults];
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1698062958u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "MobileSearch: Exception was thrown: {0}", ex.ToString());
			string empty = string.Empty;
			if (ex is AllNoiseQueryException || ex is TimeoutException || ex is QueryContainsOnlyExcludedTermsException || ex is PluggableAccessCheckException)
			{
				empty = ex.Message;
			}
			else
			{
				if (ex is SearchServiceNotFoundException || ex is ScopeNotFoundException || ex is InvalidPropertyException || ex is RankingModelNotFoundException || ex is UnSupportedTopologyException || ex is ProductExpiredException || ex is SearchApplicationIsExtendedConnectorException || ex is PartitionOptionsMismatchException)
				{
					throw new SPException(ex.ToString());
				}
				empty = StringResourceManager.GetString(LocStringId.SearchResults_GenericError);
			}
			CreateLabel(controls, empty, fBreakAfter: true);
			CreateBreak(controls);
			CreateSearchControls(controls, Keyword, SelectedScope);
			return;
		}
		int totalRows = resultTable.TotalRows;
		int totalRows2 = resultTable2.TotalRows;
		if (totalRows == 0 && totalRows2 == 0)
		{
			ULS.SendTraceTag(1698062959u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "MobileSearch: No results were returned.");
			CreateLabel(controls, StringResourceManager.GetString(LocStringId.SearchResults_ResultsNotFound), fBreakAfter: false);
			CreateSpace(controls);
			CreateLabel(controls, Keyword, 70, fBreakAfter: true);
			CreateBreak(controls);
			CreateDidYouMean(controls, SpellingSuggestion);
			CreateSearchControls(controls, Keyword, SelectedScope);
			return;
		}
		int startPosition = StartPosition;
		if (startPosition < 1 || (totalRows > 0 && startPosition > totalRows))
		{
			ULS.SendTraceTag(1698062960u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "MobileSearch: Invalid value in URL for '{0}' parameter", "start");
			CreateLabel(controls, string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.SearchResults_InvalidUrl), new object[1] { "start" }), fBreakAfter: true);
			CreateBreak(controls);
			CreateSearchControls(controls, Keyword, SelectedScope);
			return;
		}
		if (flag)
		{
			CreateDuplicatesLabel(controls);
		}
		else
		{
			CreateResultsLabel(controls);
		}
		CreateFilteredLabel(controls);
		CreateResultsStats(controls, totalRows);
		CreateBreak(controls);
		CreateBestBetsResults(controls, resultTable2);
		CreateRelevanceResults(controls, resultTable);
		CreatePageNavigation(controls, totalRows, startPosition);
		if (flag)
		{
			CreateSearchControls(controls, string.Empty, SelectedScope);
			return;
		}
		CreateResultTypeFilters(controls);
		CreateScopedSearchLinks(controls);
		CreateDidYouMean(controls, SpellingSuggestion);
		CreateSearchControls(controls, Keyword, SelectedScope);
	}

	private void CreateBestBetsResults(ControlCollection controls, ResultTable table)
	{
		if (table.TotalRows > 0 && StartPosition <= 1)
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Load(table, LoadOption.OverwriteChanges);
			for (int i = 0; i < dataTable.Rows.Count && i < 3; i++)
			{
				CreateBestBetsResult(controls, dataTable.Rows[i]);
				CreateBreak(controls);
			}
			CreateSeparator(controls);
		}
	}

	private void CreateRelevanceResults(ControlCollection controls, ResultTable table)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Load(table, LoadOption.OverwriteChanges);
		for (int i = 0; i < dataTable.Rows.Count; i++)
		{
			DataRow row = dataTable.Rows[i];
			string stringFromDataRow = GetStringFromDataRow(row, "ContentClass");
			if (stringFromDataRow.Equals("urn:content-class:SPSPeople"))
			{
				CreatePersonResult(controls, row);
			}
			else if (stringFromDataRow.Equals("STS_ListItem_Contacts"))
			{
				CreateContactResult(controls, row);
			}
			else
			{
				CreateCoreResult(controls, row);
			}
			CreateBreak(controls);
		}
	}

	private ResultTableCollection ExecuteQuery()
	{
		SearchServiceApplicationProxy searchServiceApplicationProxy = MobileSearchCommon.GetSearchServiceApplicationProxy();
		if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
		{
			return null;
		}
		SearchServiceApplicationInfo searchServiceApplicationInfo = searchServiceApplicationProxy.GetSearchServiceApplicationInfo();
		if (searchServiceApplicationInfo != null && searchServiceApplicationInfo.DefaultSearchProvider == SearchProvider.FASTSearch)
		{
			IsFASTSearch = true;
		}
		KeywordQuery keywordQuery = new KeywordQuery(searchServiceApplicationProxy);
		if (keywordQuery == null)
		{
			return null;
		}
		keywordQuery.QueryText = Keyword;
		string text = string.Empty;
		if (!string.IsNullOrEmpty(ContextualScope) && !string.IsNullOrEmpty(ContextualScopeUrl))
		{
			text = text + " site:\"" + ContextualScopeUrl + "\"";
		}
		if (!string.IsNullOrEmpty(Scopes))
		{
			text = text + " scope:\"" + Scopes + "\"";
		}
		if (!string.IsNullOrEmpty(ResultType))
		{
			string text2 = (IsFASTSearch ? "OR" : string.Empty);
			switch (ResultType)
			{
			case "PowerPoint":
				text += string.Format(CultureInfo.InvariantCulture, " FileExtension:ppt {0} FileExtension:pptx", new object[1] { text2 });
				break;
			case "Word":
				text += string.Format(CultureInfo.InvariantCulture, " FileExtension:doc {0} FileExtension:docx {0} FileExtension:dot", new object[1] { text2 });
				break;
			case "Excel":
				text += string.Format(CultureInfo.InvariantCulture, " FileExtension:xls {0} FileExtension:xlsx {0} FileExtension:xlt", new object[1] { text2 });
				break;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			keywordQuery.HiddenConstraints = text;
		}
		bool flag = IsPeopleSearch(Scopes);
		if (flag)
		{
			keywordQuery.EnablePhonetic = true;
			keywordQuery.EnableNicknames = true;
			keywordQuery.RankingModelId = "D9BFB1A1-9036-4627-83B2-BBD9983AC8A1";
			SearcherInfo searcherInfo = SearcherInfo.GetSearcherInfo();
			if (searcherInfo != null)
			{
				keywordQuery.PersonalizationData = new QueryPersonalizationData(searcherInfo.ProfileID);
			}
		}
		keywordQuery.SelectProperties.Add("ContentClass");
		keywordQuery.SelectProperties.Add("IsDocument");
		keywordQuery.SelectProperties.Add("FileExtension");
		keywordQuery.SelectProperties.Add("Title");
		keywordQuery.SelectProperties.Add("Path");
		keywordQuery.SelectProperties.Add("Size");
		keywordQuery.SelectProperties.Add("SiteTitle");
		keywordQuery.SelectProperties.Add("SiteName");
		keywordQuery.SelectProperties.Add("CollapsingStatus");
		keywordQuery.SelectProperties.Add("WorkId");
		keywordQuery.SelectProperties.Add("HitHighlightedSummary");
		keywordQuery.SelectProperties.Add("HitHighlightedProperties");
		keywordQuery.SelectProperties.Add("Write");
		keywordQuery.SelectProperties.Add("UserName");
		keywordQuery.SelectProperties.Add("OrgNames");
		keywordQuery.SelectProperties.Add("JobTitle");
		keywordQuery.SelectProperties.Add("WorkEmail");
		keywordQuery.SelectProperties.Add("WorkPhone");
		keywordQuery.SelectProperties.Add("MobilePhone");
		if (!IsFASTSearch || flag)
		{
			keywordQuery.SelectProperties.Add("Department");
			keywordQuery.SelectProperties.Add("OfficeNumber");
			keywordQuery.SelectProperties.Add("PictureURL");
			keywordQuery.HitHighlightedProperties.Add("OrgNames");
			keywordQuery.HitHighlightedProperties.Add("JobTitle");
			keywordQuery.HitHighlightedProperties.Add("Department");
			keywordQuery.HitHighlightedProperties.Add("OfficeNumber");
			keywordQuery.HitHighlightedProperties.Add("SiteTitle");
		}
		keywordQuery.IgnoreAllNoiseQuery = true;
		keywordQuery.SiteContext = new Uri(WebPartPlatform.Current.SiteUrl);
		keywordQuery.ResultTypes = Microsoft.Office.Server.Search.Query.ResultType.RelevantResults | Microsoft.Office.Server.Search.Query.ResultType.SpecialTermResults;
		keywordQuery.RowLimit = 5;
		keywordQuery.StartRow = StartPosition - 1;
		keywordQuery.SummaryLength = 120;
		keywordQuery.MaxSnippetLength = ((keywordQuery.SummaryLength > 200) ? (keywordQuery.SummaryLength / 3) : keywordQuery.SummaryLength);
		keywordQuery.DesiredSnippetLength = ((keywordQuery.SummaryLength > 200) ? (keywordQuery.SummaryLength / 4) : (keywordQuery.SummaryLength / 2));
		keywordQuery.TotalRowsExactMinimum = StartPosition + 10;
		keywordQuery.ResultsProvider = (flag ? SearchProvider.SharepointSearch : SearchProvider.Default);
		if (((Control)(object)this).Page.Request.UserLanguages != null && ((Control)(object)this).Page.Request.UserLanguages.Length > 0)
		{
			try
			{
				keywordQuery.Culture = new CultureInfo(((Control)(object)this).Page.Request.UserLanguages[0]);
			}
			catch (ArgumentNullException)
			{
				keywordQuery.Culture = CultureInfo.CurrentCulture;
			}
			catch (ArgumentException)
			{
				keywordQuery.Culture = CultureInfo.CurrentCulture;
			}
		}
		ResultTableCollection resultTableCollection = keywordQuery.Execute();
		SpellingSuggestion = resultTableCollection.SpellingSuggestion;
		NumberOfKeywords = ((resultTableCollection.QueryTerms != null) ? resultTableCollection.QueryTerms.Length : 0);
		return resultTableCollection;
	}

	private bool IsPeopleSearch(string strScope)
	{
		bool result = false;
		if (string.IsNullOrEmpty(strScope))
		{
			return false;
		}
		ScopeCache scopeCache = ScopeCache.GetScopeCache(SPServiceContext.Current);
		if (scopeCache.TryGetScopeDisplayGroup(SPContext.Current.Site.ID, SearchCommon.GetSearchDropDownDisplayGroupName(SPContext.Current.Site), out var group))
		{
			foreach (ScopeInformation scope in group.Scopes)
			{
				if (scope.Name.Equals(strScope) && MobileSearchCommon.IsPeopleScope(scope))
				{
					result = true;
				}
			}
		}
		return result;
	}

	private void CreateResultsLabel(ControlCollection controls)
	{
		string text = (string.IsNullOrEmpty(ContextualScope) ? Scopes : MobileSearchCommon.FormatThisSite());
		CreateLabel(controls, string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.MobileSearch_ResultsLabel), new object[2]
		{
			SPMobileUtility.GetEllipsisString(Keyword, 70),
			SPMobileUtility.GetEllipsisString(text, 60)
		}), fBreakAfter: true);
	}

	private void CreateDuplicatesLabel(ControlCollection controls)
	{
		int length = Keyword.Length;
		if (length > 13)
		{
			string text = Keyword.Substring(12, length - 12 - 1);
			CreateLabel(controls, string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.MobileSearch_DuplicatesLabel), new object[1] { text }), fBreakAfter: true);
		}
	}

	private void CreateFilteredLabel(ControlCollection controls)
	{
		if (!string.IsNullOrEmpty(ResultType))
		{
			string text = string.Empty;
			switch (ResultType)
			{
			case "PowerPoint":
				text = StringResourceManager.GetString(LocStringId.MobileSearch_ResultTypePowerPoint);
				break;
			case "Word":
				text = StringResourceManager.GetString(LocStringId.MobileSearch_ResultTypeWord);
				break;
			case "Excel":
				text = StringResourceManager.GetString(LocStringId.MobileSearch_ResultTypeExcel);
				break;
			}
			if (!string.IsNullOrEmpty(text))
			{
				CreateLabel(controls, string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.MobileSearch_FilteredBy), new object[1] { text }), fBreakAfter: true);
			}
		}
	}

	private void CreateResultsStats(ControlCollection controls, int iResultsCount)
	{
		if (controls == null || 0 >= iResultsCount)
		{
			return;
		}
		int startPosition = StartPosition;
		if (0 < startPosition)
		{
			int num = startPosition + 5 - 1;
			if (num > iResultsCount)
			{
				num = iResultsCount;
			}
			CreateLabel(controls, string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.MobileSearch_ResultsStats), new object[3] { startPosition, num, iResultsCount }), fBreakAfter: true);
		}
	}

	private void CreatePageNavigation(ControlCollection controls, int iResultsCount, int iStartPosition)
	{
		if (controls == null || 0 >= iResultsCount || 0 >= iStartPosition)
		{
			return;
		}
		int num = (iStartPosition - 1) / 5 + 1;
		int num2 = (iResultsCount - 1) / 5 + 1;
		if (num2 <= 1)
		{
			return;
		}
		CreateRTLStartTag(controls);
		if (num > 1)
		{
			int iPage = 5 * (num - 2) + 1;
			CreateLink(controls, StringResourceManager.GetString(LocStringId.MobileSearch_PrevPage), GetUrlPageLink(iPage), fBreakAfter: false);
		}
		for (int i = 0; i < 2; i++)
		{
			int num3 = num - 2 + i;
			if (num3 > 0)
			{
				int iPage2 = 5 * (num3 - 1) + 1;
				CreateSpace(controls);
				CreateLink(controls, num3.ToString(CultureInfo.CurrentUICulture), GetUrlPageLink(iPage2), fBreakAfter: false);
			}
		}
		CreateSpace(controls);
		CreateLabel(controls, num.ToString(CultureInfo.CurrentUICulture), fBreakAfter: false);
		for (int j = 0; j < 2; j++)
		{
			int num4 = num + j + 1;
			if (num4 <= num2)
			{
				int iPage3 = 5 * (num4 - 1) + 1;
				CreateSpace(controls);
				CreateLink(controls, num4.ToString(CultureInfo.CurrentUICulture), GetUrlPageLink(iPage3), fBreakAfter: false);
			}
		}
		if (num < num2)
		{
			int iPage4 = 5 * num + 1;
			CreateSpace(controls);
			CreateLink(controls, StringResourceManager.GetString(LocStringId.MobileSearch_NextPage), GetUrlPageLink(iPage4), fBreakAfter: false);
		}
		CreateRTLEndTag(controls);
		CreateBreak(controls);
		CreateBreak(controls);
	}

	private void CreatePersonResult(ControlCollection controls, DataRow row)
	{
		CreateRTLStartTag(controls);
		CreateImage(controls, "/_layouts/images/personresult.gif", fBreakAfter: false);
		CreateSpace(controls);
		CreateLink(controls, GetStringFromDataRow(row, "Title"), 50, GetPathFromDataRow(row, "Path"), fBreakAfter: true);
		CreateRTLEndTag(controls);
		string stringFromDataRow = GetStringFromDataRow(row, "PictureURL");
		if (!string.IsNullOrEmpty(stringFromDataRow))
		{
			int imageSizeFromUri = SPMobileUtility.GetImageSizeFromUri(stringFromDataRow);
			int maximumImageSize = SPMobileUtility.MaximumImageSize;
			if (imageSizeFromUri <= maximumImageSize)
			{
				CreateImage(controls, stringFromDataRow, fBreakAfter: true);
			}
		}
		string stringFromDataRow2 = GetStringFromDataRow(row, "HitHighlightedProperties");
		CreateHitHighlightedLabel(controls, GetHitHighlightedPropery(stringFromDataRow2, "JobTitle"), 50, fBreakAfter: true);
		CreateHitHighlightedLabel(controls, GetHitHighlightedPropery(stringFromDataRow2, "Department"), 50, fBreakAfter: true);
		CreateHitHighlightedLabel(controls, GetHitHighlightedPropery(stringFromDataRow2, "OfficeNumber"), 50, fBreakAfter: true);
		CreateEmailLink(controls, GetStringFromDataRow(row, "WorkEmail"), 50, fBreakAfter: true);
		CreatePhoneCallLink(controls, GetStringFromDataRow(row, "MobilePhone"), 50, fBreakAfter: true);
		CreatePhoneCallLink(controls, GetStringFromDataRow(row, "WorkPhone"), 50, fBreakAfter: true);
		CreateDuplicatesLink(controls, row, fBreakAfter: true);
	}

	private void CreateContactResult(ControlCollection controls, DataRow row)
	{
		string stringFromDataRow = GetStringFromDataRow(row, "UserName");
		if (string.IsNullOrEmpty(stringFromDataRow))
		{
			stringFromDataRow = GetStringFromDataRow(row, "Title");
		}
		CreateRTLStartTag(controls);
		CreateItemIcon(controls, row, fBreakAfter: false);
		CreateSpace(controls);
		CreateLink(controls, stringFromDataRow, 50, GetPathFromDataRow(row, "Path"), fBreakAfter: true);
		CreateRTLEndTag(controls);
		string stringFromDataRow2 = GetStringFromDataRow(row, "HitHighlightedProperties");
		CreateHitHighlightedLabel(controls, IsFASTSearch ? GetStringFromDataRow(row, "JobTitle") : GetHitHighlightedPropery(stringFromDataRow2, "JobTitle"), 50, fBreakAfter: true);
		CreateHitHighlightedLabel(controls, IsFASTSearch ? GetStringFromDataRow(row, "OrgNames") : GetHitHighlightedPropery(stringFromDataRow2, "OrgNames"), 50, fBreakAfter: true);
		CreateEmailLink(controls, GetStringFromDataRow(row, "WorkEmail"), 50, fBreakAfter: true);
		CreatePhoneCallLink(controls, GetStringFromDataRow(row, "MobilePhone"), 50, fBreakAfter: true);
		CreatePhoneCallLink(controls, GetStringFromDataRow(row, "WorkPhone"), 50, fBreakAfter: true);
		CreateDuplicatesLink(controls, row, fBreakAfter: true);
	}

	private void CreateCoreResult(ControlCollection controls, DataRow row)
	{
		CreateRTLStartTag(controls);
		CreateItemIcon(controls, row, fBreakAfter: false);
		CreateSpace(controls);
		CreateLink(controls, GetStringFromDataRow(row, "Title"), 50, GetPathFromDataRow(row, "Path"), fBreakAfter: true);
		CreateRTLEndTag(controls);
		CreateMetaDataLabel(controls, row, fBreakAfter: true);
		CreateHitHighlightedLabel(controls, GetStringFromDataRow(row, "HitHighlightedSummary"), fBreakAfter: true);
		CreateLocationLabel(controls, row, fBreakAfter: true);
		CreateDuplicatesLink(controls, row, fBreakAfter: true);
	}

	private void CreateBestBetsResult(ControlCollection controls, DataRow row)
	{
		CreateRTLStartTag(controls);
		CreateImage(controls, SearchCommon.m_strIconsUrlPath + "star.gif", fBreakAfter: false);
		CreateSpace(controls);
		CreateLink(controls, GetStringFromDataRow(row, "Title"), 50, GetPathFromDataRow(row, "Url"), fBreakAfter: true);
		CreateRTLEndTag(controls);
		CreateLabel(controls, GetStringFromDataRow(row, "Description"), 50, fBreakAfter: true);
		CreateLabel(controls, GetStringFromDataRow(row, "Url"), 50, Color.Green, fBreakAfter: true);
	}

	private void CreateItemIcon(ControlCollection controls, DataRow row, bool fBreakAfter)
	{
		bool boolFromDataRow = GetBoolFromDataRow(row, "IsDocument");
		string strIconDescription;
		string text = SearchCommon.GetItemIconUrl(((Control)(object)this).Page.Cache, GetStringFromDataRow(row, "ContentClass"), GetStringFromDataRow(row, "Path"), boolFromDataRow, 16, out strIconDescription);
		if (text.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(0, text.Length - 4) + ".gif";
		}
		CreateImage(controls, text, fBreakAfter: false);
	}

	private static void CreateMetaDataLabel(ControlCollection controls, DataRow row, bool fBreakAfter)
	{
		string dateStringFromDataRow = GetDateStringFromDataRow(row, "Write");
		string sizeStringFromDataRow = GetSizeStringFromDataRow(row, "Size");
		if (!string.IsNullOrEmpty(dateStringFromDataRow) || !string.IsNullOrEmpty(sizeStringFromDataRow))
		{
			string strText = ((string.IsNullOrEmpty(dateStringFromDataRow) || string.IsNullOrEmpty(sizeStringFromDataRow)) ? (string.IsNullOrEmpty(dateStringFromDataRow) ? sizeStringFromDataRow : dateStringFromDataRow) : string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.MobileSearch_MetaDataFormat), new object[2] { dateStringFromDataRow, sizeStringFromDataRow }));
			CreateLabel(controls, strText, Color.Gray, fBreakAfter);
		}
	}

	private void CreateLocationLabel(ControlCollection controls, DataRow row, bool fBreakAfter)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		string stringFromDataRow = GetStringFromDataRow(row, "HitHighlightedProperties");
		string text = GetHitHighlightedPropery(stringFromDataRow, "hhurl");
		if (string.IsNullOrEmpty(text))
		{
			text = GetStringFromDataRow(row, "Path");
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
		}
		string hitHighlightedPropery = GetHitHighlightedPropery(stringFromDataRow, "SiteTitle");
		string stringFromDataRow2 = GetStringFromDataRow(row, "SiteName");
		if (!string.IsNullOrEmpty(hitHighlightedPropery) && !string.IsNullOrEmpty(stringFromDataRow2) && text.Length > stringFromDataRow2.Length && text.StartsWith(stringFromDataRow2, StringComparison.OrdinalIgnoreCase))
		{
			CreateHitHighlightedLabel(controls, hitHighlightedPropery, 50, Color.Green, fBreakAfter: false);
			CreateSpace(controls);
			controls.Add((Control)new SPMobileRightToLeftMark());
			CreateLabel(controls, ">", Color.Green, fBreakAfter: false);
			CreateSpace(controls);
			text = "..." + text.Substring(stringFromDataRow2.Length);
		}
		CreateLTRStartTag(controls);
		CreateHitHighlightedLabel(controls, text, 50, Color.Green, fBreakAfter: false);
		CreateLTREndTag(controls);
		if (fBreakAfter)
		{
			CreateBreak(controls);
		}
	}

	private static void CreateDuplicatesLink(ControlCollection controls, DataRow row, bool fBreakAfter)
	{
		string stringFromDataRow = GetStringFromDataRow(row, "CollapsingStatus");
		if (!string.IsNullOrEmpty(stringFromDataRow) && stringFromDataRow.Equals("1"))
		{
			string stringFromDataRow2 = GetStringFromDataRow(row, "WorkId");
			if (!string.IsNullOrEmpty(stringFromDataRow2))
			{
				CreateLink(controls, StringResourceManager.GetString(LocStringId.MobileSearch_ViewDuplicates), MobileSearchCommon.GetResultsUrl("duplicates:\"" + stringFromDataRow2 + "\""), fBreakAfter);
			}
		}
	}

	private void CreateDidYouMean(ControlCollection controls, string strKeyword)
	{
		if (!string.IsNullOrEmpty(strKeyword) && string.IsNullOrEmpty(ResultType) && !IsPeopleSearch(Scopes))
		{
			CreateLink(controls, string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.MobileSearch_DidYouMean), new object[1] { SPMobileUtility.GetEllipsisString(strKeyword, 70) }), GetUrlDidYouMean(strKeyword), fBreakAfter: true);
			CreateBreak(controls);
		}
	}

	private void CreateResultTypeFilters(ControlCollection controls)
	{
		if (!IsPeopleSearch(Scopes))
		{
			if (string.IsNullOrEmpty(ResultType) || !ResultType.Equals("PowerPoint"))
			{
				CreateLink(controls, string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.MobileSearch_FilterBy), new object[1] { StringResourceManager.GetString(LocStringId.MobileSearch_ResultTypePowerPoint) }), GetUrlResultType("PowerPoint"), fBreakAfter: true);
			}
			if (string.IsNullOrEmpty(ResultType) || !ResultType.Equals("Word"))
			{
				CreateLink(controls, string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.MobileSearch_FilterBy), new object[1] { StringResourceManager.GetString(LocStringId.MobileSearch_ResultTypeWord) }), GetUrlResultType("Word"), fBreakAfter: true);
			}
			if (string.IsNullOrEmpty(ResultType) || !ResultType.Equals("Excel"))
			{
				CreateLink(controls, string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.MobileSearch_FilterBy), new object[1] { StringResourceManager.GetString(LocStringId.MobileSearch_ResultTypeExcel) }), GetUrlResultType("Excel"), fBreakAfter: true);
			}
			CreateBreak(controls);
		}
	}

	private void CreateScopedSearchLinks(ControlCollection controls)
	{
		int num = 0;
		if (string.IsNullOrEmpty(ContextualScope) || !ContextualScope.Equals("This Site"))
		{
			CreateLink(controls, string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.MobileSearch_ScopedSearch), new object[2]
			{
				SPMobileUtility.GetEllipsisString(Keyword, 70),
				SPMobileUtility.GetEllipsisString(MobileSearchCommon.FormatThisSite(), 60)
			}), GetUrlContextualScope("This Site", WebPartPlatform.Current.SiteUrl), fBreakAfter: true);
			num++;
		}
		ScopeCache scopeCache = ScopeCache.GetScopeCache(SPServiceContext.Current);
		if (scopeCache.TryGetScopeDisplayGroup(SPContext.Current.Site.ID, SearchCommon.GetSearchDropDownDisplayGroupName(SPContext.Current.Site), out var group))
		{
			foreach (ScopeInformation scope in group.Scopes)
			{
				if (num < 50)
				{
					if (scope.IsReady && !scope.Name.Equals(Scopes))
					{
						CreateLink(controls, string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.MobileSearch_ScopedSearch), new object[2]
						{
							SPMobileUtility.GetEllipsisString(Keyword, 70),
							SPMobileUtility.GetEllipsisString(scope.Name, 60)
						}), GetUrlScopes(scope.Name), fBreakAfter: true);
						num++;
					}
					continue;
				}
				break;
			}
		}
		CreateBreak(controls);
	}

	private void CreateSearchControls(ControlCollection controls, string strKeyword, string strScopes)
	{
		SearchControls = new MobileSearchControls();
		SearchControls.Keyword = strKeyword;
		SearchControls.Scopes = strScopes;
		SearchControls.Create(controls);
	}

	private static string GetHitHighlightedPropery(string strHitHighlightedProperties, string strProperty)
	{
		string result = string.Empty;
		if (string.IsNullOrEmpty(strHitHighlightedProperties))
		{
			return string.Empty;
		}
		XmlTextReader xmlTextReader = null;
		try
		{
			xmlTextReader = new XmlTextReader(new StringReader("<root>" + strHitHighlightedProperties + "</root>"));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name.Equals(strProperty, StringComparison.OrdinalIgnoreCase))
				{
					result = xmlTextReader.ReadInnerXml();
					break;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701131120u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Getting hit highlighed property \"{0}\" failed with the following exception: {1}", strProperty, ex);
			throw;
		}
		finally
		{
			xmlTextReader?.Close();
			xmlTextReader = null;
		}
	}

	private void CreateHitHighlightedLabel(ControlCollection controls, string strText, bool fBreakAfter)
	{
		CreateHitHighlightedLabel(controls, strText, fLimitMaxLength: false, 0, Color.Empty, fBreakAfter);
	}

	private void CreateHitHighlightedLabel(ControlCollection controls, string strText, int iMaxTextLengh, bool fBreakAfter)
	{
		CreateHitHighlightedLabel(controls, strText, fLimitMaxLength: true, iMaxTextLengh, Color.Empty, fBreakAfter);
	}

	private void CreateHitHighlightedLabel(ControlCollection controls, string strText, int iMaxTextLengh, Color color, bool fBreakAfter)
	{
		CreateHitHighlightedLabel(controls, strText, fLimitMaxLength: true, iMaxTextLengh, color, fBreakAfter);
	}

	private void CreateHitHighlightedLabel(ControlCollection controls, string strText, bool fLimitMaxLength, int iMaxTextLengh, Color color, bool fBreakAfter)
	{
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		if (string.IsNullOrEmpty(strText))
		{
			return;
		}
		string text = strText;
		if (NumberOfKeywords > 1)
		{
			for (int i = 1; i < NumberOfKeywords; i++)
			{
				text = text.Replace("<c" + i + ">", "<c0>");
				text = text.Replace("</c" + i + ">", "</c0>");
			}
		}
		text = text.Replace("<ddd/>", "...");
		text = text.Replace("\u200b", string.Empty);
		int num = 0;
		int num2 = 0;
		string empty = string.Empty;
		while (num < text.Length)
		{
			int num3 = text.IndexOf("<c0>", num, StringComparison.OrdinalIgnoreCase);
			if (num3 >= num)
			{
				if (num3 > num)
				{
					empty = text.Substring(num, num3 - num);
					empty = empty.Replace("</c0>", string.Empty);
					empty = SPHttpUtility.HtmlDecode(empty);
					CreateLabel(controls, empty, fLimitMaxLength, iMaxTextLengh - num2, color, fBold: false, fBreakAfter: false);
					num2 += empty.Length;
					if (fLimitMaxLength && iMaxTextLengh <= num2)
					{
						break;
					}
				}
				num = num3 + 4;
				num3 = text.IndexOf("</c0>", num, StringComparison.OrdinalIgnoreCase);
				if (num3 >= num)
				{
					if (num3 > num)
					{
						empty = text.Substring(num, num3 - num);
						empty = empty.Replace("<c0>", string.Empty);
						empty = SPHttpUtility.HtmlDecode(empty);
						CreateLabel(controls, empty, fLimitMaxLength, iMaxTextLengh - num2, color, fBold: true, fBreakAfter: false);
						num2 += empty.Length;
						if (fLimitMaxLength && iMaxTextLengh <= num2)
						{
							break;
						}
					}
					num = num3 + 5;
					continue;
				}
				if (num < text.Length - 1)
				{
					empty = text.Substring(num);
					empty = empty.Replace("<c0>", string.Empty);
					empty = SPHttpUtility.HtmlDecode(empty);
					CreateLabel(controls, empty, fLimitMaxLength, iMaxTextLengh - num2, color, fBold: false, fBreakAfter: false);
					num2 += empty.Length;
					if (fLimitMaxLength && iMaxTextLengh > num2)
					{
					}
				}
				break;
			}
			if (num < text.Length - 1)
			{
				empty = text.Substring(num);
				empty = empty.Replace("</c0>", string.Empty);
				empty = SPHttpUtility.HtmlDecode(empty);
				CreateLabel(controls, empty, fLimitMaxLength, iMaxTextLengh - num2, color, fBold: false, fBreakAfter: false);
				num2 += empty.Length;
				if (fLimitMaxLength && iMaxTextLengh > num2)
				{
				}
			}
			break;
		}
		if (fBreakAfter)
		{
			CreateBreak(controls);
		}
	}

	private static void CreateSpace(ControlCollection controls)
	{
		CreateLabel(controls, " ", fBreakAfter: false);
	}

	private static void CreateBreak(ControlCollection controls)
	{
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		Label label = new Label();
		label.Text = string.Empty;
		label.BreakAfter = true;
		controls.Add(label);
	}

	private static void CreateLabel(ControlCollection controls, string strText, bool fBreakAfter)
	{
		CreateLabel(controls, strText, fLimitTextLength: false, 0, Color.Empty, fBold: false, fBreakAfter);
	}

	private static void CreateLabel(ControlCollection controls, string strText, int iMaxTextLength, bool fBreakAfter)
	{
		CreateLabel(controls, strText, fLimitTextLength: true, iMaxTextLength, Color.Empty, fBold: false, fBreakAfter);
	}

	private static void CreateLabel(ControlCollection controls, string strText, Color color, bool fBreakAfter)
	{
		CreateLabel(controls, strText, fLimitTextLength: false, 0, color, fBold: false, fBreakAfter);
	}

	private static void CreateLabel(ControlCollection controls, string strText, int iMaxTextLength, Color color, bool fBreakAfter)
	{
		CreateLabel(controls, strText, fLimitTextLength: true, iMaxTextLength, color, fBold: false, fBreakAfter);
	}

	private static void CreateLabel(ControlCollection controls, string strText, bool fLimitTextLength, int iMaxTextLength, Color color, bool fBold, bool fBreakAfter)
	{
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		if (!string.IsNullOrEmpty(strText))
		{
			strText = ReplaceLineBreaks(strText);
			Label label = new Label();
			label.Text = (fLimitTextLength ? SPMobileUtility.GetEllipsisString(strText, iMaxTextLength) : strText);
			if (color != Color.Empty)
			{
				label.ForeColor = color;
			}
			if (fBold)
			{
				label.Font.Bold = BooleanOption.True;
			}
			label.BreakAfter = fBreakAfter;
			controls.Add(label);
		}
	}

	private static void CreateLink(ControlCollection controls, string strText, string strURL, bool fBreakAfter)
	{
		CreateLink(controls, strText, fLimitTextLength: false, 0, strURL, fBreakAfter);
	}

	private static void CreateLink(ControlCollection controls, string strText, int iMaxTextLength, string strURL, bool fBreakAfter)
	{
		CreateLink(controls, strText, fLimitTextLength: true, iMaxTextLength, strURL, fBreakAfter);
	}

	private static void CreateLink(ControlCollection controls, string strText, bool fLimitTextLength, int iMaxTextLength, string strURL, bool fBreakAfter)
	{
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		if (!string.IsNullOrEmpty(strText))
		{
			strText = ReplaceLineBreaks(strText);
			Link link = new Link();
			link.Text = (fLimitTextLength ? SPMobileUtility.GetEllipsisString(strText, iMaxTextLength) : strText);
			link.NavigateUrl = strURL;
			link.BreakAfter = fBreakAfter;
			controls.Add(link);
		}
	}

	private static void CreateEmailLink(ControlCollection controls, string strEmailAddress, int iMaxEmailAddressLength, bool fBreakAfter)
	{
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		if (!string.IsNullOrEmpty(strEmailAddress))
		{
			Link link = new Link();
			link.Text = SPMobileUtility.GetEllipsisString(strEmailAddress, iMaxEmailAddressLength);
			link.NavigateUrl = "mailto:" + HttpEncodingUtility.HtmlAttributeEncode(strEmailAddress);
			link.BreakAfter = fBreakAfter;
			controls.Add(link);
		}
	}

	private static void CreatePhoneCallLink(ControlCollection controls, string strPhoneNumber, int iMaxPhoneNumberLength, bool fBreakAfter)
	{
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		if (string.IsNullOrEmpty(strPhoneNumber))
		{
			return;
		}
		try
		{
			PhoneCall phoneCall = new PhoneCall();
			phoneCall.PhoneNumber = strPhoneNumber;
			phoneCall.Text = SPMobileUtility.GetEllipsisString(strPhoneNumber, iMaxPhoneNumberLength);
			phoneCall.AlternateFormat = "{0}";
			phoneCall.BreakAfter = fBreakAfter;
			controls.Add(phoneCall);
		}
		catch (ArgumentException)
		{
			CreateLabel(controls, strPhoneNumber, iMaxPhoneNumberLength, fBreakAfter);
		}
	}

	private static void CreateImage(ControlCollection controls, string strURL, bool fBreakAfter)
	{
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		if (!string.IsNullOrEmpty(strURL))
		{
			System.Web.UI.MobileControls.Image image = new System.Web.UI.MobileControls.Image();
			image.ImageUrl = strURL;
			image.BreakAfter = fBreakAfter;
			controls.Add(image);
		}
	}

	private static void CreateSeparator(ControlCollection controls)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		ITemplate templateByName = SPControlTemplateManager.GetTemplateByName("MobileDefaultSeparator");
		SPMobileControlContainer val = new SPMobileControlContainer();
		templateByName.InstantiateIn((Control)(object)val);
		controls.Add((Control)(object)val);
	}

	private static void CreateRTLStartTag(ControlCollection controls)
	{
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
		{
			controls.Add(new LiteralControl("<span dir='rtl'>"));
		}
	}

	private static void CreateRTLEndTag(ControlCollection controls)
	{
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
		{
			controls.Add(new LiteralControl("</span>"));
		}
	}

	private static void CreateLTRStartTag(ControlCollection controls)
	{
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
		{
			controls.Add(new LiteralControl("<span dir='ltr'>"));
		}
	}

	private static void CreateLTREndTag(ControlCollection controls)
	{
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
		{
			controls.Add(new LiteralControl("</span>"));
		}
	}
}
