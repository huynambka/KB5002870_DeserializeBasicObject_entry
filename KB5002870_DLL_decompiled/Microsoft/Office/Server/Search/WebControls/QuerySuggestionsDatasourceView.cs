using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class QuerySuggestionsDatasourceView : SearchResultsBaseDatasourceView
{
	private string _WebPartTitle = StringResourceManager.GetString(LocStringId.QuerySuggestions_Title);

	private string _WebPartDescription = StringResourceManager.GetString(LocStringId.QuerySuggestions_Description);

	private int _NumberOfSuggestions;

	public int NumberOfSuggestions => _NumberOfSuggestions;

	public QuerySuggestionsDatasourceView(SearchResultsBaseDatasource DataSourceOwner, string ViewName)
		: base(DataSourceOwner, ViewName)
	{
		if (DataSourceOwner == null)
		{
			throw new ArgumentNullException("DataSourceOwner");
		}
		if (!(base.DataSourceOwner is QuerySuggestionsDatasource querySuggestionsDatasource))
		{
			throw new ArgumentOutOfRangeException();
		}
		QuerySuggestionsWebPart querySuggestionsWebPart = querySuggestionsDatasource.ParentWebpart as QuerySuggestionsWebPart;
		if (querySuggestionsWebPart == null)
		{
			throw new ArgumentOutOfRangeException();
		}
	}

	public override void SetPropertiesOnQdra()
	{
	}

	public override XPathNavigator GetXPathNavigator(DataSourceSelectArguments selectArguments)
	{
		if (!(base.DataSourceOwner is QuerySuggestionsDatasource querySuggestionsDatasource))
		{
			throw new ArgumentOutOfRangeException();
		}
		KeywordQueryReader instance = KeywordQueryReader.GetInstance(((Control)(object)querySuggestionsDatasource.ParentWebpart).Page);
		string keywords = instance.Keywords;
		try
		{
			KeywordQuery keywordQuery = new KeywordQuery(ServerContext.Current);
			keywordQuery.QueryText = keywords;
			keywordQuery.EnableStemming = querySuggestionsDatasource.EnableStemming;
			if (((Control)(object)querySuggestionsDatasource.ParentWebpart).Page.Request.UserLanguages != null && ((Control)(object)querySuggestionsDatasource.ParentWebpart).Page.Request.UserLanguages.Length > 0)
			{
				try
				{
					keywordQuery.Culture = new CultureInfo(((Control)(object)querySuggestionsDatasource.ParentWebpart).Page.Request.UserLanguages[0]);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1684943205u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception in CultureInfo ctor: {0}", ex.GetType());
					keywordQuery.Culture = CultureInfo.CurrentCulture;
				}
			}
			QuerySuggestionResults querySuggestionsWithResults = keywordQuery.GetQuerySuggestionsWithResults(querySuggestionsDatasource.ResultsPerPage, querySuggestionsDatasource.ResultsPerPage, fPreQuerySuggestions: false, fHitHighlighting: false, fCapitalizeFirstLetters: true, fPrefixMatchAllTerms: false);
			if (querySuggestionsWithResults.Queries.Length == 0)
			{
				return null;
			}
			string text = ((QuerySuggestionsWebPart)querySuggestionsDatasource.ParentWebpart).QueryUrl;
			if (text.Length == 0)
			{
				string[] segments = SPAlternateUrl.ContextUri.Segments;
				if (segments.Length > 0)
				{
					text = segments[segments.Length - 1] + "?sq=1&k=";
				}
			}
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement xmlElement = xmlDocument.CreateElement("rss");
			xmlElement.SetAttribute("version", "2.0");
			XmlElement xmlElement2 = xmlDocument.CreateElement("channel");
			xmlElement.AppendChild(xmlElement2);
			XmlElement xmlElement3 = xmlDocument.CreateElement("title");
			xmlElement3.InnerXml = SPHttpUtility.HtmlEncode(_WebPartTitle);
			xmlElement2.AppendChild(xmlElement3);
			XmlElement xmlElement4 = xmlDocument.CreateElement("description");
			xmlElement4.InnerXml = SPHttpUtility.HtmlEncode(_WebPartDescription);
			xmlElement2.AppendChild(xmlElement4);
			QuerySuggestionQuery[] queries = querySuggestionsWithResults.Queries;
			foreach (QuerySuggestionQuery querySuggestionQuery in queries)
			{
				XmlElement xmlElement5 = xmlDocument.CreateElement("item");
				XmlElement xmlElement6 = xmlDocument.CreateElement("title");
				xmlElement6.InnerXml = SPHttpUtility.HtmlEncode(querySuggestionQuery.Query);
				xmlElement5.AppendChild(xmlElement6);
				XmlElement xmlElement7 = xmlDocument.CreateElement("link");
				xmlElement7.InnerXml = SPHttpUtility.HtmlEncode(text + SPHttpUtility.UrlKeyValueEncode(querySuggestionQuery.Query));
				xmlElement5.AppendChild(xmlElement7);
				xmlElement2.AppendChild(xmlElement5);
			}
			xmlDocument.AppendChild(xmlElement);
			return xmlDocument.CreateNavigator();
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(1684943206u, ULSCat.msoulscat_SEARCH_Query, ex2, "{0}", "Error while fetching query suggestion results.");
			querySuggestionsDatasource.ParentWebpart.RecordFatalError(ex2);
		}
		return null;
	}
}
