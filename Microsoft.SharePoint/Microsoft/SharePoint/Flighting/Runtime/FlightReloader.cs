using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.Search.Platform.Parallax;
using Microsoft.Search.Platform.Parallax.DataLoad;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AA6 RID: 6822
	internal class FlightReloader : ReloadableDataLoader
	{
		// Token: 0x060110AA RID: 69802 RVA: 0x00698423 File Offset: 0x00696623
		internal FlightReloader(VariantObjectStoreContainer container)
		{
			this.Container = container;
			this.CachedGlobalVersionDict = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
			this.CachedFoRGlobalVersionDict = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
			this.CachedFeatureConfigDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x060110AB RID: 69803 RVA: 0x006984A8 File Offset: 0x006966A8
		public override void Reload()
		{
			string text = string.Format("{0} (Re)loading flight configuration from db", FlightHelper.GetCurrentAppDomain());
			using (new SPMonitoredScope(text))
			{
				ULS.SendTraceTag(6391629U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, text);
				List<SPFlight> list = null;
				using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667145U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Fetching SPFlight list.", new ISPScopedPerformanceMonitor[]
				{
					new SPCPUCycleCounter()
				}))
				{
					list = SPFlight.Flights.ToList<SPFlight>();
				}
				Dictionary<string, SPFlight> currentFlightDict = null;
				using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667146U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Building flight name dictionary.", new ISPScopedPerformanceMonitor[]
				{
					new SPCPUCycleCounter()
				}))
				{
					currentFlightDict = new Dictionary<string, SPFlight>(StringComparer.OrdinalIgnoreCase);
					list.ForEach(delegate(SPFlight flight)
					{
						currentFlightDict[flight.Name] = flight;
					});
				}
				using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667147U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Checking for flight changes.", new ISPScopedPerformanceMonitor[]
				{
					new SPCPUCycleCounter()
				}))
				{
					this.CheckFlightChanges(currentFlightDict, out this.FlightContentDictToLoad, out this.FlightNamesToUnload);
				}
				if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch"))
				{
					using (new SPMonitoredScope(TaggingUtilities.ReserveTag(36320864U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Checking for feature changes.", new ISPScopedPerformanceMonitor[]
					{
						new SPCPUCycleCounter()
					}))
					{
						this.CheckFeatureChanges(currentFlightDict, this.FlightContentDictToLoad, out this.FeaturesContentDictToLoad, out this.FeatureNamesToFlightNamesDictToLoad);
					}
				}
				List<string> list2 = this.FlightContentDictToLoad.Keys.Union<string>(this.FlightNamesToUnload).ToList<string>();
				if (list2.Any<string>())
				{
					using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667148U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Processing affected flights.", new ISPScopedPerformanceMonitor[]
					{
						new SPCPUCycleCounter()
					}))
					{
						List<string> list3 = list2.Select<string, string>((string flightName) => FlightHelper.GetFlightDataSourceName(flightName)).ToList<string>();
						if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch") && this.FeatureNamesToFlightNamesDictToLoad != null && this.FeatureNamesToFlightNamesDictToLoad.Count > 0)
						{
							foreach (string text2 in this.FeatureNamesToFlightNamesDictToLoad.Keys)
							{
								if (!list3.Contains(text2, StringComparer.OrdinalIgnoreCase))
								{
									list3.Add(text2);
								}
							}
						}
						using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667149U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Executing flight refresh transaction.", new ISPScopedPerformanceMonitor[]
						{
							new SPCPUCycleCounter()
						}))
						{
							base.ExecuteTransaction(new DataLoader.TransactionHandler(this.RefreshDataSourceProc), list3);
						}
						this.CacheCurrentGlobalVersions(currentFlightDict);
						this.CacheCurrentFoRGlobalVersions(currentFlightDict);
						if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch"))
						{
							this.CacheCurrentFeatureConfigs(this.FeaturesContentDictToLoad);
							PrecalculatedStatusDict.Instance.Refresh(this.FlightContentDictToLoad.Keys.ToList<string>(), this.FlightNamesToUnload, this.FeatureNamesToFlightNamesDictToLoad);
						}
						else
						{
							PrecalculatedStatusDict.Instance.Refresh(this.FlightContentDictToLoad.Keys.ToList<string>(), this.FlightNamesToUnload, new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));
						}
						goto IL_0408;
					}
				}
				ULS.SendTraceTag(6845272U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} No changed flights found while highest global version indicated change. It might be normal in very rare race conditions when the previous refresh cycle refreshed more than the highest global version indicated, i.e. flight update occurred after the highest global version is read but before refresh finishes", new object[] { FlightHelper.GetCurrentAppDomain() });
				List<string> list4 = this.CachedGlobalVersionDict.Select<KeyValuePair<string, long>, string>((KeyValuePair<string, long> pair) => string.Format("{0}:{1}", pair.Key, pair.Value)).ToList<string>();
				FlightHelper.LogLongListToMultipleLines("Dump cached global versions", list4, ULSTraceLevel.High);
				IL_0408:;
			}
		}

		// Token: 0x060110AC RID: 69804 RVA: 0x00698990 File Offset: 0x00696B90
		protected override void OnInitialized()
		{
			base.OnInitialized();
		}

		// Token: 0x060110AD RID: 69805 RVA: 0x006989C4 File Offset: 0x00696BC4
		private DataLoader.TransactionResult RefreshDataSourceProc(TransactionContext context)
		{
			foreach (string text in this.FlightNamesToUnload)
			{
				try
				{
					string text2 = string.Format("{0} Unloading flight {1}.", FlightHelper.GetCurrentAppDomain(), text);
					using (new SPMonitoredScope(text2))
					{
						string flightDataSourceName = FlightHelper.GetFlightDataSourceName(text);
						context.UnloadDataSource(flightDataSourceName);
					}
				}
				catch (DataSourceLoadException ex)
				{
					ULS.SendTraceTag(6391630U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} Failed to unload flight {1} due to exception. Message: {2}\tStackTrace: {3}", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						text,
						ex.Message,
						ex.StackTrace
					});
				}
			}
			if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch"))
			{
				List<KeyValuePair<string, Func<TextReader>>> list = new List<KeyValuePair<string, Func<TextReader>>>();
				if (this.FeaturesContentDictToLoad != null && this.FeaturesContentDictToLoad.Count > 0)
				{
					foreach (KeyValuePair<string, string> keyValuePair in this.FeaturesContentDictToLoad)
					{
						string key = keyValuePair.Key;
						string text3 = string.Format(CultureInfo.InvariantCulture, "{0} Queuing load of feature {1}.", new object[]
						{
							FlightHelper.GetCurrentAppDomain(),
							key
						});
						using (new SPMonitoredScope(text3))
						{
							string featureContent = keyValuePair.Value;
							Func<TextReader> func = () => new StringReader(featureContent);
							list.Add(new KeyValuePair<string, Func<TextReader>>(key, func));
						}
					}
				}
				try
				{
					string text4 = string.Format(CultureInfo.InvariantCulture, "{0} Bulk loading {1} features.", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						list.Count
					});
					using (new SPMonitoredScope(text4))
					{
						context.LoadDataSources(list);
					}
				}
				catch (DataSourceLoadException ex2)
				{
					ULS.SendTraceTag(36320865U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} Failed to bulk (re)load features due to exception. Message: {1}. StackTrace: {2}", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						ex2.Message,
						ex2.StackTrace
					});
				}
			}
			List<KeyValuePair<string, Func<TextReader>>> list2 = new List<KeyValuePair<string, Func<TextReader>>>();
			foreach (KeyValuePair<string, string> keyValuePair2 in this.FlightContentDictToLoad)
			{
				string key2 = keyValuePair2.Key;
				string text5 = string.Format("{0} Queuing load of flight {1}.", FlightHelper.GetCurrentAppDomain(), key2);
				using (new SPMonitoredScope(text5))
				{
					string flightDataSourceName2 = FlightHelper.GetFlightDataSourceName(key2);
					string configContent = keyValuePair2.Value;
					Func<TextReader> func2 = () => new StringReader(configContent);
					list2.Add(new KeyValuePair<string, Func<TextReader>>(flightDataSourceName2, func2));
				}
			}
			try
			{
				string text6 = string.Format(CultureInfo.InvariantCulture, "{0} Bulk loading {1} flights.", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					list2.Count
				});
				using (new SPMonitoredScope(text6))
				{
					context.LoadDataSources(list2);
				}
			}
			catch (DataSourceLoadException ex3)
			{
				ULS.SendTraceTag(19227291U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} Failed to bulk (re)load flights due to exception. Message: {1}. StackTrace: {2}", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					ex3.Message,
					ex3.StackTrace
				});
			}
			return DataLoader.TransactionResult.Commit;
		}

		// Token: 0x060110AE RID: 69806 RVA: 0x00698DE8 File Offset: 0x00696FE8
		private void CheckFlightChanges(Dictionary<string, SPFlight> currentFlightDict, out Dictionary<string, string> flightContentDictToLoad, out List<string> flightNamesToUnload)
		{
			flightContentDictToLoad = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			flightNamesToUnload = new List<string>();
			List<string> list = this.Container.GetCurrentSnapshot().DataSourceNames.ToList<string>();
			List<string> list2 = null;
			List<string> list3 = null;
			if (!SPKillSwitch.IsActivated(FlightHelper.SPEED_Flighting_FlightDataSourcesRuntime4KillSwitch, "1/22/2018", "FlightDataSourcesRuntime"))
			{
				list2 = new List<string>(5000);
				list3 = new List<string>(5000);
				using (List<string>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string text = enumerator.Current;
						if (FlightHelper.IsFlightDataSourceName(text))
						{
							list2.Add(text);
							list3.Add(FlightHelper.GetFlightName(text));
						}
					}
					goto IL_00F1;
				}
			}
			list2 = list.Where<string>((string name) => FlightHelper.IsFlightDataSourceName(name)).ToList<string>();
			list3 = list2.Select<string, string>((string dataSourceName) => FlightHelper.GetFlightName(dataSourceName)).ToList<string>();
			IL_00F1:
			HashSet<string> hashSet = new HashSet<string>(list3, StringComparer.OrdinalIgnoreCase);
			List<string> list4 = currentFlightDict.Keys.ToList<string>();
			HashSet<string> hashSet2 = new HashSet<string>(list4, StringComparer.OrdinalIgnoreCase);
			List<string> list5 = hashSet.Union<string>(hashSet2, StringComparer.OrdinalIgnoreCase).ToList<string>();
			foreach (string text2 in list5)
			{
				bool flag = hashSet.Contains(text2, StringComparer.OrdinalIgnoreCase);
				bool flag2 = currentFlightDict.ContainsKey(text2);
				bool flag3 = this.CachedGlobalVersionDict.ContainsKey(text2);
				SPFlight spflight = (flag2 ? currentFlightDict[text2] : null);
				long num = (flag3 ? this.CachedGlobalVersionDict[text2] : (-1L));
				long num2 = ((flag2 && this.CachedFoRGlobalVersionDict.ContainsKey(text2)) ? this.CachedFoRGlobalVersionDict[text2] : (-1L));
				if (flag && !flag2)
				{
					flightNamesToUnload.Add(text2);
				}
				else if (flag2 && (!flag || !flag3 || FlightHelper.IsFlightChanged(text2, num, spflight.GlobalVersion)))
				{
					flightContentDictToLoad[text2] = spflight.Configuration;
				}
				else if (num2 != -1L && num2 != spflight.FlightGlobalVersion)
				{
					flightContentDictToLoad[text2] = spflight.Configuration;
				}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				this.LogActionPlan(currentFlightDict.Count, list.Count, list2.Count, flightContentDictToLoad.Keys.ToList<string>(), flightNamesToUnload);
			}
		}

		// Token: 0x060110AF RID: 69807 RVA: 0x00699088 File Offset: 0x00697288
		private void CheckFeatureChanges(Dictionary<string, SPFlight> currentFlightDict, Dictionary<string, string> flightContentDictToLoad, out Dictionary<string, string> featureContentDictToLoad, out Dictionary<string, string> featureNamesToFlightNamesDictToLoad)
		{
			featureContentDictToLoad = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			featureNamesToFlightNamesDictToLoad = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			Dictionary<string, SPFlight> dictionary = new Dictionary<string, SPFlight>(StringComparer.OrdinalIgnoreCase);
			if (currentFlightDict != null && currentFlightDict.Count > 0)
			{
				foreach (KeyValuePair<string, SPFlight> keyValuePair in currentFlightDict)
				{
					if (!string.IsNullOrEmpty(keyValuePair.Key) && flightContentDictToLoad.ContainsKey(keyValuePair.Key) && keyValuePair.Value != null && !string.IsNullOrEmpty(keyValuePair.Value.FeatureName))
					{
						dictionary.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
			}
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create("SHA1");
			List<SPFlight> list = new List<SPFlight>();
			if (dictionary != null && dictionary.Count > 0)
			{
				foreach (SPFlight spflight in dictionary.Values)
				{
					if (spflight != null && !string.IsNullOrEmpty(spflight.FeatureName) && !string.IsNullOrEmpty(spflight.FeatureConfiguration) && (!this.CachedFeatureConfigDict.ContainsKey(spflight.FeatureName) || !this.CachedFeatureConfigDict[spflight.FeatureName].Equals(FlightHelper.CalculateSHA1(hashAlgorithm, spflight.FeatureConfiguration))))
					{
						list.Add(spflight);
					}
				}
			}
			if (list != null && list.Count > 0)
			{
				foreach (SPFlight spflight2 in list)
				{
					featureContentDictToLoad[spflight2.FeatureName] = spflight2.FeatureConfiguration;
					featureNamesToFlightNamesDictToLoad[spflight2.FeatureName] = spflight2.Name;
				}
			}
			if (featureContentDictToLoad != null && featureContentDictToLoad.Count > 0 && ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				this.LogFeatureActionPlan(dictionary.Count, featureContentDictToLoad.Keys.ToList<string>());
			}
		}

		// Token: 0x060110B0 RID: 69808 RVA: 0x006992C4 File Offset: 0x006974C4
		private void LogActionPlan(int totalFlightsInDb, int totalLoadedDatasources, int totalLoadedFlights, List<string> flightNamesToLoad, List<string> flightNamesToUnload)
		{
			ULS.SendTraceTag(6845273U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} totalFlightsInCache = {1} totalFlightsInDb = {2}, totalLoadedDatasources = {3}, totalLoadedFlights = {4}, flightsTo(Re)load = {5}, flightsToUnload = {6}", new object[]
			{
				FlightHelper.GetCurrentAppDomain(),
				this.CachedGlobalVersionDict.Count<KeyValuePair<string, long>>(),
				totalFlightsInDb,
				totalLoadedDatasources,
				totalLoadedFlights,
				flightNamesToLoad.Count,
				flightNamesToUnload.Count
			});
			FlightHelper.LogLongListToMultipleLines("Flights to (re)load", flightNamesToLoad, ULSTraceLevel.Verbose);
			FlightHelper.LogLongListToMultipleLines("Flights to unload", flightNamesToUnload, ULSTraceLevel.Verbose);
		}

		// Token: 0x060110B1 RID: 69809 RVA: 0x00699360 File Offset: 0x00697560
		private void LogFeatureActionPlan(int totalFeaturesInDb, List<string> featureNamesToLoad)
		{
			ULS.SendTraceTag(36320866U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} totalFeaturesInCache = {1} totalFeaturesInDb = {2}, featuresTo(Re)load = {3}", new object[]
			{
				FlightHelper.GetCurrentAppDomain(),
				this.CachedGlobalVersionDict.Count<KeyValuePair<string, long>>(),
				totalFeaturesInDb,
				featureNamesToLoad.Count
			});
			FlightHelper.LogLongListToMultipleLines("Features to (re)load", featureNamesToLoad, ULSTraceLevel.Verbose);
		}

		// Token: 0x060110B2 RID: 69810 RVA: 0x006993F4 File Offset: 0x006975F4
		private void CacheCurrentGlobalVersions(Dictionary<string, SPFlight> currentFlightDict)
		{
			string text = string.Format("{0} Caching current global flight versions.", FlightHelper.GetCurrentAppDomain());
			using (new SPMonitoredScope(text))
			{
				ULS.SendTraceTag(18667150U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, text);
				Dictionary<string, long> cachedGlobalVersionDict = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
				currentFlightDict.ToList<KeyValuePair<string, SPFlight>>().ForEach(delegate(KeyValuePair<string, SPFlight> pair)
				{
					cachedGlobalVersionDict[pair.Key] = pair.Value.GlobalVersion;
				});
				this.CachedGlobalVersionDict = cachedGlobalVersionDict;
			}
		}

		// Token: 0x060110B3 RID: 69811 RVA: 0x00699540 File Offset: 0x00697740
		private void CacheCurrentFoRGlobalVersions(Dictionary<string, SPFlight> currentFlightDict)
		{
			string message = string.Format(CultureInfo.InvariantCulture, "{0} Caching current flight F.o.R. Global versions.", new object[] { FlightHelper.GetCurrentAppDomain() });
			using (new SPMonitoredScope(message))
			{
				ULS.SendTraceTag(19226827U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, message);
				Dictionary<string, long> cachedFoRGlobalVersionDict = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
				currentFlightDict.ToList<KeyValuePair<string, SPFlight>>().ForEach(delegate(KeyValuePair<string, SPFlight> pair)
				{
					if (pair.Value.FlightId > 0)
					{
						cachedFoRGlobalVersionDict[pair.Key] = pair.Value.FlightGlobalVersion;
						if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
						{
							message = string.Format(CultureInfo.InvariantCulture, "{0} F.o.R. Flight cached flight Name : ({1}) , Flight Globalversion: ({2}).", new object[]
							{
								FlightHelper.GetCurrentAppDomain(),
								pair.Key,
								pair.Value.FlightGlobalVersion
							});
							ULS.SendTraceTag(19226828U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, message);
						}
					}
				});
				this.CachedFoRGlobalVersionDict = cachedFoRGlobalVersionDict;
			}
		}

		// Token: 0x060110B4 RID: 69812 RVA: 0x006996B8 File Offset: 0x006978B8
		private void CacheCurrentFeatureConfigs(Dictionary<string, string> currentFeaturesContentDictToLoad)
		{
			string message = string.Format(CultureInfo.InvariantCulture, "{0} Updating Cache udpated feature configs.", new object[] { FlightHelper.GetCurrentAppDomain() });
			using (new SPMonitoredScope(message))
			{
				ULS.SendTraceTag(36320867U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, message);
				if (currentFeaturesContentDictToLoad != null && currentFeaturesContentDictToLoad.Count > 0)
				{
					Dictionary<string, string> cachedFeatureConfigDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
					cachedFeatureConfigDict = this.CachedFeatureConfigDict.ToDictionary<KeyValuePair<string, string>, string, string>((KeyValuePair<string, string> entry) => entry.Key, (KeyValuePair<string, string> entry) => entry.Value);
					HashAlgorithm hashAlgorithm = HashAlgorithm.Create("SHA1");
					currentFeaturesContentDictToLoad.ToList<KeyValuePair<string, string>>().ForEach(delegate(KeyValuePair<string, string> pair)
					{
						cachedFeatureConfigDict[pair.Key] = FlightHelper.CalculateSHA1(hashAlgorithm, pair.Value);
						if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
						{
							message = string.Format(CultureInfo.InvariantCulture, "{0} Feature cached Name : ({1}) , Feature Config : ({2}).", new object[]
							{
								FlightHelper.GetCurrentAppDomain(),
								pair.Key,
								pair.Value
							});
							ULS.SendTraceTag(36320896U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, message);
						}
					});
					this.CachedFeatureConfigDict = cachedFeatureConfigDict;
				}
			}
		}

		// Token: 0x0400AEC6 RID: 44742
		private VariantObjectStoreContainer Container;

		// Token: 0x0400AEC7 RID: 44743
		private Dictionary<string, long> CachedGlobalVersionDict;

		// Token: 0x0400AEC8 RID: 44744
		private Dictionary<string, string> FlightContentDictToLoad;

		// Token: 0x0400AEC9 RID: 44745
		private List<string> FlightNamesToUnload;

		// Token: 0x0400AECA RID: 44746
		private Dictionary<string, string> FeaturesContentDictToLoad;

		// Token: 0x0400AECB RID: 44747
		private Dictionary<string, string> FeatureNamesToFlightNamesDictToLoad;

		// Token: 0x0400AECC RID: 44748
		private Dictionary<string, long> CachedFoRGlobalVersionDict;

		// Token: 0x0400AECD RID: 44749
		private Dictionary<string, string> CachedFeatureConfigDict;
	}
}
