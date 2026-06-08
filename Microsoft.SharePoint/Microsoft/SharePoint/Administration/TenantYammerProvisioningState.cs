using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000036 RID: 54
	internal class TenantYammerProvisioningState : SPSimpleUsageEvent
	{
		// Token: 0x060002C3 RID: 707 RVA: 0x0007456C File Offset: 0x0007276C
		public TenantYammerProvisioningState(Guid pTenantSiteSubscriptionID, bool pIsYammerDefaultEligibleOnNewTenant, bool pIsYammerDomainActivated, bool pLogEligibilityOnly, bool pIsSiteSubscriptionYammerEnabled, bool pIsCNHosted, string pLicenseType, string pZoneType, DateTime pCreatedTime, DateTime pCreatedTimeThresholdDate, DateTime pYammerDomainActivatedEffective, DateTime pNewTenantEligibilityEvaluated, DateTime pYammerSwitchLastChangeEffective, string pTenantVersion, string pPreferredLanguage)
		{
			this.TenantSiteSubscriptionID = pTenantSiteSubscriptionID;
			this.IsYammerDefaultEligibleOnNewTenant = pIsYammerDefaultEligibleOnNewTenant;
			this.IsYammerDomainActivated = pIsYammerDomainActivated;
			this.LogEligibilityOnly = pLogEligibilityOnly;
			this.IsSiteSubscriptionYammerEnabled = pIsSiteSubscriptionYammerEnabled;
			this.IsCNHosted = pIsCNHosted;
			this.LicenseType = pLicenseType;
			this.ZoneType = pZoneType;
			this.CreatedTime = pCreatedTime;
			this.CreatedTimeThresholdDate = pCreatedTimeThresholdDate;
			this.YammerDomainActivatedEffective = pYammerDomainActivatedEffective;
			this.NewTenantEligibilityEvaluated = pNewTenantEligibilityEvaluated;
			this.YammerSwitchLastChangeEffective = pYammerSwitchLastChangeEffective;
			this.TenantVersion = pTenantVersion;
			this.PreferredLanguage = pPreferredLanguage;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x000745F4 File Offset: 0x000727F4
		internal TenantYammerProvisioningState()
		{
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x000745FC File Offset: 0x000727FC
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "TenantSiteSubscriptionID", this.TenantSiteSubscriptionID },
					{ "IsYammerDefaultEligibleOnNewTenant", this.IsYammerDefaultEligibleOnNewTenant },
					{ "IsYammerDomainActivated", this.IsYammerDomainActivated },
					{ "LogEligibilityOnly", this.LogEligibilityOnly },
					{ "IsSiteSubscriptionYammerEnabled", this.IsSiteSubscriptionYammerEnabled },
					{ "IsCNHosted", this.IsCNHosted },
					{ "LicenseType", this.LicenseType },
					{ "ZoneType", this.ZoneType },
					{ "CreatedTime", this.CreatedTime },
					{ "CreatedTimeThresholdDate", this.CreatedTimeThresholdDate },
					{ "YammerDomainActivatedEffective", this.YammerDomainActivatedEffective },
					{ "NewTenantEligibilityEvaluated", this.NewTenantEligibilityEvaluated },
					{ "YammerSwitchLastChangeEffective", this.YammerSwitchLastChangeEffective },
					{ "TenantVersion", this.TenantVersion },
					{ "PreferredLanguage", this.PreferredLanguage }
				};
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00074746 File Offset: 0x00072946
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("TenantYammerProvisioningState", this.PropertyDictionary);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00074758 File Offset: 0x00072958
		public static void WriteLog(Guid pTenantSiteSubscriptionID, bool pIsYammerDefaultEligibleOnNewTenant, bool pIsYammerDomainActivated, bool pLogEligibilityOnly, bool pIsSiteSubscriptionYammerEnabled, bool pIsCNHosted, string pLicenseType, string pZoneType, DateTime pCreatedTime, DateTime pCreatedTimeThresholdDate, DateTime pYammerDomainActivatedEffective, DateTime pNewTenantEligibilityEvaluated, DateTime pYammerSwitchLastChangeEffective, string pTenantVersion, string pPreferredLanguage)
		{
			SPSimpleUsageEventLog.WriteLog("TenantYammerProvisioningState", new Dictionary<string, object>
			{
				{ "TenantSiteSubscriptionID", pTenantSiteSubscriptionID },
				{ "IsYammerDefaultEligibleOnNewTenant", pIsYammerDefaultEligibleOnNewTenant },
				{ "IsYammerDomainActivated", pIsYammerDomainActivated },
				{ "LogEligibilityOnly", pLogEligibilityOnly },
				{ "IsSiteSubscriptionYammerEnabled", pIsSiteSubscriptionYammerEnabled },
				{ "IsCNHosted", pIsCNHosted },
				{ "LicenseType", pLicenseType },
				{ "ZoneType", pZoneType },
				{ "CreatedTime", pCreatedTime },
				{ "CreatedTimeThresholdDate", pCreatedTimeThresholdDate },
				{ "YammerDomainActivatedEffective", pYammerDomainActivatedEffective },
				{ "NewTenantEligibilityEvaluated", pNewTenantEligibilityEvaluated },
				{ "YammerSwitchLastChangeEffective", pYammerSwitchLastChangeEffective },
				{ "TenantVersion", pTenantVersion },
				{ "PreferredLanguage", pPreferredLanguage }
			});
		}

		// Token: 0x040000BD RID: 189
		internal Guid TenantSiteSubscriptionID;

		// Token: 0x040000BE RID: 190
		internal bool IsYammerDefaultEligibleOnNewTenant;

		// Token: 0x040000BF RID: 191
		internal bool IsYammerDomainActivated;

		// Token: 0x040000C0 RID: 192
		internal bool LogEligibilityOnly;

		// Token: 0x040000C1 RID: 193
		internal bool IsSiteSubscriptionYammerEnabled;

		// Token: 0x040000C2 RID: 194
		internal bool IsCNHosted;

		// Token: 0x040000C3 RID: 195
		internal string LicenseType;

		// Token: 0x040000C4 RID: 196
		internal string ZoneType;

		// Token: 0x040000C5 RID: 197
		internal DateTime CreatedTime;

		// Token: 0x040000C6 RID: 198
		internal DateTime CreatedTimeThresholdDate;

		// Token: 0x040000C7 RID: 199
		internal DateTime YammerDomainActivatedEffective;

		// Token: 0x040000C8 RID: 200
		internal DateTime NewTenantEligibilityEvaluated;

		// Token: 0x040000C9 RID: 201
		internal DateTime YammerSwitchLastChangeEffective;

		// Token: 0x040000CA RID: 202
		internal string TenantVersion;

		// Token: 0x040000CB RID: 203
		internal string PreferredLanguage;
	}
}
