using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Search.Platform.Parallax.DataLoad;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Flighting.Runtime;

internal class ProdCustomerSetReloader : ReloadableDataLoader
{
	private Dictionary<string, long> CachedProdCustomerSetVersionDict;

	private Dictionary<string, SPProdCustomerSet> ProdCustomerSetDictToLoad;

	private List<string> ProdCustomerSetNamesToUnload;

	internal ProdCustomerSetReloader()
	{
		CachedProdCustomerSetVersionDict = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
	}

	public override void Reload()
	{
		string text = $"{FlightHelper.GetCurrentAppDomain()} (Re)loading ProdCustomerSet from ConfigDB";
		using (new SPMonitoredScope(text))
		{
			ULS.SendTraceTag(21760193u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, text);
			List<SPProdCustomerSet> list = null;
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(21760194u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Fetching SPProdCustomerSet list.", new SPCPUCycleCounter()))
			{
				list = SPProdCustomerSet.ProdCustomerSets.ToList();
			}
			Dictionary<string, SPProdCustomerSet> currentProdCustomerSetDict = null;
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(21760195u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Building ProdCustomerSet name dictionary.", new SPCPUCycleCounter()))
			{
				currentProdCustomerSetDict = new Dictionary<string, SPProdCustomerSet>(StringComparer.OrdinalIgnoreCase);
				list.ForEach(delegate(SPProdCustomerSet prodCustomerSet)
				{
					currentProdCustomerSetDict[prodCustomerSet.Name] = prodCustomerSet;
				});
			}
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(21760196u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Checking for ProdCustomerSet changes.", new SPCPUCycleCounter()))
			{
				CheckProdCustomerSetChanges(currentProdCustomerSetDict, CachedProdCustomerSetVersionDict, out ProdCustomerSetDictToLoad, out ProdCustomerSetNamesToUnload);
			}
			List<string> source = ProdCustomerSetDictToLoad.Keys.Union(ProdCustomerSetNamesToUnload).ToList();
			if (source.Any())
			{
				using (new SPMonitoredScope(TaggingUtilities.ReserveTag(21760197u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Processing affected ProdCustomerSets.", new SPCPUCycleCounter()))
				{
					CacheCurrentProdCustomerSetVersions(currentProdCustomerSetDict);
					PrecalculatedStatusDict.Instance.RefreshProdCustomerSet(ProdCustomerSetDictToLoad.Values.ToList(), ProdCustomerSetNamesToUnload);
					return;
				}
			}
			ULS.SendTraceTag(21760198u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} No changed ProdCustomerSets found", FlightHelper.GetCurrentAppDomain());
		}
	}

	protected override void OnInitialized()
	{
		((DataLoader)this).OnInitialized();
	}

	internal static void CheckProdCustomerSetChanges(Dictionary<string, SPProdCustomerSet> currentProdCustomerSetDict, Dictionary<string, long> cachedProdCustomerSetVersionDict, out Dictionary<string, SPProdCustomerSet> prodCustomerSetDictToLoad, out List<string> prodCustomerSetNamesToUnload)
	{
		prodCustomerSetDictToLoad = new Dictionary<string, SPProdCustomerSet>(StringComparer.OrdinalIgnoreCase);
		prodCustomerSetNamesToUnload = new List<string>();
		foreach (string key in currentProdCustomerSetDict.Keys)
		{
			SPProdCustomerSet sPProdCustomerSet = currentProdCustomerSetDict[key];
			if (!cachedProdCustomerSetVersionDict.ContainsKey(key))
			{
				prodCustomerSetDictToLoad.Add(key, sPProdCustomerSet);
			}
			else if (cachedProdCustomerSetVersionDict[key] < sPProdCustomerSet.ProdCustomerSetVersion)
			{
				prodCustomerSetDictToLoad.Add(key, sPProdCustomerSet);
			}
		}
		foreach (string key2 in cachedProdCustomerSetVersionDict.Keys)
		{
			if (!currentProdCustomerSetDict.ContainsKey(key2))
			{
				prodCustomerSetNamesToUnload.Add(key2);
			}
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(21760199u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} totalProdCustomerSetsLoaded = {1} totalProdCustomerSetsInDb = {2}, prodCustomerSetsTo(Re)load = {3}, prodCustomerSetsToUnload = {4}; ProdCustomerSets to (re)load: {5}; ProdCustomerSets to unload: {6}", FlightHelper.GetCurrentAppDomain(), cachedProdCustomerSetVersionDict.Count(), currentProdCustomerSetDict.Count, prodCustomerSetDictToLoad.Count, prodCustomerSetNamesToUnload.Count, string.Join(",", prodCustomerSetDictToLoad.Keys), string.Join(",", prodCustomerSetNamesToUnload));
		}
	}

	private void CacheCurrentProdCustomerSetVersions(Dictionary<string, SPProdCustomerSet> currentProdCustomerSetDict)
	{
		string text = $"{FlightHelper.GetCurrentAppDomain()} Caching current ProdCustomerSet versions.";
		using (new SPMonitoredScope(text))
		{
			ULS.SendTraceTag(21760200u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, text);
			Dictionary<string, long> cachedProdCustomerSetVersionDict = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
			currentProdCustomerSetDict.ToList().ForEach(delegate(KeyValuePair<string, SPProdCustomerSet> pair)
			{
				cachedProdCustomerSetVersionDict[pair.Key] = pair.Value.ProdCustomerSetVersion;
			});
			CachedProdCustomerSetVersionDict = cachedProdCustomerSetVersionDict;
			string text2 = string.Join(",", CachedProdCustomerSetVersionDict.Select((KeyValuePair<string, long> p) => $"{p.Key} = {p.Value};"));
			ULS.SendTraceTag(21760201u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "ProdCustomerSet Versions: {0}", text2);
		}
	}
}
