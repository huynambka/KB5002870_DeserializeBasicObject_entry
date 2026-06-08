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

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001081 RID: 4225
	public class SPClientSideComponentManifestReader : IClientSideComponentManifestReader
	{
		// Token: 0x0600AADE RID: 43742 RVA: 0x0044AE18 File Offset: 0x00449018
		[Obsolete("Use GetClientSideComponentQueryResultCollection directly instead")]
		public IEnumerable<SPClientSideComponentQueryResult> GetClientSideComponentQueryResultCollectionItems(Guid[] componentIds, SPWeb web)
		{
			SPClientSideComponentQueryResultCollection clientSideComponentQueryResultCollection = this.GetClientSideComponentQueryResultCollection(componentIds, web, null);
			return clientSideComponentQueryResultCollection.Items;
		}

		// Token: 0x0600AADF RID: 43743 RVA: 0x0044AE4C File Offset: 0x0044904C
		public SPClientSideComponentQueryResultCollection GetClientSideComponentQueryResultCollection(Guid[] componentIds, SPWeb web, IClientSideDevCookie devCookie = null)
		{
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				return SPClientSideComponentManifestReader.GetClientSideComponentQueryResultCollection(componentIds.Select<Guid, SPClientSideComponentIdentifier>((Guid id) => new SPClientSideComponentIdentifier(id.ToString(), null)), web, devCookie);
			}
			SPClientSideComponentQueryResultCollection spclientSideComponentQueryResultCollection4;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetComponentManifests", TaggingUtilities.ReserveTag(18903937U), TaggingUtilities.ReserveTag(18903938U), TaggingUtilities.ReserveTag(18903939U), SPLogType.Diagnostic, null))
			{
				SPClientSideComponentManifestReader.ValidateInput(componentIds, web, spreliabilityMonitor);
				try
				{
					SPClientSideComponentQueryResultCollection spclientSideComponentQueryResultCollection = new SPClientSideComponentQueryResultCollection();
					SPClientSideComponentQueryResultCollection spclientSideComponentQueryResultCollection2 = new SPClientSideComponentQueryResultCollection(componentIds);
					while (spclientSideComponentQueryResultCollection2.Count > 0)
					{
						SPClientSideComponentQueryResultCollection spclientSideComponentQueryResultCollection3 = SPClientSideComponentManifestReader.FindComponents(spclientSideComponentQueryResultCollection2, web, spreliabilityMonitor, devCookie);
						spclientSideComponentQueryResultCollection.Add(spclientSideComponentQueryResultCollection3);
						spclientSideComponentQueryResultCollection2 = SPClientSideComponentManifestReader.GetNotFoundDependencies(spclientSideComponentQueryResultCollection3, spclientSideComponentQueryResultCollection);
					}
					spreliabilityMonitor.Success(null);
					spclientSideComponentQueryResultCollection4 = spclientSideComponentQueryResultCollection;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return spclientSideComponentQueryResultCollection4;
		}

		// Token: 0x0600AAE0 RID: 43744 RVA: 0x0044AF40 File Offset: 0x00449140
		internal static SPClientSideComponentQueryResultCollection GetClientSideComponentQueryResultCollection(IEnumerable<SPClientSideComponentIdentifier> ids, SPWeb web, IClientSideDevCookie devCookie = null)
		{
			SPClientSideComponentQueryResultCollection spclientSideComponentQueryResultCollection4;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetComponentManifests", TaggingUtilities.ReserveTag(25228818U), TaggingUtilities.ReserveTag(25228819U), TaggingUtilities.ReserveTag(25228820U), SPLogType.Diagnostic, null))
			{
				SPClientSideComponentManifestReader.ValidateInput(ids, web, spreliabilityMonitor);
				try
				{
					SPClientSideComponentQueryResultCollection spclientSideComponentQueryResultCollection = new SPClientSideComponentQueryResultCollection();
					SPClientSideComponentQueryResultCollection spclientSideComponentQueryResultCollection2 = new SPClientSideComponentQueryResultCollection(ids);
					while (spclientSideComponentQueryResultCollection2.Count > 0)
					{
						SPClientSideComponentQueryResultCollection spclientSideComponentQueryResultCollection3 = SPClientSideComponentManifestReader.FindComponents(spclientSideComponentQueryResultCollection2, web, spreliabilityMonitor, devCookie);
						spclientSideComponentQueryResultCollection.Add(spclientSideComponentQueryResultCollection3);
						spclientSideComponentQueryResultCollection2 = SPClientSideComponentManifestReader.GetNotFoundDependencies(spclientSideComponentQueryResultCollection3, spclientSideComponentQueryResultCollection);
					}
					spreliabilityMonitor.Success(null);
					spclientSideComponentQueryResultCollection4 = spclientSideComponentQueryResultCollection;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return spclientSideComponentQueryResultCollection4;
		}

		// Token: 0x0600AAE1 RID: 43745 RVA: 0x0044B038 File Offset: 0x00449238
		private static SPClientSideComponentQueryResultCollection GetNotFoundDependencies(SPClientSideComponentQueryResultCollection componentsWithDependencies, SPClientSideComponentQueryResultCollection foundComponents)
		{
			SPClientSideComponentQueryResultCollection dependencies = new SPClientSideComponentQueryResultCollection();
			foreach (SPClientSideComponentQueryResult spclientSideComponentQueryResult in componentsWithDependencies.Items)
			{
				if (SPClientSideComponentManifestReader.ComponentHasScriptResources(spclientSideComponentQueryResult))
				{
					Dictionary<string, SPClientSideModuleConfig> scriptResources = spclientSideComponentQueryResult.ManifestObject.LoaderConfig.ScriptResources;
					foreach (SPClientSideModuleConfig spclientSideModuleConfig in scriptResources.Values)
					{
						if (spclientSideModuleConfig.Type == ModuleConfigType.Component)
						{
							Guid guid;
							if (string.IsNullOrEmpty(spclientSideModuleConfig.Id) || !Guid.TryParse(spclientSideModuleConfig.Id, out guid))
							{
								ULS.SendTraceTag(20500759U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestReader.GetNotFoundDependencies] Skipping resource without valid id. Component Id: '{0}', Resource Id: '{1}'.", new object[] { spclientSideComponentQueryResult.Id, spclientSideModuleConfig.Id }));
							}
							else if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
							{
								Version version;
								if (string.IsNullOrEmpty(spclientSideModuleConfig.Version) || !Version.TryParse(spclientSideModuleConfig.Version, out version))
								{
									ULS.SendTraceTag(25228821U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestReader.GetNotFoundDependencies] Skipping resource without valid version. Component Id: '{0}', Resource Id: '{1}', Resource Version: '{2}'.", new object[] { spclientSideComponentQueryResult.Id, spclientSideModuleConfig.Id, spclientSideModuleConfig.Version }));
								}
								else if (!foundComponents.ContainsComponent(guid, version))
								{
									dependencies.Add(guid, version);
								}
							}
							else if (!foundComponents.ContainsKey(guid))
							{
								dependencies.Add(guid, null);
							}
						}
					}
					if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.PreloadComponentsKillSwitch, "11/20/2017", "Support preloadComponents for all types"))
					{
						if (spclientSideComponentQueryResult.ManifestObject.PreloadComponents != null)
						{
							Array.ForEach<Guid>(spclientSideComponentQueryResult.ManifestObject.PreloadComponents, delegate(Guid id)
							{
								if (!foundComponents.ContainsComponent(id, null))
								{
									dependencies.Add(id, null);
								}
							});
						}
					}
					else if (spclientSideComponentQueryResult.ComponentType == SPClientSideComponentType.Application)
					{
						SPClientSideApplicationManifest spclientSideApplicationManifest = spclientSideComponentQueryResult.ManifestObject as SPClientSideApplicationManifest;
						if (spclientSideApplicationManifest != null && spclientSideApplicationManifest.PreloadComponents != null)
						{
							Array.ForEach<Guid>(spclientSideApplicationManifest.PreloadComponents, delegate(Guid id)
							{
								if (!foundComponents.ContainsKey(id))
								{
									dependencies.Add(id, null);
								}
							});
						}
					}
				}
			}
			ULS.SendTraceTag(20500760U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestReader.GetNotFoundDependencies] Found the following dependencies : {0}", new object[] { string.Join<Guid>(",", dependencies.NotFoundComponents) }));
			return dependencies;
		}

		// Token: 0x0600AAE2 RID: 43746 RVA: 0x0044B324 File Offset: 0x00449524
		private static bool ComponentHasScriptResources(SPClientSideComponentQueryResult component)
		{
			if (component.ManifestObject == null)
			{
				ULS.SendTraceTag(20500761U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestReader.GetNotFoundDependencies] Component '{0}' doesn't have manifest. Skipping.", new object[] { component.Id }));
				return false;
			}
			if (component.ManifestObject.LoaderConfig == null || component.ManifestObject.LoaderConfig.ScriptResources == null)
			{
				ULS.SendTraceTag(20500762U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestReader.GetNotFoundDependencies] Manifest for component '{0}' had bad loader config. Skipping.", new object[] { component.Id }));
				return false;
			}
			return true;
		}

		// Token: 0x0600AAE3 RID: 43747 RVA: 0x0044B3C0 File Offset: 0x004495C0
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
				using (new SPMonitoredScope("First party client side component retrieval", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
				{
					SPClientSideDevCookieDebugComponentProvider spclientSideDevCookieDebugComponentProvider = new SPClientSideDevCookieDebugComponentProvider(devCookie);
					if (spclientSideDevCookieDebugComponentProvider.ShouldLoadManifest)
					{
						if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
						{
							num = spclientSideDevCookieDebugComponentProvider.GetNotFoundQueryResults(queryResults);
						}
						else
						{
							num = spclientSideDevCookieDebugComponentProvider.GetNotFoundComponents(queryResults);
						}
						if (!spclientSideDevCookieDebugComponentProvider.ShouldLoadManifest || spclientSideDevCookieDebugComponentProvider.IsLoadingSpecifiedComponents)
						{
							if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
							{
								num2 = SPClientSideFirstPartyComponentProvider.GetNotFoundQueryResults(queryResults);
							}
							else
							{
								num2 = SPClientSideFirstPartyComponentProvider.GetNotFoundComponents(queryResults);
							}
						}
					}
					else if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
					{
						num2 = SPClientSideFirstPartyComponentProvider.GetNotFoundQueryResults(queryResults);
					}
					else
					{
						num2 = SPClientSideFirstPartyComponentProvider.GetNotFoundComponents(queryResults);
					}
				}
				ULS.SendTraceTag(18974745U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestReader.FindComponents] Following components were not found in first party provider : {0}", new object[] { string.Join<Guid>(",", queryResults.NotFoundComponents) }));
				bool flag = queryResults.HasNotFoundComponents;
				if (flag && SPClientWebPartComponentProvider.HasClientWebParts(queryResults))
				{
					SPClientWebPartComponentProvider spclientWebPartComponentProvider = new SPClientWebPartComponentProvider(web);
					using (new SPMonitoredScope("Client web part component retrieval", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
					{
						num3 = spclientWebPartComponentProvider.GetNotFoundComponents(queryResults);
					}
					flag = queryResults.HasNotFoundComponents;
				}
				if (flag)
				{
					using (new SPMonitoredScope("Third party cached client side component retrieval", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
					{
						num6 = SPClientSideCachedThirdPartyComponentProvider.GetNotFoundComponents(queryResults, web.Site.SiteSubscription, web.Site.ID);
					}
					flag = queryResults.HasNotFoundComponents;
				}
				if (flag)
				{
					if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.LogInfoAboutNotFoundComponents, "2/21/2018", "Log not found component id info"))
					{
						ULS.SendTraceTag(36292381U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Not found components: {0}", new object[] { string.Join<Guid>(",", queryResults.NotFoundComponents) });
					}
					if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog"))
					{
						SPSiteCollectionAppCatalogProvider spsiteCollectionAppCatalogProvider = new SPSiteCollectionAppCatalogProvider(web);
						using (new SPMonitoredScope("Third party site collection client side component retrieval", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
						{
							num4 = spsiteCollectionAppCatalogProvider.GetNotFoundComponents(queryResults);
						}
						flag = queryResults.HasNotFoundComponents;
					}
				}
				if (flag)
				{
					SPTenantAppCatalogProvider sptenantAppCatalogProvider = new SPTenantAppCatalogProvider(web);
					using (new SPMonitoredScope("Third party tenant client side component retrieval", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
					{
						num5 = sptenantAppCatalogProvider.GetNotFoundComponents(queryResults);
					}
				}
				if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.LogInfoAboutNotFoundComponents, "2/21/2018", "Log not found component id info"))
				{
					ULS.SendTraceTag(36292382U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FirstPartyManifests found: {0}, ClientWebPartManifests found: {1}, ClientWebPartManifests found: {2}, ThirdPartyTenantManifests found: {3}, ThirdPartySiteCollectionManifests found: {4}", new object[] { num2, num3, num6, num5, num4 });
					if (queryResults.HasNotFoundComponents)
					{
						ULS.SendTraceTag(36292383U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Not found components: {0}", new object[] { string.Join<Guid>(",", queryResults.NotFoundComponents) });
					}
					if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.ThirdPartyCacheReliabilityMonitorKillSwitch, "3/23/2018", "Log not found component id info") && (num6 > 0 || num4 > 0 || num5 > 0))
					{
						using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("Third Party Cache Reliability", TaggingUtilities.ReserveTag(36709850U), TaggingUtilities.ReserveTag(36709851U), TaggingUtilities.ReserveTag(36709852U), SPLogType.Diagnostic, null))
						{
							if (num5 > 0 || num4 > 0)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36709853U), "Cache miss", null);
							}
							else
							{
								spreliabilityMonitor.Success(null);
							}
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
					string text = string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestReader.FindComponents] Following components were not found in first and third party providers : {0}", new object[] { string.Join<Guid>(",", queryResults.NotFoundComponents) });
					ULS.SendTraceTag(19673375U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
					monitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903942U), text, new Dictionary<string, object> { { "componentIds:", queryResults.NotFoundComponents } });
				}
				else if (num2 + num3 + num5 + num4 + num > count)
				{
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18903943U), "Found more manifests than required", null);
				}
				else
				{
					monitor.Success(null);
				}
				SPClientSideComponentManifestReader.FilterUnauthorizedManifests(queryResults.Items, web, true);
			}
			catch (Exception ex)
			{
				monitor.UnexpectedFailure(ex, null);
				throw;
			}
			return queryResults;
		}

		// Token: 0x0600AAE4 RID: 43748 RVA: 0x0044B998 File Offset: 0x00449B98
		private static void ValidateInput(Guid[] componentIds, SPWeb web, SPReliabilityMonitor monitor)
		{
			if (componentIds == null)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903940U), "componentIds is null.", null);
				throw new ArgumentNullException("componentIds");
			}
			if (componentIds.Length == 0)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903941U), "componentIds is empty.", null);
				throw new ArgumentException("componentIds is empty.");
			}
			if (web == null)
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19273869U), "web is null.", null);
				throw new ArgumentNullException("web");
			}
		}

		// Token: 0x0600AAE5 RID: 43749 RVA: 0x0044BA14 File Offset: 0x00449C14
		private static void ValidateInput(IEnumerable<SPClientSideComponentIdentifier> ids, SPWeb web, SPReliabilityMonitor monitor)
		{
			if (ids == null)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(25228822U), "ids is null.", null);
				throw new ArgumentNullException("ids");
			}
			if (ids.FirstOrDefault<SPClientSideComponentIdentifier>() == null)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(25228823U), "ids is empty.", null);
				throw new ArgumentException("ids is empty.");
			}
			if (web == null)
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25228824U), "web is null.", null);
				throw new ArgumentNullException("web");
			}
		}

		// Token: 0x0600AAE6 RID: 43750 RVA: 0x0044BA94 File Offset: 0x00449C94
		private static void FilterUnauthorizedManifests(IEnumerable<SPClientSideComponentQueryResult> manifests, SPWeb web, bool includePreviouslySetSkipFeatureDeploymentManifests)
		{
			bool flag = SPUtility.IsNoScriptEnabled(web.Site);
			foreach (SPClientSideComponentQueryResult spclientSideComponentQueryResult in manifests)
			{
				if (spclientSideComponentQueryResult.Status == SPClientSideQueryStatus.Success)
				{
					if (flag && !spclientSideComponentQueryResult.ReturnIfCustomScriptDisabled)
					{
						spclientSideComponentQueryResult.Status = SPClientSideQueryStatus.ErrorCustomScriptDisabled;
						spclientSideComponentQueryResult.Manifest = string.Empty;
						SPUserEngagement.WriteLog("ComponentUnauthorizedNoScriptEnabled", new Dictionary<string, object> { { "ComponentId", spclientSideComponentQueryResult.Id } });
						ULS.SendTraceTag(19752832U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Manifest {0} disabled due to no script", new object[] { spclientSideComponentQueryResult.Id }));
					}
					else if (spclientSideComponentQueryResult.FeatureId != Guid.Empty)
					{
						if ((SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature") || (!spclientSideComponentQueryResult.SkipFeatureDeployment && (!includePreviouslySetSkipFeatureDeploymentManifests || !spclientSideComponentQueryResult.PreviouslySetSkipFeatureDeployment))) && web.Features[spclientSideComponentQueryResult.FeatureId] == null)
						{
							spclientSideComponentQueryResult.Status = SPClientSideQueryStatus.ErrorFeatureNotEnabled;
							spclientSideComponentQueryResult.Manifest = string.Empty;
							SPUserEngagement.WriteLog("ComponentUnauthorizedFeatureDisabled", new Dictionary<string, object>
							{
								{ "ComponentId", spclientSideComponentQueryResult.Id },
								{ "FeatureId", spclientSideComponentQueryResult.FeatureId }
							});
							ULS.SendTraceTag(19673376U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Manifest {0} not returned because feature {1} not enabled", new object[] { spclientSideComponentQueryResult.Id, spclientSideComponentQueryResult.FeatureId }));
						}
					}
					else if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.BlockSPMManifestsUnlessUserIsInFlight, "01/11/2018", "Block manifests for sp-spm (and related components) unless you're in the SPMREnabled flight") && SPClientSideComponentManifestReader.SpMRestrictedManifests.Contains(spclientSideComponentQueryResult.Id.ToUpper()) && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPMREnabled))
					{
						spclientSideComponentQueryResult.Status = SPClientSideQueryStatus.ErrorNotFound;
						spclientSideComponentQueryResult.Manifest = string.Empty;
						ULS.SendTraceTag(34936459U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Manifest {0} removed due to SPM flight restriction", new object[] { spclientSideComponentQueryResult.Id }));
					}
				}
			}
		}

		// Token: 0x0600AAE7 RID: 43751 RVA: 0x0044BCEC File Offset: 0x00449EEC
		public SPClientSideComponentQueryResult GetClientSideComponentQueryResult(Guid componentId, IClientSideDevCookie devCookie = null)
		{
			Guid[] array = new Guid[] { componentId };
			SPClientSideComponentQueryResultCollection clientSideComponentQueryResultCollection = this.GetClientSideComponentQueryResultCollection(array, SPContext.Current.Web, devCookie);
			SPClientSideComponentQueryResult spclientSideComponentQueryResult = null;
			if (!clientSideComponentQueryResultCollection.TryGetValue(componentId, out spclientSideComponentQueryResult))
			{
				throw new InvalidOperationException("Client Side Component Manifests list does not contain manifest for guid " + componentId);
			}
			return spclientSideComponentQueryResult;
		}

		// Token: 0x0600AAE8 RID: 43752 RVA: 0x0044BD46 File Offset: 0x00449F46
		[Obsolete("Replaced by DevCookieEnhancementsKillSwitch")]
		internal static string GetClientSideComponentManifestJsonByBuildId(string buildId)
		{
			if (string.IsNullOrEmpty(buildId))
			{
				throw new ArgumentNullException("buildId");
			}
			return SPClientSideFirstPartyComponentProvider.GetManifestJsonById(buildId);
		}

		// Token: 0x0600AAE9 RID: 43753 RVA: 0x0044BD9C File Offset: 0x00449F9C
		public IList<SPClientSideComponentQueryResult> GetClientSideWebParts(SPWeb web, bool includeErrors, bool excludeAppParts = false, bool loadFirstPartyWebParts = true)
		{
			List<SPClientSideComponentQueryResult> list = new List<SPClientSideComponentQueryResult>();
			if (loadFirstPartyWebParts)
			{
				IEnumerable<SPClientSideWebPartComponent> enabledWebparts = SPClientSideFirstPartyComponentProvider.GetEnabledWebparts(SPContext.Current);
				Guid[] array = enabledWebparts.Select<SPClientSideWebPartComponent, Guid>((SPClientSideWebPartComponent webpart) => webpart.ClientSideWebPartId).ToArray<Guid>();
				SPClientSideComponentQueryResultCollection spclientSideComponentQueryResultCollection = new SPClientSideComponentQueryResultCollection(array);
				using (new SPMonitoredScope("First party client side component retrieval", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
				{
					int num = 0;
					SPClientSideDevCookieDebugComponentProvider spclientSideDevCookieDebugComponentProvider = new SPClientSideDevCookieDebugComponentProvider();
					if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.ReturnDebugComponentManifests, "10/04/2017", "Return debug manifests with the dev cookie"))
					{
						if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
						{
							num = spclientSideDevCookieDebugComponentProvider.GetNotFoundQueryResults(spclientSideComponentQueryResultCollection);
						}
						else
						{
							num = spclientSideDevCookieDebugComponentProvider.GetNotFoundComponents(spclientSideComponentQueryResultCollection);
						}
					}
					int num2;
					if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
					{
						num2 = SPClientSideFirstPartyComponentProvider.GetNotFoundQueryResults(spclientSideComponentQueryResultCollection);
					}
					else
					{
						num2 = SPClientSideFirstPartyComponentProvider.GetNotFoundComponents(spclientSideComponentQueryResultCollection);
					}
					if (num2 + num != array.Length)
					{
						ULS.SendTraceTag(20248321U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Expected number of manifests = {0}. Actual number of manifests loaded = {1}, Missing manifest for GUIDs : {2}", new object[]
						{
							array.Length,
							num2,
							string.Join<Guid>(",", spclientSideComponentQueryResultCollection.NotFoundComponents)
						}));
					}
					list.AddRange(spclientSideComponentQueryResultCollection.Items);
				}
			}
			if (!excludeAppParts)
			{
				SPClientWebPartComponentProvider spclientWebPartComponentProvider = new SPClientWebPartComponentProvider(web);
				if (spclientWebPartComponentProvider.HasComponents())
				{
					ULS.SendTraceTag(20248322U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ClientWebParts found in web. Adding to activated web parts");
					list.Add(spclientWebPartComponentProvider.GetQueryResult());
				}
			}
			SPSiteCollectionAppCatalogProvider spsiteCollectionAppCatalogProvider = new SPSiteCollectionAppCatalogProvider(web);
			IEnumerable<SPClientSideComponentQueryResult> components = spsiteCollectionAppCatalogProvider.GetComponents(SPClientSideComponentType.WebPart);
			HashSet<string> hashSet = new HashSet<string>();
			foreach (SPClientSideComponentQueryResult spclientSideComponentQueryResult in components)
			{
				if (!string.IsNullOrEmpty(spclientSideComponentQueryResult.Id))
				{
					list.Add(spclientSideComponentQueryResult);
					hashSet.Add(spclientSideComponentQueryResult.Id.ToLower());
				}
				else
				{
					ULS.SendTraceTag(20726237U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Client side component query result id is null or empty");
				}
			}
			SPTenantAppCatalogProvider sptenantAppCatalogProvider = new SPTenantAppCatalogProvider(web);
			IEnumerable<SPClientSideComponentQueryResult> components2 = sptenantAppCatalogProvider.GetComponents(SPClientSideComponentType.WebPart);
			foreach (SPClientSideComponentQueryResult spclientSideComponentQueryResult2 in components2)
			{
				if (string.IsNullOrEmpty(spclientSideComponentQueryResult2.Id))
				{
					ULS.SendTraceTag(20726238U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Client side component query result id is null or empty");
				}
				else if (!hashSet.Contains(spclientSideComponentQueryResult2.Id.ToLower()))
				{
					list.Add(spclientSideComponentQueryResult2);
				}
				else
				{
					ULS.SendTraceTag(20726239U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Client side component {0} is in both tenant and site collection Corporate Catalogs");
				}
			}
			SPClientSideComponentManifestReader.FilterUnauthorizedManifests(list, web, false);
			if (!SPClientSideWebPartCapabilityCollection.IsCapabilityModelKillSwitchActivated())
			{
				SPClientSideComponentCapabilityManager spclientSideComponentCapabilityManager = new SPClientSideComponentCapabilityManager(SPContext.Current);
				list = spclientSideComponentCapabilityManager.FilterComponents(list).ToList<SPClientSideComponentQueryResult>();
			}
			if (!includeErrors)
			{
				list = list.Where<SPClientSideComponentQueryResult>((SPClientSideComponentQueryResult qr) => qr.Status == SPClientSideQueryStatus.Success).ToList<SPClientSideComponentQueryResult>();
			}
			SPClientSideComponentQueryResultCollection spclientSideComponentQueryResultCollection2 = new SPClientSideComponentQueryResultCollection();
			spclientSideComponentQueryResultCollection2.Add(list);
			SPClientSideComponentQueryResultCollection spclientSideComponentQueryResultCollection3 = SPClientSideComponentManifestReader.GetNotFoundDependencies(spclientSideComponentQueryResultCollection2, spclientSideComponentQueryResultCollection2);
			if (spclientSideComponentQueryResultCollection3.Count > 0)
			{
				spclientSideComponentQueryResultCollection3 = this.GetClientSideComponentQueryResultCollection(spclientSideComponentQueryResultCollection3.Items.Select<SPClientSideComponentQueryResult, Guid>((SPClientSideComponentQueryResult qr) => qr.IdGuid).ToArray<Guid>(), web, null);
				list.AddRange(spclientSideComponentQueryResultCollection3.Items.Where<SPClientSideComponentQueryResult>((SPClientSideComponentQueryResult qr) => includeErrors || qr.Status == SPClientSideQueryStatus.Success));
			}
			return list;
		}

		// Token: 0x040061E4 RID: 25060
		private static readonly HashSet<string> SpMRestrictedManifests = new HashSet<string>(new string[]
		{
			"D39AD2CB-84BD-48A0-9DAA-4AEA9F644CD4", "FEB89E5B-D4BA-4F56-A328-01558D50086B", "792278ab-c58a-4409-8985-850944ce9e1e", "5E945EA8-0E6C-4F52-B7C2-75AE618396E5", "E19CEF07-C1AD-42EA-A3D8-A536D6415476", "4BDFB4BE-6E39-4B1D-AF8B-ADDBD3A582FF", "8902CF6D-22E5-4615-B036-57C613B8DB6B", "6EE6FE3D-ED5F-4C42-B663-B1DF52A8AE3B", "E30FF702-E1A4-4E02-8C11-3CCE0139727A", "4998A468-3AE2-400E-AC8A-4F9688B4EA5D",
			"2A8B07F2-B38F-4DF0-8E8B-2CD2A8B8D32B", "80A36065-CAD6-4380-987D-369F14527BBD", "B3A690F0-BED6-4CCB-A186-ED70412FC35B", "102F1FC1-3369-4372-8E44-F27DD11A9377", "183FE9B6-A514-4FB6-A8EB-001C5A55159A", "2D844025-D409-4192-B71F-BD45A9A881D1", "D6F9B197-D660-41A9-B4F3-4B815CC42849", "141C7740-14CE-4CD4-BC96-93A5B8EF8E65"
		});

		// Token: 0x040061E5 RID: 25061
		private static readonly Guid ReturnDebugComponentManifests = new Guid("{BB05160B-3F11-46B9-9862-8BE67BD33C8C}");

		// Token: 0x040061E6 RID: 25062
		internal static readonly Guid GetComponentByVersionKillSwitch = new Guid("{F56C0090-DCC6-4F7E-AAEC-377AED877965}");

		// Token: 0x040061E7 RID: 25063
		private static readonly Guid PreloadComponentsKillSwitch = new Guid("{A87221DE-89A2-49F5-B39A-85ABBF03B4B7}");

		// Token: 0x040061E8 RID: 25064
		private static readonly Guid BlockSPMManifestsUnlessUserIsInFlight = new Guid("{0D8692A3-F783-4987-9E68-8EE0DF67871C}");

		// Token: 0x040061E9 RID: 25065
		internal static readonly Guid LogInfoAboutNotFoundComponents = new Guid("{38EA02FF-F302-440D-A639-1551475AB0F5}");

		// Token: 0x040061EA RID: 25066
		private static readonly Guid ThirdPartyCacheReliabilityMonitorKillSwitch = new Guid("{DAAD08B4-C75B-4243-A6CB-1F91B64FED41}");
	}
}
