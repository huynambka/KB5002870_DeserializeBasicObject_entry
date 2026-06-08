using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001ABE RID: 6846
	internal sealed class VariantConfigurationOnPremNoFarm : IVariantConfigurationHandler
	{
		// Token: 0x06011197 RID: 70039 RVA: 0x0069F830 File Offset: 0x0069DA30
		private VariantConfigurationOnPremNoFarm()
		{
			ULS.SendTraceTag(18691998U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} Initializing VariantConfigurationOnPremNoFarm", new object[] { FlightHelper.GetCurrentAppDomain() });
			this.snapshot = new VariantConfigurationSnapshotOnPremNoFarm();
		}

		// Token: 0x170053E2 RID: 21474
		// (get) Token: 0x06011198 RID: 70040 RVA: 0x0069F874 File Offset: 0x0069DA74
		public static VariantConfigurationOnPremNoFarm Instance
		{
			get
			{
				if (VariantConfigurationOnPremNoFarm._instance == null)
				{
					lock (VariantConfigurationOnPremNoFarm.instanceLock)
					{
						if (VariantConfigurationOnPremNoFarm._instance == null)
						{
							VariantConfigurationOnPremNoFarm._instance = new VariantConfigurationOnPremNoFarm();
						}
					}
				}
				return VariantConfigurationOnPremNoFarm._instance;
			}
		}

		// Token: 0x06011199 RID: 70041 RVA: 0x0069F8CC File Offset: 0x0069DACC
		public bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId, KeyValuePair<string, string>[] extraContext)
		{
			string flightRingFromRegistry = FlightHelper.GetFlightRingFromRegistry();
			ULS.SendTraceTag(18691999U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} Evaluating flight for ring {1}", new object[]
			{
				FlightHelper.GetCurrentAppDomain(),
				flightRingFromRegistry
			});
			return ExpFeaturesOnPrem.IsExpFeatureEnabled(featureId, flightRingFromRegistry);
		}

		// Token: 0x0601119A RID: 70042 RVA: 0x0069F910 File Offset: 0x0069DB10
		public T GetExpFeature<T>(SPContext spContext, ExpFeatureId featureId, params KeyValuePair<string, string>[] extraContext) where T : class, IExpFeature
		{
			return this.snapshot.GetExpFeature<T>(featureId, extraContext);
		}

		// Token: 0x0601119B RID: 70043 RVA: 0x0069F91F File Offset: 0x0069DB1F
		public VariantConfigurationSnapshot GetGlobalSnapshot()
		{
			return this.snapshot;
		}

		// Token: 0x0601119C RID: 70044 RVA: 0x0069F927 File Offset: 0x0069DB27
		public VariantConfigurationSnapshot GetNewSnapshot(KeyValuePair<string, string>[] context, params KeyValuePair<string, string>[] extraContext)
		{
			return this.GetGlobalSnapshot();
		}

		// Token: 0x0601119D RID: 70045 RVA: 0x0069F92F File Offset: 0x0069DB2F
		public VariantConfigurationSnapshot GetDefaultSnapshot(SPContext spContext)
		{
			return this.GetGlobalSnapshot();
		}

		// Token: 0x0601119E RID: 70046 RVA: 0x0069F937 File Offset: 0x0069DB37
		public bool Refresh()
		{
			return true;
		}

		// Token: 0x0400AF2C RID: 44844
		private static VariantConfigurationOnPremNoFarm _instance = null;

		// Token: 0x0400AF2D RID: 44845
		private static object instanceLock = new object();

		// Token: 0x0400AF2E RID: 44846
		private VariantConfigurationSnapshotOnPremNoFarm snapshot;
	}
}
