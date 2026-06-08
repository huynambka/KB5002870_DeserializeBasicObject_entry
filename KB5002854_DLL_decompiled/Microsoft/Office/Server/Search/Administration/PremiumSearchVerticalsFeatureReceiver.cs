using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class PremiumSearchVerticalsFeatureReceiver : SPFeatureReceiver
{
	private const string SelectedRefinementControlsJson = "{\"refinerConfigurations\":[{\"sortBy\":0,\"sortOrder\":0,\"countDisplay\":1,\"maxNumberRefinementOptions\":7,\"propertyName\":\"PeopleInMedia\",\"type\":\"Text\",\"propertyID\":null,\"displayName\":null,\"description\":null,\"displayTemplate\":\"~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js\",\"refinerSpecString\":\"\",\"refinerSpecStringOverride\":\"\",\"useDefaultDateIntervals\":false,\"isInherited\":false},{\"sortBy\":0,\"sortOrder\":0,\"countDisplay\":1,\"maxNumberRefinementOptions\":100,\"propertyName\":\"MediaDuration\",\"type\":\"Integer\",\"displayTemplate\":\"~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js\",\"useDefaultDateIntervals\":false,\"refinerSpecString\":\"(discretize=manual/300/1200)\",\"refinerSpecStringOverride\":\"(discretize=manual/300/1200)\",\"propertyID\":null,\"displayName\":null,\"description\":null,\"isInherited\":false},{\"sortBy\":0,\"sortOrder\":0,\"countDisplay\":0,\"maxNumberRefinementOptions\":7,\"propertyName\":\"Created\",\"type\":\"DateTime\",\"displayTemplate\":\"~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_SliderBarGraph.js\",\"useDefaultDateIntervals\":true,\"propertyID\":null,\"displayName\":null,\"description\":null,\"refinerSpecString\":\"\",\"refinerSpecStringOverride\":\"\",\"isInherited\":false}]}";

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(905222u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "PremiumSearchVerticalsFeatureReceiver FeatureActivating: start");
		SPWeb webFromFeatureReceiverProperties = GetWebFromFeatureReceiverProperties(properties);
		try
		{
			SearchServiceApplicationProxy searchServiceApplicationProxy = PremiumSearchVerticalsUtility.GetSearchServiceApplicationProxy(webFromFeatureReceiverProperties.Site);
			if ((SPPersistedObject)(object)searchServiceApplicationProxy != (SPPersistedObject)null)
			{
				PremiumSearchVerticalsUtility.ProvisionVideoRule(webFromFeatureReceiverProperties, searchServiceApplicationProxy);
			}
			else
			{
				ULS.SendTraceTag(1073856u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Monitorable, "PremiumSearchVerticalsFeatureReceiver FeatureActivating: adding work item to provision video rule for web {0} after search service is provisioned.", "<PII web.Url>");
				PremiumSearchVerticalsUtility.AddWorkItemToProvisionVideoRule(webFromFeatureReceiverProperties);
			}
			SearchProvisionUtils.ProvisionSearchCenterVideoNavNode(webFromFeatureReceiverProperties);
		}
		catch (Exception ex)
		{
			if (PremiumSearchVerticalsUtility.IsExceptionRecoverable(ex))
			{
				ULS.SendTraceTag(1651086u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Monitorable, "PremiumSearchVerticalsFeatureReceiver FeatureActivating: Unable to provision rule due to {0}. Adding work item to provision video rule for web {1} after necessary services are enabled.", ex.GetType(), "<PII web.Url>");
				PremiumSearchVerticalsUtility.AddWorkItemToProvisionVideoRule(webFromFeatureReceiverProperties);
			}
			else
			{
				ULS.SendExceptionTag(905223u, ULSCat.msoulscat_SEARCH_Featurization, ex, "PremiumSearchVerticalsFeatureReceiver FeatureActivating: failed due to exception: {0}. Stacktrace: {1}.", ex.GetType(), ex.StackTrace);
			}
		}
		ULS.SendTraceTag(905224u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "PremiumSearchVerticalsFeatureReceiver FeatureActivating: end");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(905225u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "PremiumSearchVerticalsFeatureReceiver FeatureDeactivating: start");
		SPWeb webFromFeatureReceiverProperties = GetWebFromFeatureReceiverProperties(properties);
		try
		{
			SearchServiceApplicationProxy searchServiceApplicationProxy = PremiumSearchVerticalsUtility.GetSearchServiceApplicationProxy(webFromFeatureReceiverProperties.Site);
			if ((SPPersistedObject)(object)searchServiceApplicationProxy != (SPPersistedObject)null)
			{
				QueryRuleCollection queryRules = PremiumSearchVerticalsUtility.GetQueryRules(webFromFeatureReceiverProperties, searchServiceApplicationProxy);
				PremiumSearchVerticalsUtility.RemoveExistingVideoRule(webFromFeatureReceiverProperties, queryRules);
			}
			else
			{
				ULS.SendTraceTag(1073857u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Monitorable, "PremiumSearchVerticalsFeatureReceiver FeatureDeactivating: will not remove video rule because search service cannot be found.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(905226u, ULSCat.msoulscat_SEARCH_Featurization, ex, "PremiumSearchVerticalsFeatureReceiver FeatureDeactivating: failed due to exception: {0}. Stacktrace: {1}.", ex.GetType(), ex.StackTrace);
			throw;
		}
		ULS.SendTraceTag(905227u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "PremiumSearchVerticalsFeatureReceiver FeatureDeactivating: end");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		ULS.SendTraceTag(6848515u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "ENTER PremiumSearchVerticalsFeatureReceiver FeatureUpgrading");
		SPWeb webFromFeatureReceiverProperties = GetWebFromFeatureReceiverProperties(properties);
		if (string.IsNullOrEmpty(upgradeActionName))
		{
			throw new ArgumentNullException("upgradeActionName");
		}
		if (upgradeActionName.Equals("UpgradeRefinementConfiguration", StringComparison.OrdinalIgnoreCase))
		{
			UpgradeRefinementConfiguration(webFromFeatureReceiverProperties);
		}
		else if (upgradeActionName.Equals("UpgradeQueryRuleLocalization", StringComparison.OrdinalIgnoreCase))
		{
			PremiumSearchVerticalsUtility.UpgradeQueryRuleLocalization(webFromFeatureReceiverProperties, null);
		}
		else if (upgradeActionName.Equals("ProvisionSearchCenterVideoNavNode", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				SearchProvisionUtils.ProvisionSearchCenterVideoNavNode(webFromFeatureReceiverProperties);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1979458u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PremiumSearchVerticalsFeatureReceiver.FeatureUpgrading() - Failed to provision search video node, proceed without blocking spweb upgrade", ex);
			}
		}
		else if (upgradeActionName.Equals("UpgradeResultsWebPartConfiguration", StringComparison.OrdinalIgnoreCase))
		{
			UpgradeResultsWebPartConfiguration(webFromFeatureReceiverProperties);
		}
		else if (upgradeActionName.Equals("UpgradeQueryRuleConditionType", StringComparison.OrdinalIgnoreCase))
		{
			PremiumSearchVerticalsUtility.UpgradeQueryRuleConditionType(webFromFeatureReceiverProperties, null);
		}
		ULS.SendTraceTag(6848516u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "EXIT PremiumSearchVerticalsFeatureReceiver FeatureUpgrading");
	}

	private static void UpgradeRefinementConfiguration(SPWeb web)
	{
		ULS.SendTraceTag(1905794u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "ENTER PremiumSearchVerticalsFeatureReceiver UpgradeRefinementConfiguration");
		PremiumSearchVerticalsUtility.PerformVideoResultsWebPageFileUpdateOperation(web, UpgradeRefinementConfigurationCore, "UpgradeRefinementConfiguration", "upgrade refinement configuration");
		ULS.SendTraceTag(1905795u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "EXIT PremiumSearchVerticalsFeatureReceiver UpgradeRefinementConfiguration");
	}

	private static void UpgradeRefinementConfigurationCore(SPFile pageFile)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		SPLimitedWebPartManager limitedWebPartManager = pageFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
		try
		{
			foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
			{
				WebPart val = item;
				if (val is RefinementScriptWebPart refinementScriptWebPart)
				{
					refinementScriptWebPart.SelectedRefinementControlsJson = "{\"refinerConfigurations\":[{\"sortBy\":0,\"sortOrder\":0,\"countDisplay\":1,\"maxNumberRefinementOptions\":7,\"propertyName\":\"PeopleInMedia\",\"type\":\"Text\",\"propertyID\":null,\"displayName\":null,\"description\":null,\"displayTemplate\":\"~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js\",\"refinerSpecString\":\"\",\"refinerSpecStringOverride\":\"\",\"useDefaultDateIntervals\":false,\"isInherited\":false},{\"sortBy\":0,\"sortOrder\":0,\"countDisplay\":1,\"maxNumberRefinementOptions\":100,\"propertyName\":\"MediaDuration\",\"type\":\"Integer\",\"displayTemplate\":\"~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js\",\"useDefaultDateIntervals\":false,\"refinerSpecString\":\"(discretize=manual/300/1200)\",\"refinerSpecStringOverride\":\"(discretize=manual/300/1200)\",\"propertyID\":null,\"displayName\":null,\"description\":null,\"isInherited\":false},{\"sortBy\":0,\"sortOrder\":0,\"countDisplay\":0,\"maxNumberRefinementOptions\":7,\"propertyName\":\"Created\",\"type\":\"DateTime\",\"displayTemplate\":\"~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_SliderBarGraph.js\",\"useDefaultDateIntervals\":true,\"propertyID\":null,\"displayName\":null,\"description\":null,\"refinerSpecString\":\"\",\"refinerSpecStringOverride\":\"\",\"isInherited\":false}]}";
					limitedWebPartManager.SaveChanges((WebPart)(object)refinementScriptWebPart);
					ULS.SendTraceTag(1905810u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PremiumSearchVerticalsFeatureReceiver UpgradeRefinementConfiguration: Successfully upgraded refinement configuration for video vertical page to {0}", "{\"refinerConfigurations\":[{\"sortBy\":0,\"sortOrder\":0,\"countDisplay\":1,\"maxNumberRefinementOptions\":7,\"propertyName\":\"PeopleInMedia\",\"type\":\"Text\",\"propertyID\":null,\"displayName\":null,\"description\":null,\"displayTemplate\":\"~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js\",\"refinerSpecString\":\"\",\"refinerSpecStringOverride\":\"\",\"useDefaultDateIntervals\":false,\"isInherited\":false},{\"sortBy\":0,\"sortOrder\":0,\"countDisplay\":1,\"maxNumberRefinementOptions\":100,\"propertyName\":\"MediaDuration\",\"type\":\"Integer\",\"displayTemplate\":\"~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js\",\"useDefaultDateIntervals\":false,\"refinerSpecString\":\"(discretize=manual/300/1200)\",\"refinerSpecStringOverride\":\"(discretize=manual/300/1200)\",\"propertyID\":null,\"displayName\":null,\"description\":null,\"isInherited\":false},{\"sortBy\":0,\"sortOrder\":0,\"countDisplay\":0,\"maxNumberRefinementOptions\":7,\"propertyName\":\"Created\",\"type\":\"DateTime\",\"displayTemplate\":\"~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_SliderBarGraph.js\",\"useDefaultDateIntervals\":true,\"propertyID\":null,\"displayName\":null,\"description\":null,\"refinerSpecString\":\"\",\"refinerSpecStringOverride\":\"\",\"isInherited\":false}]}");
					break;
				}
			}
		}
		finally
		{
			((IDisposable)limitedWebPartManager)?.Dispose();
		}
	}

	private static void UpgradeResultsWebPartConfiguration(SPWeb web)
	{
		ULS.SendTraceTag(2365337u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "ENTER PremiumSearchVerticalsFeatureReceiver UpgradeResultsWebPartConfiguration");
		PremiumSearchVerticalsUtility.PerformVideoResultsWebPageFileUpdateOperation(web, UpgradeResultsWebPartConfigurationCore, "UpgradeResultsWebPartConfiguration", "upgrade results webpart configuration");
		ULS.SendTraceTag(2365338u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "EXIT PremiumSearchVerticalsFeatureReceiver UpgradeResultsWebPartConfiguration");
	}

	private static void UpgradeResultsWebPartConfigurationCore(SPFile pageFile)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		SPLimitedWebPartManager limitedWebPartManager = pageFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
		try
		{
			foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
			{
				WebPart val = item;
				if (val is ResultScriptWebPart resultScriptWebPart)
				{
					resultScriptWebPart.ShowBestBets = true;
					resultScriptWebPart.ShowPersonalFavorites = false;
					resultScriptWebPart.ShowDefinitions = false;
					resultScriptWebPart.ShowDidYouMean = true;
					resultScriptWebPart.ShowAdvancedLink = false;
					resultScriptWebPart.ShowSortOptions = false;
					resultScriptWebPart.AvailableSorts = null;
					resultScriptWebPart.PreloadedItemTemplateIds = new string[1] { "~sitecollection/_catalogs/masterpage/Display Templates/System/Item_VideoVertical.js" };
					resultScriptWebPart.ResultsPerPage = 24;
					limitedWebPartManager.SaveChanges((WebPart)(object)resultScriptWebPart);
					string text = "ON: ShowBestBets, ShowDidYouMean; OFF: ShowPersonalFavorites, ShowDefinitions, ShowAdvancedLink, ShowSortOptions";
					ULS.SendTraceTag(2365339u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PremiumSearchVerticalsFeatureReceiver UpgradeResultsWebPartConfigurationCore: Successfully upgraded Results WebPart configuration for video vertical page to {0}", text);
					break;
				}
			}
		}
		finally
		{
			((IDisposable)limitedWebPartManager)?.Dispose();
		}
	}

	private static SPWeb GetWebFromFeatureReceiverProperties(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.Feature == null)
		{
			throw new ArgumentNullException("properties.Feature");
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new ArgumentNullException("properties.Feature.Parent");
		}
		if (val.Site == null)
		{
			throw new ArgumentNullException("properties.Feature.Parent.Site");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)val.Site.WebApplication)
		{
			throw new ArgumentNullException("properties.Feature.Parent.Site.WebApplication");
		}
		return val;
	}
}
