using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

internal static class SPAuditingMigrateSignalsToSiphonIPConnector
{
	private const string EnvSubTypeKey = "Deployment_TargetEnvironmentSubtype";

	private const string SiphonIPPushPropertyKey = "SiphonIPPush";

	private const string ProdEnvSubType = "Prod";

	private static readonly HashSet<string> WhiteListedUsersUpn = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase) { "rishamm@microsoft.com", "puneetn@microsoft.com", "joeham@microsoft.com", "miluk@microsoft.com", "nikulka@microsoft.com", "visamp@microsoft.com" };

	private static readonly HashSet<string> WhiteListedEnvSubType = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase) { "Edog", "ProdBubble", "Prod" };

	private static readonly HashSet<string> UserRestrictionEnabledEnvSubType = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase) { "Edog", "ProdBubble" };

	private static readonly Guid AllUsersEnableKillSwitch = new Guid("9F2CD169-30D6-4954-8570-653DDCF395D1");

	private static bool IsMigrateToSiphonIPConnectorFlightEnabled => VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MigrateToSiphonIPConnector);

	internal static void AddMigrationEventProperties(AuditRecord auditData, ref Dictionary<string, KeyValuePair<bool, string>> properties)
	{
		if (properties == null)
		{
			properties = new Dictionary<string, KeyValuePair<bool, string>>();
		}
		if (auditData == null)
		{
			return;
		}
		properties["SiphonIPPush"] = new KeyValuePair<bool, string>(key: false, false.ToString());
		if (!IsMigrateToSiphonIPConnectorFlightEnabled)
		{
			return;
		}
		string text = string.Empty;
		if (SPFarm.Local != null && SPFarm.Local.InitializationSettings != null)
		{
			text = SPFarm.Local.InitializationSettings.GetValue<string>("Deployment_TargetEnvironmentSubtype");
		}
		if (!SPKillSwitch.IsActivated(AllUsersEnableKillSwitch, "2018/02/22", "AllUsersEnableKillSwitch"))
		{
			if ((UserRestrictionEnabledEnvSubType.Contains(text) && IsWhiteListedUser(auditData.UserId)) || text.Equals("Prod", StringComparison.InvariantCultureIgnoreCase))
			{
				properties["SiphonIPPush"] = new KeyValuePair<bool, string>(key: false, true.ToString());
			}
		}
		else if (WhiteListedEnvSubType.Contains(text) && IsWhiteListedUser(auditData.UserId))
		{
			properties["SiphonIPPush"] = new KeyValuePair<bool, string>(key: false, true.ToString());
		}
	}

	private static bool IsWhiteListedUser(string userUpn)
	{
		if (!SPKillSwitch.IsActivated(AllUsersEnableKillSwitch, "2018/02/22", "AllUsersEnableKillSwitch") && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MigrateToSiphonIPAllUsersSwitch))
		{
			return true;
		}
		if (string.IsNullOrWhiteSpace(userUpn))
		{
			return false;
		}
		return WhiteListedUsersUpn.Contains(userUpn);
	}
}
