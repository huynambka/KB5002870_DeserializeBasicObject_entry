using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001ABD RID: 6845
	internal sealed class VariantConfigurationOnPrem : IVariantConfigurationHandler
	{
		// Token: 0x0601118E RID: 70030 RVA: 0x0069F6FC File Offset: 0x0069D8FC
		private VariantConfigurationOnPrem()
		{
			ULS.SendTraceTag(6836497U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} Initializing VariantConfigurationOnPrem", new object[] { FlightHelper.GetCurrentAppDomain() });
			this.snapshot = new VariantConfigurationSnapshotOnPrem();
		}

		// Token: 0x170053E1 RID: 21473
		// (get) Token: 0x0601118F RID: 70031 RVA: 0x0069F740 File Offset: 0x0069D940
		public static VariantConfigurationOnPrem Instance
		{
			get
			{
				if (VariantConfigurationOnPrem._instance == null)
				{
					lock (VariantConfigurationOnPrem.instanceLock)
					{
						if (VariantConfigurationOnPrem._instance == null)
						{
							VariantConfigurationOnPrem._instance = new VariantConfigurationOnPrem();
						}
					}
				}
				return VariantConfigurationOnPrem._instance;
			}
		}

		// Token: 0x06011190 RID: 70032 RVA: 0x0069F798 File Offset: 0x0069D998
		public bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId, KeyValuePair<string, string>[] extraContext)
		{
			SPFlightRing local = SPFlightRing.Local;
			string text = ((local == null) ? string.Empty : local.FlightingRing);
			ULS.SendTraceTag(18691997U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} Evaluating flight for ring {1}", new object[]
			{
				FlightHelper.GetCurrentAppDomain(),
				text
			});
			return ExpFeaturesOnPrem.IsExpFeatureEnabled(featureId, text);
		}

		// Token: 0x06011191 RID: 70033 RVA: 0x0069F7F3 File Offset: 0x0069D9F3
		public T GetExpFeature<T>(SPContext spContext, ExpFeatureId featureId, params KeyValuePair<string, string>[] extraContext) where T : class, IExpFeature
		{
			return this.snapshot.GetExpFeature<T>(featureId, extraContext);
		}

		// Token: 0x06011192 RID: 70034 RVA: 0x0069F802 File Offset: 0x0069DA02
		public VariantConfigurationSnapshot GetGlobalSnapshot()
		{
			return this.snapshot;
		}

		// Token: 0x06011193 RID: 70035 RVA: 0x0069F80A File Offset: 0x0069DA0A
		public VariantConfigurationSnapshot GetNewSnapshot(KeyValuePair<string, string>[] context, params KeyValuePair<string, string>[] extraContext)
		{
			return this.GetGlobalSnapshot();
		}

		// Token: 0x06011194 RID: 70036 RVA: 0x0069F812 File Offset: 0x0069DA12
		public VariantConfigurationSnapshot GetDefaultSnapshot(SPContext spContext)
		{
			return this.GetGlobalSnapshot();
		}

		// Token: 0x06011195 RID: 70037 RVA: 0x0069F81A File Offset: 0x0069DA1A
		public bool Refresh()
		{
			return true;
		}

		// Token: 0x0400AF29 RID: 44841
		private static VariantConfigurationOnPrem _instance = null;

		// Token: 0x0400AF2A RID: 44842
		private static object instanceLock = new object();

		// Token: 0x0400AF2B RID: 44843
		private VariantConfigurationSnapshotOnPrem snapshot;
	}
}
