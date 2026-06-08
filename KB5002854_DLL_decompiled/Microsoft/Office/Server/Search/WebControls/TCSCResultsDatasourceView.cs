using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TCSCResultsDatasourceView : CoreResultsDatasourceView
{
	public TCSCResultsDatasourceView(SearchResultsBaseDatasource DataSourceOwner, string ViewName)
		: base(DataSourceOwner, ViewName)
	{
		if (DataSourceOwner == null)
		{
			throw new ArgumentNullException("DataSourceOwner");
		}
		if (!(base.DataSourceOwner is TCSCResultsDatasource tCSCResultsDatasource))
		{
			throw new InvalidOperationException();
		}
		base.QueryManager = SharedQueryManager.GetInstance(((Control)(object)tCSCResultsDatasource.ParentWebpart).Page).QueryManager;
	}

	private void CreateLocationList(bool fCreate)
	{
		if (!(base.DataSourceOwner is TCSCResultsDatasource tCSCResultsDatasource))
		{
			throw new InvalidOperationException();
		}
		if (string.IsNullOrEmpty(tCSCResultsDatasource.Location))
		{
			return;
		}
		FullResultLocationList fullResultLocationList = ((!fCreate) ? ((FullResultLocationList)base.LocationList) : new FullResultLocationList());
		LocationConfiguration configuration = null;
		if (!LocationCacheManager.GetLocationCache((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current), forceRefresh: false).LocationConfigurations.TryGetLocationConfigurationByInternalName(tCSCResultsDatasource.Location, out configuration))
		{
			ULS.SendTraceTag(1718891896u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TCSCResultsDatasourceView: Couldnt find location with internal name {0}", tCSCResultsDatasource.Location);
			return;
		}
		Location location = new Location(tCSCResultsDatasource.Location, (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current));
		if (tCSCResultsDatasource.UseLocationVisualization)
		{
			Visualization fullVisualization = configuration.FullVisualization;
			if (fullVisualization == null || string.IsNullOrEmpty(fullVisualization.Properties))
			{
				ULS.SendTraceTag(1718891897u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TCSCResultsDatasourceView: TCSCResults Visualisation information doesnt exist or is incomplete for location {0}", tCSCResultsDatasource.Location);
				return;
			}
			FederationUtility.ParsePropertiesXml(fullVisualization.Properties, location.RequestedProperties, location.HitHighLightProperties);
		}
		else
		{
			if (string.IsNullOrEmpty(tCSCResultsDatasource.PropertiesToRetrieve))
			{
				ULS.SendTraceTag(1718891898u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TCSCResultsDatasourceView: PropertiesToRetrieve is not set on the webpart");
				return;
			}
			FederationUtility.ParsePropertiesXml(tCSCResultsDatasource.PropertiesToRetrieve, location.RequestedProperties, location.HitHighLightProperties);
		}
		InitializeLocation(location, tCSCResultsDatasource, configuration);
		fullResultLocationList.Add(location);
		if (fCreate)
		{
			fullResultLocationList.ItemsPerPage = tCSCResultsDatasource.ResultsPerPage;
			fullResultLocationList.StartItem = location.StartItem;
			if (fullResultLocationList != null && fullResultLocationList.Count > 0)
			{
				base.LocationList = fullResultLocationList;
			}
		}
	}

	private void InitializeLocation(Location location, TCSCResultsDatasource ds, LocationConfiguration lc)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		KeywordQueryReader instance = KeywordQueryReader.GetInstance(((Control)(object)ds.ParentWebpart).Page);
		location.StartItem = ((instance.StartAt <= 0) ? 1 : instance.StartAt);
		location.ItemsPerPage = ds.ResultsPerPage;
		location.SupplementaryQueries = ds.SupplementalQuery;
		location.TrimExtraProperties = false;
		location.AllowMissingProperties = true;
		location.RequestedLanguage = ds.QueryLanguage;
		location.DateFormat = ds.DateFormat;
		location.TimeZone = SearchCommon.GetCurrentTimeZone();
		if (lc.Type == LocationType.LocalSharepoint || lc.Type == LocationType.FASTSearch)
		{
			location.EnableStemming = ds.EnableStemming;
			location.EnablePhonetic = ds.EnablePhonetic;
			location.EnableNicknames = ds.EnableNicknames;
			location.IgnoreAllNoiseQuery = ds.IgnoreNoise;
			location.TrimDuplicates = ds.RemoveDuplicates;
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(instance.Scope))
			{
				string[] array = instance.Scope.Split(',');
				string[] array2 = array;
				foreach (string value in array2)
				{
					stringBuilder.Append(" scope:\"");
					stringBuilder.Append(value);
					stringBuilder.Append('"');
				}
			}
			if (!string.IsNullOrEmpty(instance.ContextualScopeUrl))
			{
				stringBuilder.Append(" site:\"" + instance.ContextualScopeUrl + "\" ");
			}
			if (lc.Type == LocationType.LocalSharepoint)
			{
				SharePointSearchRuntime sharePointSearchRuntime = location.LocationRuntime as SharePointSearchRuntime;
				AddSortOrder(sharePointSearchRuntime);
				if (!(ds.ParentWebpart is TCSCResultsWebPart tCSCResultsWebPart))
				{
					throw new InvalidOperationException();
				}
				sharePointSearchRuntime.NeedHighConfidenceResults = tCSCResultsWebPart.qdra.NeedHighConfidenceResults;
				sharePointSearchRuntime.NeedSpecialTerms = tCSCResultsWebPart.qdra.NeedSpecialTerms;
				if (!string.IsNullOrEmpty(ds.RankingModelID))
				{
					location.RankingModelID = ds.RankingModelID;
				}
				if (!string.IsNullOrEmpty(instance.RefinementFilters))
				{
					stringBuilder.Append(" " + instance.RefinementFilters);
				}
				sharePointSearchRuntime.HiddenConstraints += stringBuilder.ToString();
			}
			if (lc.Type == LocationType.FASTSearch)
			{
				FASTSearchRuntime fASTSearchRuntime = location.LocationRuntime as FASTSearchRuntime;
				AddSortOrder(fASTSearchRuntime);
				if (!(ds.ParentWebpart is TCSCResultsWebPart tCSCResultsWebPart2))
				{
					throw new InvalidOperationException();
				}
				RefinementManager instance2 = RefinementManager.GetInstance(((Control)(object)ds.ParentWebpart).Page, tCSCResultsWebPart2.QueryNumber);
				instance2.Initialize(location);
				if (!string.IsNullOrEmpty(ds.RankingModelID))
				{
					location.RankingModelID = ds.RankingModelID;
				}
				fASTSearchRuntime.SimilarTo = instance.SimilarTo;
				if (instance.SimilarType.Equals("find", StringComparison.OrdinalIgnoreCase))
				{
					fASTSearchRuntime.SimilarType = SimilarType.Find;
					fASTSearchRuntime.SortSimilar = true;
				}
				fASTSearchRuntime.UserContextGroupID = SPContext.GetContext(HttpContext.Current).Site.RootWeb.ID.ToString();
				fASTSearchRuntime.EnableSpellcheck = tCSCResultsWebPart2.SpellcheckingMode;
				fASTSearchRuntime.HiddenConstraints += stringBuilder.ToString();
				fASTSearchRuntime.MaxSummaryLength = tCSCResultsWebPart2.CharactersInSummary;
				fASTSearchRuntime.MaxUrlLength = tCSCResultsWebPart2.CharactersInUrl;
				if (int.TryParse(tCSCResultsWebPart2.ResubmitFlag.ToString("d"), out var result))
				{
					fASTSearchRuntime.ResubmitFlags = (ResubmitFlag)Enum.ToObject(typeof(ResubmitFlag), result);
				}
				else
				{
					ULS.SendTraceTag(1718892080u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TCSCResultsDatasourceView: Property ResubmitFlag could not be set! Value of ResubmitFlag: " + tCSCResultsWebPart2.ResubmitFlag.ToString("d") + " could not be converted to int");
				}
			}
		}
		if (location.LocationRuntime is IRefinableRuntime)
		{
			RefinementManager instance3 = RefinementManager.GetInstance(((Control)(object)ds.ParentWebpart).Page);
			instance3.Initialize(location);
		}
		location.UserQuery = ds.Query;
		location.BeExactIfLess = location.StartItem + location.ItemsPerPage * instance.ForwardPages;
		location.RefinementFilters = instance.RefinementFilters;
	}

	private void CreateTCSCLocationList()
	{
		if (!(base.DataSourceOwner is TCSCResultsDatasource tCSCResultsDatasource))
		{
			throw new InvalidOperationException();
		}
		if (string.IsNullOrEmpty(tCSCResultsDatasource.Location))
		{
			return;
		}
		if (!(tCSCResultsDatasource.ParentWebpart is TCSCResultsWebPart tCSCResultsWebPart))
		{
			throw new InvalidOperationException();
		}
		if (string.IsNullOrEmpty(tCSCResultsWebPart.QueryCHT) && string.IsNullOrEmpty(tCSCResultsWebPart.QueryCHS))
		{
			CreateLocationList(fCreate: true);
			return;
		}
		switch (tCSCResultsWebPart.QueryScope)
		{
		case DualChineseDropDownModes.SimplifiedChinese:
			tCSCResultsDatasource.QueryLanguage = new CultureInfo("zh-cn");
			CreateLocationList(fCreate: true);
			return;
		case DualChineseDropDownModes.TraditionalChinese:
			tCSCResultsDatasource.QueryLanguage = new CultureInfo("zh-tw");
			CreateLocationList(fCreate: true);
			return;
		}
		tCSCResultsDatasource.QueryLanguage = new CultureInfo("zh-tw");
		CreateLocationList(fCreate: true);
		tCSCResultsDatasource.QueryLanguage = new CultureInfo("zh-cn");
		tCSCResultsDatasource.Query = tCSCResultsWebPart.QueryCHS;
		CreateLocationList(fCreate: false);
	}

	public override void SetPropertiesOnQdra()
	{
		if (!(base.DataSourceOwner is TCSCResultsDatasource tCSCResultsDatasource))
		{
			throw new InvalidOperationException();
		}
		if (!((TCSCResultsWebPart)tCSCResultsDatasource.ParentWebpart).ShowSearchResults)
		{
			return;
		}
		CreateTCSCLocationList();
		if (base.LocationList != null && base.LocationList.Count > 0)
		{
			base.QueryManager.UserQuery = tCSCResultsDatasource.Query;
			base.QueryManager.TrimDuplicates = true;
			base.QueryManager.Add(base.LocationList);
			if (!IsTriggered)
			{
				ULS.SendTraceTag(1718892081u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "TCSCResultsDatasourceView: tcscresults locationlist was not triggered!");
			}
		}
	}
}
