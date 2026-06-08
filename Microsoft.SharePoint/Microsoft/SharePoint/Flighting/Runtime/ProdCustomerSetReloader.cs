using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Search.Platform.Parallax.DataLoad;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001A9D RID: 6813
	internal class ProdCustomerSetReloader : ReloadableDataLoader
	{
		// Token: 0x0601106F RID: 69743 RVA: 0x00696918 File Offset: 0x00694B18
		internal ProdCustomerSetReloader()
		{
			this.CachedProdCustomerSetVersionDict = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x06011070 RID: 69744 RVA: 0x0069694C File Offset: 0x00694B4C
		public override void Reload()
		{
			string text = string.Format("{0} (Re)loading ProdCustomerSet from ConfigDB", FlightHelper.GetCurrentAppDomain());
			using (new SPMonitoredScope(text))
			{
				ULS.SendTraceTag(21760193U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, text);
				List<SPProdCustomerSet> list = null;
				using (new SPMonitoredScope(TaggingUtilities.ReserveTag(21760194U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Fetching SPProdCustomerSet list.", new ISPScopedPerformanceMonitor[]
				{
					new SPCPUCycleCounter()
				}))
				{
					list = SPProdCustomerSet.ProdCustomerSets.ToList<SPProdCustomerSet>();
				}
				Dictionary<string, SPProdCustomerSet> currentProdCustomerSetDict = null;
				using (new SPMonitoredScope(TaggingUtilities.ReserveTag(21760195U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Building ProdCustomerSet name dictionary.", new ISPScopedPerformanceMonitor[]
				{
					new SPCPUCycleCounter()
				}))
				{
					currentProdCustomerSetDict = new Dictionary<string, SPProdCustomerSet>(StringComparer.OrdinalIgnoreCase);
					list.ForEach(delegate(SPProdCustomerSet prodCustomerSet)
					{
						currentProdCustomerSetDict[prodCustomerSet.Name] = prodCustomerSet;
					});
				}
				using (new SPMonitoredScope(TaggingUtilities.ReserveTag(21760196U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Checking for ProdCustomerSet changes.", new ISPScopedPerformanceMonitor[]
				{
					new SPCPUCycleCounter()
				}))
				{
					ProdCustomerSetReloader.CheckProdCustomerSetChanges(currentProdCustomerSetDict, this.CachedProdCustomerSetVersionDict, out this.ProdCustomerSetDictToLoad, out this.ProdCustomerSetNamesToUnload);
				}
				List<string> list2 = this.ProdCustomerSetDictToLoad.Keys.Union<string>(this.ProdCustomerSetNamesToUnload).ToList<string>();
				if (list2.Any<string>())
				{
					using (new SPMonitoredScope(TaggingUtilities.ReserveTag(21760197U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Processing affected ProdCustomerSets.", new ISPScopedPerformanceMonitor[]
					{
						new SPCPUCycleCounter()
					}))
					{
						this.CacheCurrentProdCustomerSetVersions(currentProdCustomerSetDict);
						PrecalculatedStatusDict.Instance.RefreshProdCustomerSet(this.ProdCustomerSetDictToLoad.Values.ToList<SPProdCustomerSet>(), this.ProdCustomerSetNamesToUnload);
						goto IL_0201;
					}
				}
				ULS.SendTraceTag(21760198U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} No changed ProdCustomerSets found", new object[] { FlightHelper.GetCurrentAppDomain() });
				IL_0201:;
			}
		}

		// Token: 0x06011071 RID: 69745 RVA: 0x00696BE4 File Offset: 0x00694DE4
		protected override void OnInitialized()
		{
			base.OnInitialized();
		}

		// Token: 0x06011072 RID: 69746 RVA: 0x00696BEC File Offset: 0x00694DEC
		internal static void CheckProdCustomerSetChanges(Dictionary<string, SPProdCustomerSet> currentProdCustomerSetDict, Dictionary<string, long> cachedProdCustomerSetVersionDict, out Dictionary<string, SPProdCustomerSet> prodCustomerSetDictToLoad, out List<string> prodCustomerSetNamesToUnload)
		{
			prodCustomerSetDictToLoad = new Dictionary<string, SPProdCustomerSet>(StringComparer.OrdinalIgnoreCase);
			prodCustomerSetNamesToUnload = new List<string>();
			foreach (string text in currentProdCustomerSetDict.Keys)
			{
				SPProdCustomerSet spprodCustomerSet = currentProdCustomerSetDict[text];
				if (!cachedProdCustomerSetVersionDict.ContainsKey(text))
				{
					prodCustomerSetDictToLoad.Add(text, spprodCustomerSet);
				}
				else if (cachedProdCustomerSetVersionDict[text] < (long)spprodCustomerSet.ProdCustomerSetVersion)
				{
					prodCustomerSetDictToLoad.Add(text, spprodCustomerSet);
				}
			}
			foreach (string text2 in cachedProdCustomerSetVersionDict.Keys)
			{
				if (!currentProdCustomerSetDict.ContainsKey(text2))
				{
					prodCustomerSetNamesToUnload.Add(text2);
				}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(21760199U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} totalProdCustomerSetsLoaded = {1} totalProdCustomerSetsInDb = {2}, prodCustomerSetsTo(Re)load = {3}, prodCustomerSetsToUnload = {4}; ProdCustomerSets to (re)load: {5}; ProdCustomerSets to unload: {6}", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					cachedProdCustomerSetVersionDict.Count<KeyValuePair<string, long>>(),
					currentProdCustomerSetDict.Count,
					prodCustomerSetDictToLoad.Count,
					prodCustomerSetNamesToUnload.Count,
					string.Join(",", prodCustomerSetDictToLoad.Keys),
					string.Join(",", prodCustomerSetNamesToUnload)
				});
			}
		}

		// Token: 0x06011073 RID: 69747 RVA: 0x00696DB4 File Offset: 0x00694FB4
		private void CacheCurrentProdCustomerSetVersions(Dictionary<string, SPProdCustomerSet> currentProdCustomerSetDict)
		{
			string text = string.Format("{0} Caching current ProdCustomerSet versions.", FlightHelper.GetCurrentAppDomain());
			using (new SPMonitoredScope(text))
			{
				ULS.SendTraceTag(21760200U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, text);
				Dictionary<string, long> cachedProdCustomerSetVersionDict = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
				currentProdCustomerSetDict.ToList<KeyValuePair<string, SPProdCustomerSet>>().ForEach(delegate(KeyValuePair<string, SPProdCustomerSet> pair)
				{
					cachedProdCustomerSetVersionDict[pair.Key] = (long)pair.Value.ProdCustomerSetVersion;
				});
				this.CachedProdCustomerSetVersionDict = cachedProdCustomerSetVersionDict;
				string text2 = string.Join(",", this.CachedProdCustomerSetVersionDict.Select<KeyValuePair<string, long>, string>((KeyValuePair<string, long> p) => string.Format("{0} = {1};", p.Key, p.Value)));
				ULS.SendTraceTag(21760201U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "ProdCustomerSet Versions: {0}", new object[] { text2 });
			}
		}

		// Token: 0x0400AE9F RID: 44703
		private Dictionary<string, long> CachedProdCustomerSetVersionDict;

		// Token: 0x0400AEA0 RID: 44704
		private Dictionary<string, SPProdCustomerSet> ProdCustomerSetDictToLoad;

		// Token: 0x0400AEA1 RID: 44705
		private List<string> ProdCustomerSetNamesToUnload;
	}
}
