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
public class TopFederatedResultsDatasourceView : SearchResultsBaseDatasourceView
{
	internal Location ResultLocation
	{
		get
		{
			if (base.LocationList == null || base.LocationList.Count <= 0)
			{
				return null;
			}
			if (!(base.LocationList is PrioritizedLocationList prioritizedLocationList))
			{
				ULS.SendTraceTag(1684944493u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TopFederatedResultsDatasourceView: The locationList is not of type TopAnswerLocationList or is null");
				return null;
			}
			return prioritizedLocationList.ResultLocation;
		}
	}

	public override string MoreLink
	{
		get
		{
			if (ResultLocation != null)
			{
				return ResultLocation.MoreResultsLink;
			}
			return null;
		}
	}

	public TopFederatedResultsDatasourceView(SearchResultsBaseDatasource DataSourceOwner, string ViewName)
		: base(DataSourceOwner, ViewName)
	{
		if (DataSourceOwner == null)
		{
			throw new ArgumentNullException("dataSourceOwner");
		}
		if (!(base.DataSourceOwner is TopFederatedResultsDatasource topFederatedResultsDatasource))
		{
			throw new ArgumentOutOfRangeException("DataSourceOwner");
		}
		base.QueryManager = SharedQueryManager.GetInstance(((Control)(object)topFederatedResultsDatasource.ParentWebpart).Page).QueryManager;
	}

	private void CreateLocationList()
	{
		if (!(base.DataSourceOwner is TopFederatedResultsDatasource topFederatedResultsDatasource))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (string.IsNullOrEmpty(topFederatedResultsDatasource.LocationPriorityList))
		{
			return;
		}
		string[] array = topFederatedResultsDatasource.LocationPriorityList.Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries);
		if (array == null || array.Length <= 0)
		{
			return;
		}
		PrioritizedLocationList prioritizedLocationList = new PrioritizedLocationList();
		prioritizedLocationList.StartItem = topFederatedResultsDatasource.StartAt;
		prioritizedLocationList.ItemsPerPage = topFederatedResultsDatasource.ResultsPerPage;
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			LocationConfiguration configuration = null;
			if (!LocationCacheManager.GetLocationCache((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current), forceRefresh: false).LocationConfigurations.TryGetLocationConfigurationByInternalName(text, out configuration))
			{
				ULS.SendTraceTag(1684944483u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TopFederatedResultsDatasourceView: Couldnt find location with internal name {0}", text);
				continue;
			}
			try
			{
				configuration?.ThrowIfRestrictedAccess();
			}
			catch (UnauthorizedAccessException)
			{
				ULS.SendTraceTag(1684944484u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TopFederatedResultsDatasourceView: Site restriction exists on location with internal name {0}", text);
				continue;
			}
			Location location = new Location(text, (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current));
			location.BelongsToTopAnswer = true;
			if (topFederatedResultsDatasource.UseLocationVisualization)
			{
				Visualization topAnswerVisualization = configuration.TopAnswerVisualization;
				if (topAnswerVisualization == null || string.IsNullOrEmpty(topAnswerVisualization.Properties))
				{
					ULS.SendTraceTag(1684944485u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TopFederatedResultsDatasourceView: Top Answer Visualization information doesnt exist or is incomplete for location {0}", text);
					continue;
				}
				FederationUtility.ParsePropertiesXml(topAnswerVisualization.Properties, location.RequestedProperties, location.HitHighLightProperties);
			}
			else
			{
				if (string.IsNullOrEmpty(topFederatedResultsDatasource.PropertiesToRetrieve))
				{
					ULS.SendTraceTag(1684944486u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TopFederatedResultsDatasourceView: PropertiesToRetrieve is not set on the webpart");
					continue;
				}
				FederationUtility.ParsePropertiesXml(topFederatedResultsDatasource.PropertiesToRetrieve, location.RequestedProperties, location.HitHighLightProperties);
			}
			location.StartItem = topFederatedResultsDatasource.StartAt;
			location.ItemsPerPage = topFederatedResultsDatasource.ResultsPerPage;
			if (topFederatedResultsDatasource.SupplementalQuery != null)
			{
				location.SupplementaryQueries = topFederatedResultsDatasource.SupplementalQuery;
			}
			location.TrimExtraProperties = false;
			location.AllowMissingProperties = true;
			location.RequestedLanguage = topFederatedResultsDatasource.QueryLanguage;
			location.TimeZone = SearchCommon.GetCurrentTimeZone();
			if (configuration.Type == LocationType.LocalSharepoint)
			{
				location.EnableStemming = topFederatedResultsDatasource.EnableStemming;
				location.IgnoreAllNoiseQuery = topFederatedResultsDatasource.IgnoreNoise;
				location.TrimDuplicates = topFederatedResultsDatasource.RemoveDuplicates;
				if (configuration.Type == LocationType.LocalSharepoint)
				{
					SharePointSearchRuntime runtime = location.LocationRuntime as SharePointSearchRuntime;
					AddSortOrder(runtime);
					location.IsLocationPeople = topFederatedResultsDatasource.IsLocationPeople;
					location.RankingModelID = topFederatedResultsDatasource.RankingModelID;
					if (location.IsLocationPeople && string.IsNullOrEmpty(location.RankingModelID))
					{
						location.RankingModelID = "D9BFB1A1-9036-4627-83B2-BBD9983AC8A1";
					}
				}
			}
			if (configuration.AuthInfo == null)
			{
				ULS.SendTraceTag(1684944487u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TopFederatedResultsDatasourceView: AuthInfo object for the location with Internal Name: {0} is null. Skipping setting per user credentials.", configuration.InternalName);
			}
			else if (configuration.AuthInfo.AuthenticationType == FederationAuthType.PerUserBasicAuth || configuration.AuthInfo.AuthenticationType == FederationAuthType.PerUserCookie || configuration.AuthInfo.AuthenticationType == FederationAuthType.PerUserCustom || configuration.AuthInfo.AuthenticationType == FederationAuthType.PerUserDigest || configuration.AuthInfo.AuthenticationType == FederationAuthType.PerUserFormsAuthentication || configuration.AuthInfo.AuthenticationType == FederationAuthType.PerUserNTLM)
			{
				if (topFederatedResultsDatasource.UserCredentials.Count <= 0)
				{
					ULS.SendTraceTag(1684944488u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TopFederatedResultsDatasourceView: UserCredentials dictionary has count 0. AuthType: {0}", configuration.AuthInfo.AuthenticationType.ToString());
				}
				else if (!topFederatedResultsDatasource.UserCredentials.ContainsKey(configuration.InternalName))
				{
					ULS.SendTraceTag(1684944489u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TopFederatedResultsDatasourceView: UserCredentials dictionary does not have a key for location internal name: {0}. AuthType: {1}", configuration.InternalName, configuration.AuthInfo.AuthenticationType.ToString());
				}
				else
				{
					ICredentials value = null;
					if (topFederatedResultsDatasource.UserCredentials.TryGetValue(configuration.InternalName, out value) && value != null)
					{
						location.Credentials = value;
					}
					else
					{
						ULS.SendTraceTag(1684944490u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TopFederatedResultsDatasourceView: creds are null for location internal name: {0}. AuthType: {1}", configuration.InternalName, configuration.AuthInfo.AuthenticationType.ToString());
					}
				}
			}
			prioritizedLocationList.Add(location);
		}
		if (prioritizedLocationList != null && prioritizedLocationList.Count > 0)
		{
			base.LocationList = prioritizedLocationList;
		}
	}

	public override void SetPropertiesOnQdra()
	{
		CreateLocationList();
		if (base.LocationList != null && base.LocationList.Count > 0)
		{
			if (!(base.DataSourceOwner is TopFederatedResultsDatasource topFederatedResultsDatasource))
			{
				throw new ArgumentOutOfRangeException();
			}
			base.QueryManager.UserQuery = topFederatedResultsDatasource.Query;
			base.QueryManager.TrimDuplicates = true;
			base.QueryManager.Add(base.LocationList);
			if (!IsTriggered)
			{
				ULS.SendTraceTag(1684944491u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "FederatedResultsDatasourceView: topanswer locationlist was not triggered!");
			}
		}
	}

	public override XPathNavigator GetXPathNavigator(DataSourceSelectArguments selectArguments)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "TopFederatedResultsDatasourceView GetXPathNavigator";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (base.LocationList == null || base.LocationList.Count <= 0)
			{
				return null;
			}
			if (!(base.DataSourceOwner is TopFederatedResultsDatasource topFederatedResultsDatasource))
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
						topFederatedResultsDatasource.ParentWebpart.RecordFatalError(location.Exception);
					}
					base.QueryManager.TraceLog.Report((WebPart)(object)topFederatedResultsDatasource.ParentWebpart, "Top Answer Location:" + location.Config.InternalName, location.ElapsedTime, location.CompletedTime, TraceType.ObjectModel);
				}
				if (results != null)
				{
					return results.CreateNavigator();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684944492u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Error while fetching results: {0}", ex.GetType());
				topFederatedResultsDatasource.ParentWebpart.RecordFatalError(ex);
			}
			return null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
