using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x020002AE RID: 686
	internal static class SPAuditingMigrateSignalsS2OToMicroservice
	{
		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x0600220B RID: 8715 RVA: 0x001E12E4 File Offset: 0x001DF4E4
		private static bool IsFlightMigrateSignalsS2OToMicroserviceEnabled
		{
			get
			{
				if (!string.IsNullOrWhiteSpace(SPAuditingMigrateSignalsS2OToMicroservice.FarmLabel) && SPAuditingMigrateSignalsS2OToMicroservice.MsitFarm.Contains(SPAuditingMigrateSignalsS2OToMicroservice.FarmLabel))
				{
					return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MigratePercentageS2OToSDE);
				}
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuditingAllSignalsToMicroservice);
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x0600220C RID: 8716 RVA: 0x001E1318 File Offset: 0x001DF518
		private static string FarmLabel
		{
			get
			{
				string empty = string.Empty;
				if (SPFarm.Local != null)
				{
					SPFarm.Local.InitializationSettings.TryGetValue("GridFarmLabel", out empty);
				}
				return empty;
			}
		}

		// Token: 0x0600220D RID: 8717 RVA: 0x001E1350 File Offset: 0x001DF550
		private static bool IsOpertaionToMigrate(AuditRecord auditData)
		{
			return SPAuditingMigrateSignalsS2OToMicroservice.SignalsToMigrate.Contains(auditData.Operation);
		}

		// Token: 0x0600220E RID: 8718 RVA: 0x001E1364 File Offset: 0x001DF564
		public static void AddMigrationEventProperties(AuditRecord auditData, ref Dictionary<string, KeyValuePair<bool, string>> properties)
		{
			if (properties == null)
			{
				properties = new Dictionary<string, KeyValuePair<bool, string>>();
			}
			if (auditData == null)
			{
				return;
			}
			if (!SPAuditingMigrateSignalsS2OToMicroservice.IsOpertaionToMigrate(auditData))
			{
				properties["S2O"] = new KeyValuePair<bool, string>(false, false.ToString());
				properties["SIGS"] = new KeyValuePair<bool, string>(false, true.ToString());
				return;
			}
			if (SPAuditingMigrateSignalsS2OToMicroservice.IsFlightMigrateSignalsS2OToMicroserviceEnabled)
			{
				properties["S2O"] = new KeyValuePair<bool, string>(false, false.ToString());
				properties["SIGS"] = new KeyValuePair<bool, string>(false, true.ToString());
				return;
			}
			properties["S2O"] = new KeyValuePair<bool, string>(false, true.ToString());
			properties["SIGS"] = new KeyValuePair<bool, string>(false, false.ToString());
		}

		// Token: 0x040016FC RID: 5884
		private const string SpdfFarm = "SPDF";

		// Token: 0x040016FD RID: 5885
		private const string shouldS2OProcessSignals = "S2O";

		// Token: 0x040016FE RID: 5886
		private const string shouldMicroserviceProcessSignals = "SIGS";

		// Token: 0x040016FF RID: 5887
		private static HashSet<string> SignalsToMigrate = new HashSet<string>
		{
			SharePointAuditOperation.FileAccessed.ToString(),
			SharePointAuditOperation.FileDownloaded.ToString(),
			SharePointAuditOperation.PageViewed.ToString(),
			SharePointAuditOperation.ClientViewSignaled.ToString(),
			SharePointAuditOperation.FileModified.ToString(),
			SharePointAuditOperation.FileUploaded.ToString()
		};

		// Token: 0x04001700 RID: 5888
		private static HashSet<string> MsitFarm = new HashSet<string> { "MSIT_Content", "MSIT_US_1_Content", "MSIT_APAC_1_Content" };
	}
}
