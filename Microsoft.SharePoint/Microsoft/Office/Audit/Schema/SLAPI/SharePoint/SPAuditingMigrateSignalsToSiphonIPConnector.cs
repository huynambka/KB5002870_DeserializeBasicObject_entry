using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x020002AF RID: 687
	internal static class SPAuditingMigrateSignalsToSiphonIPConnector
	{
		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06002210 RID: 8720 RVA: 0x001E14F9 File Offset: 0x001DF6F9
		private static bool IsMigrateToSiphonIPConnectorFlightEnabled
		{
			get
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MigrateToSiphonIPConnector);
			}
		}

		// Token: 0x06002211 RID: 8721 RVA: 0x001E1508 File Offset: 0x001DF708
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
			properties["SiphonIPPush"] = new KeyValuePair<bool, string>(false, false.ToString());
			if (SPAuditingMigrateSignalsToSiphonIPConnector.IsMigrateToSiphonIPConnectorFlightEnabled)
			{
				string text = string.Empty;
				if (SPFarm.Local != null && SPFarm.Local.InitializationSettings != null)
				{
					text = SPFarm.Local.InitializationSettings.GetValue<string>("Deployment_TargetEnvironmentSubtype");
				}
				if (!SPKillSwitch.IsActivated(SPAuditingMigrateSignalsToSiphonIPConnector.AllUsersEnableKillSwitch, "2018/02/22", "AllUsersEnableKillSwitch"))
				{
					if ((SPAuditingMigrateSignalsToSiphonIPConnector.UserRestrictionEnabledEnvSubType.Contains(text) && SPAuditingMigrateSignalsToSiphonIPConnector.IsWhiteListedUser(auditData.UserId)) || text.Equals("Prod", StringComparison.InvariantCultureIgnoreCase))
					{
						properties["SiphonIPPush"] = new KeyValuePair<bool, string>(false, true.ToString());
						return;
					}
				}
				else if (SPAuditingMigrateSignalsToSiphonIPConnector.WhiteListedEnvSubType.Contains(text) && SPAuditingMigrateSignalsToSiphonIPConnector.IsWhiteListedUser(auditData.UserId))
				{
					properties["SiphonIPPush"] = new KeyValuePair<bool, string>(false, true.ToString());
				}
			}
		}

		// Token: 0x06002212 RID: 8722 RVA: 0x001E160C File Offset: 0x001DF80C
		private static bool IsWhiteListedUser(string userUpn)
		{
			return (!SPKillSwitch.IsActivated(SPAuditingMigrateSignalsToSiphonIPConnector.AllUsersEnableKillSwitch, "2018/02/22", "AllUsersEnableKillSwitch") && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MigrateToSiphonIPAllUsersSwitch)) || (!string.IsNullOrWhiteSpace(userUpn) && SPAuditingMigrateSignalsToSiphonIPConnector.WhiteListedUsersUpn.Contains(userUpn));
		}

		// Token: 0x04001701 RID: 5889
		private const string EnvSubTypeKey = "Deployment_TargetEnvironmentSubtype";

		// Token: 0x04001702 RID: 5890
		private const string SiphonIPPushPropertyKey = "SiphonIPPush";

		// Token: 0x04001703 RID: 5891
		private const string ProdEnvSubType = "Prod";

		// Token: 0x04001704 RID: 5892
		private static readonly HashSet<string> WhiteListedUsersUpn = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase) { "rishamm@microsoft.com", "puneetn@microsoft.com", "joeham@microsoft.com", "miluk@microsoft.com", "nikulka@microsoft.com", "visamp@microsoft.com" };

		// Token: 0x04001705 RID: 5893
		private static readonly HashSet<string> WhiteListedEnvSubType = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase) { "Edog", "ProdBubble", "Prod" };

		// Token: 0x04001706 RID: 5894
		private static readonly HashSet<string> UserRestrictionEnabledEnvSubType = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase) { "Edog", "ProdBubble" };

		// Token: 0x04001707 RID: 5895
		private static readonly Guid AllUsersEnableKillSwitch = new Guid("9F2CD169-30D6-4954-8570-653DDCF395D1");
	}
}
