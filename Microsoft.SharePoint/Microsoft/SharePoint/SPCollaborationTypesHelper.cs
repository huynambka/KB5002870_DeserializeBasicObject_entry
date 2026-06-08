using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint
{
	// Token: 0x020012FA RID: 4858
	internal static class SPCollaborationTypesHelper
	{
		// Token: 0x0600C018 RID: 49176 RVA: 0x004DAC99 File Offset: 0x004D8E99
		internal static bool GetEveryoneClaimEnabledDefaultValue(Guid siteSubscriptionId)
		{
			SPCollaborationTypesHelper.WriteTraceLog("SPCollaborationTypesHelper.GetEveryoneClaimEnabledDefaultValue: EveryoneClaimEnabled default value is true");
			return true;
		}

		// Token: 0x0600C019 RID: 49177 RVA: 0x004DACA6 File Offset: 0x004D8EA6
		internal static bool GetEveryoneClaimEnabledDefaultValue(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetEveryoneClaimEnabledDefaultValue((siteSubscription == null) ? Guid.Empty : siteSubscription.Id.Id);
		}

		// Token: 0x0600C01A RID: 49178 RVA: 0x004DACC2 File Offset: 0x004D8EC2
		internal static bool GetAllUserClaimEnabledDefaultValue(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetAllUserClaimEnabledDefaultValue((siteSubscription == null) ? Guid.Empty : siteSubscription.Id.Id);
		}

		// Token: 0x0600C01B RID: 49179 RVA: 0x004DACDE File Offset: 0x004D8EDE
		internal static bool GetAllUserClaimEnabledDefaultValue(Guid siteSubscriptionId)
		{
			SPCollaborationTypesHelper.WriteTraceLog("SPCollaborationTypesHelper.GetAllUserClaimEnabledDefaultValue: AllUserClaimEnabled default value is true");
			return true;
		}

		// Token: 0x0600C01C RID: 49180 RVA: 0x004DACEC File Offset: 0x004D8EEC
		public static bool GuestSharingEnabledOnFarm()
		{
			bool flag = false;
			if (SPFarm.Local == null)
			{
				string text = "Local farm does not exist.  Therefore, treating as if guest sharing is disabled on the farm.";
				ULS.SendTraceTag(2101259U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
			}
			else if (!SPFarm.Local.Properties.ContainsKey("GuestSharingEnabled"))
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "Local farm does not have a '{0}' property.  Therefore, guest sharing is disabled on the farm.", new object[] { "GuestSharingEnabled" });
				ULS.SendTraceTag(2101261U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text2);
			}
			else
			{
				bool? flag2 = SPFarm.Local.Properties["GuestSharingEnabled"] as bool?;
				if (flag2 == null)
				{
					string text3 = string.Format(CultureInfo.InvariantCulture, "'{0}' property on local farm is not boolean.  Therefore, guest sharing is disabled on the farm.", new object[] { "GuestSharingEnabled" });
					ULS.SendTraceTag(2101263U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text3);
				}
				else
				{
					flag = flag2.Value;
					string text4 = string.Format(CultureInfo.InvariantCulture, "Value of '{0}' property on local farm is {1}.", new object[] { "GuestSharingEnabled", flag });
					ULS.SendTraceTag(2101265U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text4);
				}
			}
			return flag;
		}

		// Token: 0x0600C01D RID: 49181 RVA: 0x004DAE20 File Offset: 0x004D9020
		public static bool GuestSharingUIEnabledOnFarm()
		{
			bool flag = false;
			if (SPFarm.Local == null)
			{
				string text = "Local farm does not exist.  Therefore, treating as if guest sharing UI is disabled on the farm.";
				ULS.SendTraceTag(2101267U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
			}
			else if (!SPFarm.Local.Properties.ContainsKey("SPO-GuestSharingUIEnabled"))
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "Local farm does not have a '{0}' property.  Therefore, guest sharing UI is disabled on the farm.", new object[] { "SPO-GuestSharingUIEnabled" });
				ULS.SendTraceTag(2101269U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text2);
			}
			else
			{
				bool? flag2 = SPFarm.Local.Properties["SPO-GuestSharingUIEnabled"] as bool?;
				if (flag2 == null)
				{
					string text3 = string.Format(CultureInfo.InvariantCulture, "'{0}' property on local farm is not boolean.  Therefore, guest sharing UIs is disabled on the farm.", new object[] { "SPO-GuestSharingUIEnabled" });
					ULS.SendTraceTag(2101271U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text3);
				}
				else
				{
					flag = flag2.Value;
					string text4 = string.Format(CultureInfo.InvariantCulture, "Value of '{0}' property on local farm is {1}.", new object[] { "SPO-GuestSharingUIEnabled", flag });
					ULS.SendTraceTag(2101273U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text4);
				}
			}
			return flag;
		}

		// Token: 0x0600C01E RID: 49182 RVA: 0x004DAF54 File Offset: 0x004D9154
		public static bool GetShowExternalSharingWarningOnFarm()
		{
			if (SPFarm.Local != null && SPFarm.Local.Properties.ContainsKey("ShowExternalSharingWarning"))
			{
				bool? flag = SPFarm.Local.Properties["ShowExternalSharingWarning"] as bool?;
				if (flag != null)
				{
					bool value = flag.Value;
					string text = string.Format(CultureInfo.InvariantCulture, "Value of '{0}' property on local farm is {1}.", new object[] { "ShowExternalSharingWarning", value });
					ULS.SendTraceTag(2488266U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
					return value;
				}
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "'{0}' property on local farm is false because Farm doesn't exist, or property doesn't exist, or it's not a Boolean.", new object[] { "ShowExternalSharingWarning" });
			ULS.SendTraceTag(2488268U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text2);
			return false;
		}

		// Token: 0x0600C01F RID: 49183 RVA: 0x004DB030 File Offset: 0x004D9230
		public static string GetExternalSharingHelpLinkUrlWithDefault(SPSiteSubscription subscription)
		{
			string text = SPCollaborationTypesHelper.GetExternalSharingHelpLinkUrlInTenant(subscription);
			if (text == null)
			{
				string text2 = ((CultureInfo.CurrentUICulture != null) ? CultureInfo.CurrentUICulture.Name : "en-us");
				text = string.Format(CultureInfo.InvariantCulture, "http://office.microsoft.com/{0}/redir/HA102894713.aspx", new object[] { text2 });
			}
			return text;
		}

		// Token: 0x0600C020 RID: 49184 RVA: 0x004DB080 File Offset: 0x004D9280
		private static bool IsLimitedCollaborationTypeValidator(SPCollaborationTypes collaborationType)
		{
			bool flag = false;
			if (collaborationType == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly || collaborationType == SPCollaborationTypes.ExtranetWithShareByLink || collaborationType == SPCollaborationTypes.Extranet || collaborationType == SPCollaborationTypes.Intranet)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600C021 RID: 49185 RVA: 0x004DB0A4 File Offset: 0x004D92A4
		private static SPCollaborationTypes GetMaxCollaborationTypeForSite(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
		{
			return SPCollaborationTypesHelper.GetMaxCollaborationTypeForSite(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, TenantSettingsReadMode.RequestCache);
		}

		// Token: 0x0600C022 RID: 49186 RVA: 0x004DB0B0 File Offset: 0x004D92B0
		private static SPCollaborationTypes GetMaxCollaborationTypeForSite(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp, TenantSettingsReadMode readMode)
		{
			SPCollaborationTypes spcollaborationTypes = SPCollaborationTypes.ExtranetWithShareByLink;
			SPCollaborationTypesHelper.PrefixSharingMap<SPCollaborationTypes> prefixSharingMap = SPCollaborationTypesHelper.PrefixSharingMap<SPCollaborationTypes>.Deserialize(siteSubscription, "SitePrefixSharingMap", readMode, new SPCollaborationTypesHelper.IsValidEnum<SPCollaborationTypes>(SPCollaborationTypesHelper.IsLimitedCollaborationTypeValidator));
			if (prefixSharingMap != null)
			{
				bool flag;
				spcollaborationTypes = prefixSharingMap.GetEnumForSite(hostHeaderIsSiteName, serverRelativeUrl, webApp, SPCollaborationTypes.ExtranetWithShareByLink, out flag);
			}
			return spcollaborationTypes;
		}

		// Token: 0x0600C023 RID: 49187 RVA: 0x004DB0EC File Offset: 0x004D92EC
		private static SPCollaborationTypes GetMaxCollaborationTypeForSiteCached(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
		{
			SPCollaborationTypes spcollaborationTypes = SPCollaborationTypes.ExtranetWithShareByLink;
			SPCollaborationTypesHelper.PrefixSharingMap<SPCollaborationTypes> prefixSharingMap = SPCollaborationTypesHelper.PrefixSharingMap<SPCollaborationTypes>.DeserializeCached(siteSubscription, "SitePrefixSharingMap", new SPCollaborationTypesHelper.IsValidEnum<SPCollaborationTypes>(SPCollaborationTypesHelper.IsLimitedCollaborationTypeValidator));
			if (prefixSharingMap != null)
			{
				bool flag;
				spcollaborationTypes = prefixSharingMap.GetEnumForSite(hostHeaderIsSiteName, serverRelativeUrl, webApp, SPCollaborationTypes.ExtranetWithShareByLink, out flag);
			}
			return spcollaborationTypes;
		}

		// Token: 0x0600C024 RID: 49188 RVA: 0x004DB128 File Offset: 0x004D9328
		public static void SetMaxCollaborationTypeForPrefix(SPSiteSubscription siteSubscription, string prefix, SPCollaborationTypes maxCollaborationType)
		{
			SPCollaborationTypesHelper.PrefixSharingMap<SPCollaborationTypes> prefixSharingMap = SPCollaborationTypesHelper.PrefixSharingMap<SPCollaborationTypes>.Deserialize(siteSubscription, "SitePrefixSharingMap", new SPCollaborationTypesHelper.IsValidEnum<SPCollaborationTypes>(SPCollaborationTypesHelper.IsLimitedCollaborationTypeValidator));
			SPCollaborationTypes spcollaborationTypes = SPCollaborationTypes.None;
			if (prefixSharingMap.ContainsKey(prefix))
			{
				spcollaborationTypes = prefixSharingMap[prefix];
			}
			SPCollaborationTypesHelper.AuditPrefixCollaborationType(prefix, spcollaborationTypes, maxCollaborationType);
			prefixSharingMap[prefix] = maxCollaborationType;
			prefixSharingMap.Serialize();
		}

		// Token: 0x0600C025 RID: 49189 RVA: 0x004DB178 File Offset: 0x004D9378
		private static bool IsExistingGuestUserSignInEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
		{
			bool flag = SPCollaborationTypesHelper.GuestSharingEnabledOnFarm();
			if (flag && siteSubscription != null)
			{
				SPCollaborationTypes tenantLevelCollaborationType = SPCollaborationTypesHelper.GetTenantLevelCollaborationType(siteSubscription);
				SPCollaborationTypes maxCollaborationTypeForSite = SPCollaborationTypesHelper.GetMaxCollaborationTypeForSite(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp);
				flag = (maxCollaborationTypeForSite == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly || maxCollaborationTypeForSite == SPCollaborationTypes.Extranet || maxCollaborationTypeForSite == SPCollaborationTypes.ExtranetWithShareByLink) && (tenantLevelCollaborationType == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly || tenantLevelCollaborationType == SPCollaborationTypes.Extranet || tenantLevelCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink);
			}
			return flag;
		}

		// Token: 0x0600C026 RID: 49190 RVA: 0x004DB1C8 File Offset: 0x004D93C8
		public static bool IsExistingGuestUserSignInEnabledCached(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
		{
			bool flag = SPCollaborationTypesHelper.GuestSharingEnabledOnFarm();
			if (flag && siteSubscription != null)
			{
				SPCollaborationTypes tenantLevelCollaborationTypeCached = SPCollaborationTypesHelper.GetTenantLevelCollaborationTypeCached(siteSubscription);
				SPCollaborationTypes maxCollaborationTypeForSiteCached = SPCollaborationTypesHelper.GetMaxCollaborationTypeForSiteCached(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp);
				flag = (maxCollaborationTypeForSiteCached == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly || maxCollaborationTypeForSiteCached == SPCollaborationTypes.Extranet || maxCollaborationTypeForSiteCached == SPCollaborationTypes.ExtranetWithShareByLink) && (tenantLevelCollaborationTypeCached == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly || tenantLevelCollaborationTypeCached == SPCollaborationTypes.Extranet || tenantLevelCollaborationTypeCached == SPCollaborationTypes.ExtranetWithShareByLink);
			}
			return flag;
		}

		// Token: 0x0600C027 RID: 49191 RVA: 0x004DB218 File Offset: 0x004D9418
		private static bool IsShareByEmailEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
		{
			if (string.IsNullOrWhiteSpace(serverRelativeUrl))
			{
				throw new ArgumentNullException("serverRelativeUrl is null or empty.");
			}
			if (webApp == null)
			{
				throw new ArgumentNullException("webApp");
			}
			bool flag = SPCollaborationTypesHelper.GuestSharingEnabledOnFarm();
			if (flag)
			{
				SPCollaborationTypes tenantLevelCollaborationType = SPCollaborationTypesHelper.GetTenantLevelCollaborationType(siteSubscription);
				SPCollaborationTypes maxCollaborationTypeForSite = SPCollaborationTypesHelper.GetMaxCollaborationTypeForSite(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp);
				flag = (maxCollaborationTypeForSite == SPCollaborationTypes.Extranet || maxCollaborationTypeForSite == SPCollaborationTypes.ExtranetWithShareByLink) && (tenantLevelCollaborationType == SPCollaborationTypes.Extranet || tenantLevelCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink);
			}
			return flag;
		}

		// Token: 0x0600C028 RID: 49192 RVA: 0x004DB280 File Offset: 0x004D9480
		private static bool IsShareByEmailEnabledCached(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
		{
			if (string.IsNullOrWhiteSpace(serverRelativeUrl))
			{
				throw new ArgumentNullException("serverRelativeUrl is null or empty.");
			}
			if (webApp == null)
			{
				throw new ArgumentNullException("webApp");
			}
			bool flag = SPCollaborationTypesHelper.GuestSharingEnabledOnFarm();
			if (flag && siteSubscription != null)
			{
				SPCollaborationTypes tenantLevelCollaborationTypeCached = SPCollaborationTypesHelper.GetTenantLevelCollaborationTypeCached(siteSubscription);
				SPCollaborationTypes maxCollaborationTypeForSiteCached = SPCollaborationTypesHelper.GetMaxCollaborationTypeForSiteCached(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp);
				flag = (maxCollaborationTypeForSiteCached == SPCollaborationTypes.Extranet || maxCollaborationTypeForSiteCached == SPCollaborationTypes.ExtranetWithShareByLink) && (tenantLevelCollaborationTypeCached == SPCollaborationTypes.Extranet || tenantLevelCollaborationTypeCached == SPCollaborationTypes.ExtranetWithShareByLink);
			}
			return flag;
		}

		// Token: 0x0600C029 RID: 49193 RVA: 0x004DB2EC File Offset: 0x004D94EC
		private static bool IsShareByEmailEnabledCore(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp, TenantSettingsReadMode readMode)
		{
			if (string.IsNullOrWhiteSpace(serverRelativeUrl))
			{
				throw new ArgumentNullException("serverRelativeUrl is null or empty.");
			}
			if (webApp == null)
			{
				throw new ArgumentNullException("webApp");
			}
			bool flag = SPCollaborationTypesHelper.GuestSharingEnabledOnFarm();
			if (flag && siteSubscription != null)
			{
				SPCollaborationTypes tenantLevelCollaborationType = SPCollaborationTypesHelper.GetTenantLevelCollaborationType(siteSubscription, readMode);
				SPCollaborationTypes maxCollaborationTypeForSite = SPCollaborationTypesHelper.GetMaxCollaborationTypeForSite(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, readMode);
				flag = (maxCollaborationTypeForSite == SPCollaborationTypes.Extranet || maxCollaborationTypeForSite == SPCollaborationTypes.ExtranetWithShareByLink) && (tenantLevelCollaborationType == SPCollaborationTypes.Extranet || tenantLevelCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink);
			}
			return flag;
		}

		// Token: 0x0600C02A RID: 49194 RVA: 0x004DB35B File Offset: 0x004D955B
		public static bool IsShareByLinkEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			return SPCollaborationTypesHelper.IsShareByLinkEnabledOnSiteSubscription(siteSubscription, site.HostHeaderIsSiteName, site.ServerRelativeUrl, site.WebApplication);
		}

		// Token: 0x0600C02B RID: 49195 RVA: 0x004DB383 File Offset: 0x004D9583
		private static bool IsShareByLinkEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
		{
			return SPCollaborationTypesHelper.IsShareByLinkEnabledOnSiteSubscription(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, TenantSettingsReadMode.RequestCache);
		}

		// Token: 0x0600C02C RID: 49196 RVA: 0x004DB390 File Offset: 0x004D9590
		private static bool IsShareByLinkEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp, TenantSettingsReadMode readMode)
		{
			bool flag = SPCollaborationTypesHelper.GuestSharingEnabledOnFarm();
			if (flag && siteSubscription != null)
			{
				SPCollaborationTypes tenantLevelCollaborationType = SPCollaborationTypesHelper.GetTenantLevelCollaborationType(siteSubscription, readMode);
				SPCollaborationTypes maxCollaborationTypeForSite = SPCollaborationTypesHelper.GetMaxCollaborationTypeForSite(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, readMode);
				flag = tenantLevelCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink && maxCollaborationTypeForSite == SPCollaborationTypes.ExtranetWithShareByLink;
			}
			return flag;
		}

		// Token: 0x0600C02D RID: 49197 RVA: 0x004DB3CD File Offset: 0x004D95CD
		public static bool IsShareByEmailUIEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, SPSite site)
		{
			return SPCollaborationTypesHelper.IsShareByEmailUIEnabledOnSiteSubscription(siteSubscription, site.HostHeaderIsSiteName, site.ServerRelativeUrl, site.WebApplication);
		}

		// Token: 0x0600C02E RID: 49198 RVA: 0x004DB3E7 File Offset: 0x004D95E7
		private static bool IsShareByEmailUIEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
		{
			return SPCollaborationTypesHelper.IsShareByEmailUIEnabledOnSiteSubscription(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, TenantSettingsReadMode.RequestCache);
		}

		// Token: 0x0600C02F RID: 49199 RVA: 0x004DB3F3 File Offset: 0x004D95F3
		private static bool IsShareByEmailUIEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp, TenantSettingsReadMode readMode)
		{
			return SPCollaborationTypesHelper.GuestSharingUIEnabledOnFarm() && SPCollaborationTypesHelper.IsShareByEmailEnabledCore(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, readMode);
		}

		// Token: 0x0600C030 RID: 49200 RVA: 0x004DB409 File Offset: 0x004D9609
		public static bool IsShareByLinkUIEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, SPSite site)
		{
			return SPCollaborationTypesHelper.GuestSharingUIEnabledOnFarm() && SPCollaborationTypesHelper.IsShareByLinkEnabledOnSiteSubscription(siteSubscription, site);
		}

		// Token: 0x0600C031 RID: 49201 RVA: 0x004DB41B File Offset: 0x004D961B
		public static SPCollaborationTypes GetMaxCollaborationTypeForPrefix(SPSiteSubscription siteSubscription, string prefix)
		{
			return SPCollaborationTypesHelper.GetMaxCollaborationTypeForPrefix(siteSubscription, prefix, TenantSettingsReadMode.RequestCache);
		}

		// Token: 0x0600C032 RID: 49202 RVA: 0x004DB428 File Offset: 0x004D9628
		public static SPCollaborationTypes GetMaxCollaborationTypeForPrefix(SPSiteSubscription siteSubscription, string prefix, TenantSettingsReadMode readMode)
		{
			SPCollaborationTypes spcollaborationTypes = SPCollaborationTypes.ExtranetWithShareByLink;
			SPCollaborationTypesHelper.PrefixSharingMap<SPCollaborationTypes> prefixSharingMap = SPCollaborationTypesHelper.PrefixSharingMap<SPCollaborationTypes>.Deserialize(siteSubscription, "SitePrefixSharingMap", readMode, new SPCollaborationTypesHelper.IsValidEnum<SPCollaborationTypes>(SPCollaborationTypesHelper.IsLimitedCollaborationTypeValidator));
			if (prefixSharingMap != null && prefixSharingMap.ContainsKey(prefix))
			{
				spcollaborationTypes = prefixSharingMap[prefix];
			}
			return spcollaborationTypes;
		}

		// Token: 0x0600C033 RID: 49203 RVA: 0x004DB468 File Offset: 0x004D9668
		private static void AuditPrefixCollaborationType(string prefix, SPCollaborationTypes oldCollaborationType, SPCollaborationTypes newCollaborationType)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			if (oldCollaborationType == newCollaborationType)
			{
				ULS.SendTraceTag(23212365U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "AuditPrefixCollaborationType: Skip auditing due to no change on collaboration type. OldValue: '{0}'. NewValue: '{1}'.", new object[] { oldCollaborationType, newCollaborationType });
				return;
			}
			SPAuditContext spauditContext = new SPAuditContext();
			spauditContext.ModifiedProperties.Add<SPCollaborationTypes>(prefix + " CollabType setting", oldCollaborationType, newCollaborationType, null);
			spauditContext.SetCurrentUserAsOriginatingUser();
			SharePointAuditRecord.WriteTenantItem(SharePointAuditOperation.SharingPolicyChanged, spauditContext);
		}

		// Token: 0x0600C034 RID: 49204 RVA: 0x004DB4E0 File Offset: 0x004D96E0
		internal static bool IsShareByLinkEnabled(SPSite.BitField flags, SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp, TenantSettingsReadMode readMode = TenantSettingsReadMode.RequestCache)
		{
			bool flag = (flags & SPSite.BitField.shareByLinkEnabled) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			if (flag)
			{
				flag = SPCollaborationTypesHelper.IsShareByLinkEnabledOnSiteSubscription(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, readMode);
			}
			return flag;
		}

		// Token: 0x0600C035 RID: 49205 RVA: 0x004DB509 File Offset: 0x004D9709
		internal static bool IsInternalShareByLinkEnabled(SPSite.BitField flags)
		{
			return (flags & SPSite.BitField.shareByLinkEnabled) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
		}

		// Token: 0x0600C036 RID: 49206 RVA: 0x004DB515 File Offset: 0x004D9715
		internal static bool IsInternalShareByEmailEnabled(SPSite.BitField flags)
		{
			return (flags & ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission)) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
		}

		// Token: 0x0600C037 RID: 49207 RVA: 0x004DB524 File Offset: 0x004D9724
		internal static bool IsShareByEmailEnabled(SPSite.BitField flags, SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
		{
			bool flag = (flags & ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission)) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			if (flag)
			{
				flag = SPCollaborationTypesHelper.IsShareByEmailUIEnabledOnSiteSubscription(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp);
			}
			return flag;
		}

		// Token: 0x0600C038 RID: 49208 RVA: 0x004DB54B File Offset: 0x004D974B
		internal static bool IsInternalAllowGuestUserSignIn(SPSite.SiteFlags2Field flags2)
		{
			return (flags2 & SPSite.SiteFlags2Field.AllowGuestUserSignIn) > (SPSite.SiteFlags2Field)0L;
		}

		// Token: 0x0600C039 RID: 49209 RVA: 0x004DB558 File Offset: 0x004D9758
		internal static bool IsAllowGuestUserSignIn(SPSite.SiteFlags2Field flags2, SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
		{
			bool flag = (flags2 & SPSite.SiteFlags2Field.AllowGuestUserSignIn) > (SPSite.SiteFlags2Field)0L;
			if (flag && siteSubscription != null)
			{
				SPCollaborationTypes tenantLevelCollaborationType = SPCollaborationTypesHelper.GetTenantLevelCollaborationType(siteSubscription, TenantSettingsReadMode.RequestCache);
				SPCollaborationTypes maxCollaborationTypeForSite = SPCollaborationTypesHelper.GetMaxCollaborationTypeForSite(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, TenantSettingsReadMode.RequestCache);
				flag = (maxCollaborationTypeForSite == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly || maxCollaborationTypeForSite == SPCollaborationTypes.Extranet || maxCollaborationTypeForSite == SPCollaborationTypes.ExtranetWithShareByLink) && (tenantLevelCollaborationType == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly || tenantLevelCollaborationType == SPCollaborationTypes.Extranet || tenantLevelCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink);
			}
			return flag;
		}

		// Token: 0x0600C03A RID: 49210 RVA: 0x004DB5AC File Offset: 0x004D97AC
		public static SPCollaborationTypes GetSiteCollaborationType(SPSite site)
		{
			SPCollaborationTypes spcollaborationTypes = SPCollaborationTypes.None;
			if (site == null)
			{
				return spcollaborationTypes;
			}
			return SPCollaborationTypesHelper.GetSiteCollaborationType(site.Flags, site.Flags2);
		}

		// Token: 0x0600C03B RID: 49211 RVA: 0x004DB5D4 File Offset: 0x004D97D4
		internal static SPCollaborationTypes GetSiteCollaborationType(SPSiteInfo siteInfo, SPSiteSubscription siteSubscription, SPWebApplication webApp)
		{
			SPCollaborationTypes spcollaborationTypes = SPCollaborationTypes.None;
			if (siteInfo == null)
			{
				return spcollaborationTypes;
			}
			SPSite.BitField siteFlags = (SPSite.BitField)siteInfo.SiteFlags;
			SPSite.SiteFlags2Field siteFlags2 = siteInfo.SiteFlags2;
			return SPCollaborationTypesHelper.GetSiteCollaborationType(siteFlags, siteFlags2);
		}

		// Token: 0x0600C03C RID: 49212 RVA: 0x004DB600 File Offset: 0x004D9800
		private static SPCollaborationTypes GetSiteCollaborationType(SPSite.BitField flags, SPSite.SiteFlags2Field flags2)
		{
			SPCollaborationTypes spcollaborationTypes = SPCollaborationTypes.None;
			bool flag = SPCollaborationTypesHelper.IsInternalShareByLinkEnabled(flags);
			bool flag2 = SPCollaborationTypesHelper.IsInternalShareByEmailEnabled(flags);
			bool flag3 = SPCollaborationTypesHelper.IsInternalAllowGuestUserSignIn(flags2);
			if (flag2 && flag)
			{
				spcollaborationTypes = SPCollaborationTypes.ExtranetWithShareByLink;
			}
			else if (flag2 && !flag)
			{
				spcollaborationTypes = SPCollaborationTypes.Extranet;
			}
			else if (!flag2 && !flag && !flag3)
			{
				spcollaborationTypes = SPCollaborationTypes.Intranet;
			}
			else if (!flag2 && !flag && flag3)
			{
				spcollaborationTypes = SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly;
			}
			else
			{
				ULS.SendTraceTag(17647744U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "This is not supported. We shouldn't have the case where InternalShareByEmailEnabled is '{0}', InternalShareByLinkEnabled is '{1}' and InternalAllowShareByEmailtoGuest is '{2}'", new object[] { flag2, flag, flag3 });
			}
			return spcollaborationTypes;
		}

		// Token: 0x0600C03D RID: 49213 RVA: 0x004DB694 File Offset: 0x004D9894
		public static bool TryParseCollaborationType(SPSite site, SPCollaborationTypes collaborationType, out bool? shareByEmailEnabled, out bool? shareByLinkEnabled, out bool? allowGuestUserSignIn)
		{
			bool flag = false;
			shareByEmailEnabled = null;
			shareByLinkEnabled = null;
			allowGuestUserSignIn = null;
			switch (collaborationType)
			{
			case SPCollaborationTypes.None:
				break;
			case SPCollaborationTypes.Intranet:
				shareByEmailEnabled = new bool?(false);
				shareByLinkEnabled = new bool?(false);
				allowGuestUserSignIn = new bool?(false);
				flag = true;
				break;
			case SPCollaborationTypes.Extranet:
				shareByEmailEnabled = new bool?(true);
				shareByLinkEnabled = new bool?(false);
				allowGuestUserSignIn = new bool?(true);
				flag = true;
				break;
			default:
				if (collaborationType != SPCollaborationTypes.ExtranetWithShareByLink)
				{
					if (collaborationType != SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly)
					{
						shareByEmailEnabled = new bool?(false);
						shareByLinkEnabled = new bool?(false);
						allowGuestUserSignIn = new bool?(false);
						flag = true;
					}
					else
					{
						shareByEmailEnabled = new bool?(false);
						shareByLinkEnabled = new bool?(false);
						allowGuestUserSignIn = new bool?(true);
						flag = true;
					}
				}
				else
				{
					shareByEmailEnabled = new bool?(true);
					shareByLinkEnabled = new bool?(true);
					allowGuestUserSignIn = new bool?(true);
					flag = true;
				}
				break;
			}
			return flag;
		}

		// Token: 0x0600C03E RID: 49214 RVA: 0x004DB7B0 File Offset: 0x004D99B0
		public static void SetSiteCollaborationType(SPSite site, SPCollaborationTypes collaborationType)
		{
			if (site == null || site.SiteSubscription == null)
			{
				return;
			}
			ULS.SendTraceTag(18112658U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SetSiteCollaborationType: Begin. SiteId: '{0}'. CollaborationType: '{1}'.", new object[] { site.ID, collaborationType });
			SPCollaborationTypes siteCollaborationType = SPCollaborationTypesHelper.GetSiteCollaborationType(site);
			bool? flag = new bool?(false);
			bool? flag2 = new bool?(false);
			bool? flag3 = new bool?(false);
			if (!SPCollaborationTypesHelper.TryParseCollaborationType(site, collaborationType, out flag, out flag2, out flag3))
			{
				ULS.SendTraceTag(17647746U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetSiteCollaborationType: Failed to parse collaboration type: '{0}'.", new object[] { collaborationType });
				throw new InvalidOperationException();
			}
			using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(SPAuditSuppressionFlags.SkipSharingPolicyAudit, null))
			{
				if (flag != null)
				{
					site.InternalShareByEmailEnabled = flag.Value;
				}
				if (flag2 != null)
				{
					site.ShareByLinkEnabled = flag2.Value;
				}
				if (flag3 != null)
				{
					site.AllowGuestUserSignIn = flag3.Value;
				}
			}
			SPSiteSubscriptionAuditHelper.AuditCollaborationType(site, siteCollaborationType, collaborationType, null);
		}

		// Token: 0x0600C03F RID: 49215 RVA: 0x004DB8EC File Offset: 0x004D9AEC
		public static SPCollaborationTypes ExtractCollaborationTypeFromString(string text)
		{
			SPCollaborationTypes spcollaborationTypes;
			if (!Enum.TryParse<SPCollaborationTypes>(text, true, out spcollaborationTypes))
			{
				spcollaborationTypes = SPCollaborationTypes.None;
			}
			return spcollaborationTypes;
		}

		// Token: 0x0600C040 RID: 49216 RVA: 0x004DB908 File Offset: 0x004D9B08
		private static void LogAbsentTenantSettingsProperty(string propertyName)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "'{0}' property in tenant cannot be retrieved, because the tenant settings don't exist, or property doesn't exist, or it's not of the intended type.", new object[] { propertyName });
			ULS.SendTraceTag(5566733U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
		}

		// Token: 0x0600C041 RID: 49217 RVA: 0x004DB944 File Offset: 0x004D9B44
		private static void LogTenantSettingsPropertyValue(string propertyName, object propertyValue)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "'{0}' property in tenant is being reported as: {1}.", new object[] { propertyName, propertyValue });
			ULS.SendTraceTag(5566736U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
		}

		// Token: 0x0600C042 RID: 49218 RVA: 0x004DB984 File Offset: 0x004D9B84
		private static void GetSiteSubscriptionProperty(SPSiteSubscription siteSubscription, SPCollaborationTypesHelper.GetPropertyCallback callback)
		{
			if (siteSubscription != null)
			{
				SPSiteSubscriptionSettings spsiteSubscriptionSettings = siteSubscription.SharingSettings.SiteSubscriptionSettings;
				if (spsiteSubscriptionSettings == null)
				{
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenUseSssCache))
					{
						spsiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, false);
					}
					else
					{
						spsiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
					}
				}
				if (spsiteSubscriptionSettings != null)
				{
					callback(spsiteSubscriptionSettings);
				}
			}
		}

		// Token: 0x0600C043 RID: 49219 RVA: 0x004DBA70 File Offset: 0x004D9C70
		public static T GetSiteSubscriptionSetting<T>(SPSiteSubscription siteSubscription, string propertyName, T defaultValue, TenantSettingsReadMode readMode) where T : struct, IConvertible
		{
			T value = defaultValue;
			if (siteSubscription != null)
			{
				string valueString;
				SPCollaborationTypesHelper.GetSiteSubscriptionPropertyCore(siteSubscription, readMode, delegate(SPSiteSubscriptionSettings subscriptionSettings)
				{
					if (!subscriptionSettings.TryGetProperty(propertyName, out valueString))
					{
						SPCollaborationTypesHelper.LogAbsentTenantSettingsProperty(propertyName);
						return;
					}
					if (!Enum.TryParse<T>(valueString, true, out value))
					{
						string text2 = string.Concat(new string[]
						{
							"The property:",
							propertyName,
							" stored in Subscription property bag is not of type:",
							typeof(T).ToString(),
							"."
						});
						SPCollaborationTypesHelper.LogUnexpectedMessage(text2);
						return;
					}
					SPCollaborationTypesHelper.LogTenantSettingsPropertyValue(propertyName, valueString);
				});
			}
			else
			{
				string text = string.Format("SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{0}'. Property name: '{1}'.", defaultValue, propertyName);
				SPCollaborationTypesHelper.LogVerboseMessage(text);
			}
			return value;
		}

		// Token: 0x0600C044 RID: 49220 RVA: 0x004DBB1C File Offset: 0x004D9D1C
		public static string GetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, string defaultValue, TenantSettingsReadMode readMode)
		{
			string value = defaultValue;
			if (siteSubscription != null)
			{
				SPCollaborationTypesHelper.GetSiteSubscriptionPropertyCore(siteSubscription, readMode, delegate(SPSiteSubscriptionSettings subscriptionSettings)
				{
					if (!subscriptionSettings.TryGetProperty(propertyName, out value))
					{
						value = defaultValue;
						SPCollaborationTypesHelper.LogAbsentTenantSettingsProperty(propertyName);
						return;
					}
					SPCollaborationTypesHelper.LogTenantSettingsPropertyValue(propertyName, value);
				});
			}
			else
			{
				string text = string.Format("SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{0}'. Property name: '{1}'.", defaultValue, propertyName);
				SPCollaborationTypesHelper.LogVerboseMessage(text);
			}
			return value;
		}

		// Token: 0x0600C045 RID: 49221 RVA: 0x004DBBE4 File Offset: 0x004D9DE4
		public static bool GetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, bool defaultValue, TenantSettingsReadMode readMode)
		{
			bool value = defaultValue;
			if (siteSubscription != null)
			{
				SPCollaborationTypesHelper.GetSiteSubscriptionPropertyCore(siteSubscription, readMode, delegate(SPSiteSubscriptionSettings subscriptionSettings)
				{
					if (!subscriptionSettings.TryGetProperty(propertyName, out value))
					{
						value = defaultValue;
						SPCollaborationTypesHelper.LogAbsentTenantSettingsProperty(propertyName);
						return;
					}
					SPCollaborationTypesHelper.LogTenantSettingsPropertyValue(propertyName, value);
				});
			}
			else
			{
				string text = string.Format("SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{0}'. Property name: '{1}'.", defaultValue, propertyName);
				SPCollaborationTypesHelper.LogVerboseMessage(text);
			}
			return value;
		}

		// Token: 0x0600C046 RID: 49222 RVA: 0x004DBCB0 File Offset: 0x004D9EB0
		public static int GetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, int defaultValue, TenantSettingsReadMode readMode)
		{
			int value = defaultValue;
			if (siteSubscription != null)
			{
				SPCollaborationTypesHelper.GetSiteSubscriptionPropertyCore(siteSubscription, readMode, delegate(SPSiteSubscriptionSettings subscriptionSettings)
				{
					if (!subscriptionSettings.TryGetProperty(propertyName, out value))
					{
						value = defaultValue;
						SPCollaborationTypesHelper.LogAbsentTenantSettingsProperty(propertyName);
						return;
					}
					SPCollaborationTypesHelper.LogTenantSettingsPropertyValue(propertyName, value);
				});
			}
			else
			{
				string text = string.Format(CultureInfo.InvariantCulture, "SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{0}'. Property name: '{1}'.", new object[] { defaultValue, propertyName });
				SPCollaborationTypesHelper.LogVerboseMessage(text);
			}
			return value;
		}

		// Token: 0x0600C047 RID: 49223 RVA: 0x004DBD37 File Offset: 0x004D9F37
		private static void LogUnexpectedMessage(string message)
		{
			if (message == null)
			{
				return;
			}
			ULS.SendTraceTag(23367752U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, message);
		}

		// Token: 0x0600C048 RID: 49224 RVA: 0x004DBD4F File Offset: 0x004D9F4F
		private static void LogVerboseMessage(string message)
		{
			if (message == null)
			{
				return;
			}
			ULS.SendTraceTag(23367755U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, message);
		}

		// Token: 0x0600C049 RID: 49225 RVA: 0x004DBD67 File Offset: 0x004D9F67
		private static void LogAbsentSiteSubscription(string message)
		{
			ULS.SendTraceTag(23367759U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, message);
		}

		// Token: 0x0600C04A RID: 49226 RVA: 0x004DBD7C File Offset: 0x004D9F7C
		private static void GetSiteSubscriptionPropertyCore(SPSiteSubscription siteSubscription, TenantSettingsReadMode readMode, SPCollaborationTypesHelper.GetPropertyCallback callback)
		{
			if (siteSubscription == null)
			{
				ULS.SendTraceTag(23367766U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCollaborationTypesHelper.GetSiteSubscriptionPropertyCore: siteSubscription is null and can not get site subscription property.");
				return;
			}
			ULS.SendTraceTag(23367763U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPCollaborationTypesHelper.GetSiteSubscriptionPropertyCore: SiteSubscriptionSettings for site subscription: {0} read mode: {1}.", new object[]
			{
				siteSubscription.Id.Id,
				readMode
			});
			SPSiteSubscriptionSettings spsiteSubscriptionSettings;
			switch (readMode)
			{
			case TenantSettingsReadMode.Store:
				spsiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, false);
				break;
			case TenantSettingsReadMode.StoreCache:
				spsiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, true);
				break;
			case TenantSettingsReadMode.RequestCache:
				spsiteSubscriptionSettings = siteSubscription.SharingSettings.SiteSubscriptionSettings;
				if (spsiteSubscriptionSettings == null)
				{
					ULS.SendTraceTag(23367764U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCollaborationTypesHelper.GetSiteSubscriptionPropertyCore: Fall back to store to get SiteSubscriptionSettings for site subscription: {0} read mode: {1}.", new object[]
					{
						siteSubscription.Id.Id,
						readMode
					});
					spsiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, false);
				}
				break;
			default:
				spsiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, true);
				break;
			}
			if (spsiteSubscriptionSettings != null)
			{
				callback(spsiteSubscriptionSettings);
				return;
			}
			ULS.SendTraceTag(23367765U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCollaborationTypesHelper.GetSiteSubscriptionPropertyCore: subscriptionSettings is null and can not get site subscription property for site subscription:{0}, site subscription setting read mode: {1}.", new object[]
			{
				siteSubscription.Id.Id,
				readMode
			});
		}

		// Token: 0x0600C04B RID: 49227 RVA: 0x004DBEB0 File Offset: 0x004DA0B0
		private static void GetSiteSubscriptionPropertyCached(SPSiteSubscription siteSubscription, SPCollaborationTypesHelper.GetPropertyCallback callback)
		{
			if (siteSubscription != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, true);
				if (settings != null)
				{
					callback(settings);
				}
			}
		}

		// Token: 0x0600C04C RID: 49228 RVA: 0x004DBEFC File Offset: 0x004DA0FC
		private static void SetSiteSubscriptionProperty(SPSiteSubscription siteSubscription, SPCollaborationTypesHelper.SetPropertyCallback callback, string propertyName = null, string newValue = null)
		{
			if (siteSubscription != null)
			{
				SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
				if (local != null)
				{
					SPSiteSubscriptionPropertyCollection subscriptionPropertyColl = local.GetProperties(siteSubscription);
					bool flag = false;
					if (!string.IsNullOrEmpty(propertyName))
					{
						Action action = delegate
						{
							callback(subscriptionPropertyColl);
						};
						SPSiteSubscriptionAuditHelper.HandleSetSiteSubscriptionSettingAudit(propertyName, action, subscriptionPropertyColl, newValue);
						flag = true;
					}
					if (!flag)
					{
						callback(subscriptionPropertyColl);
						return;
					}
				}
			}
			else
			{
				string text = "Site subscription for the current tenant does not exist.";
				ULS.SendTraceTag(2131526U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
			}
		}

		// Token: 0x0600C04D RID: 49229 RVA: 0x004DBFFC File Offset: 0x004DA1FC
		public static bool GetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, bool defaultValue)
		{
			bool value = defaultValue;
			if (siteSubscription != null)
			{
				SPCollaborationTypesHelper.GetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
				{
					if (!subscriptionSettings.TryGetProperty(propertyName, out value))
					{
						value = defaultValue;
						SPCollaborationTypesHelper.LogAbsentTenantSettingsProperty(propertyName);
						return;
					}
					SPCollaborationTypesHelper.LogTenantSettingsPropertyValue(propertyName, value);
				});
			}
			else
			{
				string text = string.Format("SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{0}'. Property name: '{1}'.", defaultValue, propertyName);
				ULS.SendTraceTag(16827531U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			}
			return value;
		}

		// Token: 0x0600C04E RID: 49230 RVA: 0x004DC0D4 File Offset: 0x004DA2D4
		public static bool GetSiteSubscriptionSettingCached(SPSiteSubscription siteSubscription, string propertyName, bool defaultValue)
		{
			bool value = defaultValue;
			if (siteSubscription != null)
			{
				SPCollaborationTypesHelper.GetSiteSubscriptionPropertyCached(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
				{
					if (!subscriptionSettings.TryGetProperty(propertyName, out value))
					{
						value = defaultValue;
						SPCollaborationTypesHelper.LogAbsentTenantSettingsProperty(propertyName);
						return;
					}
					SPCollaborationTypesHelper.LogTenantSettingsPropertyValue(propertyName, value);
				});
			}
			else
			{
				string text = string.Format("SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{0}'. Property name: '{1}'.", defaultValue, propertyName);
				ULS.SendTraceTag(20555350U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			}
			return value;
		}

		// Token: 0x0600C04F RID: 49231 RVA: 0x004DC19C File Offset: 0x004DA39C
		public static string GetSiteSubscriptionSettingCached(SPSiteSubscription siteSubscription, string propertyName, string defaultValue)
		{
			string value = defaultValue;
			if (siteSubscription != null)
			{
				SPCollaborationTypesHelper.GetSiteSubscriptionPropertyCached(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
				{
					if (!subscriptionSettings.TryGetProperty(propertyName, out value))
					{
						value = defaultValue;
						SPCollaborationTypesHelper.LogAbsentTenantSettingsProperty(propertyName);
						return;
					}
					SPCollaborationTypesHelper.LogTenantSettingsPropertyValue(propertyName, value);
				});
			}
			else
			{
				string text = string.Format("SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{0}'. Property name: '{1}'.", defaultValue, propertyName);
				ULS.SendTraceTag(23352070U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			}
			return value;
		}

		// Token: 0x0600C050 RID: 49232 RVA: 0x004DC270 File Offset: 0x004DA470
		public static int GetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, int defaultValue)
		{
			int value = defaultValue;
			if (siteSubscription != null)
			{
				SPCollaborationTypesHelper.GetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
				{
					if (!subscriptionSettings.TryGetProperty(propertyName, out value))
					{
						value = defaultValue;
						SPCollaborationTypesHelper.LogAbsentTenantSettingsProperty(propertyName);
						return;
					}
					SPCollaborationTypesHelper.LogTenantSettingsPropertyValue(propertyName, value);
				});
			}
			else
			{
				string text = string.Format(CultureInfo.InvariantCulture, "SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{0}'. Property name: '{1}'.", new object[] { defaultValue, propertyName });
				ULS.SendTraceTag(17158222U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			}
			return value;
		}

		// Token: 0x0600C051 RID: 49233 RVA: 0x004DC324 File Offset: 0x004DA524
		public static void SetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, int value)
		{
			string text;
			if (siteSubscription != null)
			{
				text = string.Format("Setting site subscription property: '{0}'. New value: '{1}'.", propertyName, value);
				ULS.SendTraceTag(18430157U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
				SPCollaborationTypesHelper.SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
				{
					propertyCollection.SetValue(propertyName, value);
					propertyCollection.Update();
				}, propertyName, value.ToString(CultureInfo.InvariantCulture));
				return;
			}
			text = string.Format("SPSiteSubscription is null in SetSiteSubscriptionSetting. New value '{0}' cannot be set for property: '{1}'.", value, propertyName);
			ULS.SendTraceTag(18430161U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
		}

		// Token: 0x0600C052 RID: 49234 RVA: 0x004DC3F8 File Offset: 0x004DA5F8
		public static void SetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, bool value)
		{
			string text;
			if (siteSubscription != null)
			{
				text = string.Format("Setting site subscription property: '{0}'. New value: '{1}'.", propertyName, value);
				ULS.SendTraceTag(16827534U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
				SPCollaborationTypesHelper.SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
				{
					propertyCollection.SetValue(propertyName, value);
					propertyCollection.Update();
				}, propertyName, value.ToString(CultureInfo.InvariantCulture));
				return;
			}
			text = string.Format("SPSiteSubscription is null in SetSiteSubscriptionSetting. New value '{0}' cannot be set for property: '{1}'.", value, propertyName);
			ULS.SendTraceTag(16827537U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
		}

		// Token: 0x0600C053 RID: 49235 RVA: 0x004DC4F4 File Offset: 0x004DA6F4
		public static string GetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, string defaultValue)
		{
			string value = defaultValue;
			if (siteSubscription != null)
			{
				SPCollaborationTypesHelper.GetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
				{
					if (!subscriptionSettings.TryGetProperty(propertyName, out value))
					{
						value = defaultValue;
						SPCollaborationTypesHelper.LogAbsentTenantSettingsProperty(propertyName);
						return;
					}
					SPCollaborationTypesHelper.LogTenantSettingsPropertyValue(propertyName, value);
				});
			}
			else
			{
				string text = string.Format("SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{0}'. Property name: '{1}'.", defaultValue, propertyName);
				ULS.SendTraceTag(16827540U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			}
			return value;
		}

		// Token: 0x0600C054 RID: 49236 RVA: 0x004DC590 File Offset: 0x004DA790
		public static void SetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, string value)
		{
			string text;
			if (siteSubscription != null)
			{
				text = string.Format("Setting site subscription property: '{0}'. New value: '{1}'.", propertyName, value);
				ULS.SendTraceTag(16827543U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
				SPCollaborationTypesHelper.SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
				{
					propertyCollection.SetValue(propertyName, value);
					propertyCollection.Update();
				}, propertyName, value);
				return;
			}
			text = string.Format("SPSiteSubscription is null in SetSiteSubscriptionSetting. New value '{0}' cannot be set for property: '{1}'.", value, propertyName);
			ULS.SendTraceTag(16827546U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
		}

		// Token: 0x0600C055 RID: 49237 RVA: 0x004DC6A4 File Offset: 0x004DA8A4
		public static T GetSiteSubscriptionSetting<T>(SPSiteSubscription siteSubscription, string propertyName, T defaultValue) where T : struct, IConvertible
		{
			T value = defaultValue;
			if (siteSubscription != null)
			{
				string valueString;
				SPCollaborationTypesHelper.GetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
				{
					if (!subscriptionSettings.TryGetProperty(propertyName, out valueString))
					{
						SPCollaborationTypesHelper.LogAbsentTenantSettingsProperty(propertyName);
						return;
					}
					if (!Enum.TryParse<T>(valueString, true, out value))
					{
						string text2 = "The collaboration key type stored in Subscription property bag is not of String Type.";
						ULS.SendTraceTag(16827549U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text2);
						return;
					}
					SPCollaborationTypesHelper.LogTenantSettingsPropertyValue(propertyName, valueString);
				});
			}
			else
			{
				string text = string.Format("SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{0}'. Property name: '{1}'.", defaultValue, propertyName);
				ULS.SendTraceTag(16827552U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			}
			return value;
		}

		// Token: 0x0600C056 RID: 49238 RVA: 0x004DC744 File Offset: 0x004DA944
		public static void SetSiteSubscriptionSetting<T>(SPSiteSubscription siteSubscription, string propertyName, T value) where T : struct, IConvertible
		{
			string text;
			if (siteSubscription != null)
			{
				text = string.Format("Setting site subscription enum property: '{0}'. New value: '{1}'.", propertyName, value);
				ULS.SendTraceTag(16827555U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
				string valueString = Enum.GetName(typeof(T), value);
				SPCollaborationTypesHelper.SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
				{
					propertyCollection.SetValue(propertyName, valueString);
					propertyCollection.Update();
				}, propertyName, valueString);
				return;
			}
			text = string.Format("SPSiteSubscription is null in SetSiteSubscriptionSetting. New value '{0}' cannot be set for property: '{1}'.", value, propertyName);
			ULS.SendTraceTag(16827586U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
		}

		// Token: 0x0600C057 RID: 49239 RVA: 0x004DC7FC File Offset: 0x004DA9FC
		public static bool GetStringSubscriptionSettingAsBool(SPSiteSubscription siteSubscription, SPCollaborationTypesHelper.PropertyName propertyName, bool defaultValue)
		{
			bool flag = defaultValue;
			if (!SPCollaborationTypesHelper.PropertyNameToSubscriptionSettingDictionary.ContainsKey(propertyName))
			{
				throw new InvalidOperationException(string.Format("Property name not supported: '{0}'.", propertyName));
			}
			try
			{
				string siteSubscriptionSetting = SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, SPCollaborationTypesHelper.PropertyNameToSubscriptionSettingDictionary[propertyName], string.Empty, TenantSettingsReadMode.RequestCache);
				if (!bool.TryParse(siteSubscriptionSetting, out flag))
				{
					flag = defaultValue;
				}
			}
			catch (InvalidCastException)
			{
				flag = SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, SPCollaborationTypesHelper.PropertyNameToSubscriptionSettingDictionary[propertyName], defaultValue);
			}
			return flag;
		}

		// Token: 0x0600C058 RID: 49240 RVA: 0x004DC87C File Offset: 0x004DAA7C
		public static void SetStringSubscriptionSettingFromBool(SPSiteSubscription siteSubscription, SPCollaborationTypesHelper.PropertyName propertyName, bool value)
		{
			if (!SPCollaborationTypesHelper.PropertyNameToSubscriptionSettingDictionary.ContainsKey(propertyName))
			{
				throw new InvalidOperationException(string.Format("Property name not supported: '{0}'.", propertyName));
			}
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, SPCollaborationTypesHelper.PropertyNameToSubscriptionSettingDictionary[propertyName], value.ToString());
		}

		// Token: 0x0600C059 RID: 49241 RVA: 0x004DC8BC File Offset: 0x004DAABC
		private static NoACP GetTenantNoACP(SPSiteSubscription siteSubscription, SPSite site, out bool isValid)
		{
			NoACP noACP = NoACP.NotTenantControlled;
			isValid = false;
			string prefixForSite = SPCollaborationTypesHelper.GetPrefixForSite(site);
			if (!string.IsNullOrWhiteSpace(prefixForSite))
			{
				SPCollaborationTypesHelper.PrefixSharingMap<NoACP> prefixSharingMap = SPCollaborationTypesHelper.PrefixSharingMap<NoACP>.Deserialize(siteSubscription, "SitePrefixNoACPMap", null);
				if (prefixSharingMap != null)
				{
					bool flag;
					noACP = prefixSharingMap.GetEnumForPrefix(prefixForSite, NoACP.NotTenantControlled, out flag);
					SPCollaborationTypesHelper.OverrideDefaultNoAcpForMySite(prefixForSite, ref noACP, ref flag);
					isValid = !flag;
				}
			}
			return noACP;
		}

		// Token: 0x0600C05A RID: 49242 RVA: 0x004DC90C File Offset: 0x004DAB0C
		private static NoACP GetTenantNoACP(SPSiteSubscriptionSettings subscriptionSettings, SPSiteSubscription siteSubscription, SPSite site, out bool isValid)
		{
			NoACP noACP = NoACP.NotTenantControlled;
			isValid = false;
			string prefixForSite = SPCollaborationTypesHelper.GetPrefixForSite(site);
			if (!string.IsNullOrWhiteSpace(prefixForSite))
			{
				SPCollaborationTypesHelper.PrefixSharingMap<NoACP> prefixSharingMap = SPCollaborationTypesHelper.PrefixSharingMap<NoACP>.Deserialize(subscriptionSettings, siteSubscription, "SitePrefixNoACPMap", null);
				if (prefixSharingMap != null)
				{
					bool flag;
					noACP = prefixSharingMap.GetEnumForPrefix(prefixForSite, NoACP.NotTenantControlled, out flag);
					SPCollaborationTypesHelper.OverrideDefaultNoAcpForMySite(prefixForSite, ref noACP, ref flag);
					isValid = !flag;
				}
			}
			return noACP;
		}

		// Token: 0x0600C05B RID: 49243 RVA: 0x004DC95C File Offset: 0x004DAB5C
		public static NoACP GetTenantNoACPForPrefix(SPSiteSubscription siteSubscription, string prefix)
		{
			NoACP noACP = NoACP.NotTenantControlled;
			SPCollaborationTypesHelper.PrefixSharingMap<NoACP> prefixSharingMap = SPCollaborationTypesHelper.PrefixSharingMap<NoACP>.Deserialize(siteSubscription, "SitePrefixNoACPMap", null);
			if (prefixSharingMap != null)
			{
				bool flag;
				noACP = prefixSharingMap.GetEnumForPrefix(prefix, NoACP.NotTenantControlled, out flag);
				SPCollaborationTypesHelper.OverrideDefaultNoAcpForMySite(prefix, ref noACP, ref flag);
			}
			return noACP;
		}

		// Token: 0x0600C05C RID: 49244 RVA: 0x004DC994 File Offset: 0x004DAB94
		public static NoACP GetTenantNoACPForPrefix(SPSiteSubscriptionSettings subscriptionSettings, SPSiteSubscription siteSubscription, string prefix)
		{
			NoACP noACP = NoACP.NotTenantControlled;
			SPCollaborationTypesHelper.PrefixSharingMap<NoACP> prefixSharingMap = SPCollaborationTypesHelper.PrefixSharingMap<NoACP>.Deserialize(subscriptionSettings, siteSubscription, "SitePrefixNoACPMap", null);
			if (prefixSharingMap != null)
			{
				bool flag;
				noACP = prefixSharingMap.GetEnumForPrefix(prefix, NoACP.NotTenantControlled, out flag);
				SPCollaborationTypesHelper.OverrideDefaultNoAcpForMySite(prefix, ref noACP, ref flag);
			}
			return noACP;
		}

		// Token: 0x0600C05D RID: 49245 RVA: 0x004DCA08 File Offset: 0x004DAC08
		public static NoACP GetNoACPForKnownSite(SPSiteSubscription siteSubscription, string propertyName)
		{
			NoACP result = NoACP.NotTenantControlled;
			SPCollaborationTypesHelper.GetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				bool flag = false;
				if (subscriptionSettings.TryGetProperty(propertyName, out flag))
				{
					result = (flag ? NoACP.Enabled : NoACP.Disabled);
					return;
				}
				result = NoACP.NotTenantControlled;
			});
			return result;
		}

		// Token: 0x0600C05E RID: 49246 RVA: 0x004DCA44 File Offset: 0x004DAC44
		public static NoACP GetNoACPForKnownSite(SPSiteSubscriptionSettings subscriptionSettings, string propertyName)
		{
			bool flag = false;
			NoACP noACP;
			if (subscriptionSettings.TryGetProperty(propertyName, out flag))
			{
				noACP = (flag ? NoACP.Enabled : NoACP.Disabled);
			}
			else
			{
				noACP = NoACP.NotTenantControlled;
			}
			return noACP;
		}

		// Token: 0x0600C05F RID: 49247 RVA: 0x004DCA70 File Offset: 0x004DAC70
		public static void SetTenantNoACP(SPSiteSubscription siteSubscription, SPSite site, NoACP noACPValue)
		{
			SPCollaborationTypesHelper.PrefixSharingMap<NoACP> prefixSharingMap = SPCollaborationTypesHelper.PrefixSharingMap<NoACP>.Deserialize(siteSubscription, "SitePrefixNoACPMap", null);
			if (prefixSharingMap != null)
			{
				prefixSharingMap.SetEnumForSite(site, noACPValue);
			}
		}

		// Token: 0x0600C060 RID: 49248 RVA: 0x004DCAD4 File Offset: 0x004DACD4
		public static void SetSSSCRootNoACPNoThrow(SPSiteSubscription siteSubscription, NoACP newNoACPValue)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
			{
				if (newNoACPValue == NoACP.NotTenantControlled)
				{
					propertyCollection.Remove("SSSCNoACP");
				}
				else
				{
					propertyCollection.SetValue("SSSCNoACP", newNoACPValue == NoACP.Enabled);
				}
				propertyCollection.Update();
			}, null, null);
		}

		// Token: 0x0600C061 RID: 49249 RVA: 0x004DCB04 File Offset: 0x004DAD04
		public static void SetTenantNoACPForPrefix(SPSiteSubscription siteSubscription, string prefix, NoACP noACPValue)
		{
			SPCollaborationTypesHelper.PrefixSharingMap<NoACP> prefixSharingMap = SPCollaborationTypesHelper.PrefixSharingMap<NoACP>.Deserialize(siteSubscription, "SitePrefixNoACPMap", null);
			if (prefixSharingMap != null)
			{
				prefixSharingMap.SetEnumForPrefix(prefix, noACPValue);
			}
		}

		// Token: 0x0600C062 RID: 49250 RVA: 0x004DCB2C File Offset: 0x004DAD2C
		private static SPBasePermissions ApplyNoACPToPermissions(NoACP noACPValue, SPBasePermissions initialPermissions)
		{
			SPBasePermissions spbasePermissions = initialPermissions;
			switch (noACPValue)
			{
			case NoACP.Disabled:
				spbasePermissions &= ~SPBasePermissions.AddAndCustomizePages;
				break;
			case NoACP.Enabled:
				spbasePermissions |= SPBasePermissions.AddAndCustomizePages;
				break;
			default:
				if (noACPValue != NoACP.NotTenantControlled)
				{
					ULS.SendTraceTag(3973456U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Not Tenant Controlled should be the only other setting. Encountered: " + noACPValue.ToString());
				}
				break;
			}
			return spbasePermissions;
		}

		// Token: 0x0600C063 RID: 49251 RVA: 0x004DCB90 File Offset: 0x004DAD90
		private static SPBasePermissions GetACPAdjustedPermissionsForPrefixSite(SPSiteSubscription siteSubscription, SPSite site, SPBasePermissions initialPermissions, out bool isValid)
		{
			NoACP tenantNoACP = SPCollaborationTypesHelper.GetTenantNoACP(siteSubscription, site, out isValid);
			return SPCollaborationTypesHelper.ApplyNoACPToPermissions(tenantNoACP, initialPermissions);
		}

		// Token: 0x0600C064 RID: 49252 RVA: 0x004DCBB4 File Offset: 0x004DADB4
		private static SPBasePermissions GetACPAdjustedPermissionsForPrefixSite(SPSiteSubscriptionSettings subscriptionSettings, SPSiteSubscription siteSubscription, SPSite site, SPBasePermissions initialPermissions, out bool isValid)
		{
			NoACP tenantNoACP = SPCollaborationTypesHelper.GetTenantNoACP(subscriptionSettings, siteSubscription, site, out isValid);
			return SPCollaborationTypesHelper.ApplyNoACPToPermissions(tenantNoACP, initialPermissions);
		}

		// Token: 0x0600C065 RID: 49253 RVA: 0x004DCBD8 File Offset: 0x004DADD8
		private static SPBasePermissions TryGetACPAdjustedPermissionsForKnownSite(SPSiteSubscription siteSubscription, SPSite site, SPBasePermissions initialPermissions, out bool isValid, string portalUrl = null, string denyPermMaskGroupId = null)
		{
			SPBasePermissions spbasePermissions = initialPermissions;
			isValid = false;
			string url = site.Url;
			if (!string.IsNullOrEmpty(portalUrl))
			{
				string text = portalUrl.TrimEnd(new char[] { '/' });
				NoACP noACP = NoACP.NotTenantControlled;
				if (url.Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					isValid = true;
					noACP = SPCollaborationTypesHelper.GetNoACPForKnownSite(siteSubscription, "SSSCNoACP");
				}
				else if (!string.IsNullOrWhiteSpace(denyPermMaskGroupId))
				{
					isValid = true;
					noACP = SPCollaborationTypesHelper.GetNoACPForKnownSite(siteSubscription, denyPermMaskGroupId);
				}
				spbasePermissions = SPCollaborationTypesHelper.ApplyNoACPToPermissions(noACP, initialPermissions);
			}
			return spbasePermissions;
		}

		// Token: 0x0600C066 RID: 49254 RVA: 0x004DCC50 File Offset: 0x004DAE50
		private static SPBasePermissions TryGetACPAdjustedPermissionsForKnownSite(SPSiteSubscriptionSettings subscriptionSettings, SPSiteSubscription siteSubscription, SPSite site, SPBasePermissions initialPermissions, out bool isValid, string portalUrl = null, string denyPermMaskGroupId = null)
		{
			SPBasePermissions spbasePermissions = initialPermissions;
			isValid = false;
			string url = site.Url;
			if (!string.IsNullOrEmpty(portalUrl))
			{
				string text = portalUrl.TrimEnd(new char[] { '/' });
				NoACP noACP = NoACP.NotTenantControlled;
				if (url.Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					isValid = true;
					noACP = SPCollaborationTypesHelper.GetNoACPForKnownSite(subscriptionSettings, "SSSCNoACP");
				}
				else if (!string.IsNullOrWhiteSpace(denyPermMaskGroupId))
				{
					isValid = true;
					noACP = SPCollaborationTypesHelper.GetNoACPForKnownSite(subscriptionSettings, denyPermMaskGroupId);
				}
				spbasePermissions = SPCollaborationTypesHelper.ApplyNoACPToPermissions(noACP, initialPermissions);
			}
			return spbasePermissions;
		}

		// Token: 0x0600C067 RID: 49255 RVA: 0x004DCCCC File Offset: 0x004DAECC
		public static SPBasePermissions GetACPAdjustedPermissionsForSite(SPSiteSubscription siteSubscription, SPSite site, SPBasePermissions initialPermissions, out bool isValid, string portalUrl = null, string denyPermMaskGroupId = null)
		{
			isValid = false;
			SPBasePermissions spbasePermissions = SPCollaborationTypesHelper.GetACPAdjustedPermissionsForPrefixSite(siteSubscription, site, initialPermissions, out isValid);
			if (!isValid)
			{
				spbasePermissions = SPCollaborationTypesHelper.TryGetACPAdjustedPermissionsForKnownSite(siteSubscription, site, initialPermissions, out isValid, portalUrl, denyPermMaskGroupId);
			}
			if (!isValid)
			{
				spbasePermissions = initialPermissions;
				isValid = true;
			}
			return spbasePermissions;
		}

		// Token: 0x0600C068 RID: 49256 RVA: 0x004DCD04 File Offset: 0x004DAF04
		public static SPBasePermissions GetACPAdjustedPermissionsForSite(SPSiteSubscriptionSettings subscriptionSettings, SPSiteSubscription siteSubscription, SPSite site, SPBasePermissions initialPermissions, out bool isValid, string portalUrl = null, string denyPermMaskGroupId = null)
		{
			isValid = false;
			SPBasePermissions spbasePermissions = SPCollaborationTypesHelper.GetACPAdjustedPermissionsForPrefixSite(subscriptionSettings, siteSubscription, site, initialPermissions, out isValid);
			if (!isValid)
			{
				spbasePermissions = SPCollaborationTypesHelper.TryGetACPAdjustedPermissionsForKnownSite(subscriptionSettings, siteSubscription, site, initialPermissions, out isValid, portalUrl, denyPermMaskGroupId);
			}
			if (!isValid)
			{
				spbasePermissions = initialPermissions;
				isValid = true;
			}
			return spbasePermissions;
		}

		// Token: 0x0600C069 RID: 49257 RVA: 0x004DCD44 File Offset: 0x004DAF44
		public static SPCollaborationTypes GetTenantLevelCollaborationType(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting<SPCollaborationTypes>(siteSubscription, "CollaborationTypeKey", SPCollaborationTypes.None, TenantSettingsReadMode.RequestCache);
		}

		// Token: 0x0600C06A RID: 49258 RVA: 0x004DCD53 File Offset: 0x004DAF53
		public static SPCollaborationTypes GetTenantLevelCollaborationType(SPSiteSubscription siteSubscription, TenantSettingsReadMode readMode)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting<SPCollaborationTypes>(siteSubscription, "CollaborationTypeKey", SPCollaborationTypes.None, readMode);
		}

		// Token: 0x0600C06B RID: 49259 RVA: 0x004DCD64 File Offset: 0x004DAF64
		public static SPCollaborationTypes GetTenantLevelCollaborationTypeCached(SPSiteSubscription siteSubscription)
		{
			SPCollaborationTypes spcollaborationTypes = SPCollaborationTypes.None;
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, true);
			string text;
			if (settings.TryGetProperty("CollaborationTypeKey", out text) && !Enum.TryParse<SPCollaborationTypes>(text, true, out spcollaborationTypes))
			{
				string text2 = "The collaboration key type stored in Subscription property bag is not of String Type.";
				ULS.SendTraceTag(18121679U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text2);
			}
			return spcollaborationTypes;
		}

		// Token: 0x0600C06C RID: 49260 RVA: 0x004DCDAE File Offset: 0x004DAFAE
		public static bool GetSharingEverEnabled(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, "SharingEverEnabled", false, TenantSettingsReadMode.RequestCache);
		}

		// Token: 0x0600C06D RID: 49261 RVA: 0x004DCDC0 File Offset: 0x004DAFC0
		public static void SetTenantLevelCollaborationType(SPSiteSubscription siteSubscription, SPCollaborationTypes collaborationType)
		{
			ULS.SendTraceTag(18112672U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SetTenantLevelCollaborationType: Begin. CollaborationType: '{0}'.", new object[] { collaborationType });
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting<SPCollaborationTypes>(siteSubscription, "CollaborationTypeKey", collaborationType);
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "SharingEverEnabled", true);
		}

		// Token: 0x0600C06E RID: 49262 RVA: 0x004DCE0C File Offset: 0x004DB00C
		public static bool GetExternalSharingTipsEnabledInTenant(SPSiteSubscription subscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting(subscription, "ShowExternalSharingTips", false);
		}

		// Token: 0x0600C06F RID: 49263 RVA: 0x004DCE1A File Offset: 0x004DB01A
		public static void SetExternalSharingTipsEnabledInTenant(SPSiteSubscription siteSubscription, bool externalSharingTipsEnabled)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "ShowExternalSharingTips", false);
		}

		// Token: 0x0600C070 RID: 49264 RVA: 0x004DCE28 File Offset: 0x004DB028
		public static string GetExternalSharingHelpLinkUrlInTenant(SPSiteSubscription subscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting(subscription, "ExternalSharingHelpLink", null);
		}

		// Token: 0x0600C071 RID: 49265 RVA: 0x004DCE36 File Offset: 0x004DB036
		public static void SetExternalSharingHelpLinkUrlInTenant(SPSiteSubscription siteSubscription, string externalSharingHelpLinkUrl)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "ExternalSharingHelpLink", null);
		}

		// Token: 0x0600C072 RID: 49266 RVA: 0x004DCE44 File Offset: 0x004DB044
		public static bool GetSearchResolveSettingInTenant(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, "DutyOfCarePeoplePicker", false);
		}

		// Token: 0x0600C073 RID: 49267 RVA: 0x004DCE52 File Offset: 0x004DB052
		public static void SetSearchResolveSettingInTenant(SPSiteSubscription siteSubscription, bool value)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "DutyOfCarePeoplePicker", value);
		}

		// Token: 0x0600C074 RID: 49268 RVA: 0x004DCE60 File Offset: 0x004DB060
		public static SharingLinkKind GetTenantDefaultLinkType(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting<SharingLinkKind>(siteSubscription, "DefaultSharingLinkType", SharingLinkKind.Uninitialized, TenantSettingsReadMode.RequestCache);
		}

		// Token: 0x0600C075 RID: 49269 RVA: 0x004DCE6F File Offset: 0x004DB06F
		public static void SetTenantDefaultLinkType(SPSiteSubscription siteSubscription, SharingLinkKind defaultLinkType)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting<SharingLinkKind>(siteSubscription, "DefaultSharingLinkType", defaultLinkType);
		}

		// Token: 0x0600C076 RID: 49270 RVA: 0x004DCE7D File Offset: 0x004DB07D
		public static SharingLinkKind GetTenantFileAnonymousLinkPermission(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting<SharingLinkKind>(siteSubscription, "FileAnonymousLinkPermission", SharingLinkKind.AnonymousEdit, TenantSettingsReadMode.RequestCache);
		}

		// Token: 0x0600C077 RID: 49271 RVA: 0x004DCE8C File Offset: 0x004DB08C
		public static SharingLinkKind GetTenantFolderAnonymousLinkPermission(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting<SharingLinkKind>(siteSubscription, "FolderAnonymousLinkPermission", SharingLinkKind.AnonymousEdit, TenantSettingsReadMode.RequestCache);
		}

		// Token: 0x0600C078 RID: 49272 RVA: 0x004DCE9B File Offset: 0x004DB09B
		public static void SetTenantFileAnonymousLinkPermission(SPSiteSubscription siteSubscription, SharingLinkKind fileAnonymousLinkPermission)
		{
			if (SPCollaborationTypesHelper.IsValidTenantAnonymousLinkPermission(fileAnonymousLinkPermission))
			{
				SPCollaborationTypesHelper.SetSiteSubscriptionSetting<SharingLinkKind>(siteSubscription, "FileAnonymousLinkPermission", fileAnonymousLinkPermission);
			}
		}

		// Token: 0x0600C079 RID: 49273 RVA: 0x004DCEB1 File Offset: 0x004DB0B1
		public static void SetTenantFolderAnonymousLinkPermission(SPSiteSubscription siteSubscription, SharingLinkKind folderAnonymousLinkPermission)
		{
			if (SPCollaborationTypesHelper.IsValidTenantAnonymousLinkPermission(folderAnonymousLinkPermission))
			{
				SPCollaborationTypesHelper.SetSiteSubscriptionSetting<SharingLinkKind>(siteSubscription, "FolderAnonymousLinkPermission", folderAnonymousLinkPermission);
			}
		}

		// Token: 0x0600C07A RID: 49274 RVA: 0x004DCEC7 File Offset: 0x004DB0C7
		public static Role GetTenantDefaultLinkPermission(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting<Role>(siteSubscription, "DefaultLinkPermission", Role.None, TenantSettingsReadMode.RequestCache);
		}

		// Token: 0x0600C07B RID: 49275 RVA: 0x004DCED6 File Offset: 0x004DB0D6
		public static void SetTenantDefaultLinkPermission(SPSiteSubscription siteSubscription, Role defaultLinkPermission)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting<Role>(siteSubscription, "DefaultLinkPermission", defaultLinkPermission);
		}

		// Token: 0x0600C07C RID: 49276 RVA: 0x004DCEE4 File Offset: 0x004DB0E4
		public static string GetTenantWhoCanShareAllowList(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, "WhoCanShareAllowList", string.Empty, TenantSettingsReadMode.RequestCache);
		}

		// Token: 0x0600C07D RID: 49277 RVA: 0x004DCEF8 File Offset: 0x004DB0F8
		public static void SetTenantWhoCanShareAllowList(SPSiteSubscription siteSubscription, string groupAcls)
		{
			if (string.IsNullOrWhiteSpace(groupAcls))
			{
				groupAcls = string.Empty;
			}
			string empty = string.Empty;
			if (SPSharingUtility.ValidateSecurityGroupList(groupAcls, out empty))
			{
				SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "WhoCanShareAllowList", groupAcls);
				ULS.SendTraceTag(22848320U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SetTenantWhoCanShareAllowList: Updated who can share acls {0} for site subscription: {1}.", new object[]
				{
					groupAcls,
					siteSubscription.Id.Id.ToString()
				});
				return;
			}
			ULS.SendTraceTag(19961361U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SetTenantWhoCanShareAllowList: Invalid who can share acls {0} for site subscription: {1}, error: {2}. Skipping set.", new object[]
			{
				groupAcls,
				siteSubscription.Id.Id.ToString(),
				empty
			});
			throw new SPException(empty);
		}

		// Token: 0x0600C07E RID: 49278 RVA: 0x004DCFB8 File Offset: 0x004DB1B8
		public static void SetGuestSharingGroupAllowList(SPSiteSubscription siteSubscription, string groupAcls)
		{
			if (string.IsNullOrWhiteSpace(groupAcls))
			{
				groupAcls = string.Empty;
			}
			string empty = string.Empty;
			if (SPSharingUtility.ValidateSecurityGroupList(groupAcls, out empty))
			{
				SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "GuestSharingGroupAllowList", groupAcls);
				ULS.SendTraceTag(22848321U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SetGuestSharingGroupAllowList: Updated guest sharing group acls {0} for site subscription: {1}.", new object[]
				{
					groupAcls,
					siteSubscription.Id.Id.ToString()
				});
				return;
			}
			ULS.SendTraceTag(22848322U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SetGuestSharingGroupAllowList: Invalid guest sharing group acls {0} for site subscription: {1}, error: {2}. Skipping set.", new object[]
			{
				groupAcls,
				siteSubscription.Id.Id.ToString(),
				empty
			});
			throw new SPException(empty);
		}

		// Token: 0x0600C07F RID: 49279 RVA: 0x004DD078 File Offset: 0x004DB278
		public static void SetTenantOwnerNotificationReshare(SPSiteSubscription siteSubscription, bool reshare)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "OwnerNotificationReshare", reshare.ToString());
		}

		// Token: 0x0600C080 RID: 49280 RVA: 0x004DD08C File Offset: 0x004DB28C
		public static void SetTenantOwnerNotificationAccept(SPSiteSubscription siteSubscription, bool accept)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "OwnerNotificationAccept", accept.ToString());
		}

		// Token: 0x0600C081 RID: 49281 RVA: 0x004DD0A0 File Offset: 0x004DB2A0
		public static void SetTenantOwnerNotificationAnonymous(SPSiteSubscription siteSubscription, bool anonymous)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "OwnerNotificationAnonymous", anonymous.ToString());
		}

		// Token: 0x0600C082 RID: 49282 RVA: 0x004DD0B4 File Offset: 0x004DB2B4
		public static SharingLinkKind GetDefaultSharingLinkTypeFromCollabrationType(SPSiteSubscription siteSubscription)
		{
			SPCollaborationTypes tenantLevelCollaborationType = SPCollaborationTypesHelper.GetTenantLevelCollaborationType(siteSubscription);
			if (tenantLevelCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink)
			{
				return SharingLinkKind.AnonymousEdit;
			}
			return SharingLinkKind.OrganizationEdit;
		}

		// Token: 0x0600C083 RID: 49283 RVA: 0x004DD0D0 File Offset: 0x004DB2D0
		public static bool GetBlockMsoFbaAndIdcrlChallenges(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, "SPO-BlockMsoFbaAndIdcrlChallenges", false);
		}

		// Token: 0x0600C084 RID: 49284 RVA: 0x004DD0DE File Offset: 0x004DB2DE
		public static void SetBlockMsoFbaAndIdcrlChallenges(SPSiteSubscription siteSubscription, bool value)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "SPO-BlockMsoFbaAndIdcrlChallenges", value);
		}

		// Token: 0x0600C085 RID: 49285 RVA: 0x004DD0EC File Offset: 0x004DB2EC
		public static bool GetOfficeClientADALDisabledInTenant(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, "OfficeClientADALDisabled", false);
		}

		// Token: 0x0600C086 RID: 49286 RVA: 0x004DD0FA File Offset: 0x004DB2FA
		public static void SetOfficeClientADALDisabledInTenant(SPSiteSubscription siteSubscription, bool officeClientADALDisabled)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "OfficeClientADALDisabled", officeClientADALDisabled);
		}

		// Token: 0x0600C087 RID: 49287 RVA: 0x004DD108 File Offset: 0x004DB308
		public static bool GetRequireAcceptingAccountMatchInvitedAccountInTenant(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, "RequireAcceptingAccountMatchInvitedAccount", false);
		}

		// Token: 0x0600C088 RID: 49288 RVA: 0x004DD116 File Offset: 0x004DB316
		public static void SetRequireAcceptingAccountMatchInvitedAccountInTenant(SPSiteSubscription siteSubscription, bool value)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "RequireAcceptingAccountMatchInvitedAccount", value);
		}

		// Token: 0x0600C089 RID: 49289 RVA: 0x004DD124 File Offset: 0x004DB324
		public static void SetGenerateMobileFriendlyUrlsInTenant(SPSiteSubscription siteSubscription, bool value)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "GenerateMobileFriendlyUrls", value);
		}

		// Token: 0x0600C08A RID: 49290 RVA: 0x004DD132 File Offset: 0x004DB332
		public static bool GetPreventExternalUsersFromResharing(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, "PreventExternalUsersFromResharing", false, TenantSettingsReadMode.RequestCache);
		}

		// Token: 0x0600C08B RID: 49291 RVA: 0x004DD141 File Offset: 0x004DB341
		public static void SetPreventExternalUsersFromResharing(SPSiteSubscription siteSubscription, bool value)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "PreventExternalUsersFromResharing", value);
		}

		// Token: 0x0600C08C RID: 49292 RVA: 0x004DD14F File Offset: 0x004DB34F
		public static SharingState GetODBMembersCanShare(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting<SharingState>(siteSubscription, "ODBMembersCanShare", SharingState.Unspecified, TenantSettingsReadMode.RequestCache);
		}

		// Token: 0x0600C08D RID: 49293 RVA: 0x004DD15E File Offset: 0x004DB35E
		public static void SetODBMembersCanShare(SPSiteSubscription siteSubscription, SharingState value)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting<SharingState>(siteSubscription, "ODBMembersCanShare", value);
		}

		// Token: 0x0600C08E RID: 49294 RVA: 0x004DD16C File Offset: 0x004DB36C
		public static SharingState GetODBAccessRequests(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting<SharingState>(siteSubscription, "ODBAccessRequests", SharingState.Unspecified, TenantSettingsReadMode.RequestCache);
		}

		// Token: 0x0600C08F RID: 49295 RVA: 0x004DD17B File Offset: 0x004DB37B
		public static void SetODBAccessRequests(SPSiteSubscription siteSubscription, SharingState value)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting<SharingState>(siteSubscription, "ODBAccessRequests", value);
		}

		// Token: 0x0600C090 RID: 49296 RVA: 0x004DD18C File Offset: 0x004DB38C
		public static bool GetProvisionSharedWithEveryoneFolderSetting(SPSiteSubscription siteSubscription)
		{
			bool flag = false;
			if (siteSubscription == null)
			{
				flag = true;
			}
			else
			{
				string siteSubscriptionSetting = SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, "ProvisionSharedWithEveryoneFolder", string.Empty);
				if (!bool.TryParse(siteSubscriptionSetting, out flag))
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x0600C091 RID: 49297 RVA: 0x004DD1C0 File Offset: 0x004DB3C0
		public static void SetProvisionSharedWithEveryoneFolderSetting(SPSiteSubscription siteSubscription, bool provisionSharedWithEveryoneFolder)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "ProvisionSharedWithEveryoneFolder", provisionSharedWithEveryoneFolder.ToString());
		}

		// Token: 0x0600C092 RID: 49298 RVA: 0x004DD1D4 File Offset: 0x004DB3D4
		public static string GetSignInAccelerationDomain(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, "TenantWhrValue", string.Empty);
		}

		// Token: 0x0600C093 RID: 49299 RVA: 0x004DD1E6 File Offset: 0x004DB3E6
		public static void SetSignInAccelerationDomain(SPSiteSubscription siteSubscription, string value)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "TenantWhrValue", value);
		}

		// Token: 0x0600C094 RID: 49300 RVA: 0x004DD1F4 File Offset: 0x004DB3F4
		public static bool GetIPAddressEnforcement(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, "IPAddressEnforcement", false);
		}

		// Token: 0x0600C095 RID: 49301 RVA: 0x004DD202 File Offset: 0x004DB402
		public static void SetIPAddressEnforcement(SPSiteSubscription siteSubscription, bool value)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "IPAddressEnforcement", value);
		}

		// Token: 0x0600C096 RID: 49302 RVA: 0x004DD210 File Offset: 0x004DB410
		public static string GetIPAddressAllowList(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, "IPAddressAllowList", string.Empty);
		}

		// Token: 0x0600C097 RID: 49303 RVA: 0x004DD222 File Offset: 0x004DB422
		public static void SetIPAddressAllowList(SPSiteSubscription siteSubscription, string value)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "IPAddressAllowList", value);
		}

		// Token: 0x0600C098 RID: 49304 RVA: 0x004DD230 File Offset: 0x004DB430
		public static int GetIPAddressWACTokenLifetime(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, "IPAddressWACTokenLifetime", 15);
		}

		// Token: 0x0600C099 RID: 49305 RVA: 0x004DD23F File Offset: 0x004DB43F
		public static void SetIPAddressWACTokenLifetime(SPSiteSubscription siteSubscription, int value)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "IPAddressWACTokenLifetime", value);
		}

		// Token: 0x0600C09A RID: 49306 RVA: 0x004DD24D File Offset: 0x004DB44D
		public static bool GetUseFindPeopleInPeoplePickerInTenant(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, "UseFindPeopleInPeoplePicker", false);
		}

		// Token: 0x0600C09B RID: 49307 RVA: 0x004DD25B File Offset: 0x004DB45B
		public static void SetUseFindPeopleInPeoplePickerInTenant(SPSiteSubscription siteSubscription, bool useFindPeopleInPeoplePicker)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "UseFindPeopleInPeoplePicker", useFindPeopleInPeoplePicker);
		}

		// Token: 0x0600C09C RID: 49308 RVA: 0x004DD269 File Offset: 0x004DB469
		public static bool GetShowPeoplePickerSuggestionsForGuestUsers(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, "ShowPeoplePickerSuggestionsForGuestUsers", false);
		}

		// Token: 0x0600C09D RID: 49309 RVA: 0x004DD277 File Offset: 0x004DB477
		public static bool GetShowPeoplePickerSuggestionsForGuestUsersCached(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSettingCached(siteSubscription, "ShowPeoplePickerSuggestionsForGuestUsers", false);
		}

		// Token: 0x0600C09E RID: 49310 RVA: 0x004DD285 File Offset: 0x004DB485
		public static void SetShowPeoplePickerSuggestionsForGuestUsers(SPSiteSubscription siteSubscription, bool enableShowPeoplePickerSuggestionsForGuestUsers)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "ShowPeoplePickerSuggestionsForGuestUsers", enableShowPeoplePickerSuggestionsForGuestUsers);
		}

		// Token: 0x0600C09F RID: 49311 RVA: 0x004DD294 File Offset: 0x004DB494
		internal static int GetRequireAnonymousLinksExpireInDays(SPSiteSubscription subscription)
		{
			if (subscription != null)
			{
				int siteSubscriptionSetting = SPCollaborationTypesHelper.GetSiteSubscriptionSetting(subscription, "RequireAnonymousLinksExpireInDays", 0);
				if (SPCollaborationTypesHelper.IsRequireAnonymousLinksExpireInDaysValid(siteSubscriptionSetting))
				{
					return siteSubscriptionSetting;
				}
			}
			return -1;
		}

		// Token: 0x0600C0A0 RID: 49312 RVA: 0x004DD2BC File Offset: 0x004DB4BC
		internal static bool IsRequireAnonymousLinksExpireInDaysValid(int linkExpireInDays)
		{
			return linkExpireInDays >= 1 && linkExpireInDays <= 730;
		}

		// Token: 0x0600C0A1 RID: 49313 RVA: 0x004DD2D0 File Offset: 0x004DB4D0
		internal static DateTime GetAnonymousLinksExpirationModifiedDate(SPSiteSubscription subscription)
		{
			if (subscription != null)
			{
				string siteSubscriptionSetting = SPCollaborationTypesHelper.GetSiteSubscriptionSetting(subscription, "AnonymousLinksExpirationModifiedDate", null, TenantSettingsReadMode.RequestCache);
				if (!string.IsNullOrWhiteSpace(siteSubscriptionSetting))
				{
					return DateTime.Parse(siteSubscriptionSetting, CultureInfo.InvariantCulture);
				}
			}
			return DateTime.UtcNow;
		}

		// Token: 0x0600C0A2 RID: 49314 RVA: 0x004DD307 File Offset: 0x004DB507
		internal static bool IsValidTenantAnonymousLinkPermission(SharingLinkKind anonymousLinkPermission)
		{
			return anonymousLinkPermission == SharingLinkKind.AnonymousView || anonymousLinkPermission == SharingLinkKind.AnonymousEdit;
		}

		// Token: 0x0600C0A3 RID: 49315 RVA: 0x004DD313 File Offset: 0x004DB513
		public static bool GetRequiresEmailAttestation(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSettingCached(siteSubscription, "EmailAttestationRequired", false);
		}

		// Token: 0x0600C0A4 RID: 49316 RVA: 0x004DD321 File Offset: 0x004DB521
		public static void SetRequiresEmailAttestation(SPSiteSubscription siteSubscription, bool value)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "EmailAttestationRequired", value);
		}

		// Token: 0x0600C0A5 RID: 49317 RVA: 0x004DD32F File Offset: 0x004DB52F
		private static bool ValidateEmailAttestationReAuthTime(TimeSpan value)
		{
			return value.TotalDays >= 1.0 && value.TotalDays <= 365.0;
		}

		// Token: 0x0600C0A6 RID: 49318 RVA: 0x004DD35A File Offset: 0x004DB55A
		public static void SetTenantEmailAttestationReAuthTime(SPSiteSubscription siteSubscription, TimeSpan value)
		{
			if (SPCollaborationTypesHelper.ValidateEmailAttestationReAuthTime(value))
			{
				SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "EmailAttestationReAuthTime", value.ToString("c"));
				return;
			}
			throw new ArgumentOutOfRangeException("TimeSpan must be between 1 and 365 days. TimeSpan: {0}", value.ToString());
		}

		// Token: 0x0600C0A7 RID: 49319 RVA: 0x004DD394 File Offset: 0x004DB594
		public static TimeSpan GetTenantEmailAttestationReAuthTime(SPSiteSubscription siteSubscription)
		{
			string siteSubscriptionSettingCached = SPCollaborationTypesHelper.GetSiteSubscriptionSettingCached(siteSubscription, "EmailAttestationReAuthTime", SPCollaborationTypesHelper.DefaultEmailAttestationTimeSpan);
			TimeSpan timeSpan;
			if (!TimeSpan.TryParse(siteSubscriptionSettingCached, out timeSpan))
			{
				timeSpan = TimeSpan.FromDays(30.0);
				ULS.SendTraceTag(23352074U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPCollaborationTypesHelper.GetTenantEmailAttestationReAuthTime: Failed to parse the stored timespan. value: {0}", new object[] { siteSubscriptionSettingCached });
			}
			return timeSpan;
		}

		// Token: 0x0600C0A8 RID: 49320 RVA: 0x004DD3EE File Offset: 0x004DB5EE
		internal static bool GetTenantEmailAuthGuestsDisabled(SPSiteSubscription siteSubscription)
		{
			return SPCollaborationTypesHelper.GetSiteSubscriptionSettingCached(siteSubscription, "EmailAuthGuestsDisabled", false);
		}

		// Token: 0x0600C0A9 RID: 49321 RVA: 0x004DD3FC File Offset: 0x004DB5FC
		private static void OverrideDefaultNoAcpForMySite(string prefix, ref NoACP noAcp, ref bool defaultUsed)
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.FileServiceV2DefaultMySiteNoAcp) && noAcp == NoACP.NotTenantControlled && prefix != null && prefix.Equals("personal", StringComparison.OrdinalIgnoreCase))
			{
				defaultUsed = false;
				noAcp = NoACP.Enabled;
				ULS.SendTraceTag(25208218U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPCollaborationTypesHelper.OverrideDefaultNoAcpForMySite: Forcing NoACP.Enabled for my site host");
			}
		}

		// Token: 0x0600C0AA RID: 49322 RVA: 0x004DD43C File Offset: 0x004DB63C
		public static bool GetIdleSessionSignOutForUnmanagedDevicesEnabled(SPSiteSubscription siteSubscription)
		{
			string text = false.ToString();
			SPIdleSessionSignOutSettings spidleSessionSignOutSettings = new SPIdleSessionSignOutSettings(false, 0L, 0L);
			if (siteSubscription != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
				if (!settings.TryGetProperty("SPO-IdleSessionSignOutForUnmanagedDevices", out text))
				{
					SPCollaborationTypesHelper.LogAbsentTenantSettingsProperty("SPO-IdleSessionSignOutForUnmanagedDevices");
					text = false.ToString();
				}
				spidleSessionSignOutSettings = new SPIdleSessionSignOutSettings(text);
			}
			return spidleSessionSignOutSettings.Enabled;
		}

		// Token: 0x0600C0AB RID: 49323 RVA: 0x004DD49C File Offset: 0x004DB69C
		public static bool GetIdleSessionSignOutForUnmanagedDevicesEnabled(SPSiteSubscriptionSettings siteSubscriptionSettings)
		{
			string text = false.ToString();
			SPIdleSessionSignOutSettings spidleSessionSignOutSettings = new SPIdleSessionSignOutSettings(false, 0L, 0L);
			if (siteSubscriptionSettings != null && !siteSubscriptionSettings.TryGetProperty("SPO-IdleSessionSignOutForUnmanagedDevices", out text))
			{
				SPCollaborationTypesHelper.LogAbsentTenantSettingsProperty("SPO-IdleSessionSignOutForUnmanagedDevices");
				text = false.ToString();
			}
			spidleSessionSignOutSettings = new SPIdleSessionSignOutSettings(text);
			return spidleSessionSignOutSettings.Enabled;
		}

		// Token: 0x0600C0AC RID: 49324 RVA: 0x004DD538 File Offset: 0x004DB738
		public static string GetIdleSessionSignOutForUnmanagedDevicesSettings(SPSiteSubscription siteSubscription)
		{
			string settingsString = false.ToString();
			if (siteSubscription != null)
			{
				SPCollaborationTypesHelper.GetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
				{
					if (!subscriptionSettings.TryGetProperty("SPO-IdleSessionSignOutForUnmanagedDevices", out settingsString))
					{
						SPCollaborationTypesHelper.LogAbsentTenantSettingsProperty("SPO-IdleSessionSignOutForUnmanagedDevices");
						settingsString = false.ToString();
					}
				});
				SPIdleSessionSignOutSettings spidleSessionSignOutSettings = new SPIdleSessionSignOutSettings(settingsString);
				settingsString = spidleSessionSignOutSettings.Serialize();
			}
			return settingsString;
		}

		// Token: 0x0600C0AD RID: 49325 RVA: 0x004DD5BC File Offset: 0x004DB7BC
		public static bool SetIdleSessionSignOutForUnmanagedDevicesSettings(SPSiteSubscription siteSubscription, bool enabled, TimeSpan warnAfter, TimeSpan signOutAfter)
		{
			bool flag = false;
			if (siteSubscription != null)
			{
				SPIdleSessionSignOutSettings settings = new SPIdleSessionSignOutSettings(enabled, (long)warnAfter.TotalSeconds, (long)signOutAfter.TotalSeconds);
				if (settings.Validate())
				{
					SPCollaborationTypesHelper.SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
					{
						propertyCollection.SetValue("SPO-IdleSessionSignOutForUnmanagedDevices", settings.Serialize());
						propertyCollection.Update();
					}, "SPO-IdleSessionSignOutForUnmanagedDevices", settings.Serialize());
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600C0AE RID: 49326 RVA: 0x004DD629 File Offset: 0x004DB829
		internal static bool GetCommentsOnSitePagesDisabled(SPSiteSubscription siteSubscription, bool useCache)
		{
			if (useCache)
			{
				return SPCollaborationTypesHelper.GetSiteSubscriptionSettingCached(siteSubscription, "CommentsOnSitePagesDisabled", false);
			}
			return SPCollaborationTypesHelper.GetSiteSubscriptionSetting(siteSubscription, "CommentsOnSitePagesDisabled", false);
		}

		// Token: 0x0600C0AF RID: 49327 RVA: 0x004DD647 File Offset: 0x004DB847
		internal static void SetCommentsOnSitePagesDisabled(SPSiteSubscription siteSubscription, bool value)
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting(siteSubscription, "CommentsOnSitePagesDisabled", value);
		}

		// Token: 0x0600C0B0 RID: 49328 RVA: 0x004DD655 File Offset: 0x004DB855
		internal static string GetPrefixForSite(SPSite site)
		{
			return SPCollaborationTypesHelper.GetPrefixForSite(site.HostHeaderIsSiteName, site.ServerRelativeUrl, site.WebApplication);
		}

		// Token: 0x0600C0B1 RID: 49329 RVA: 0x004DD670 File Offset: 0x004DB870
		private static string GetPrefixForSite(bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
		{
			string text = string.Empty;
			SPPrefixCollection spprefixCollection;
			if (hostHeaderIsSiteName)
			{
				spprefixCollection = SPWebService.ContentService.HostHeaderPrefixes;
			}
			else
			{
				if (null == webApp)
				{
					throw new ArgumentNullException("webApp");
				}
				spprefixCollection = webApp.Prefixes;
			}
			if (spprefixCollection != null)
			{
				SPPrefix spprefix = null;
				spprefixCollection.FindSiteRoot(serverRelativeUrl, out spprefix);
				if (spprefix != null)
				{
					string name = spprefix.Name;
					if (!string.IsNullOrWhiteSpace(name))
					{
						text = name;
					}
				}
			}
			return text;
		}

		// Token: 0x0600C0B2 RID: 49330 RVA: 0x004DD6D4 File Offset: 0x004DB8D4
		private static void WriteTraceLog(string message)
		{
			if (string.IsNullOrEmpty(message))
			{
				return;
			}
			ULS.SendTraceTag(23094338U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, message);
		}

		// Token: 0x0600C0B3 RID: 49331 RVA: 0x004DD6F1 File Offset: 0x004DB8F1
		private static void WriteUnexpectedTraceLog(string message)
		{
			if (string.IsNullOrEmpty(message))
			{
				return;
			}
			ULS.SendTraceTag(23094341U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, message);
		}

		// Token: 0x04007139 RID: 28985
		internal const string CollaborationTypeKey = "CollaborationTypeKey";

		// Token: 0x0400713A RID: 28986
		internal const SPCollaborationTypes CollaborationTypeDefault = SPCollaborationTypes.None;

		// Token: 0x0400713B RID: 28987
		internal const string SharingEverEnabledKey = "SharingEverEnabled";

		// Token: 0x0400713C RID: 28988
		internal const string SitePrefixSharingMapKey = "SitePrefixSharingMap";

		// Token: 0x0400713D RID: 28989
		internal const string SitePrefixNoACPMapKey = "SitePrefixNoACPMap";

		// Token: 0x0400713E RID: 28990
		internal const string SSSCNoACPPropertyName = "SSSCNoACP";

		// Token: 0x0400713F RID: 28991
		internal const string GuestSharingEnabledPropertyName = "GuestSharingEnabled";

		// Token: 0x04007140 RID: 28992
		internal const string GuestSharingUIEnabledPropertyName = "SPO-GuestSharingUIEnabled";

		// Token: 0x04007141 RID: 28993
		internal const string ShowExternalSharingWarningPropertyName = "ShowExternalSharingWarning";

		// Token: 0x04007142 RID: 28994
		internal const string ShowExternalSharingTipsPropertyName = "ShowExternalSharingTips";

		// Token: 0x04007143 RID: 28995
		internal const bool ShowExternalSharingTipsDefault = false;

		// Token: 0x04007144 RID: 28996
		internal const string ExternalSharingHelpLinkPropertyName = "ExternalSharingHelpLink";

		// Token: 0x04007145 RID: 28997
		internal const string AllUserClaimVisibilityPropertyName = "AllUserClaimEnabled";

		// Token: 0x04007146 RID: 28998
		internal const string EveryoneClaimVisibilityPropertyName = "EveryoneClaimEnabled";

		// Token: 0x04007147 RID: 28999
		internal const string OfficeClientADALDisabledPropertyName = "OfficeClientADALDisabled";

		// Token: 0x04007148 RID: 29000
		internal const string SearchResolveExactEmailOrUPNPropertyName = "DutyOfCarePeoplePicker";

		// Token: 0x04007149 RID: 29001
		internal const string BlockMsoFbaAndIdcrlChallengesPropertyName = "SPO-BlockMsoFbaAndIdcrlChallenges";

		// Token: 0x0400714A RID: 29002
		internal const string IPAddressEnforcementPropertyName = "IPAddressEnforcement";

		// Token: 0x0400714B RID: 29003
		internal const string IPAddressAllowListPropertyName = "IPAddressAllowList";

		// Token: 0x0400714C RID: 29004
		internal const string IPAddressWACTokenLifetimePropertyName = "IPAddressWACTokenLifetime";

		// Token: 0x0400714D RID: 29005
		internal const string ShowPeoplePickerSuggestionsForGuestUsersPropertyName = "ShowPeoplePickerSuggestionsForGuestUsers";

		// Token: 0x0400714E RID: 29006
		internal const string MySiteHostPrefix = "personal";

		// Token: 0x0400714F RID: 29007
		internal const string EveryoneExceptExternalClaimVisibilityPropertyName = "EveryoneExceptExternalClaimEnabled";

		// Token: 0x04007150 RID: 29008
		internal const string PreventExternalUsersFromResharingPropertyName = "PreventExternalUsersFromResharing";

		// Token: 0x04007151 RID: 29009
		internal const bool PreventExternalUsersFromResharingDefault = false;

		// Token: 0x04007152 RID: 29010
		internal const string ODBMembersCanSharePropertyName = "ODBMembersCanShare";

		// Token: 0x04007153 RID: 29011
		internal const string ODBAccessRequestsPropertyName = "ODBAccessRequests";

		// Token: 0x04007154 RID: 29012
		internal const SharingState ODBAccessRequestsDefault = SharingState.Unspecified;

		// Token: 0x04007155 RID: 29013
		internal const string RequireAcceptingAccountMatchInvitedAccountPropertyName = "RequireAcceptingAccountMatchInvitedAccount";

		// Token: 0x04007156 RID: 29014
		internal const bool RequireAcceptingAccountMatchInvitedAccountDefault = false;

		// Token: 0x04007157 RID: 29015
		internal const string GenerateMobileFriendlyUrlsPropertyName = "GenerateMobileFriendlyUrls";

		// Token: 0x04007158 RID: 29016
		internal const bool GenerateMobileFriendlyUrlsDefault = true;

		// Token: 0x04007159 RID: 29017
		internal const string ProvisionSharedWithEveryoneFolderPropertyName = "ProvisionSharedWithEveryoneFolder";

		// Token: 0x0400715A RID: 29018
		internal const string DefaultLinkTypePropertyName = "DefaultSharingLinkType";

		// Token: 0x0400715B RID: 29019
		internal const SharingLinkKind DefaultLinkTypeDefault = SharingLinkKind.Uninitialized;

		// Token: 0x0400715C RID: 29020
		internal const string FolderAnonymousLinkPermissionPropertyName = "FolderAnonymousLinkPermission";

		// Token: 0x0400715D RID: 29021
		internal const string FileAnonymousLinkPermissionPropertyName = "FileAnonymousLinkPermission";

		// Token: 0x0400715E RID: 29022
		internal const SharingLinkKind DefaultTenantFileAnonymousLinkPermission = SharingLinkKind.AnonymousEdit;

		// Token: 0x0400715F RID: 29023
		internal const SharingLinkKind DefaultTenantFolderAnonymousLinkPermission = SharingLinkKind.AnonymousEdit;

		// Token: 0x04007160 RID: 29024
		internal const string WhoCanShareAllowListPropertyName = "WhoCanShareAllowList";

		// Token: 0x04007161 RID: 29025
		internal const int WhoCanShareAllowListMax = 1000;

		// Token: 0x04007162 RID: 29026
		internal const string WhoCanShareAllowListDefault = "";

		// Token: 0x04007163 RID: 29027
		internal const string AllowedSecurityGroupsForODBSharing = "AllowedSecurityGroupsForODBList";

		// Token: 0x04007164 RID: 29028
		internal const int AllowedSecurityGroupsForODBSharingMax = 10;

		// Token: 0x04007165 RID: 29029
		internal const string AllowedSecurityGroupsForODBSharingDefault = "";

		// Token: 0x04007166 RID: 29030
		internal const string GuestSharingGroupAllowListPropertyName = "GuestSharingGroupAllowList";

		// Token: 0x04007167 RID: 29031
		internal const string GuestSharingGroupAllowListDefault = "";

		// Token: 0x04007168 RID: 29032
		internal const string OwnerNotificationResharePropertyName = "OwnerNotificationReshare";

		// Token: 0x04007169 RID: 29033
		internal const bool OwnerNotificationReshareDefault = true;

		// Token: 0x0400716A RID: 29034
		internal const string OwnerNotificationAcceptPropertyName = "OwnerNotificationAccept";

		// Token: 0x0400716B RID: 29035
		internal const bool OwnerNotificationAcceptDefault = true;

		// Token: 0x0400716C RID: 29036
		internal const string OwnerNotificationAnonymousPropertyName = "OwnerNotificationAnonymous";

		// Token: 0x0400716D RID: 29037
		internal const bool OwnerNotificationAnonymousDefault = true;

		// Token: 0x0400716E RID: 29038
		internal const string SignInAccelerationDomainPropertyName = "TenantWhrValue";

		// Token: 0x0400716F RID: 29039
		internal const string UsePersistentCookiesForExplorerViewPropertyName = "TenantEnableWebDavCookieIssuance";

		// Token: 0x04007170 RID: 29040
		internal const string BccExternalSharingInvitationsPropertyName = "BccExternalSharingInvitations";

		// Token: 0x04007171 RID: 29041
		internal const string BccExternalSharingInvitationsListPropertyName = "BccExternalSharingInvitationsList";

		// Token: 0x04007172 RID: 29042
		internal const string AnonymousLinksExpirationModifiedDatePropertyName = "AnonymousLinksExpirationModifiedDate";

		// Token: 0x04007173 RID: 29043
		internal const string AnonymousLinksExpirationModifiedDateDefault = null;

		// Token: 0x04007174 RID: 29044
		internal const int RequireAnonymousLinksExpireInDaysMin = 1;

		// Token: 0x04007175 RID: 29045
		internal const int RequireAnonymousLinksExpireInDaysMax = 730;

		// Token: 0x04007176 RID: 29046
		internal const int RequireAnonymousLinksExpireInDaysDefault = 0;

		// Token: 0x04007177 RID: 29047
		internal const int RequireAnonymousLinksExpireInDaysInvalid = -1;

		// Token: 0x04007178 RID: 29048
		internal const string RequireAnonymousLinksExpireInDaysPropertyName = "RequireAnonymousLinksExpireInDays";

		// Token: 0x04007179 RID: 29049
		internal const string DomainRestrictionModeProp = "DomainRestrictionModeProp";

		// Token: 0x0400717A RID: 29050
		internal const string UseFindPeopleInPeoplePickerPropertyName = "UseFindPeopleInPeoplePicker";

		// Token: 0x0400717B RID: 29051
		internal const string BlockDownloadOfViewableFilesOnUnmanagedDevicesPropertyName = "SPO-BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy";

		// Token: 0x0400717C RID: 29052
		internal const string BlockDownloadOfAllFilesOnUnmanagedDevicesPropertyName = "SPO-BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy";

		// Token: 0x0400717D RID: 29053
		internal const string BlockAccessOnUnmanagedDevicesPropertyName = "SPO-BlockAccessOnUnmanagedDevices";

		// Token: 0x0400717E RID: 29054
		internal const string LimitedAccessOnUnmanagedDevicesPropertyName = "SPO-LimitedAccessOnUnmanagedDevices";

		// Token: 0x0400717F RID: 29055
		internal const string SPOBlockAccessPolicyPropertyName = "SPO-BlockAccessPolicy";

		// Token: 0x04007180 RID: 29056
		internal const string SPOBlockAccessFromNativeAppPolicyPropertyName = "SPO-BlockAccessFromNativeAppPolicy";

		// Token: 0x04007181 RID: 29057
		internal const string SPOUseAppEnforcedRestrictionPolicyPropertyName = "SPO-UseAppEnforcedRestrictionPolicy";

		// Token: 0x04007182 RID: 29058
		internal const string BlockDownloadOfViewableFilesByIpAddressPropertyName = "SPO-BlockDownloadOfViewableFilesByIpAddress";

		// Token: 0x04007183 RID: 29059
		internal const string BlockDownloadOfAllFilesByIpAddressPropertyName = "SPO-BlockDownloadOfAllFilesByIpAddress";

		// Token: 0x04007184 RID: 29060
		internal const string IdleSessionSignOutForUnmanagedDevicesPropertyName = "SPO-IdleSessionSignOutForUnmanagedDevices";

		// Token: 0x04007185 RID: 29061
		internal const string EmailAttestationRequiredPropertyName = "EmailAttestationRequired";

		// Token: 0x04007186 RID: 29062
		internal const string EmailAttestationTimePeriodPropertyName = "EmailAttestationReAuthTime";

		// Token: 0x04007187 RID: 29063
		internal const string EmailAuthGuestsDisabledPropertyName = "EmailAuthGuestsDisabled";

		// Token: 0x04007188 RID: 29064
		internal const string DefaultLinkPermissionPropertyName = "DefaultLinkPermission";

		// Token: 0x04007189 RID: 29065
		internal const string CommentsOnSitePagesDisabledPropertyName = "CommentsOnSitePagesDisabled";

		// Token: 0x0400718A RID: 29066
		internal const string ViewOnlyForBlockDownloadPolicyPropertyName = "SPO-ViewOnlyForBlockDownloadPolicy";

		// Token: 0x0400718B RID: 29067
		internal const string ExternalUsersLimitPerEmailSharingPropertyName = "ExternalUsersLimitPerEmailSharing";

		// Token: 0x0400718C RID: 29068
		internal const int ExternalUsersLimitPerEmailSharingDefault = 100;

		// Token: 0x0400718D RID: 29069
		internal const int ExternalUsersLimitPerEmailSharingMin = 1;

		// Token: 0x0400718E RID: 29070
		internal const string ExternalSharingInvitationEmailsTenantOverridePropertyName = "ExternalSharingInvitationEmailsTenantOverride";

		// Token: 0x0400718F RID: 29071
		internal const int ExternalSharingInvitationEmailsTenantOverrideMin = 1;

		// Token: 0x04007190 RID: 29072
		internal const int ExternalSharingInvitationEmailsTenantOverrideDefault = 0;

		// Token: 0x04007191 RID: 29073
		internal const string ApplyAppEnforcedRestrictionsToAdHocRecipientsPropertyName = "SPO-ApplyAppEnforcedRestrictionsToAdHocRecipients";

		// Token: 0x04007192 RID: 29074
		internal const bool ApplyAppEnforcedRestrictionsToAdHocRecipientsDefault = true;

		// Token: 0x04007193 RID: 29075
		internal const string LimitedAccessBlockClientSidePreviewersPropertyName = "SPO-LimitedAccessBlockClientSidePreviewers";

		// Token: 0x04007194 RID: 29076
		internal const int DefaultEmailAttestationDays = 30;

		// Token: 0x04007195 RID: 29077
		internal static readonly Dictionary<SPCollaborationTypesHelper.PropertyName, string> PropertyNameToSubscriptionSettingDictionary = new Dictionary<SPCollaborationTypesHelper.PropertyName, string>
		{
			{
				SPCollaborationTypesHelper.PropertyName.AllUserClaim,
				"AllUserClaimEnabled"
			},
			{
				SPCollaborationTypesHelper.PropertyName.EveryoneClaim,
				"EveryoneClaimEnabled"
			},
			{
				SPCollaborationTypesHelper.PropertyName.EveryoneExceptExternalClaim,
				"EveryoneExceptExternalClaimEnabled"
			},
			{
				SPCollaborationTypesHelper.PropertyName.UsePersistentCookiesForExplorerView,
				"TenantEnableWebDavCookieIssuance"
			}
		};

		// Token: 0x04007196 RID: 29078
		internal static readonly string DefaultEmailAttestationTimeSpan = TimeSpan.FromDays(30.0).ToString("c");

		// Token: 0x020012FB RID: 4859
		// (Invoke) Token: 0x0600C0B6 RID: 49334
		private delegate bool IsValidEnum<EnumType>(EnumType enumValue);

		// Token: 0x020012FC RID: 4860
		private class PrefixSharingMap<EnumType> : Dictionary<string, EnumType> where EnumType : struct
		{
			// Token: 0x0600C0B9 RID: 49337 RVA: 0x004DD779 File Offset: 0x004DB979
			private PrefixSharingMap(SPSiteSubscription siteSubscription, string propertyName, SPCollaborationTypesHelper.IsValidEnum<EnumType> enumValidator = null)
			{
				this.siteSubscription = siteSubscription;
				this.propertyName = propertyName;
				this.enumValidator = enumValidator;
			}

			// Token: 0x0600C0BA RID: 49338 RVA: 0x004DD798 File Offset: 0x004DB998
			private static SPCollaborationTypesHelper.PrefixSharingMap<EnumType> Deserialize(string serializedMap, SPSiteSubscription siteSubscription, string propertyName, SPCollaborationTypesHelper.IsValidEnum<EnumType> enumValidator = null)
			{
				SPCollaborationTypesHelper.PrefixSharingMap<EnumType> prefixSharingMap = null;
				if (serializedMap != null)
				{
					string[] array = serializedMap.Split(new char[] { '#' }, StringSplitOptions.None);
					if (array.Length % 2 == 1)
					{
						prefixSharingMap = new SPCollaborationTypesHelper.PrefixSharingMap<EnumType>(siteSubscription, propertyName, enumValidator);
						int num = (array.Length - 1) / 2;
						for (int i = 0; i < num; i++)
						{
							string text = array[i * 2];
							string text2 = array[i * 2 + 1];
							EnumType enumType = default(EnumType);
							if (!Enum.TryParse<EnumType>(text2, out enumType))
							{
								prefixSharingMap = null;
								break;
							}
							if (enumValidator != null && !enumValidator(enumType))
							{
								prefixSharingMap = null;
								break;
							}
							prefixSharingMap[text] = enumType;
						}
					}
				}
				return prefixSharingMap;
			}

			// Token: 0x0600C0BB RID: 49339 RVA: 0x004DD82C File Offset: 0x004DBA2C
			private string SerializeToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (KeyValuePair<string, EnumType> keyValuePair in this)
				{
					if (this.enumValidator != null && !this.enumValidator(keyValuePair.Value))
					{
						string text = "Unexpected sharing setting for this type of site: \"" + keyValuePair.Value + "\"";
						ULS.SendTraceTag(2476040U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
					}
					StringBuilder stringBuilder2 = stringBuilder;
					IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
					string text2 = "{0}{1}{2}{3}";
					object[] array = new object[4];
					array[0] = keyValuePair.Key;
					array[1] = '#';
					object[] array2 = array;
					int num = 2;
					EnumType value = keyValuePair.Value;
					array2[num] = value.ToString();
					array[3] = '#';
					stringBuilder2.AppendFormat(invariantCulture, text2, array);
				}
				return stringBuilder.ToString();
			}

			// Token: 0x0600C0BC RID: 49340 RVA: 0x004DD928 File Offset: 0x004DBB28
			internal static SPCollaborationTypesHelper.PrefixSharingMap<EnumType> Deserialize(SPSiteSubscription siteSubscription, string propertyName, SPCollaborationTypesHelper.IsValidEnum<EnumType> enumValidator = null)
			{
				return SPCollaborationTypesHelper.PrefixSharingMap<EnumType>.Deserialize(siteSubscription, propertyName, TenantSettingsReadMode.RequestCache, enumValidator);
			}

			// Token: 0x0600C0BD RID: 49341 RVA: 0x004DD9E0 File Offset: 0x004DBBE0
			internal static SPCollaborationTypesHelper.PrefixSharingMap<EnumType> Deserialize(SPSiteSubscription siteSubscription, string propertyName, TenantSettingsReadMode readMode, SPCollaborationTypesHelper.IsValidEnum<EnumType> enumValidator = null)
			{
				SPCollaborationTypesHelper.PrefixSharingMap<EnumType> result = null;
				SPCollaborationTypesHelper.GetSiteSubscriptionPropertyCore(siteSubscription, readMode, delegate(SPSiteSubscriptionSettings subscriptionSettings)
				{
					string text;
					if (!subscriptionSettings.TryGetProperty(propertyName, out text))
					{
						result = new SPCollaborationTypesHelper.PrefixSharingMap<EnumType>(siteSubscription, propertyName, enumValidator);
						return;
					}
					string text2 = text;
					SPCollaborationTypesHelper.PrefixSharingMap<EnumType> prefixSharingMap = SPCollaborationTypesHelper.PrefixSharingMap<EnumType>.Deserialize(text2, siteSubscription, propertyName, enumValidator);
					if (prefixSharingMap == null)
					{
						string text3 = "Incorrect prefix sharing map: \"" + text2 + "\"";
						ULS.SendTraceTag(23367749U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text3);
						result = new SPCollaborationTypesHelper.PrefixSharingMap<EnumType>(siteSubscription, propertyName, enumValidator);
						return;
					}
					result = prefixSharingMap;
				});
				return result;
			}

			// Token: 0x0600C0BE RID: 49342 RVA: 0x004DDA30 File Offset: 0x004DBC30
			internal static SPCollaborationTypesHelper.PrefixSharingMap<EnumType> Deserialize(SPSiteSubscriptionSettings subscriptionSettings, SPSiteSubscription siteSubscription, string propertyName, SPCollaborationTypesHelper.IsValidEnum<EnumType> enumValidator = null)
			{
				string text;
				SPCollaborationTypesHelper.PrefixSharingMap<EnumType> prefixSharingMap2;
				if (subscriptionSettings.TryGetProperty(propertyName, out text))
				{
					string text2 = text;
					SPCollaborationTypesHelper.PrefixSharingMap<EnumType> prefixSharingMap = SPCollaborationTypesHelper.PrefixSharingMap<EnumType>.Deserialize(text2, siteSubscription, propertyName, enumValidator);
					if (prefixSharingMap == null)
					{
						string text3 = "Incorrect prefix sharing map: \"" + text2 + "\"";
						ULS.SendTraceTag(22857631U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text3);
						prefixSharingMap2 = new SPCollaborationTypesHelper.PrefixSharingMap<EnumType>(siteSubscription, propertyName, enumValidator);
					}
					else
					{
						prefixSharingMap2 = prefixSharingMap;
					}
				}
				else
				{
					prefixSharingMap2 = new SPCollaborationTypesHelper.PrefixSharingMap<EnumType>(siteSubscription, propertyName, enumValidator);
				}
				return prefixSharingMap2;
			}

			// Token: 0x0600C0BF RID: 49343 RVA: 0x004DDB44 File Offset: 0x004DBD44
			internal static SPCollaborationTypesHelper.PrefixSharingMap<EnumType> DeserializeCached(SPSiteSubscription siteSubscription, string propertyName, SPCollaborationTypesHelper.IsValidEnum<EnumType> enumValidator = null)
			{
				SPCollaborationTypesHelper.PrefixSharingMap<EnumType> result = null;
				SPCollaborationTypesHelper.GetSiteSubscriptionPropertyCached(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
				{
					string text;
					if (!subscriptionSettings.TryGetProperty(propertyName, out text))
					{
						result = new SPCollaborationTypesHelper.PrefixSharingMap<EnumType>(siteSubscription, propertyName, enumValidator);
						return;
					}
					string text2 = text;
					SPCollaborationTypesHelper.PrefixSharingMap<EnumType> prefixSharingMap = SPCollaborationTypesHelper.PrefixSharingMap<EnumType>.Deserialize(text2, siteSubscription, propertyName, enumValidator);
					if (prefixSharingMap == null)
					{
						string text3 = "Incorrect prefix sharing map: \"" + text2 + "\"";
						ULS.SendTraceTag(18121676U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text3);
						result = new SPCollaborationTypesHelper.PrefixSharingMap<EnumType>(siteSubscription, propertyName, enumValidator);
						return;
					}
					result = prefixSharingMap;
				});
				return result;
			}

			// Token: 0x0600C0C0 RID: 49344 RVA: 0x004DDBB8 File Offset: 0x004DBDB8
			internal void Serialize()
			{
				string serializedMap = this.SerializeToString();
				SPCollaborationTypesHelper.SetSiteSubscriptionProperty(this.siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
				{
					propertyCollection.SetValue(this.propertyName, serializedMap);
					propertyCollection.Update();
				}, null, null);
			}

			// Token: 0x0600C0C1 RID: 49345 RVA: 0x004DDBF7 File Offset: 0x004DBDF7
			private string GetPrefixForSite(SPSite site)
			{
				return this.GetPrefixForSite(site.HostHeaderIsSiteName, site.ServerRelativeUrl, site.WebApplication);
			}

			// Token: 0x0600C0C2 RID: 49346 RVA: 0x004DDC14 File Offset: 0x004DBE14
			private string GetPrefixForSite(bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
			{
				string text = string.Empty;
				if (base.Count > 0)
				{
					text = SPCollaborationTypesHelper.GetPrefixForSite(hostHeaderIsSiteName, serverRelativeUrl, webApp);
				}
				return text;
			}

			// Token: 0x0600C0C3 RID: 49347 RVA: 0x004DDC3A File Offset: 0x004DBE3A
			internal EnumType GetEnumForSite(SPSite site, EnumType defaultValue, out bool defaultUsed)
			{
				return this.GetEnumForSite(site.HostHeaderIsSiteName, site.ServerRelativeUrl, site.WebApplication, defaultValue, out defaultUsed);
			}

			// Token: 0x0600C0C4 RID: 49348 RVA: 0x004DDC58 File Offset: 0x004DBE58
			internal EnumType GetEnumForSite(bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp, EnumType defaultValue, out bool defaultUsed)
			{
				string prefixForSite = this.GetPrefixForSite(hostHeaderIsSiteName, serverRelativeUrl, webApp);
				return this.GetEnumForPrefix(prefixForSite, defaultValue, out defaultUsed);
			}

			// Token: 0x0600C0C5 RID: 49349 RVA: 0x004DDC7C File Offset: 0x004DBE7C
			internal void SetEnumForSite(SPSite site, EnumType enumValue)
			{
				string prefixForSite = this.GetPrefixForSite(site);
				this.SetEnumForPrefix(prefixForSite, enumValue);
			}

			// Token: 0x0600C0C6 RID: 49350 RVA: 0x004DDC9C File Offset: 0x004DBE9C
			internal EnumType GetEnumForPrefix(string prefix, EnumType defaultValue, out bool defaultUsed)
			{
				EnumType enumType = defaultValue;
				if (base.ContainsKey(prefix))
				{
					defaultUsed = false;
					enumType = base[prefix];
				}
				else
				{
					defaultUsed = true;
				}
				return enumType;
			}

			// Token: 0x0600C0C7 RID: 49351 RVA: 0x004DDCC5 File Offset: 0x004DBEC5
			internal void SetEnumForPrefix(string prefix, EnumType enumValue)
			{
				base[prefix] = enumValue;
				this.Serialize();
			}

			// Token: 0x04007197 RID: 29079
			private const char separator = '#';

			// Token: 0x04007198 RID: 29080
			private SPSiteSubscription siteSubscription;

			// Token: 0x04007199 RID: 29081
			private string propertyName;

			// Token: 0x0400719A RID: 29082
			private SPCollaborationTypesHelper.IsValidEnum<EnumType> enumValidator;
		}

		// Token: 0x020012FD RID: 4861
		public enum PropertyName
		{
			// Token: 0x0400719C RID: 29084
			AllUserClaim = 1,
			// Token: 0x0400719D RID: 29085
			EveryoneClaim,
			// Token: 0x0400719E RID: 29086
			EveryoneExceptExternalClaim,
			// Token: 0x0400719F RID: 29087
			UsePersistentCookiesForExplorerView
		}

		// Token: 0x020012FE RID: 4862
		// (Invoke) Token: 0x0600C0C9 RID: 49353
		private delegate void GetPropertyCallback(SPSiteSubscriptionSettings settings);

		// Token: 0x020012FF RID: 4863
		// (Invoke) Token: 0x0600C0CD RID: 49357
		private delegate void SetPropertyCallback(SPSiteSubscriptionPropertyCollection propertyCollection);
	}
}
