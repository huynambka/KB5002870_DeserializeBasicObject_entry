using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent;

public class SPClientSideComponentManifestReader : IClientSideComponentManifestReader
{
	private static readonly HashSet<string> SpMRestrictedManifests = new HashSet<string>(new string[18]
	{
		"D39AD2CB-84BD-48A0-9DAA-4AEA9F644CD4", "FEB89E5B-D4BA-4F56-A328-01558D50086B", "792278ab-c58a-4409-8985-850944ce9e1e", "5E945EA8-0E6C-4F52-B7C2-75AE618396E5", "E19CEF07-C1AD-42EA-A3D8-A536D6415476", "4BDFB4BE-6E39-4B1D-AF8B-ADDBD3A582FF", "8902CF6D-22E5-4615-B036-57C613B8DB6B", "6EE6FE3D-ED5F-4C42-B663-B1DF52A8AE3B", "E30FF702-E1A4-4E02-8C11-3CCE0139727A", "4998A468-3AE2-400E-AC8A-4F9688B4EA5D",
		"2A8B07F2-B38F-4DF0-8E8B-2CD2A8B8D32B", "80A36065-CAD6-4380-987D-369F14527BBD", "B3A690F0-BED6-4CCB-A186-ED70412FC35B", "102F1FC1-3369-4372-8E44-F27DD11A9377", "183FE9B6-A514-4FB6-A8EB-001C5A55159A", "2D844025-D409-4192-B71F-BD45A9A881D1", "D6F9B197-D660-41A9-B4F3-4B815CC42849", "141C7740-14CE-4CD4-BC96-93A5B8EF8E65"
	});

	private static readonly Guid ReturnDebugComponentManifests = new Guid("{BB05160B-3F11-46B9-9862-8BE67BD33C8C}");

	internal static readonly Guid GetComponentByVersionKillSwitch = new Guid("{F56C0090-DCC6-4F7E-AAEC-377AED877965}");

	private static readonly Guid PreloadComponentsKillSwitch = new Guid("{A87221DE-89A2-49F5-B39A-85ABBF03B4B7}");

	private static readonly Guid BlockSPMManifestsUnlessUserIsInFlight = new Guid("{0D8692A3-F783-4987-9E68-8EE0DF67871C}");

	internal static readonly Guid LogInfoAboutNotFoundComponents = new Guid("{38EA02FF-F302-440D-A639-1551475AB0F5}");

	private static readonly Guid ThirdPartyCacheReliabilityMonitorKillSwitch = new Guid("{DAAD08B4-C75B-4243-A6CB-1F91B64FED41}");

	[Obsolete("Use GetClientSideComponentQueryResultCollection directly instead")]
	public IEnumerable<SPClientSideComponentQueryResult> GetClientSideComponentQueryResultCollectionItems(Guid[] componentIds, SPWeb web)
	{
		SPClientSideComponentQueryResultCollection clientSideComponentQueryResultCollection = GetClientSideComponentQueryResultCollection(componentIds, web);
		return clientSideComponentQueryResultCollection.Items;
	}

