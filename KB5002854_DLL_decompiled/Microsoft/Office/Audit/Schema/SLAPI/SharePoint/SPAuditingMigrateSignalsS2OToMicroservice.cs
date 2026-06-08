using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

internal static class SPAuditingMigrateSignalsS2OToMicroservice
{
	private const string SpdfFarm = "SPDF";

	private const string shouldS2OProcessSignals = "S2O";

	private const string shouldMicroserviceProcessSignals = "SIGS";

	private static HashSet<string> SignalsToMigrate = new HashSet<string>
	{
		SharePointAuditOperation.FileAccessed.ToString(),
		SharePointAuditOperation.FileDownloaded.ToString(),
		SharePointAuditOperation.PageViewed.ToString(),
		SharePointAuditOperation.ClientViewSignaled.ToString(),
		SharePointAuditOperation.FileModified.ToString(),
		SharePointAuditOperation.FileUploaded.ToString()
	};

	private static HashSet<string> MsitFarm = new HashSet<string> { "MSIT_Content", "MSIT_US_1_Content", "MSIT_APAC_1_Content" };

	private static bool IsFlightMigrateSignalsS2OToMicroserviceEnabled
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(FarmLabel) && MsitFarm.Contains(FarmLabel))
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MigratePercentageS2OToSDE);
			}
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuditingAllSignalsToMicroservice);
		}
	}

	private static string FarmLabel
	{
		get
		{
			string value = string.Empty;
			if (SPFarm.Local != null)
			{
				SPFarm.Local.InitializationSettings.TryGetValue("GridFarmLabel", out value);
			}
			return value;
		}
	}

	private static bool IsOpertaionToMigrate(AuditRecord auditData)
	{
		return SignalsToMigrate.Contains(auditData.Operation);
	}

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
		if (IsOpertaionToMigrate(auditData))
		{
			if (IsFlightMigrateSignalsS2OToMicroserviceEnabled)
			{
				properties["S2O"] = new KeyValuePair<bool, string>(key: false, false.ToString());
				properties["SIGS"] = new KeyValuePair<bool, string>(key: false, true.ToString());
			}
			else
			{
				properties["S2O"] = new KeyValuePair<bool, string>(key: false, true.ToString());
				properties["SIGS"] = new KeyValuePair<bool, string>(key: false, false.ToString());
			}
		}
		else
		{
			properties["S2O"] = new KeyValuePair<bool, string>(key: false, false.ToString());
			properties["SIGS"] = new KeyValuePair<bool, string>(key: false, true.ToString());
		}
	}
}
