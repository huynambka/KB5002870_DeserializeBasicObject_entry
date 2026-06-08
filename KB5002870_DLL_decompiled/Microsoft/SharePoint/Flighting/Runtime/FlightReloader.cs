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

namespace Microsoft.SharePoint.Flighting.Runtime;

internal class FlightReloader : ReloadableDataLoader
{
	private VariantObjectStoreContainer Container;

	private Dictionary<string, long> CachedGlobalVersionDict;

	private Dictionary<string, string> FlightContentDictToLoad;

	private List<string> FlightNamesToUnload;

	private Dictionary<string, string> FeaturesContentDictToLoad;

	private Dictionary<string, string> FeatureNamesToFlightNamesDictToLoad;

	private Dictionary<string, long> CachedFoRGlobalVersionDict;

	private Dictionary<string, string> CachedFeatureConfigDict;

	internal FlightReloader(VariantObjectStoreContainer container)
	{
		Container = container;
		CachedGlobalVersionDict = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
		CachedFoRGlobalVersionDict = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
		CachedFeatureConfigDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	}

	public override void Reload()
	{
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Expected O, but got Unknown
		string text = $"{FlightHelper.GetCurrentAppDomain()} (Re)loading flight configuration from db";
		using (new SPMonitoredScope(text))
		{
			ULS.SendTraceTag(6391629u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, text);
			List<SPFlight> list = null;
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667145u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Fetching SPFlight list.", new SPCPUCycleCounter()))
			{
				list = SPFlight.Flights.ToList();
			}
			Dictionary<string, SPFlight> currentFlightDict = null;
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667146u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Building flight name dictionary.", new SPCPUCycleCounter()))
			{
				currentFlightDict = new Dictionary<string, SPFlight>(StringComparer.OrdinalIgnoreCase);
				list.ForEach(delegate(SPFlight flight)
				{
					currentFlightDict[flight.Name] = flight;
				});
			}
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667147u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Checking for flight changes.", new SPCPUCycleCounter()))
			{
				CheckFlightChanges(currentFlightDict, out FlightContentDictToLoad, out FlightNamesToUnload);
			}
			if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch"))
			{
				using (new SPMonitoredScope(TaggingUtilities.ReserveTag(36320864u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Checking for feature changes.", new SPCPUCycleCounter()))
				{
					CheckFeatureChanges(currentFlightDict, FlightContentDictToLoad, out FeaturesContentDictToLoad, out FeatureNamesToFlightNamesDictToLoad);
				}
			}
			List<string> source = FlightContentDictToLoad.Keys.Union(FlightNamesToUnload).ToList();
			if (source.Any())
			{
				using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667148u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Processing affected flights.", new SPCPUCycleCounter()))
				{
					List<string> list2 = source.Select((string flightName) => FlightHelper.GetFlightDataSourceName(flightName)).ToList();
					if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch") && FeatureNamesToFlightNamesDictToLoad != null && FeatureNamesToFlightNamesDictToLoad.Count > 0)
					{
						foreach (string key in FeatureNamesToFlightNamesDictToLoad.Keys)
						{
							if (!list2.Contains(key, StringComparer.OrdinalIgnoreCase))
							{
								list2.Add(key);
							}
						}
					}
					using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667149u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Executing flight refresh transaction.", new SPCPUCycleCounter()))
					{
						((DataLoader)this).ExecuteTransaction(new TransactionHandler(RefreshDataSourceProc), (IEnumerable<string>)list2);
					}
					CacheCurrentGlobalVersions(currentFlightDict);
					CacheCurrentFoRGlobalVersions(currentFlightDict);
					if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch"))
					{
						CacheCurrentFeatureConfigs(FeaturesContentDictToLoad);
						PrecalculatedStatusDict.Instance.Refresh(FlightContentDictToLoad.Keys.ToList(), FlightNamesToUnload, FeatureNamesToFlightNamesDictToLoad);
					}
					else
					{
						PrecalculatedStatusDict.Instance.Refresh(FlightContentDictToLoad.Keys.ToList(), FlightNamesToUnload, new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));
					}
					return;
				}
			}
			ULS.SendTraceTag(6845272u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} No changed flights found while highest global version indicated change. It might be normal in very rare race conditions when the previous refresh cycle refreshed more than the highest global version indicated, i.e. flight update occurred after the highest global version is read but before refresh finishes", FlightHelper.GetCurrentAppDomain());
			List<string> values = CachedGlobalVersionDict.Select((KeyValuePair<string, long> pair) => $"{pair.Key}:{pair.Value}").ToList();
			FlightHelper.LogLongListToMultipleLines("Dump cached global versions", values, ULSTraceLevel.High);
		}
	}

	protected override void OnInitialized()
	{
		((DataLoader)this).OnInitialized();
	}

	private TransactionResult RefreshDataSourceProc(TransactionContext context)
	{
		//IL_0052: Expected O, but got Unknown
		//IL_01fa: Expected O, but got Unknown
		//IL_033d: Expected O, but got Unknown
		foreach (string item in FlightNamesToUnload)
		{
			try
			{
				string name = $"{FlightHelper.GetCurrentAppDomain()} Unloading flight {item}.";
				using (new SPMonitoredScope(name))
				{
					string flightDataSourceName = FlightHelper.GetFlightDataSourceName(item);
					context.UnloadDataSource(flightDataSourceName);
				}
			}
			catch (DataSourceLoadException ex)
			{
				DataSourceLoadException ex2 = ex;
				ULS.SendTraceTag(6391630u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} Failed to unload flight {1} due to exception. Message: {2}\tStackTrace: {3}", FlightHelper.GetCurrentAppDomain(), item, ((Exception)(object)ex2).Message, ((Exception)(object)ex2).StackTrace);
			}
		}
		if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch"))
		{
			List<KeyValuePair<string, Func<TextReader>>> list = new List<KeyValuePair<string, Func<TextReader>>>();
			if (FeaturesContentDictToLoad != null && FeaturesContentDictToLoad.Count > 0)
			{
				foreach (KeyValuePair<string, string> item2 in FeaturesContentDictToLoad)
				{
					string key = item2.Key;
					string name2 = string.Format(CultureInfo.InvariantCulture, "{0} Queuing load of feature {1}.", new object[2]
					{
						FlightHelper.GetCurrentAppDomain(),
						key
					});
					using (new SPMonitoredScope(name2))
					{
						string featureContent = item2.Value;
						Func<TextReader> value = () => new StringReader(featureContent);
						list.Add(new KeyValuePair<string, Func<TextReader>>(key, value));
					}
				}
			}
			try
			{
				string name3 = string.Format(CultureInfo.InvariantCulture, "{0} Bulk loading {1} features.", new object[2]
				{
					FlightHelper.GetCurrentAppDomain(),
					list.Count
				});
				using (new SPMonitoredScope(name3))
				{
					context.LoadDataSources((IEnumerable<KeyValuePair<string, Func<TextReader>>>)list);
				}
			}
			catch (DataSourceLoadException ex3)
			{
				DataSourceLoadException ex4 = ex3;
				ULS.SendTraceTag(36320865u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} Failed to bulk (re)load features due to exception. Message: {1}. StackTrace: {2}", FlightHelper.GetCurrentAppDomain(), ((Exception)(object)ex4).Message, ((Exception)(object)ex4).StackTrace);
			}
		}
		List<KeyValuePair<string, Func<TextReader>>> list2 = new List<KeyValuePair<string, Func<TextReader>>>();
		foreach (KeyValuePair<string, string> item3 in FlightContentDictToLoad)
		{
			string key2 = item3.Key;
			string name4 = $"{FlightHelper.GetCurrentAppDomain()} Queuing load of flight {key2}.";
			using (new SPMonitoredScope(name4))
			{
				string flightDataSourceName2 = FlightHelper.GetFlightDataSourceName(key2);
				string configContent = item3.Value;
				Func<TextReader> value2 = () => new StringReader(configContent);
				list2.Add(new KeyValuePair<string, Func<TextReader>>(flightDataSourceName2, value2));
			}
		}
		try
		{
			string name5 = string.Format(CultureInfo.InvariantCulture, "{0} Bulk loading {1} flights.", new object[2]
			{
				FlightHelper.GetCurrentAppDomain(),
				list2.Count
			});
			using (new SPMonitoredScope(name5))
			{
				context.LoadDataSources((IEnumerable<KeyValuePair<string, Func<TextReader>>>)list2);
			}
		}
		catch (DataSourceLoadException ex5)
		{
			DataSourceLoadException ex6 = ex5;
			ULS.SendTraceTag(19227291u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} Failed to bulk (re)load flights due to exception. Message: {1}. StackTrace: {2}", FlightHelper.GetCurrentAppDomain(), ((Exception)(object)ex6).Message, ((Exception)(object)ex6).StackTrace);
		}
		return (TransactionResult)0;
	}

	private void CheckFlightChanges(Dictionary<string, SPFlight> currentFlightDict, out Dictionary<string, string> flightContentDictToLoad, out List<string> flightNamesToUnload)
	{
		flightContentDictToLoad = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		flightNamesToUnload = new List<string>();
		List<string> list = Container.GetCurrentSnapshot().DataSourceNames.ToList();
		List<string> list2 = null;
		List<string> list3 = null;
		if (!SPKillSwitch.IsActivated(FlightHelper.SPEED_Flighting_FlightDataSourcesRuntime4KillSwitch, "1/22/2018", "FlightDataSourcesRuntime"))
		{
			list2 = new List<string>(5000);
			list3 = new List<string>(5000);
			foreach (string item in list)
			{
				if (FlightHelper.IsFlightDataSourceName(item))
				{
					list2.Add(item);
					list3.Add(FlightHelper.GetFlightName(item));
				}
			}
		}
		else
		{
			list2 = list.Where((string name) => FlightHelper.IsFlightDataSourceName(name)).ToList();
			list3 = list2.Select((string dataSourceName) => FlightHelper.GetFlightName(dataSourceName)).ToList();
		}
		HashSet<string> hashSet = new HashSet<string>(list3, StringComparer.OrdinalIgnoreCase);
		List<string> collection = currentFlightDict.Keys.ToList();
		HashSet<string> second = new HashSet<string>(collection, StringComparer.OrdinalIgnoreCase);
		List<string> list4 = hashSet.Union(second, StringComparer.OrdinalIgnoreCase).ToList();
		foreach (string item2 in list4)
		{
			bool flag = hashSet.Contains(item2, StringComparer.OrdinalIgnoreCase);
			bool flag2 = currentFlightDict.ContainsKey(item2);
			bool flag3 = CachedGlobalVersionDict.ContainsKey(item2);
			SPFlight sPFlight = (flag2 ? currentFlightDict[item2] : null);
			long cachedGlobalVersion = (flag3 ? CachedGlobalVersionDict[item2] : (-1));
			long num = -1L;
			num = ((flag2 && CachedFoRGlobalVersionDict.ContainsKey(item2)) ? CachedFoRGlobalVersionDict[item2] : (-1));
			if (flag && !flag2)
			{
				flightNamesToUnload.Add(item2);
			}
			else if (flag2 && (!flag || !flag3 || FlightHelper.IsFlightChanged(item2, cachedGlobalVersion, sPFlight.GlobalVersion)))
			{
				flightContentDictToLoad[item2] = sPFlight.Configuration;
			}
			else if (num != -1 && num != sPFlight.FlightGlobalVersion)
			{
				flightContentDictToLoad[item2] = sPFlight.Configuration;
			}
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
		{
			LogActionPlan(currentFlightDict.Count, list.Count, list2.Count, flightContentDictToLoad.Keys.ToList(), flightNamesToUnload);
		}
	}

	private void CheckFeatureChanges(Dictionary<string, SPFlight> currentFlightDict, Dictionary<string, string> flightContentDictToLoad, out Dictionary<string, string> featureContentDictToLoad, out Dictionary<string, string> featureNamesToFlightNamesDictToLoad)
	{
		featureContentDictToLoad = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		featureNamesToFlightNamesDictToLoad = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, SPFlight> dictionary = new Dictionary<string, SPFlight>(StringComparer.OrdinalIgnoreCase);
		if (currentFlightDict != null && currentFlightDict.Count > 0)
		{
			foreach (KeyValuePair<string, SPFlight> item in currentFlightDict)
			{
				if (!string.IsNullOrEmpty(item.Key) && flightContentDictToLoad.ContainsKey(item.Key) && item.Value != null && !string.IsNullOrEmpty(item.Value.FeatureName))
				{
					dictionary.Add(item.Key, item.Value);
				}
			}
		}
		HashAlgorithm hashAlgorithm = HashAlgorithm.Create("SHA1");
		List<SPFlight> list = new List<SPFlight>();
		if (dictionary != null && dictionary.Count > 0)
		{
			foreach (SPFlight value in dictionary.Values)
			{
				if (value != null && !string.IsNullOrEmpty(value.FeatureName) && !string.IsNullOrEmpty(value.FeatureConfiguration) && (!CachedFeatureConfigDict.ContainsKey(value.FeatureName) || !CachedFeatureConfigDict[value.FeatureName].Equals(FlightHelper.CalculateSHA1(hashAlgorithm, value.FeatureConfiguration))))
				{
					list.Add(value);
				}
			}
		}
		if (list != null && list.Count > 0)
		{
			foreach (SPFlight item2 in list)
			{
				featureContentDictToLoad[item2.FeatureName] = item2.FeatureConfiguration;
				featureNamesToFlightNamesDictToLoad[item2.FeatureName] = item2.Name;
			}
		}
		if (featureContentDictToLoad != null && featureContentDictToLoad.Count > 0 && ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
		{
			LogFeatureActionPlan(dictionary.Count, featureContentDictToLoad.Keys.ToList());
		}
	}

	private void LogActionPlan(int totalFlightsInDb, int totalLoadedDatasources, int totalLoadedFlights, List<string> flightNamesToLoad, List<string> flightNamesToUnload)
	{
		ULS.SendTraceTag(6845273u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} totalFlightsInCache = {1} totalFlightsInDb = {2}, totalLoadedDatasources = {3}, totalLoadedFlights = {4}, flightsTo(Re)load = {5}, flightsToUnload = {6}", FlightHelper.GetCurrentAppDomain(), CachedGlobalVersionDict.Count(), totalFlightsInDb, totalLoadedDatasources, totalLoadedFlights, flightNamesToLoad.Count, flightNamesToUnload.Count);
		FlightHelper.LogLongListToMultipleLines("Flights to (re)load", flightNamesToLoad, ULSTraceLevel.Verbose);
		FlightHelper.LogLongListToMultipleLines("Flights to unload", flightNamesToUnload, ULSTraceLevel.Verbose);
	}

	private void LogFeatureActionPlan(int totalFeaturesInDb, List<string> featureNamesToLoad)
	{
		ULS.SendTraceTag(36320866u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} totalFeaturesInCache = {1} totalFeaturesInDb = {2}, featuresTo(Re)load = {3}", FlightHelper.GetCurrentAppDomain(), CachedGlobalVersionDict.Count(), totalFeaturesInDb, featureNamesToLoad.Count);
		FlightHelper.LogLongListToMultipleLines("Features to (re)load", featureNamesToLoad, ULSTraceLevel.Verbose);
	}

	private void CacheCurrentGlobalVersions(Dictionary<string, SPFlight> currentFlightDict)
	{
		string text = $"{FlightHelper.GetCurrentAppDomain()} Caching current global flight versions.";
		using (new SPMonitoredScope(text))
		{
			ULS.SendTraceTag(18667150u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, text);
			Dictionary<string, long> cachedGlobalVersionDict = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
			currentFlightDict.ToList().ForEach(delegate(KeyValuePair<string, SPFlight> pair)
			{
				cachedGlobalVersionDict[pair.Key] = pair.Value.GlobalVersion;
			});
			CachedGlobalVersionDict = cachedGlobalVersionDict;
		}
	}

	private void CacheCurrentFoRGlobalVersions(Dictionary<string, SPFlight> currentFlightDict)
	{
		string message = string.Format(CultureInfo.InvariantCulture, "{0} Caching current flight F.o.R. Global versions.", new object[1] { FlightHelper.GetCurrentAppDomain() });
		using (new SPMonitoredScope(message))
		{
			ULS.SendTraceTag(19226827u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, message);
			Dictionary<string, long> cachedFoRGlobalVersionDict = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
			currentFlightDict.ToList().ForEach(delegate(KeyValuePair<string, SPFlight> pair)
			{
				if (pair.Value.FlightId > 0)
				{
					cachedFoRGlobalVersionDict[pair.Key] = pair.Value.FlightGlobalVersion;
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
					{
						message = string.Format(CultureInfo.InvariantCulture, "{0} F.o.R. Flight cached flight Name : ({1}) , Flight Globalversion: ({2}).", new object[3]
						{
							FlightHelper.GetCurrentAppDomain(),
							pair.Key,
							pair.Value.FlightGlobalVersion
						});
						ULS.SendTraceTag(19226828u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, message);
					}
				}
			});
			CachedFoRGlobalVersionDict = cachedFoRGlobalVersionDict;
		}
	}

	private void CacheCurrentFeatureConfigs(Dictionary<string, string> currentFeaturesContentDictToLoad)
	{
		string message = string.Format(CultureInfo.InvariantCulture, "{0} Updating Cache udpated feature configs.", new object[1] { FlightHelper.GetCurrentAppDomain() });
		using (new SPMonitoredScope(message))
		{
			ULS.SendTraceTag(36320867u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, message);
			if (currentFeaturesContentDictToLoad == null || currentFeaturesContentDictToLoad.Count <= 0)
			{
				return;
			}
			Dictionary<string, string> cachedFeatureConfigDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			cachedFeatureConfigDict = CachedFeatureConfigDict.ToDictionary((KeyValuePair<string, string> entry) => entry.Key, (KeyValuePair<string, string> entry) => entry.Value);
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create("SHA1");
			currentFeaturesContentDictToLoad.ToList().ForEach(delegate(KeyValuePair<string, string> pair)
			{
				cachedFeatureConfigDict[pair.Key] = FlightHelper.CalculateSHA1(hashAlgorithm, pair.Value);
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
				{
					message = string.Format(CultureInfo.InvariantCulture, "{0} Feature cached Name : ({1}) , Feature Config : ({2}).", new object[3]
					{
						FlightHelper.GetCurrentAppDomain(),
						pair.Key,
						pair.Value
					});
					ULS.SendTraceTag(36320896u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, message);
				}
			});
			CachedFeatureConfigDict = cachedFeatureConfigDict;
		}
	}
}