	public SPClientSideComponentQueryResultCollection GetClientSideComponentQueryResultCollection(Guid[] componentIds, SPWeb web, IClientSideDevCookie devCookie = null)
	{
		if (!SPKillSwitch.IsActivated(GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
		{
			return GetClientSideComponentQueryResultCollection(componentIds.Select((Guid id) => new SPClientSideComponentIdentifier(id.ToString())), web, devCookie);
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetComponentManifests", TaggingUtilities.ReserveTag(18903937u), TaggingUtilities.ReserveTag(18903938u), TaggingUtilities.ReserveTag(18903939u), SPLogType.Diagnostic);
		ValidateInput(componentIds, web, sPReliabilityMonitor);
		try
		{
			SPClientSideComponentQueryResultCollection sPClientSideComponentQueryResultCollection = new SPClientSideComponentQueryResultCollection();
			SPClientSideComponentQueryResultCollection sPClientSideComponentQueryResultCollection2 = new SPClientSideComponentQueryResultCollection(componentIds);
			while (sPClientSideComponentQueryResultCollection2.Count > 0)
			{
				SPClientSideComponentQueryResultCollection sPClientSideComponentQueryResultCollection3 = FindComponents(sPClientSideComponentQueryResultCollection2, web, sPReliabilityMonitor, devCookie);
				sPClientSideComponentQueryResultCollection.Add(sPClientSideComponentQueryResultCollection3);
				sPClientSideComponentQueryResultCollection2 = GetNotFoundDependencies(sPClientSideComponentQueryResultCollection3, sPClientSideComponentQueryResultCollection);
			}
			sPReliabilityMonitor.Success();
			return sPClientSideComponentQueryResultCollection;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	internal static SPClientSideComponentQueryResultCollection GetClientSideComponentQueryResultCollection(IEnumerable<SPClientSideComponentIdentifier> ids, SPWeb web, IClientSideDevCookie devCookie = null)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetComponentManifests", TaggingUtilities.ReserveTag(25228818u), TaggingUtilities.ReserveTag(25228819u), TaggingUtilities.ReserveTag(25228820u), SPLogType.Diagnostic);
		ValidateInput(ids, web, sPReliabilityMonitor);
		try
		{
			SPClientSideComponentQueryResultCollection sPClientSideComponentQueryResultCollection = new SPClientSideComponentQueryResultCollection();
			SPClientSideComponentQueryResultCollection sPClientSideComponentQueryResultCollection2 = new SPClientSideComponentQueryResultCollection(ids);
			while (sPClientSideComponentQueryResultCollection2.Count > 0)
			{
				SPClientSideComponentQueryResultCollection sPClientSideComponentQueryResultCollection3 = FindComponents(sPClientSideComponentQueryResultCollection2, web, sPReliabilityMonitor, devCookie);
				sPClientSideComponentQueryResultCollection.Add(sPClientSideComponentQueryResultCollection3);
				sPClientSideComponentQueryResultCollection2 = GetNotFoundDependencies(sPClientSideComponentQueryResultCollection3, sPClientSideComponentQueryResultCollection);
			}
			sPReliabilityMonitor.Success();
			return sPClientSideComponentQueryResultCollection;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	private static SPClientSideComponentQueryResultCollection GetNotFoundDependencies(SPClientSideComponentQueryResultCollection componentsWithDependencies, SPClientSideComponentQueryResultCollection foundComponents)
	{
		SPClientSideComponentQueryResultCollection dependencies = new SPClientSideComponentQueryResultCollection();
		foreach (SPClientSideComponentQueryResult item in componentsWithDependencies.Items)
		{
			if (!ComponentHasScriptResources(item))
			{
				continue;
			}
			Dictionary<string, SPClientSideModuleConfig> scriptResources = item.ManifestObject.LoaderConfig.ScriptResources;
			foreach (SPClientSideModuleConfig value in scriptResources.Values)
			{
				if (value.Type != ModuleConfigType.Component)
				{
					continue;
				}
				if (string.IsNullOrEmpty(value.Id) || !Guid.TryParse(value.Id, out var result))
				{
					ULS.SendTraceTag(20500759u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestReader.GetNotFoundDependencies] Skipping resource without valid id. Component Id: '{0}', Resource Id: '{1}'.", new object[2] { item.Id, value.Id }));
				}
				else if (!SPKillSwitch.IsActivated(GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
				{
					if (string.IsNullOrEmpty(value.Version) || !Version.TryParse(value.Version, out var result2))
					{
						ULS.SendTraceTag(25228821u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestReader.GetNotFoundDependencies] Skipping resource without valid version. Component Id: '{0}', Resource Id: '{1}', Resource Version: '{2}'.", new object[3] { item.Id, value.Id, value.Version }));
					}
					else if (!foundComponents.ContainsComponent(result, result2))
					{
						dependencies.Add(result, result2);
					}
				}
				else if (!foundComponents.ContainsKey(result))
				{
					dependencies.Add(result);
				}
			}
			if (!SPKillSwitch.IsActivated(PreloadComponentsKillSwitch, "11/20/2017", "Support preloadComponents for all types"))
			{
				if (item.ManifestObject.PreloadComponents == null)
				{
					continue;
				}
				Array.ForEach(item.ManifestObject.PreloadComponents, delegate(Guid id)
				{
					if (!foundComponents.ContainsComponent(id))
					{
						dependencies.Add(id);
					}
				});
			}
			else
			{
				if (item.ComponentType != SPClientSideComponentType.Application || !(item.ManifestObject is SPClientSideApplicationManifest { PreloadComponents: not null } sPClientSideApplicationManifest))
				{
					continue;
				}
				Array.ForEach(sPClientSideApplicationManifest.PreloadComponents, delegate(Guid id)
				{
					if (!foundComponents.ContainsKey(id))
					{
						dependencies.Add(id);
					}
				});
			}
		}
		ULS.SendTraceTag(20500760u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestReader.GetNotFoundDependencies] Found the following dependencies : {0}", new object[1] { string.Join(",", dependencies.NotFoundComponents) }));
		return dependencies;
	}

	private static bool ComponentHasScriptResources(SPClientSideComponentQueryResult component)
	{
		if (component.ManifestObject == null)
		{
			ULS.SendTraceTag(20500761u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestReader.GetNotFoundDependencies] Component '{0}' doesn't have manifest. Skipping.", new object[1] { component.Id }));
			return false;
		}
		if (component.ManifestObject.LoaderConfig == null || component.ManifestObject.LoaderConfig.ScriptResources == null)
		{
			ULS.SendTraceTag(20500762u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestReader.GetNotFoundDependencies] Manifest for component '{0}' had bad loader config. Skipping.", new object[1] { component.Id }));
			return false;
		}
		return true;
	}

	private static SPClientSideComponentQueryResultCollection FindComponents(SPClientSideComponentQueryResultCollection queryResults, SPWeb web, SPReliabilityMonitor monitor, IClientSideDevCookie devCookie)
	{
		try
		{
			int count = queryResults.Count;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			using (new SPMonitoredScope("First party client side component retrieval", TraceSeverity.Medium))
			{
				SPClientSideDevCookieDebugComponentProvider sPClientSideDevCookieDebugComponentProvider = new SPClientSideDevCookieDebugComponentProvider(devCookie);
				if (!sPClientSideDevCookieDebugComponentProvider.ShouldLoadManifest)
				{
					num2 = (SPKillSwitch.IsActivated(GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version") ? SPClientSideFirstPartyComponentProvider.GetNotFoundComponents(queryResults) : SPClientSideFirstPartyComponentProvider.GetNotFoundQueryResults(queryResults));
				}
				else
				{
					num = (SPKillSwitch.IsActivated(GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version") ? sPClientSideDevCookieDebugComponentProvider.GetNotFoundComponents(queryResults) : sPClientSideDevCookieDebugComponentProvider.GetNotFoundQueryResults(queryResults));
					if (!sPClientSideDevCookieDebugComponentProvider.ShouldLoadManifest || sPClientSideDevCookieDebugComponentProvider.IsLoadingSpecifiedComponents)
					{
						num2 = (SPKillSwitch.IsActivated(GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version") ? SPClientSideFirstPartyComponentProvider.GetNotFoundComponents(queryResults) : SPClientSideFirstPartyComponentProvider.GetNotFoundQueryResults(queryResults));
					}
				}
			}
			ULS.SendTraceTag(18974745u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestReader.FindComponents] Following components were not found in first party provider : {0}", new object[1] { string.Join(",", queryResults.NotFoundComponents) }));
			bool hasNotFoundComponents = queryResults.HasNotFoundComponents;
			if (hasNotFoundComponents && SPClientWebPartComponentProvider.HasClientWebParts(queryResults))
			{
				SPClientWebPartComponentProvider sPClientWebPartComponentProvider = new SPClientWebPartComponentProvider(web);
				using (new SPMonitoredScope("Client web part component retrieval", TraceSeverity.Medium))
				{
					num3 = sPClientWebPartComponentProvider.GetNotFoundComponents(queryResults);
				}
				hasNotFoundComponents = queryResults.HasNotFoundComponents;
			}
			if (hasNotFoundComponents)
			{
				using (new SPMonitoredScope("Third party cached client side component retrieval", TraceSeverity.Medium))
				{
					num6 = SPClientSideCachedThirdPartyComponentProvider.GetNotFoundComponents(queryResults, web.Site.SiteSubscription, web.Site.ID);
				}
				hasNotFoundComponents = queryResults.HasNotFoundComponents;
			}
			if (hasNotFoundComponents)
			{
				if (!SPKillSwitch.IsActivated(LogInfoAboutNotFoundComponents, "2/21/2018", "Log not found component id info"))
				{
					ULS.SendTraceTag(36292381u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Not found components: {0}", string.Join(",", queryResults.NotFoundComponents));
				}
				if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog"))
				{
					SPSiteCollectionAppCatalogProvider sPSiteCollectionAppCatalogProvider = new SPSiteCollectionAppCatalogProvider(web);
					using (new SPMonitoredScope("Third party site collection client side component retrieval", TraceSeverity.Medium))
					{
						num4 = sPSiteCollectionAppCatalogProvider.GetNotFoundComponents(queryResults);
					}
					hasNotFoundComponents = queryResults.HasNotFoundComponents;
				}
			}
			if (hasNotFoundComponents)
			{
				SPTenantAppCatalogProvider sPTenantAppCatalogProvider = new SPTenantAppCatalogProvider(web);
				using (new SPMonitoredScope("Third party tenant client side component retrieval", TraceSeverity.Medium))
				{
					num5 = sPTenantAppCatalogProvider.GetNotFoundComponents(queryResults);
				}
			}
			if (!SPKillSwitch.IsActivated(LogInfoAboutNotFoundComponents, "2/21/2018", "Log not found component id info"))
			{
				ULS.SendTraceTag(36292382u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FirstPartyManifests found: {0}, ClientWebPartManifests found: {1}, ClientWebPartManifests found: {2}, ThirdPartyTenantManifests found: {3}, ThirdPartySiteCollectionManifests found: {4}", num2, num3, num6, num5, num4);
				if (queryResults.HasNotFoundComponents)
				{
					ULS.SendTraceTag(36292383u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Not found components: {0}", string.Join(",", queryResults.NotFoundComponents));
				}
				if (!SPKillSwitch.IsActivated(ThirdPartyCacheReliabilityMonitorKillSwitch, "3/23/2018", "Log not found component id info") && (num6 > 0 || num4 > 0 || num5 > 0))
				{
					using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Third Party Cache Reliability", TaggingUtilities.ReserveTag(36709850u), TaggingUtilities.ReserveTag(36709851u), TaggingUtilities.ReserveTag(36709852u), SPLogType.Diagnostic);
					if (num5 > 0 || num4 > 0)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36709853u), "Cache miss");
					}
					else
					{
						sPReliabilityMonitor.Success();
					}
				}
			}
			SPUserEngagement.WriteLog("ComponentFoundManifests", new Dictionary<string, object>
			{
				{ "TotalManifests", count },
				{ "FirstPartyManifests", num2 },
				{ "ClientWebPartManifests", num3 },
				{ "CachedThirdPartyManifests", num6 },
				{ "ThirdPartyTenantManifests", num5 },
				{ "ThirdPartySiteCollectionManifests", num4 },
				{ "DevCookieDebugManifests", num }
			});
			if (num2 + num3 + num6 + num5 + num4 + num < count)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestReader.FindComponents] Following components were not found in first and third party providers : {0}", new object[1] { string.Join(",", queryResults.NotFoundComponents) });
				ULS.SendTraceTag(19673375u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903942u), text, new Dictionary<string, object> { { "componentIds:", queryResults.NotFoundComponents } });
			}
			else if (num2 + num3 + num5 + num4 + num > count)
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18903943u), "Found more manifests than required");
			}
			else
			{
				monitor.Success();
			}
			FilterUnauthorizedManifests(queryResults.Items, web, includePreviouslySetSkipFeatureDeploymentManifests: true);
			return queryResults;
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex);
			throw;
		}
	}

	private static void ValidateInput(Guid[] componentIds, SPWeb web, SPReliabilityMonitor monitor)
	{
		if (componentIds == null)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903940u), "componentIds is null.");
			throw new ArgumentNullException("componentIds");
		}
		if (componentIds.Length == 0)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903941u), "componentIds is empty.");
			throw new ArgumentException("componentIds is empty.");
		}
		if (web == null)
		{
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19273869u), "web is null.");
			throw new ArgumentNullException("web");
		}
	}

	private static void ValidateInput(IEnumerable<SPClientSideComponentIdentifier> ids, SPWeb web, SPReliabilityMonitor monitor)
	{
		if (ids == null)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(25228822u), "ids is null.");
			throw new ArgumentNullException("ids");
		}
		if (ids.FirstOrDefault() == null)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(25228823u), "ids is empty.");
			throw new ArgumentException("ids is empty.");
		}
		if (web == null)
		{
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25228824u), "web is null.");
			throw new ArgumentNullException("web");
		}
	}

	private static void FilterUnauthorizedManifests(IEnumerable<SPClientSideComponentQueryResult> manifests, SPWeb web, bool includePreviouslySetSkipFeatureDeploymentManifests)
	{
		bool flag = SPUtility.IsNoScriptEnabled(web.Site);
		foreach (SPClientSideComponentQueryResult manifest in manifests)
		{
			if (manifest.Status != SPClientSideQueryStatus.Success)
			{
				continue;
			}
			if (flag && !manifest.ReturnIfCustomScriptDisabled)
			{
				manifest.Status = SPClientSideQueryStatus.ErrorCustomScriptDisabled;
				manifest.Manifest = string.Empty;
				SPUserEngagement.WriteLog("ComponentUnauthorizedNoScriptEnabled", new Dictionary<string, object> { { "ComponentId", manifest.Id } });
				ULS.SendTraceTag(19752832u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Manifest {0} disabled due to no script", new object[1] { manifest.Id }));
			}
			else if (manifest.FeatureId != Guid.Empty)
			{
				if ((SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature") || (!manifest.SkipFeatureDeployment && (!includePreviouslySetSkipFeatureDeploymentManifests || !manifest.PreviouslySetSkipFeatureDeployment))) && web.Features[manifest.FeatureId] == null)
				{
					manifest.Status = SPClientSideQueryStatus.ErrorFeatureNotEnabled;
					manifest.Manifest = string.Empty;
					SPUserEngagement.WriteLog("ComponentUnauthorizedFeatureDisabled", new Dictionary<string, object>
					{
						{ "ComponentId", manifest.Id },
						{ "FeatureId", manifest.FeatureId }
					});
					ULS.SendTraceTag(19673376u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Manifest {0} not returned because feature {1} not enabled", new object[2] { manifest.Id, manifest.FeatureId }));
				}
			}
			else if (!SPKillSwitch.IsActivated(BlockSPMManifestsUnlessUserIsInFlight, "01/11/2018", "Block manifests for sp-spm (and related components) unless you're in the SPMREnabled flight") && SpMRestrictedManifests.Contains(manifest.Id.ToUpper()) && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPMREnabled))
			{
				manifest.Status = SPClientSideQueryStatus.ErrorNotFound;
				manifest.Manifest = string.Empty;
				ULS.SendTraceTag(34936459u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Manifest {0} removed due to SPM flight restriction", new object[1] { manifest.Id }));
			}
		}
	}

	public SPClientSideComponentQueryResult GetClientSideComponentQueryResult(Guid componentId, IClientSideDevCookie devCookie = null)
	{
		Guid[] componentIds = new Guid[1] { componentId };
		SPClientSideComponentQueryResultCollection clientSideComponentQueryResultCollection = GetClientSideComponentQueryResultCollection(componentIds, SPContext.Current.Web, devCookie);
		SPClientSideComponentQueryResult result = null;
		if (!clientSideComponentQueryResultCollection.TryGetValue(componentId, out result))
		{
			throw new InvalidOperationException("Client Side Component Manifests list does not contain manifest for guid " + componentId);
		}
		return result;
	}

	[Obsolete("Replaced by DevCookieEnhancementsKillSwitch")]
	internal static string GetClientSideComponentManifestJsonByBuildId(string buildId)
	{
		if (string.IsNullOrEmpty(buildId))
		{
			throw new ArgumentNullException("buildId");
		}
		return SPClientSideFirstPartyComponentProvider.GetManifestJsonById(buildId);
	}

	public IList<SPClientSideComponentQueryResult> GetClientSideWebParts(SPWeb web, bool includeErrors, bool excludeAppParts = false, bool loadFirstPartyWebParts = true)
	{
		List<SPClientSideComponentQueryResult> list = new List<SPClientSideComponentQueryResult>();
		if (loadFirstPartyWebParts)
		{
			IEnumerable<SPClientSideWebPartComponent> enabledWebparts = SPClientSideFirstPartyComponentProvider.GetEnabledWebparts(SPContext.Current);
			Guid[] array = enabledWebparts.Select((SPClientSideWebPartComponent webpart) => webpart.ClientSideWebPartId).ToArray();
			SPClientSideComponentQueryResultCollection sPClientSideComponentQueryResultCollection = new SPClientSideComponentQueryResultCollection(array);
			using (new SPMonitoredScope("First party client side component retrieval", TraceSeverity.Medium))
			{
				int num = 0;
				SPClientSideDevCookieDebugComponentProvider sPClientSideDevCookieDebugComponentProvider = new SPClientSideDevCookieDebugComponentProvider();
				if (!SPKillSwitch.IsActivated(ReturnDebugComponentManifests, "10/04/2017", "Return debug manifests with the dev cookie"))
				{
					num = (SPKillSwitch.IsActivated(GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version") ? sPClientSideDevCookieDebugComponentProvider.GetNotFoundComponents(sPClientSideComponentQueryResultCollection) : sPClientSideDevCookieDebugComponentProvider.GetNotFoundQueryResults(sPClientSideComponentQueryResultCollection));
				}
				int num2 = (SPKillSwitch.IsActivated(GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version") ? SPClientSideFirstPartyComponentProvider.GetNotFoundComponents(sPClientSideComponentQueryResultCollection) : SPClientSideFirstPartyComponentProvider.GetNotFoundQueryResults(sPClientSideComponentQueryResultCollection));
				if (num2 + num != array.Length)
				{
					ULS.SendTraceTag(20248321u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Expected number of manifests = {0}. Actual number of manifests loaded = {1}, Missing manifest for GUIDs : {2}", new object[3]
					{
						array.Length,
						num2,
						string.Join(",", sPClientSideComponentQueryResultCollection.NotFoundComponents)
					}));
				}
				list.AddRange(sPClientSideComponentQueryResultCollection.Items);
			}
		}
		if (!excludeAppParts)
		{
			SPClientWebPartComponentProvider sPClientWebPartComponentProvider = new SPClientWebPartComponentProvider(web);
			if (sPClientWebPartComponentProvider.HasComponents())
			{
				ULS.SendTraceTag(20248322u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ClientWebParts found in web. Adding to activated web parts");
				list.Add(sPClientWebPartComponentProvider.GetQueryResult());
			}
		}
		IEnumerable<SPClientSideComponentQueryResult> enumerable = null;
		SPSiteCollectionAppCatalogProvider sPSiteCollectionAppCatalogProvider = new SPSiteCollectionAppCatalogProvider(web);
		IEnumerable<SPClientSideComponentQueryResult> components = sPSiteCollectionAppCatalogProvider.GetComponents(SPClientSideComponentType.WebPart);
		HashSet<string> hashSet = new HashSet<string>();
		foreach (SPClientSideComponentQueryResult item in components)
		{
			if (!string.IsNullOrEmpty(item.Id))
			{
				list.Add(item);
				hashSet.Add(item.Id.ToLower());
			}
			else
			{
				ULS.SendTraceTag(20726237u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Client side component query result id is null or empty");
			}
		}
		SPTenantAppCatalogProvider sPTenantAppCatalogProvider = new SPTenantAppCatalogProvider(web);
		enumerable = sPTenantAppCatalogProvider.GetComponents(SPClientSideComponentType.WebPart);
		foreach (SPClientSideComponentQueryResult item2 in enumerable)
		{
			if (string.IsNullOrEmpty(item2.Id))
			{
				ULS.SendTraceTag(20726238u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Client side component query result id is null or empty");
			}
			else if (!hashSet.Contains(item2.Id.ToLower()))
			{
				list.Add(item2);
			}
			else
			{
				ULS.SendTraceTag(20726239u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Client side component {0} is in both tenant and site collection Corporate Catalogs");
			}
		}
		FilterUnauthorizedManifests(list, web, includePreviouslySetSkipFeatureDeploymentManifests: false);
		if (!SPClientSideWebPartCapabilityCollection.IsCapabilityModelKillSwitchActivated())
		{
			SPClientSideComponentCapabilityManager sPClientSideComponentCapabilityManager = new SPClientSideComponentCapabilityManager(SPContext.Current);
			list = sPClientSideComponentCapabilityManager.FilterComponents(list).ToList();
		}
		if (!includeErrors)
		{
			list = list.Where((SPClientSideComponentQueryResult qr) => qr.Status == SPClientSideQueryStatus.Success).ToList();
		}
		SPClientSideComponentQueryResultCollection sPClientSideComponentQueryResultCollection2 = new SPClientSideComponentQueryResultCollection();
		sPClientSideComponentQueryResultCollection2.Add(list);
		SPClientSideComponentQueryResultCollection notFoundDependencies = GetNotFoundDependencies(sPClientSideComponentQueryResultCollection2, sPClientSideComponentQueryResultCollection2);
		if (notFoundDependencies.Count > 0)
		{
			notFoundDependencies = GetClientSideComponentQueryResultCollection(notFoundDependencies.Items.Select((SPClientSideComponentQueryResult qr) => qr.IdGuid).ToArray(), web);
			list.AddRange(notFoundDependencies.Items.Where((SPClientSideComponentQueryResult qr) => includeErrors || qr.Status == SPClientSideQueryStatus.Success));
		}
		return list;
	}
}
