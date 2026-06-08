using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Search.Platform.Parallax;
using Microsoft.Search.Platform.Parallax.Dom;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AA2 RID: 6818
	internal class FeatureFlightMap
	{
		// Token: 0x06011079 RID: 69753 RVA: 0x00696EB8 File Offset: 0x006950B8
		public static void Initialize(VariantObjectStoreContainer container)
		{
			if (container == null)
			{
				throw new ArgumentNullException("container");
			}
			lock (FeatureFlightMap.LockObject)
			{
				if (FeatureFlightMap.MapInstance == null)
				{
					try
					{
						FeatureFlightMap.MapInstance = new FeatureFlightMap(container);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(7890209U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} FeatureFlightMap failed to initialize. Message: {1}. StackTrace: {2}", new object[]
						{
							FlightHelper.GetCurrentAppDomain(),
							ex.Message,
							ex.StackTrace
						});
					}
				}
			}
		}

		// Token: 0x170053BF RID: 21439
		// (get) Token: 0x0601107A RID: 69754 RVA: 0x00696F5C File Offset: 0x0069515C
		public static FeatureFlightMap Instance
		{
			get
			{
				if (FeatureFlightMap.MapInstance == null)
				{
					throw new ArgumentException("MapInstance not initialized");
				}
				return FeatureFlightMap.MapInstance;
			}
		}

		// Token: 0x0601107B RID: 69755 RVA: 0x00696FA4 File Offset: 0x006951A4
		private FeatureFlightMap(VariantObjectStoreContainer container)
		{
			this.FeatureToFlightDict = new Dictionary<ExpFeatureId, List<string>>();
			this.FlightToFeatureDict = new Dictionary<string, List<ExpFeatureId>>(StringComparer.OrdinalIgnoreCase);
			List<string> definedVariantNames = FlightHelper.GetDefinedVariantNames();
			VariantObjectStore currentSnapshot = container.GetCurrentSnapshot();
			IStore dom = DomProvider.Default.GetDom(currentSnapshot);
			Array enumValues = typeof(ExpFeatureId).GetEnumValues();
			foreach (object obj in enumValues)
			{
				ExpFeatureId expFeatureId = (ExpFeatureId)obj;
				try
				{
					string nameById = ExpFeaturesLoader.GetNameById(expFeatureId);
					IEnumerable<KeyValuePair<string, string>> variantFilters = FlightHelper.GetVariantFilters(dom, nameById);
					IEnumerable<KeyValuePair<string, string>> enumerable = variantFilters.Where<KeyValuePair<string, string>>((KeyValuePair<string, string> filter) => !definedVariantNames.Contains(filter.Key, StringComparer.OrdinalIgnoreCase));
					List<string> list = enumerable.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> filter) => filter.Value).ToList<string>();
					this.FeatureToFlightDict[expFeatureId] = list;
					foreach (string text in list)
					{
						if (!this.FlightToFeatureDict.ContainsKey(text))
						{
							this.FlightToFeatureDict[text] = new List<ExpFeatureId>();
						}
						this.FlightToFeatureDict[text].Add(expFeatureId);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7890210U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} FeatureFlightMap: failed to initialize for feature {1}. Message: {2}. StackTrace: {3}", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						expFeatureId,
						ex.Message,
						ex.StackTrace
					});
				}
			}
			FeatureFlightMap.LogFeatureToFlightMap(this.FeatureToFlightDict);
		}

		// Token: 0x0601107C RID: 69756 RVA: 0x006971B8 File Offset: 0x006953B8
		public List<string> GetFlightNames(ExpFeatureId id)
		{
			return this.FeatureToFlightDict[id];
		}

		// Token: 0x0601107D RID: 69757 RVA: 0x006971C8 File Offset: 0x006953C8
		public List<ExpFeatureId> GetFeatureIds(string flightName)
		{
			if (string.IsNullOrWhiteSpace(flightName))
			{
				throw new ArgumentException("flightName is null or white space");
			}
			List<ExpFeatureId> list;
			if (this.FlightToFeatureDict.ContainsKey(flightName))
			{
				list = this.FlightToFeatureDict[flightName];
			}
			else
			{
				list = new List<ExpFeatureId>();
			}
			return list;
		}

		// Token: 0x0601107E RID: 69758 RVA: 0x00697238 File Offset: 0x00695438
		private static void LogFeatureToFlightMap(Dictionary<ExpFeatureId, List<string>> featureToFlightDict)
		{
			IEnumerable<string> enumerable = featureToFlightDict.Select<KeyValuePair<ExpFeatureId, List<string>>, string>((KeyValuePair<ExpFeatureId, List<string>> entry) => string.Format("{0}:{1}", entry.Key, string.Join(",", entry.Value)));
			FlightHelper.LogLongListToMultipleLines("Feature->Flight", enumerable, ULSTraceLevel.Verbose);
		}

		// Token: 0x0400AEB0 RID: 44720
		private static object LockObject = new object();

		// Token: 0x0400AEB1 RID: 44721
		private static FeatureFlightMap MapInstance;

		// Token: 0x0400AEB2 RID: 44722
		private Dictionary<ExpFeatureId, List<string>> FeatureToFlightDict;

		// Token: 0x0400AEB3 RID: 44723
		private Dictionary<string, List<ExpFeatureId>> FlightToFeatureDict;
	}
}
