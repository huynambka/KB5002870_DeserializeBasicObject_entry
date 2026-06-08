using System;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Help.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class HelpPage : HelpPageBase
{
	private string m_helpItemID;

	private string m_searchString;

	private string m_showNav;

	private string m_contextKeyword;

	private string m_productKeyword;

	private bool m_showMultipleHelpCollections;

	private bool m_showMultipleContextHelpItems;

	private string m_interPageAssetId;

	protected PlaceHolder m_topNavPlaceHolder;

	private string[] m_enabledHelpCollections;

	private string[] m_disabledHelpCollections;

	private bool m_isOnlineCollection;

	private string m_contextWebUrl = string.Empty;

	protected override bool AllowAnonymousAccess => true;

	protected override void OnLoad(EventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		CodeToRunElevated val = null;
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		try
		{
			ProcessQueryString();
			HelpContextManager.SetHelpSessionWeb();
			if (string.IsNullOrEmpty(m_helpItemID))
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						SPSite helpSessionSite = HelpContextManager.GetHelpSessionSite();
						try
						{
							if (helpSessionSite != null)
							{
								m_disabledHelpCollections = HelpContextManager.GetSiteDisabledHelpCollections(helpSessionSite);
								m_enabledHelpCollections = HelpContextManager.GetSiteEnabledHelpCollections(helpSessionSite);
								SPWeb helpSessionWeb = HelpContextManager.GetHelpSessionWeb(helpSessionSite);
								try
								{
									if (helpSessionWeb != null)
									{
										m_sPageTitle = SPHttpUtility.NoEncode(SPResource.GetString("HelpSiteBasedPageTitle", new object[1] { helpSessionWeb.Title }));
										m_contextWebUrl = helpSessionWeb.Url;
									}
								}
								finally
								{
									((IDisposable)helpSessionWeb)?.Dispose();
								}
							}
						}
						finally
						{
							((IDisposable)helpSessionSite)?.Dispose();
						}
						SPQueryProvider val2 = null;
						SPQueryProvider val3 = null;
						try
						{
							m_helpItemID = GetHelpItemAssetKey(val2, val3);
						}
						finally
						{
							if (val2 != null)
							{
								val2.Dispose();
							}
							if (val3 != null)
							{
								val3.Dispose();
							}
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			if (m_showNav.Equals("true", StringComparison.OrdinalIgnoreCase))
			{
				LoadNavigationControls();
			}
			else
			{
				LoadContentControls();
			}
		}
		catch (Exception ex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (ex is IOException)
			{
				if (!ex.Data.Contains("errorMessageTitle"))
				{
					ex.Data.Add("errorMessageTitle", SPResource.GetString("HelpCannotRenderHelpNullHC", new object[0]));
				}
				if (!ex.Data.Contains("errorMessageBody"))
				{
					ex.Data.Add("errorMessageBody", SPResource.GetString("HelpRootListNotFoundInSystem", new object[0]));
				}
			}
			else if (ex is ArgumentException)
			{
				if (!ex.Data.Contains("errorMessageTitle"))
				{
					ex.Data.Add("errorMessageTitle", SPResource.GetVersionedString15("HelpUIGenericErrorTitle", new object[0]));
				}
				if (!ex.Data.Contains("errorMessageBody"))
				{
					ex.Data.Add("errorMessageBody", ex.Message);
				}
			}
			else if (!ex.Data.Contains("errorMessageTitle"))
			{
				ex.Data.Add("errorMessageTitle", SPResource.GetVersionedString15("HelpUIGenericErrorTitle", new object[0]));
			}
			RenderErrorAndLogIt(stringBuilder, ex);
			Label label = new Label();
			label.Text = SPHttpUtility.NoEncode(stringBuilder.ToString());
			m_mainPlaceHolder.Controls.Add(label);
			m_topNavPlaceHolder.Controls.Clear();
		}
	}

	protected override void ProcessQueryString()
	{
		EnsureLcidInited();
		string text = SPHttpUtility.UrlPathDecode(SPHttpUtility.HtmlDecode(((Page)(object)this).Request.RawUrl), true);
		m_searchString = SPUtility.GetUrlKeyValue(text, "Search");
		m_showNav = SPUtility.GetUrlKeyValue(text, "ShowNav");
		if (string.IsNullOrEmpty(m_showNav))
		{
			m_showNav = "false";
		}
		m_contextKeyword = SPUtility.GetUrlKeyValue(text, "Key");
		if (!string.IsNullOrEmpty(m_contextKeyword))
		{
			m_contextKeyword = m_contextKeyword.Trim();
		}
		if (string.IsNullOrEmpty(m_contextKeyword) || m_contextKeyword.Equals("NavBarHelpHome", StringComparison.OrdinalIgnoreCase) || m_contextKeyword.Equals("wssMain", StringComparison.OrdinalIgnoreCase) || m_contextKeyword.Equals("HelpHome"))
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				m_contextKeyword = "WSSEndUser";
			}
			else
			{
				m_contextKeyword = "HelpHome";
			}
		}
		string urlKeyValue = SPUtility.GetUrlKeyValue(text, "ShowMultipleCollections");
		if (!string.IsNullOrEmpty(urlKeyValue) && urlKeyValue.Equals(true.ToString(), StringComparison.OrdinalIgnoreCase))
		{
			m_showMultipleHelpCollections = true;
		}
		string urlKeyValue2 = SPUtility.GetUrlKeyValue(text, "ShowMultipleItems");
		if (!string.IsNullOrEmpty(urlKeyValue2) && urlKeyValue2.Equals(true.ToString(), StringComparison.OrdinalIgnoreCase))
		{
			m_showMultipleContextHelpItems = true;
		}
		string urlKeyValue3 = SPUtility.GetUrlKeyValue(text, "AssetKey");
		if (!string.IsNullOrEmpty(urlKeyValue3))
		{
			m_helpItemID = urlKeyValue3;
			return;
		}
		string urlKeyValue4 = SPUtility.GetUrlKeyValue(text, "tid");
		if (!string.IsNullOrEmpty(urlKeyValue4))
		{
			m_interPageAssetId = urlKeyValue4;
		}
	}

	internal string GetHelpItemAssetKey(SPQueryProvider siteHelpQueryProvider, SPQueryProvider productHelpQueryProvider)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected O, but got Unknown
		string contextWebHelpUrl = HelpContextManager.ContextWebHelpUrl;
		string text = null;
		if (string.Compare(contextWebHelpUrl, HelpContextManager.ProductHelpLibraryUrl, StringComparison.OrdinalIgnoreCase) != 0)
		{
			Uri uri = new Uri(contextWebHelpUrl, UriKind.RelativeOrAbsolute);
			if (HelpContextManager.IsValidHelpLibraryUrl(uri))
			{
				siteHelpQueryProvider = new SPQueryProvider(uri, base.UiLcid);
			}
		}
		if (!string.IsNullOrEmpty(HelpContextManager.ProductHelpLibraryUrl))
		{
			Uri uri2 = new Uri(HelpContextManager.ProductHelpLibraryUrl, UriKind.RelativeOrAbsolute);
			if (HelpContextManager.IsValidHelpLibraryUrl(uri2))
			{
				productHelpQueryProvider = new SPQueryProvider(uri2, base.UiLcid);
			}
		}
		if (!string.IsNullOrEmpty(m_interPageAssetId))
		{
			text = GetHelpItemById(siteHelpQueryProvider, productHelpQueryProvider, m_interPageAssetId);
		}
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (string.IsNullOrEmpty(m_contextKeyword))
		{
			m_contextKeyword = "HelpContents";
		}
		string text2 = null;
		int num = m_contextKeyword.LastIndexOf('_');
		if (num > 0 && num < m_contextKeyword.Length)
		{
			m_productKeyword = m_contextKeyword.Substring(0, num);
			text2 = m_contextKeyword.Substring(num + 1);
		}
		else
		{
			m_productKeyword = m_contextKeyword;
		}
		if (m_productKeyword == "WSSEndUser")
		{
			SPSite helpSessionSite = HelpContextManager.GetHelpSessionSite();
			try
			{
				SPWeb rootWeb = helpSessionSite.RootWeb;
				string text3 = ((StringDictionary)(object)rootWeb.Properties)["SharePointHelpOverride"];
				if (!string.IsNullOrEmpty(text3))
				{
					m_productKeyword = text3;
				}
			}
			finally
			{
				((IDisposable)helpSessionSite)?.Dispose();
			}
		}
		bool isOnlineHelpCollection = false;
		bool isCustomHelpLib = false;
		string helpCollectionByKeyword = GetHelpCollectionByKeyword(m_productKeyword, siteHelpQueryProvider, productHelpQueryProvider, out isCustomHelpLib, out isOnlineHelpCollection);
		if (m_showMultipleHelpCollections)
		{
			m_isOnlineCollection = false;
			return helpCollectionByKeyword;
		}
		if (isOnlineHelpCollection)
		{
			m_isOnlineCollection = true;
			return helpCollectionByKeyword;
		}
		if (string.IsNullOrEmpty(helpCollectionByKeyword))
		{
			m_showMultipleContextHelpItems = true;
			isCustomHelpLib = false;
			return contextWebHelpUrl;
		}
		text = helpCollectionByKeyword;
		if (!string.IsNullOrEmpty(text2))
		{
			SPAssetKey val = new SPAssetKey(helpCollectionByKeyword);
			DataTable dataTable = null;
			string[] array = new string[1] { "Title" };
			if (isCustomHelpLib && siteHelpQueryProvider != null)
			{
				dataTable = siteHelpQueryProvider.GetAssetsByKeyword(val, text2, array);
			}
			else if (productHelpQueryProvider != null)
			{
				dataTable = productHelpQueryProvider.GetAssetsByKeyword(val, text2, array);
			}
			if (dataTable != null)
			{
				if (dataTable.Rows.Count == 1)
				{
					text = dataTable.Rows[0]["HelpAssetKey"].ToString();
				}
				else
				{
					text = helpCollectionByKeyword;
					if (dataTable.Rows.Count > 1)
					{
						m_showMultipleContextHelpItems = true;
					}
				}
			}
		}
		return text;
	}

	private string GetHelpItemById(SPQueryProvider siteHelpQueryProvider, SPQueryProvider productHelpQueryProvider, string helpItemID)
	{
		SPAssetKey val = null;
		bool flag = false;
		try
		{
			if (siteHelpQueryProvider != null)
			{
				flag = true;
				val = siteHelpQueryProvider.GetAsset(helpItemID);
			}
			if (val == null && productHelpQueryProvider != null)
			{
				flag = false;
				val = productHelpQueryProvider.GetAsset(helpItemID);
			}
		}
		catch (ArgumentException)
		{
			if (flag)
			{
				val = productHelpQueryProvider.GetAsset(helpItemID);
			}
		}
		return ((object)val)?.ToString();
	}

	private string GetHelpCollectionByKeyword(string collectionKeyword, SPQueryProvider siteHelpQueryProvider, SPQueryProvider productHelpQueryProvider, out bool isCustomHelpLib, out bool isOnlineHelpCollection)
	{
		isOnlineHelpCollection = false;
		isCustomHelpLib = false;
		string text = null;
		if (siteHelpQueryProvider != null)
		{
			text = GetHelpCollectionMatchingKeywordInLibrary(collectionKeyword, siteHelpQueryProvider, out isOnlineHelpCollection);
			if (!string.IsNullOrEmpty(text))
			{
				isCustomHelpLib = true;
				return text;
			}
		}
		if (productHelpQueryProvider != null)
		{
			text = GetHelpCollectionMatchingKeywordInLibrary(collectionKeyword, productHelpQueryProvider, out isOnlineHelpCollection);
			if (!string.IsNullOrEmpty(text))
			{
				isCustomHelpLib = false;
				return text;
			}
		}
		string text2 = null;
		string text3 = null;
		if (siteHelpQueryProvider != null)
		{
			text2 = GetAllEnabledHelpCollectionsInLibrary(siteHelpQueryProvider, out isOnlineHelpCollection);
		}
		if (productHelpQueryProvider != null)
		{
			text3 = GetAllEnabledHelpCollectionsInLibrary(productHelpQueryProvider, out isOnlineHelpCollection);
		}
		if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
		{
			m_showMultipleHelpCollections = true;
			isOnlineHelpCollection = false;
		}
		if (!string.IsNullOrEmpty(text3))
		{
			isCustomHelpLib = false;
			return text3;
		}
		if (!string.IsNullOrEmpty(text2))
		{
			isCustomHelpLib = true;
			return text2;
		}
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentException(SPResource.GetVersionedString15("HelpNoCollectionFoundForLocale", new object[1] { "\n\n" }));
		}
		return null;
	}

	private string GetHelpCollectionMatchingKeywordInLibrary(string collectionKeyword, SPQueryProvider queryProvider, out bool isOnlineHelpCollection)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		isOnlineHelpCollection = false;
		string[] array = new string[2] { "Title", "HelpCollectionOnlineBrowseUrl" };
		DataTable helpCollectionByKeyword;
		try
		{
			helpCollectionByKeyword = queryProvider.GetHelpCollectionByKeyword(array, collectionKeyword, m_enabledHelpCollections, m_disabledHelpCollections);
		}
		catch (ArgumentException)
		{
			return null;
		}
		if (helpCollectionByKeyword.Rows.Count > 0)
		{
			string text = helpCollectionByKeyword.Rows[0]["HelpCollectionOnlineBrowseUrl"].ToString();
			string result = helpCollectionByKeyword.Rows[0]["HelpAssetKey"].ToString();
			if (!string.IsNullOrEmpty(text) && HelpContextManager.OnlineHelpIsDefault)
			{
				isOnlineHelpCollection = true;
				SPFieldUrlValue val = new SPFieldUrlValue(text);
				return HelpContextManager.ReplaceTokensInOnlineUrl(val.Url, base.UiLcid.ToString(CultureInfo.InvariantCulture), m_contextKeyword, collectionKeyword, (string)null, "19");
			}
			return result;
		}
		return null;
	}

	private string GetAllEnabledHelpCollectionsInLibrary(SPQueryProvider queryProvider, out bool isOnlineHelpCollection)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		isOnlineHelpCollection = false;
		string[] array = new string[3] { "Title", "HelpCollectionOnlineBrowseUrl", "HelpCollectionProduct" };
		DataTable enabledHelpCollections;
		try
		{
			enabledHelpCollections = queryProvider.GetEnabledHelpCollections(array, m_enabledHelpCollections, m_disabledHelpCollections);
		}
		catch (ArgumentException)
		{
			return null;
		}
		if (enabledHelpCollections.Rows.Count == 1)
		{
			string text = enabledHelpCollections.Rows[0]["HelpCollectionOnlineBrowseUrl"].ToString();
			string result = enabledHelpCollections.Rows[0]["HelpAssetKey"].ToString();
			string text2 = enabledHelpCollections.Rows[0]["HelpCollectionProduct"].ToString();
			if (!string.IsNullOrEmpty(text) && HelpContextManager.OnlineHelpIsDefault)
			{
				isOnlineHelpCollection = true;
				SPFieldUrlValue val = new SPFieldUrlValue(text);
				return HelpContextManager.ReplaceTokensInOnlineUrl(val.Url, base.UiLcid.ToString(CultureInfo.InvariantCulture), m_contextKeyword, text2, (string)null, "19");
			}
			return result;
		}
		if (enabledHelpCollections.Rows.Count > 0)
		{
			m_showMultipleHelpCollections = true;
			return enabledHelpCollections.Rows[0]["HelpAssetKey"].ToString();
		}
		return null;
	}

	internal void LoadNavigationControls()
	{
		Label label = new Label();
		string contentFrameSource = GetContentFrameSource();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<iframe id=\"help_contentFrame\" name=\"help_contentFrame\" src=\"{0}\" marginwidth=\"1\" marginheight=\"10\" frameborder=\"0\" scrolling=\"auto\" class=\"ms-HPcontentFrame\" {1}\">", new object[2]
		{
			contentFrameSource,
			SPUtility.IsCompatibilityLevel15Up ? "onload=\"OnContentNavigate();\"" : ""
		});
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, SPResource.GetString("HelpUIFrameNotSupported", new object[0]), new object[1] { contentFrameSource });
		stringBuilder.Append("</iframe>");
		label.Text = SPHttpUtility.NoEncode(stringBuilder.ToString());
		m_mainPlaceHolder.Controls.Add(label);
	}

	internal string GetContentFrameSource()
	{
		string contextWebUrl = m_contextWebUrl;
		if (m_isOnlineCollection)
		{
			string scheme = new Uri(contextWebUrl).Scheme;
			contextWebUrl = HelpContextManager.ReplaceTokensInOnlineUrl(m_helpItemID, base.UiLcid.ToString(CultureInfo.InvariantCulture), m_contextKeyword, m_productKeyword, (string)null, "19");
			if (scheme == Uri.UriSchemeHttps)
			{
				return HelpContextManager.EnsureHttpsUrl(contextWebUrl);
			}
			return contextWebUrl;
		}
		string text = contextWebUrl;
		contextWebUrl = text + "/" + SPUtility.ContextLayoutsFolder + "/help.aspx?showNav=false&AssetKey=" + SPHttpUtility.UrlKeyValueEncode(m_helpItemID) + "&lcid=" + SPHttpUtility.UrlKeyValueEncode(base.UiLcid.ToString(CultureInfo.InvariantCulture));
		if (!string.IsNullOrEmpty(m_searchString))
		{
			contextWebUrl = contextWebUrl + "&Search=" + SPHttpUtility.UrlKeyValueEncode(m_searchString);
		}
		if (m_showMultipleHelpCollections)
		{
			contextWebUrl += "&ShowMultipleCollections=true";
		}
		if (m_showMultipleContextHelpItems)
		{
			contextWebUrl = contextWebUrl + "&ShowMultipleItems=true&Key=" + SPHttpUtility.UrlKeyValueEncode(m_contextKeyword);
		}
		return contextWebUrl;
	}

	internal void LoadContentControls()
	{
		if (m_topNavPlaceHolder != null && m_topNavPlaceHolder.Controls != null)
		{
			m_topNavPlaceHolder.Controls.Clear();
		}
		if (m_isOnlineCollection)
		{
			string url = HelpContextManager.ReplaceTokensInOnlineUrl(m_helpItemID, base.UiLcid.ToString(CultureInfo.InvariantCulture), m_contextKeyword, m_productKeyword, (string)null, "19");
			((Page)(object)this).Response.Redirect(url);
			return;
		}
		if (!string.IsNullOrEmpty(m_searchString))
		{
			int? value = SPRequestParameterUtility.GetValue<int?>(((Page)(object)this).Request, "numResults");
			int? value2 = SPRequestParameterUtility.GetValue<int?>(((Page)(object)this).Request, "pg");
			SearchResultsControl searchResultsControl = new SearchResultsControl();
			searchResultsControl.HelpItemKey = m_helpItemID;
			searchResultsControl.Locale = base.UiLcid;
			searchResultsControl.SearchQuery = m_searchString;
			searchResultsControl.HelpContextKey = m_contextKeyword;
			if (value.HasValue)
			{
				searchResultsControl.TotalNumOfItems = value.Value;
			}
			if (value2.HasValue)
			{
				searchResultsControl.ResultsPageNumber = value2.Value;
			}
			m_mainPlaceHolder.Controls.Add(searchResultsControl);
			return;
		}
		if (m_showMultipleHelpCollections)
		{
			ContextHelpSuggestionsControl contextHelpSuggestionsControl = new ContextHelpSuggestionsControl();
			contextHelpSuggestionsControl.HelpItemKey = null;
			contextHelpSuggestionsControl.Locale = base.UiLcid;
			m_mainPlaceHolder.Controls.Add(contextHelpSuggestionsControl);
			return;
		}
		BreadCrumbsControl breadCrumbsControl = new BreadCrumbsControl();
		breadCrumbsControl.HelpItemKey = m_helpItemID;
		breadCrumbsControl.Locale = base.UiLcid;
		m_mainPlaceHolder.Controls.Add(breadCrumbsControl);
		RenderingControl renderingControl = new RenderingControl();
		renderingControl.HelpItemKey = m_helpItemID;
		renderingControl.Locale = base.UiLcid;
		m_mainPlaceHolder.Controls.Add(renderingControl);
		if (m_showMultipleContextHelpItems)
		{
			string helpContextKey = null;
			int num = m_contextKeyword.LastIndexOf('_');
			if (num > 0 && num < m_contextKeyword.Length)
			{
				helpContextKey = m_contextKeyword.Substring(num + 1);
			}
			ContextHelpSuggestionsControl contextHelpSuggestionsControl2 = new ContextHelpSuggestionsControl();
			contextHelpSuggestionsControl2.HelpItemKey = m_helpItemID;
			contextHelpSuggestionsControl2.Locale = base.UiLcid;
			contextHelpSuggestionsControl2.HelpContextKey = helpContextKey;
			m_mainPlaceHolder.Controls.Add(contextHelpSuggestionsControl2);
		}
		TableOfContentsControl tableOfContentsControl = new TableOfContentsControl();
		tableOfContentsControl.HelpItemKey = m_helpItemID;
		tableOfContentsControl.Locale = base.UiLcid;
		m_mainPlaceHolder.Controls.Add(tableOfContentsControl);
		SeeAlsoControl seeAlsoControl = new SeeAlsoControl();
		seeAlsoControl.HelpItemKey = m_helpItemID;
		seeAlsoControl.Locale = base.UiLcid;
		m_mainPlaceHolder.Controls.Add(seeAlsoControl);
	}

	protected static void RenderErrorAndLogIt(StringBuilder sbHtml, Exception exception)
	{
		if (exception == null)
		{
			throw new ArgumentNullException("exception");
		}
		if (sbHtml == null)
		{
			throw new ArgumentNullException("sbHtml");
		}
		ULS.SendTraceTag(943092788u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ServerHelp, (ULSTraceLevel)50, "{0}", new object[1] { exception.Message });
		string text = null;
		string text2 = null;
		if (exception.Data.Contains("errorMessageTitle"))
		{
			text = (string)exception.Data["errorMessageTitle"];
		}
		if (exception.Data.Contains("errorMessageBody"))
		{
			text2 = (string)exception.Data["errorMessageBody"];
		}
		if (!string.IsNullOrEmpty(text))
		{
			sbHtml.Append("<div id=\"help_errorTitle\" class=\"");
			sbHtml.Append("ms-HPcdclvAssistTitleCont");
			sbHtml.Append("\">");
			sbHtml.Append(Environment.NewLine);
			sbHtml.Append("<div class=\"");
			sbHtml.Append("ms-HPcdclvAssistTitle");
			sbHtml.Append("\">");
			sbHtml.Append(SPHttpUtility.HtmlEncode(text));
			sbHtml.Append("</div>");
			sbHtml.Append(Environment.NewLine);
			sbHtml.Append("</div>");
		}
		if (!string.IsNullOrEmpty(text2))
		{
			sbHtml.Append(Environment.NewLine);
			sbHtml.Append("<div class=\"");
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				sbHtml.Append("ms-HPcdclvErrorMessage");
			}
			else
			{
				sbHtml.Append("ms-HPTopicsListLineItemText");
			}
			sbHtml.Append("\">");
			sbHtml.Append(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text2));
			sbHtml.Append("</div>");
		}
	}
}
