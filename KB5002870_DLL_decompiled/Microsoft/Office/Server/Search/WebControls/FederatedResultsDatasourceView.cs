using System;
using System.Net;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FederatedResultsDatasourceView : SearchResultsBaseDatasourceView
{
	public FederatedResultsDatasourceView(SearchResultsBaseDatasource DataSourceOwner, string ViewName)
		: base(DataSourceOwner, ViewName)
	{
		if (DataSourceOwner == null)
		{
			throw new ArgumentNullException("DataSourceOwner");
		}
		if (!(base.DataSourceOwner is FederatedResultsDatasource federatedResultsDatasource))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (!(federatedResultsDatasource.ParentWebpart is FederatedResultsWebPart federatedResultsWebPart))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (federatedResultsWebPart.LoadAsynchronously)
		{
			base.QueryManager = new QueryManager();
		}
		else
		{
			base.QueryManager = SharedQueryManager.GetInstance(((Control)(object)federatedResultsDatasource.ParentWebpart).Page).QueryManager;
		}
	}

	private void CreateLocationList()
	{
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		if (!(base.DataSourceOwner is FederatedResultsDatasource federatedResultsDatasource))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (string.IsNullOrEmpty(federatedResultsDatasource.Location))
		{
			return;
		}
		LocationList locationList = new LocationList();
		LocationConfiguration configuration = null;
		if (!LocationCacheManager.GetLocationCache((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current), forceRefresh: false).LocationConfigurations.TryGetLocationConfigurationByInternalName(federatedResultsDatasource.Location, out configuration))
		{
			ULS.SendTraceTag(1684944244u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FederatedResultsDatasourceView: Couldnt find location with internal name {0}", federatedResultsDatasource.Location);
			return;
		}
		try
		{
			configuration?.ThrowIfRestrictedAccess();
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(1684944245u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FederatedResultsDatasourceView: Site restriction exists on location {0}", federatedResultsDatasource.Location);
			return;
		}
		Location location = new Location(federatedResultsDatasource.Location, (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current));
		if (federatedResultsDatasource.UseLocationVisualization)
		{
			Visualization summaryVisualization = configuration.SummaryVisualization;
			if (summaryVisualization == null || string.IsNullOrEmpty(summaryVisualization.Properties))
			{
				ULS.SendTraceTag(1684944246u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FederatedResultsDatasourceView: Summary Visualization information doesnt exist or is incomplete for location {0}", federatedResultsDatasource.Location);
				return;
			}
			FederationUtility.ParsePropertiesXml(summaryVisualization.Properties, location.RequestedProperties, location.HitHighLightProperties);
		}
		else
		{
			if (string.IsNullOrEmpty(federatedResultsDatasource.PropertiesToRetrieve))
			{
				ULS.SendTraceTag(1684944247u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FederatedResultsDatasourceView: PropertiesToRetrieve is not set on the webpart");
				return;
			}
			FederationUtility.ParsePropertiesXml(federatedResultsDatasource.PropertiesToRetrieve, location.RequestedProperties, location.HitHighLightProperties);
		}
		location.StartItem = federatedResultsDatasource.StartAt;
		location.ItemsPerPage = federatedResultsDatasource.ResultsPerPage;
		if (federatedResultsDatasource.SupplementalQuery != null)
		{
			location.SupplementaryQueries = federatedResultsDatasource.SupplementalQuery;
		}
		location.TrimExtraProperties = false;
		location.AllowMissingProperties = true;
		location.RequestedLanguage = federatedResultsDatasource.QueryLanguage;
		location.DateFormat = federatedResultsDatasource.DateFormat;
		location.TimeZone = SearchCommon.GetCurrentTimeZone();
		if (configuration.Type == LocationType.LocalSharepoint || configuration.Type == LocationType.FASTSearch)
		{
			location.EnableStemming = federatedResultsDatasource.EnableStemming;
			location.EnablePhonetic = federatedResultsDatasource.EnablePhonetic;
			location.EnableNicknames = federatedResultsDatasource.EnableNicknames;
			location.IgnoreAllNoiseQuery = federatedResultsDatasource.IgnoreNoise;
			location.TrimDuplicates = federatedResultsDatasource.RemoveDuplicates;
			if (configuration.Type == LocationType.LocalSharepoint)
			{
				SharePointSearchRuntime runtime = location.LocationRuntime as SharePointSearchRuntime;
				AddSortOrder(runtime);
				location.IsLocationPeople = federatedResultsDatasource.IsLocationPeople;
				location.RankingModelID = federatedResultsDatasource.RankingModelID;
				if (location.IsLocationPeople && string.IsNullOrEmpty(location.RankingModelID))
				{
					location.RankingModelID = "D9BFB1A1-9036-4627-83B2-BBD9983AC8A1";
				}
			}
			if (configuration.Type == LocationType.FASTSearch)
			{
				FASTSearchRuntime runtime2 = location.LocationRuntime as FASTSearchRuntime;
				AddSortOrder(runtime2);
			}
		}
		if (configuration.AuthInfo == null)
		{
			ULS.SendTraceTag(1684944248u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FederatedResultsDatasourceView: AuthInfo object for the location with Internal Name: {0} is null. Skipping setting per user credentials.", configuration.InternalName);
		}
		else if (configuration.AuthInfo.AuthenticationType == FederationAuthType.PerUserBasicAuth || configuration.AuthInfo.AuthenticationType == FederationAuthType.PerUserCookie || configuration.AuthInfo.AuthenticationType == FederationAuthType.PerUserCustom || configuration.AuthInfo.AuthenticationType == FederationAuthType.PerUserDigest || configuration.AuthInfo.AuthenticationType == FederationAuthType.PerUserFormsAuthentication || configuration.AuthInfo.AuthenticationType == FederationAuthType.PerUserNTLM)
		{
			if (federatedResultsDatasource.UserCredentials.Count <= 0)
			{
				ULS.SendTraceTag(1684944249u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FederatedResultsDatasourceView: UserCredentials dictionary has count 0. AuthType: {0}", configuration.AuthInfo.AuthenticationType.ToString());
			}
			else if (!federatedResultsDatasource.UserCredentials.ContainsKey(configuration.InternalName))
			{
				ULS.SendTraceTag(1684944250u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FederatedResultsDatasourceView: UserCredentials dictionary does not have a key for location internal name: {0}. AuthType: {1}", configuration.InternalName, configuration.AuthInfo.AuthenticationType.ToString());
			}
			else
			{
				ICredentials value = null;
				if (federatedResultsDatasource.UserCredentials.TryGetValue(configuration.InternalName, out value) && value != null)
				{
					location.Credentials = value;
				}
				else
				{
					ULS.SendTraceTag(1684944432u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FederatedResultsDatasourceView: creds are null for location internal name: {0}. AuthType: {1}", configuration.InternalName, configuration.AuthInfo.AuthenticationType.ToString());
				}
			}
		}
		locationList.Add(location);
		if (locationList != null && locationList.Count > 0)
		{
			base.LocationList = locationList;
		}
	}

	public override void SetPropertiesOnQdra()
	{
		CreateLocationList();
		if (base.LocationList != null && base.LocationList.Count > 0)
		{
			if (!(base.DataSourceOwner is FederatedResultsDatasource federatedResultsDatasource))
			{
				throw new ArgumentOutOfRangeException();
			}
			base.QueryManager.UserQuery = federatedResultsDatasource.Query;
			base.QueryManager.TrimDuplicates = true;
			base.QueryManager.Add(base.LocationList);
			if (!IsTriggered)
			{
				ULS.SendTraceTag(1684944433u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "FederatedResultsDatasourceView: summary locationlist was not triggered!");
			}
		}
	}

	public override XPathNavigator GetXPathNavigator(DataSourceSelectArguments selectArguments)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "FederatedResultsDatasourceView GetXPathNavigator";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (base.LocationList == null || base.LocationList.Count <= 0)
			{
				return null;
			}
			if (!(base.DataSourceOwner is FederatedResultsDatasource federatedResultsDatasource))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (!IsTriggered)
			{
				return null;
			}
			try
			{
				XmlDocument results = base.QueryManager.GetResults(base.LocationList);
				foreach (Location location in base.LocationList)
				{
					if (location != null && location.Exception != null)
					{
						federatedResultsDatasource.ParentWebpart.RecordFatalError(location.Exception);
					}
					((FederatedResultsWebPart)federatedResultsDatasource.ParentWebpart)._Qdra.TraceLog.Report((WebPart)(object)federatedResultsDatasource.ParentWebpart, "Summary Location:" + location.Config.InternalName, location.ElapsedTime, location.CompletedTime, TraceType.ObjectModel);
				}
				if (results != null)
				{
					return results.CreateNavigator();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684944434u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Error while fetching summary results: {0}", ex.GetType());
				federatedResultsDatasource.ParentWebpart.RecordFatalError(ex);
			}
			return null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
