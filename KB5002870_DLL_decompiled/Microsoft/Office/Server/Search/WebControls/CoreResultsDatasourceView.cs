using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CoreResultsDatasourceView : SearchResultsBaseDatasourceView
{
	public CoreResultsDatasourceView(SearchResultsBaseDatasource DataSourceOwner, string ViewName)
		: base(DataSourceOwner, ViewName)
	{
		if (DataSourceOwner == null)
		{
			throw new ArgumentNullException("DataSourceOwner");
		}
		if (!(base.DataSourceOwner is CoreResultsDatasource coreResultsDatasource))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (!(coreResultsDatasource.ParentWebpart is CoreResultsWebPart coreResultsWebPart))
		{
			throw new ArgumentOutOfRangeException();
		}
		base.QueryManager = SharedQueryManager.GetInstance(((Control)(object)coreResultsWebPart).Page, coreResultsWebPart.QueryNumber).QueryManager;
	}

	private void CreateLocationList()
	{
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		if (!(base.DataSourceOwner is CoreResultsDatasource coreResultsDatasource))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (string.IsNullOrEmpty(coreResultsDatasource.Location))
		{
			return;
		}
		FullResultLocationList fullResultLocationList = new FullResultLocationList();
		LocationConfiguration configuration = null;
		if (!LocationCacheManager.GetLocationCache((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current), forceRefresh: false).LocationConfigurations.TryGetLocationConfigurationByInternalName(coreResultsDatasource.Location, out configuration))
		{
			ULS.SendTraceTag(1684942947u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "CoreResultsDatasourceView: Couldnt find location with internal name {0}", coreResultsDatasource.Location);
			return;
		}
		Location location = new Location(coreResultsDatasource.Location, (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current));
		if (coreResultsDatasource.UseLocationVisualization)
		{
			Visualization fullVisualization = configuration.FullVisualization;
			if (fullVisualization == null || string.IsNullOrEmpty(fullVisualization.Properties))
			{
				ULS.SendTraceTag(1684942948u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "CoreResultsDatasourceView: CoreResults Visualisation information doesnt exist or is incomplete for location {0}", coreResultsDatasource.Location);
				return;
			}
			FederationUtility.ParsePropertiesXml(fullVisualization.Properties, location.RequestedProperties, location.HitHighLightProperties);
		}
		else
		{
			if (string.IsNullOrEmpty(coreResultsDatasource.PropertiesToRetrieve))
			{
				ULS.SendTraceTag(1684942949u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "CoreResultsDatasourceView: PropertiesToRetrieve is not set on the webpart");
				return;
			}
			FederationUtility.ParsePropertiesXml(coreResultsDatasource.PropertiesToRetrieve, location.RequestedProperties, location.HitHighLightProperties);
		}
		if (!(coreResultsDatasource.ParentWebpart is CoreResultsWebPart { queryReader: var queryReader } coreResultsWebPart))
		{
			throw new ArgumentOutOfRangeException();
		}
		location.StartItem = ((queryReader.StartAt <= 0) ? 1 : queryReader.StartAt);
		location.ItemsPerPage = coreResultsDatasource.ResultsPerPage;
		location.SupplementaryQueries = coreResultsDatasource.SupplementalQuery;
		location.TrimExtraProperties = false;
		location.AllowMissingProperties = true;
		location.RequestedLanguage = coreResultsDatasource.QueryLanguage;
		location.DateFormat = coreResultsDatasource.DateFormat;
		location.TimeZone = SearchCommon.GetCurrentTimeZone();
		if (configuration.Type == LocationType.LocalSharepoint || configuration.Type == LocationType.FASTSearch)
		{
			location.EnableStemming = coreResultsDatasource.EnableStemming;
			location.EnablePhonetic = coreResultsDatasource.EnablePhonetic;
			location.EnableNicknames = coreResultsDatasource.EnableNicknames;
			location.IgnoreAllNoiseQuery = coreResultsDatasource.IgnoreNoise;
			location.TrimDuplicates = coreResultsDatasource.RemoveDuplicates;
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(queryReader.Scope))
			{
				string[] array = queryReader.Scope.Split(',');
				string[] array2 = array;
				foreach (string value in array2)
				{
					stringBuilder.Append(" scope:\"");
					stringBuilder.Append(value);
					stringBuilder.Append('"');
				}
			}
			if (!string.IsNullOrEmpty(queryReader.ContextualScopeUrl))
			{
				stringBuilder.Append(" site:\"" + queryReader.ContextualScopeUrl + "\" ");
			}
			if (configuration.Type == LocationType.LocalSharepoint)
			{
				SharePointSearchRuntime sharePointSearchRuntime = location.LocationRuntime as SharePointSearchRuntime;
				AddSortOrder(sharePointSearchRuntime);
				sharePointSearchRuntime.NeedHighConfidenceResults = coreResultsWebPart.qdra.NeedHighConfidenceResults;
				sharePointSearchRuntime.NeedSpecialTerms = coreResultsWebPart.qdra.NeedSpecialTerms;
				sharePointSearchRuntime.MaxSummaryLength = coreResultsWebPart.CharactersInSummary;
				sharePointSearchRuntime.MaxUrlLength = coreResultsWebPart.CharactersInUrl;
				location.IsLocationPeople = coreResultsDatasource.IsLocationPeople;
				location.RankingModelID = coreResultsDatasource.RankingModelID;
				if (string.IsNullOrEmpty(coreResultsWebPart.FixedQuery) && !string.IsNullOrEmpty(queryReader.RefinementFilters))
				{
					stringBuilder.Append(" AND (" + queryReader.RefinementFilters + ") ");
				}
				sharePointSearchRuntime.HiddenConstraints += stringBuilder.ToString();
			}
			if (configuration.Type == LocationType.FASTSearch)
			{
				FASTSearchRuntime fASTSearchRuntime = location.LocationRuntime as FASTSearchRuntime;
				AddSortOrder(fASTSearchRuntime);
				RefinementManager instance = RefinementManager.GetInstance(((Control)(object)coreResultsDatasource.ParentWebpart).Page, coreResultsWebPart.QueryNumber);
				instance.Initialize(location);
				if (!string.IsNullOrEmpty(coreResultsDatasource.RankingModelID))
				{
					location.RankingModelID = coreResultsDatasource.RankingModelID;
				}
				fASTSearchRuntime.SimilarTo = queryReader.SimilarTo;
				if (queryReader.SimilarType.Equals("find", StringComparison.OrdinalIgnoreCase))
				{
					fASTSearchRuntime.SimilarType = SimilarType.Find;
					fASTSearchRuntime.SortSimilar = true;
				}
				fASTSearchRuntime.TrimDuplicatesIncludeId = queryReader.TrimDuplicatesIncludeId;
				fASTSearchRuntime.UserContextGroupID = SPContext.GetContext(HttpContext.Current).Site.ID.ToString();
				fASTSearchRuntime.EnableSpellcheck = coreResultsWebPart.SpellcheckingMode;
				fASTSearchRuntime.HiddenConstraints += stringBuilder.ToString();
				fASTSearchRuntime.MaxSummaryLength = coreResultsWebPart.CharactersInSummary;
				fASTSearchRuntime.MaxUrlLength = coreResultsWebPart.CharactersInUrl;
				if (int.TryParse(coreResultsWebPart.ResubmitFlag.ToString("d"), out var result))
				{
					fASTSearchRuntime.ResubmitFlags = (ResubmitFlag)Enum.ToObject(typeof(ResubmitFlag), result);
				}
				else
				{
					ULS.SendTraceTag(1684942951u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "CoreResultsDatasourceView: Property ResubmitFlag could not be set! Value of ResubmitFlag: " + coreResultsWebPart.ResubmitFlag.ToString("d") + " could not be converted to int");
				}
			}
		}
		if (location.LocationRuntime is IRefinableRuntime)
		{
			RefinementManager instance2 = RefinementManager.GetInstance(((Control)(object)coreResultsDatasource.ParentWebpart).Page, coreResultsWebPart.QueryNumber);
			instance2.Initialize(location);
		}
		if (configuration.Type != LocationType.OpenSearch)
		{
			location.BeExactIfLess = location.StartItem + location.ItemsPerPage * queryReader.ForwardPages;
			location.RefinementFilters = queryReader.RefinementFilters;
		}
		fullResultLocationList.Add(location);
		fullResultLocationList.ItemsPerPage = coreResultsDatasource.ResultsPerPage;
		fullResultLocationList.StartItem = location.StartItem;
		if (fullResultLocationList != null && fullResultLocationList.Count > 0)
		{
			base.LocationList = fullResultLocationList;
		}
	}

	public override void SetPropertiesOnQdra()
	{
		if (!(base.DataSourceOwner is CoreResultsDatasource coreResultsDatasource))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (!((CoreResultsWebPart)coreResultsDatasource.ParentWebpart).ShowSearchResults)
		{
			return;
		}
		CreateLocationList();
		if (base.LocationList != null && base.LocationList.Count > 0)
		{
			base.QueryManager.UserQuery = coreResultsDatasource.Query;
			base.QueryManager.TrimDuplicates = true;
			base.QueryManager.Add(base.LocationList);
			if (!IsTriggered)
			{
				ULS.SendTraceTag(1684942952u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "CoreResultsDatasourceView: coreresults locationlist was not triggered!");
			}
		}
	}

	public override XPathNavigator GetXPathNavigator(DataSourceSelectArguments selectArguments)
	{
		return GetXmlResponseDoc(selectArguments)?.CreateNavigator();
	}

	public XmlDocument GetXmlResponseDoc(DataSourceSelectArguments selectArguments)
	{
		if (base.LocationList == null || base.LocationList.Count <= 0)
		{
			return null;
		}
		if (!(base.DataSourceOwner is CoreResultsDatasource coreResultsDatasource))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (!IsTriggered)
		{
			if (coreResultsDatasource.IsInPopupControlAsyncPostBack)
			{
				XmlDocument xmlDocument = new XmlDocument();
				XmlElement xmlElement = xmlDocument.CreateElement("All_Results");
				XmlElement newChild = xmlDocument.CreateElement("FakeResult");
				xmlElement.AppendChild(newChild);
				xmlDocument.AppendChild(xmlElement);
				return xmlDocument;
			}
			return null;
		}
		XmlDocument results = base.QueryManager.GetResults(base.LocationList);
		Exception ex = null;
		foreach (Location location in base.LocationList)
		{
			base.QueryManager.TraceLog.Report((WebPart)(object)coreResultsDatasource.ParentWebpart, "CoreResults Location:" + location.Config.InternalName, location.ElapsedTime, location.CompletedTime, TraceType.ObjectModel);
			if (location.Exception != null)
			{
				ex = location.Exception;
				break;
			}
		}
		if (ex != null)
		{
			CoreResultsWebPart coreResultsWebPart = coreResultsDatasource.ParentWebpart as CoreResultsWebPart;
			if (coreResultsWebPart == null)
			{
				QueryUIError.RedirectToErrorPage();
			}
			coreResultsWebPart._QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, coreResultsWebPart.ShowMessages));
		}
		return results;
	}
}
