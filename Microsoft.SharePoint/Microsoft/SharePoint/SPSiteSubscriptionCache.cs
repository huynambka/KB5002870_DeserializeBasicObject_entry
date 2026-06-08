using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200170F RID: 5903
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPSiteSubscriptionCache
	{
		// Token: 0x0600F40A RID: 62474 RVA: 0x005F9691 File Offset: 0x005F7891
		internal SPSiteSubscriptionCache(SPWeb web, ulong cacheFlags, int cacheAgeMinutes, bool isTenantStore)
		{
			this.m_web = web;
			this.m_cacheFlags = cacheFlags;
			this.m_cacheAgeMinutes = cacheAgeMinutes;
			this.m_isTenantStore = isTenantStore;
		}

		// Token: 0x17004B03 RID: 19203
		// (get) Token: 0x0600F40B RID: 62475 RVA: 0x005F96BD File Offset: 0x005F78BD
		internal bool IsEnabled
		{
			get
			{
				return this.IsEnabledCore && this.m_cacheAgeMinutes != -1 && this.m_web.Site.SiteSubscription != null;
			}
		}

		// Token: 0x17004B04 RID: 19204
		// (get) Token: 0x0600F40C RID: 62476 RVA: 0x005F96E8 File Offset: 0x005F78E8
		private bool IsEnabledCore
		{
			get
			{
				return this.m_web.Site.ContentDatabase.SupportsSubSettingsCache;
			}
		}

		// Token: 0x17004B05 RID: 19205
		// (get) Token: 0x0600F40D RID: 62477 RVA: 0x005F96FF File Offset: 0x005F78FF
		internal bool RoamingAppsEnabled
		{
			get
			{
				return (this.m_cacheFlags & 1UL) != 0UL;
			}
		}

		// Token: 0x17004B06 RID: 19206
		// (get) Token: 0x0600F40E RID: 62478 RVA: 0x005F9711 File Offset: 0x005F7911
		internal bool ExcludeOfflineClient
		{
			get
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableTenantLevelClientSyncFlag) && (this.m_cacheFlags & 8UL) != 0UL;
			}
		}

		// Token: 0x17004B07 RID: 19207
		// (get) Token: 0x0600F40F RID: 62479 RVA: 0x005F9731 File Offset: 0x005F7931
		internal bool CheckDomainJoined
		{
			get
			{
				return (this.m_cacheFlags & 32UL) != 0UL;
			}
		}

		// Token: 0x17004B08 RID: 19208
		// (get) Token: 0x0600F410 RID: 62480 RVA: 0x005F9744 File Offset: 0x005F7944
		internal bool OptOutOfGrooveBlock
		{
			get
			{
				return (this.m_cacheFlags & 512UL) != 0UL;
			}
		}

		// Token: 0x17004B09 RID: 19209
		// (get) Token: 0x0600F411 RID: 62481 RVA: 0x005F975A File Offset: 0x005F795A
		internal bool OptOutOfGrooveSoftBlock
		{
			get
			{
				return (this.m_cacheFlags & 524288UL) != 0UL;
			}
		}

		// Token: 0x17004B0A RID: 19210
		// (get) Token: 0x0600F412 RID: 62482 RVA: 0x005F9770 File Offset: 0x005F7970
		internal bool PermissiveBrowserFileHandlingOverride
		{
			get
			{
				return (this.m_cacheFlags & 16777216UL) != 0UL;
			}
		}

		// Token: 0x17004B0B RID: 19211
		// (get) Token: 0x0600F413 RID: 62483 RVA: 0x005F9786 File Offset: 0x005F7986
		internal bool DisallowInfectedFileDownload
		{
			get
			{
				return (this.m_cacheFlags & 268435456UL) != 0UL;
			}
		}

		// Token: 0x17004B0C RID: 19212
		// (get) Token: 0x0600F414 RID: 62484 RVA: 0x005F979C File Offset: 0x005F799C
		internal bool InfoPathFormBrowserDisabled
		{
			get
			{
				return (this.m_cacheFlags & 16UL) != 0UL;
			}
		}

		// Token: 0x17004B0D RID: 19213
		// (get) Token: 0x0600F415 RID: 62485 RVA: 0x005F97AF File Offset: 0x005F79AF
		internal bool ThirdPartyMdmEnabled
		{
			get
			{
				return (this.m_cacheFlags & 64UL) != 0UL;
			}
		}

		// Token: 0x17004B0E RID: 19214
		// (get) Token: 0x0600F416 RID: 62486 RVA: 0x005F97C2 File Offset: 0x005F79C2
		internal bool OfficeClientADALDisabled
		{
			get
			{
				return (this.m_cacheFlags & 128UL) != 0UL;
			}
		}

		// Token: 0x17004B0F RID: 19215
		// (get) Token: 0x0600F417 RID: 62487 RVA: 0x005F97D8 File Offset: 0x005F79D8
		internal bool BlockMsoFbaAndIdcrlChallenges
		{
			get
			{
				return (this.m_cacheFlags & 1024UL) != 0UL;
			}
		}

		// Token: 0x17004B10 RID: 19216
		// (get) Token: 0x0600F418 RID: 62488 RVA: 0x005F97EE File Offset: 0x005F79EE
		internal bool OptOutObjectCachePerRequest
		{
			get
			{
				return (this.m_cacheFlags & 256UL) != 0UL;
			}
		}

		// Token: 0x17004B11 RID: 19217
		// (get) Token: 0x0600F419 RID: 62489 RVA: 0x005F9804 File Offset: 0x005F7A04
		internal bool TenantHoldEnabled
		{
			get
			{
				return (this.m_cacheFlags & 262144UL) != 0UL;
			}
		}

		// Token: 0x17004B12 RID: 19218
		// (get) Token: 0x0600F41A RID: 62490 RVA: 0x005F981A File Offset: 0x005F7A1A
		internal bool IsYammerEnabled
		{
			get
			{
				return (this.m_cacheFlags & 2048UL) != 0UL;
			}
		}

		// Token: 0x17004B13 RID: 19219
		// (get) Token: 0x0600F41B RID: 62491 RVA: 0x005F9830 File Offset: 0x005F7A30
		internal bool IsIRMEnabledForSiteSubscription
		{
			get
			{
				return (this.m_cacheFlags & 4096UL) != 0UL;
			}
		}

		// Token: 0x17004B14 RID: 19220
		// (get) Token: 0x0600F41C RID: 62492 RVA: 0x005F9846 File Offset: 0x005F7A46
		internal bool TenantSyncExtensionExclusionEnabled
		{
			get
			{
				return (this.m_cacheFlags & 8192UL) != 0UL;
			}
		}

		// Token: 0x17004B15 RID: 19221
		// (get) Token: 0x0600F41D RID: 62493 RVA: 0x005F985C File Offset: 0x005F7A5C
		internal bool SPListNewUXOff
		{
			get
			{
				return (this.m_cacheFlags & 16384UL) != 0UL;
			}
		}

		// Token: 0x17004B16 RID: 19222
		// (get) Token: 0x0600F41E RID: 62494 RVA: 0x005F9872 File Offset: 0x005F7A72
		internal bool PreviewFeaturesEnabled
		{
			get
			{
				return (this.m_cacheFlags & 2097152UL) != 0UL;
			}
		}

		// Token: 0x17004B17 RID: 19223
		// (get) Token: 0x0600F41F RID: 62495 RVA: 0x005F9888 File Offset: 0x005F7A88
		internal bool TenantTagPolicyEnabled
		{
			get
			{
				return (this.m_cacheFlags & 32768UL) != 0UL;
			}
		}

		// Token: 0x17004B18 RID: 19224
		// (get) Token: 0x0600F420 RID: 62496 RVA: 0x005F989E File Offset: 0x005F7A9E
		internal bool HideSyncButtonOnODB
		{
			get
			{
				return (this.m_cacheFlags & 65536UL) != 0UL;
			}
		}

		// Token: 0x17004B19 RID: 19225
		// (get) Token: 0x0600F421 RID: 62497 RVA: 0x005F98B4 File Offset: 0x005F7AB4
		internal bool ShowNGSCDialogForSyncOnODB
		{
			get
			{
				return (this.m_cacheFlags & 131072UL) != 0UL;
			}
		}

		// Token: 0x17004B1A RID: 19226
		// (get) Token: 0x0600F422 RID: 62498 RVA: 0x005F98CA File Offset: 0x005F7ACA
		internal bool ShowNGSCDialogForSyncOnTS
		{
			get
			{
				return (this.m_cacheFlags & 67108864UL) != 0UL;
			}
		}

		// Token: 0x17004B1B RID: 19227
		// (get) Token: 0x0600F423 RID: 62499 RVA: 0x005F98E0 File Offset: 0x005F7AE0
		internal bool HideSyncSectionForTenant
		{
			get
			{
				return (this.m_cacheFlags & 134217728UL) != 0UL;
			}
		}

		// Token: 0x17004B1C RID: 19228
		// (get) Token: 0x0600F424 RID: 62500 RVA: 0x005F98F6 File Offset: 0x005F7AF6
		internal bool SitePagesEnabled
		{
			get
			{
				return (this.m_cacheFlags & 1048576UL) != 0UL;
			}
		}

		// Token: 0x17004B1D RID: 19229
		// (get) Token: 0x0600F425 RID: 62501 RVA: 0x005F990C File Offset: 0x005F7B0C
		internal bool PoundPercentEnabled
		{
			get
			{
				return (this.m_cacheFlags & 4194304UL) != 0UL;
			}
		}

		// Token: 0x17004B1E RID: 19230
		// (get) Token: 0x0600F426 RID: 62502 RVA: 0x005F9922 File Offset: 0x005F7B22
		internal bool NoScriptPolicySet
		{
			get
			{
				return (this.m_cacheFlags & 8388608UL) != 0UL;
			}
		}

		// Token: 0x17004B1F RID: 19231
		// (get) Token: 0x0600F427 RID: 62503 RVA: 0x005F9938 File Offset: 0x005F7B38
		internal bool DisableReportProblemDialog
		{
			get
			{
				return (this.m_cacheFlags & 33554432UL) != 0UL;
			}
		}

		// Token: 0x17004B20 RID: 19232
		// (get) Token: 0x0600F428 RID: 62504 RVA: 0x005F994E File Offset: 0x005F7B4E
		internal bool NewSubsiteInModernOff
		{
			get
			{
				return (this.m_cacheFlags & 536870912UL) != 0UL;
			}
		}

		// Token: 0x0600F429 RID: 62505 RVA: 0x005F9964 File Offset: 0x005F7B64
		internal void EnsureCache()
		{
			if (!this.IsEnabledCore)
			{
				return;
			}
			bool flag = false;
			double totalMinutes = this.m_web.Site.WebApplication.WebService.SiteSubscriptionCacheRefreshInterval.TotalMinutes;
			bool flag2 = this.m_cacheAgeMinutes == -1 || (double)this.m_cacheAgeMinutes > totalMinutes;
			ULS.SendTraceTag(5017873U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "For web '{0}' the sub settings were cached {1} minutes ago with value 0x{2}. The service's refresh interval is {3} minutes.", new object[]
			{
				this.m_web.Url,
				this.m_cacheAgeMinutes,
				this.m_cacheFlags.ToString("X", CultureInfo.InvariantCulture),
				(totalMinutes + 1.0).ToString(CultureInfo.InvariantCulture)
			});
			SPSite site = this.m_web.Site;
			bool flag3 = (site.Flags & SPSite.BitField.readOnlyLock) != ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			ULS.SendTraceTag(5017874U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, string.Concat(new string[]
			{
				"Web '",
				this.m_web.Url,
				"' is ",
				flag3 ? string.Empty : "not",
				" in a read-only state."
			}));
			bool flag4 = false;
			if (!SPKillSwitch.IsActivated(SPSiteSubscriptionCache.ReadOnlyIntentBypassSaveFlagsToDatabase, "9/7/2017", "ReadOnlyIntentBypassSaveFlagsToDatabase"))
			{
				flag4 = site.ReadOnlyIntent;
				ULS.SendTraceTag(24666531U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Web {0} has been opened with ReadOnlyIntent = {1}", new object[]
				{
					this.m_web.Url,
					site.ReadOnlyIntent.ToString()
				});
			}
			bool flag5 = site.SiteSubscription != null;
			if (flag5)
			{
				ULS.SendTraceTag(6919184U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Web '{0}' has a subscription with id {1}.", new object[]
				{
					this.m_web.Url,
					site.SiteSubscription.Id.Id
				});
				if (SPSiteMaster.ShouldIgnoreSiteMasterSubscriptionSettings())
				{
					flag = site.SiteSubscription.Id.Id == SPSiteMaster.SiteMasterSubscriptionId;
				}
			}
			else
			{
				ULS.SendTraceTag(6919185U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Web '{0}' has NO subscription", new object[] { this.m_web.Url });
			}
			ULS.SendTraceTag(5601096U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, string.Concat(new string[]
			{
				"Web '",
				this.m_web.Url,
				"' is ",
				this.m_isTenantStore ? string.Empty : "not",
				" a tenant store."
			}));
			if (flag)
			{
				ULS.SendTraceTag(19800922U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Web '" + this.m_web.Url + "' is a site master.");
			}
			else
			{
				ULS.SendTraceTag(19800923U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Web '" + this.m_web.Url + "' is not a site master.");
			}
			if (flag2 && !flag4 && !flag3 && flag5 && !this.m_isTenantStore && (!flag || !SPSiteMaster.ShouldIgnoreSiteMasterSubscriptionSettings()))
			{
				ulong num = 0UL;
				if (this.FGetFlagsFromSubSettingsService(out num))
				{
					this.SaveFlagsToDatabase(num);
				}
			}
		}

		// Token: 0x17004B21 RID: 19233
		// (get) Token: 0x0600F42A RID: 62506 RVA: 0x005F9CC2 File Offset: 0x005F7EC2
		internal SPTenantAdmin.ReleaseTrack ReleaseTrack
		{
			get
			{
				if ((this.m_cacheFlags & 2UL) != 0UL)
				{
					return SPTenantAdmin.ReleaseTrack.FirstRelease;
				}
				return SPTenantAdmin.ReleaseTrack.Default;
			}
		}

		// Token: 0x0600F42B RID: 62507 RVA: 0x005F9CD4 File Offset: 0x005F7ED4
		private bool FGetFlagsFromSubSettingsService(out ulong cacheFlags)
		{
			cacheFlags = 0UL;
			bool flag = false;
			if (this.m_web.Site.SiteSubscription != null)
			{
				try
				{
					SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(this.m_web.Site.SiteSubscription);
					if (settings != null)
					{
						bool flag2 = false;
						cacheFlags = this.m_cacheFlags;
						if (settings.TryGetProperty("RoamApps", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 1UL;
							}
							else
							{
								cacheFlags &= 18446744073709551614UL;
							}
						}
						else
						{
							cacheFlags |= 1UL;
						}
						using (SPTenantStore sptenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(this.m_web.Site.SiteSubscription.Id.Id, true))
						{
							if (sptenantStore != null)
							{
								SPTenantAdmin.ReleaseTrack releaseTrack = SPTenantAdmin.GetReleaseTrack(sptenantStore);
								if (releaseTrack == SPTenantAdmin.ReleaseTrack.FirstRelease)
								{
									cacheFlags |= 2UL;
								}
								else
								{
									cacheFlags &= 18446744073709551613UL;
								}
							}
						}
						flag2 = false;
						if (settings.TryGetProperty("ExcludeOfflineClientSync", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 8UL;
							}
							else
							{
								cacheFlags &= 18446744073709551607UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073709551607UL;
						}
						flag2 = false;
						if (settings.TryGetProperty("OptOutOfGrooveBlock", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 512UL;
							}
							else
							{
								cacheFlags &= 18446744073709551103UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073709551103UL;
						}
						flag2 = false;
						if (settings.TryGetProperty("OptOutOfGrooveSoftBlock", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 524288UL;
							}
							else
							{
								cacheFlags &= 18446744073709027327UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073709027327UL;
						}
						flag2 = false;
						if (settings.TryGetProperty("PermissiveBrowserFileHandlingOverride", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 16777216UL;
							}
							else
							{
								cacheFlags &= 18446744073692774399UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073692774399UL;
						}
						flag2 = false;
						if (settings.TryGetProperty("DisallowInfectedFileDownload", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 268435456UL;
							}
							else
							{
								cacheFlags &= 18446744073441116159UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073441116159UL;
						}
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AccessDeprecateIPFS))
						{
							bool flag3 = true;
							if (!settings.TryGetProperty("InfoPath_AllowUserFormBrowser_Enabling", out flag3))
							{
								flag3 = true;
							}
							if (flag3)
							{
								cacheFlags &= 18446744073709551599UL;
							}
							else
							{
								cacheFlags |= 16UL;
							}
						}
						flag2 = false;
						if (settings.TryGetProperty("RestrictUnmanagedSyncClientForTenant", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 32UL;
							}
							else
							{
								cacheFlags &= 18446744073709551583UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073709551583UL;
						}
						flag2 = false;
						if (settings.TryGetProperty("ThirdPartyMdmEnabled", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 64UL;
							}
							else
							{
								cacheFlags &= 18446744073709551551UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073709551551UL;
						}
						flag2 = false;
						if (settings.TryGetProperty("OptOutObjectCachePerRequest", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 256UL;
							}
							else
							{
								cacheFlags &= 18446744073709551359UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073709551359UL;
						}
						flag2 = false;
						if (settings.TryGetProperty("DisableReportProblemDialog", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 33554432UL;
							}
							else
							{
								cacheFlags &= 18446744073675997183UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073675997183UL;
						}
						string text = null;
						if (settings.TryGetProperty("TenantHolds", out text))
						{
							if (!string.IsNullOrEmpty(text))
							{
								cacheFlags |= 262144UL;
							}
							else
							{
								cacheFlags &= 18446744073709289471UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073709289471UL;
						}
						flag2 = false;
						if (settings.TryGetProperty("TenantSyncExtensionExclusionEnabled", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 8192UL;
							}
							else
							{
								cacheFlags &= 18446744073709543423UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073709543423UL;
						}
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOfficeClientADAL))
						{
							flag2 = false;
							if (settings.TryGetProperty("OfficeClientADALDisabled", out flag2))
							{
								ULS.SendTraceTag(7680461U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Found OfficeClientADALDisabled Property. Value: '{0}'", new object[] { flag2 });
								if (flag2)
								{
									cacheFlags |= 128UL;
								}
								else
								{
									cacheFlags &= 18446744073709551487UL;
								}
							}
							else
							{
								ULS.SendTraceTag(7680462U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Can't find OfficeClientADALDisabled Property");
								cacheFlags &= 18446744073709551487UL;
							}
						}
						flag2 = false;
						if (settings.TryGetProperty("SPO-BlockMsoFbaAndIdcrlChallenges", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 1024UL;
							}
							else
							{
								cacheFlags &= 18446744073709550591UL;
							}
						}
						else
						{
							ULS.SendTraceTag(9189008U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Can't find SSS property: '{0}'.", new object[] { "SPO-BlockMsoFbaAndIdcrlChallenges" });
							cacheFlags &= 18446744073709550591UL;
						}
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NewsfeedOffByDefault))
						{
							flag2 = false;
							if (settings.TryGetProperty("YammerEnabled", out flag2))
							{
								if (flag2)
								{
									cacheFlags |= 2048UL;
								}
								else
								{
									cacheFlags &= 18446744073709549567UL;
								}
							}
							else
							{
								ULS.SendTraceTag(9266779U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Can't find YammerSwitch property: '{0}'.", new object[] { "YammerEnabled" });
								cacheFlags &= 18446744073709549567UL;
							}
						}
						string text2 = null;
						if (settings.TryGetProperty("IrmServerUrl", out text2))
						{
							ULS.SendTraceTag(16778753U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Found IrmServerUrl Property. Value: '{0}'", new object[] { text2 });
							if (!string.IsNullOrEmpty(text2))
							{
								cacheFlags |= 4096UL;
							}
							else
							{
								cacheFlags &= 18446744073709547519UL;
							}
						}
						else
						{
							ULS.SendTraceTag(16778754U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Can't find SSS property: '{0}'.", new object[] { "IrmServerUrl" });
							cacheFlags &= 18446744073709547519UL;
						}
						flag2 = false;
						if (settings.TryGetProperty("SPListNewUXOff", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 16384UL;
							}
							else
							{
								cacheFlags &= 18446744073709535231UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073709535231UL;
						}
						flag2 = false;
						bool flag4 = false;
						if (!settings.TryGetProperty("AutoDisablePreviewFeatures", out flag4))
						{
							flag4 = false;
						}
						if (!flag4)
						{
							bool flag5 = false;
							if (!settings.TryGetProperty("TenantPreview", out flag5))
							{
								flag5 = true;
							}
							flag2 = flag5;
						}
						if (flag2)
						{
							cacheFlags |= 2097152UL;
						}
						else
						{
							cacheFlags &= 18446744073707454463UL;
						}
						string text3 = null;
						if (settings.TryGetProperty("TenantComplianceSetting", out text3) && !string.IsNullOrEmpty(text3))
						{
							cacheFlags |= 32768UL;
						}
						flag2 = false;
						if (settings.TryGetProperty("HideSyncButtonOnODB", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 65536UL;
							}
							else
							{
								cacheFlags &= 18446744073709486079UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073709486079UL;
						}
						flag2 = false;
						if (settings.TryGetProperty("ShowNGSCDialogForSyncOnODB", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 131072UL;
							}
							else
							{
								cacheFlags &= 18446744073709420543UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073709420543UL;
						}
						flag2 = false;
						if (settings.TryGetProperty("ShowNGSCDialogForSyncOnTS", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 67108864UL;
							}
							else
							{
								cacheFlags &= 18446744073642442751UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073642442751UL;
						}
						flag2 = false;
						if (settings.TryGetProperty("HideSyncSectionForTenant", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 134217728UL;
							}
							else
							{
								cacheFlags &= 18446744073575333887UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073575333887UL;
						}
						if (this.m_web.Site.SiteSubscription.IsSitePagesEnabledOnSiteSubscription())
						{
							cacheFlags |= 1048576UL;
						}
						else
						{
							cacheFlags &= 18446744073708503039UL;
						}
						bool flag6 = (SPKillSwitch.IsActivated(SPSiteSubscriptionCache.KillDefaultPoundPercentKeyId, "1/9/2018", "SNAP_DefaultPoundPercentKey") ? VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.NoPreferenceAllowsPoundPercent, this.m_web.Site.SiteSubscription) : this.m_web.Site.WebApplication.AllowSpecialCharactersInFileFolderNames);
						SPSiteSubscriptionCache.SetSubscriptionCacheFlag(settings, "PoundPercent", SubSettingsCache.PoundPercentEnabled, ref cacheFlags, flag6);
						if (!SPKillSwitch.IsActivated(SPSiteSubscriptionCache.SPCollaborationTypesHelperForNonAdminCodePathsKillSwitch, "05/04/2017", "SPCollaborationTypesHelperForNonAdminCodePathsKillSwitch"))
						{
							if (SPCollaborationTypesHelper.GetNoACPForKnownSite(settings, "SSSCNoACP") != NoACP.NotTenantControlled && SPCollaborationTypesHelper.GetTenantNoACPForPrefix(settings, this.m_web.Site.SiteSubscription, "personal") != NoACP.NotTenantControlled)
							{
								cacheFlags |= 8388608UL;
							}
							else
							{
								cacheFlags &= 18446744073701163007UL;
							}
						}
						else if (SPCollaborationTypesHelper.GetNoACPForKnownSite(this.m_web.Site.SiteSubscription, "SSSCNoACP") != NoACP.NotTenantControlled && SPCollaborationTypesHelper.GetTenantNoACPForPrefix(this.m_web.Site.SiteSubscription, "personal") != NoACP.NotTenantControlled)
						{
							cacheFlags |= 8388608UL;
						}
						else
						{
							cacheFlags &= 18446744073701163007UL;
						}
						flag2 = false;
						if (settings.TryGetProperty("NewSubsiteInModernOff", out flag2))
						{
							if (flag2)
							{
								cacheFlags |= 536870912UL;
							}
							else
							{
								cacheFlags &= 18446744073172680703UL;
							}
						}
						else
						{
							cacheFlags &= 18446744073172680703UL;
						}
						ULS.SendTraceTag(5017876U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Called the subscription settings service and cached flags 0x{0} for subscription {1}", new object[]
						{
							cacheFlags.ToString("X", CultureInfo.InvariantCulture),
							this.m_web.Site.SiteSubscription.Id.Id
						});
						flag = true;
					}
					else
					{
						ULS.SendTraceTag(5017877U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "We got a null getting the subscription settings for subscription: {0}", new object[] { this.m_web.Site.SiteSubscription.Id.Id });
					}
					return flag;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5017878U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Calling the subscription settings service failed in a bad way. Site: {0} Subscription: {1} - {2}", new object[]
					{
						this.m_web.Site.ID,
						this.m_web.Site.SiteSubscription.Id.Id,
						ex.ToString()
					});
					return flag;
				}
			}
			ULS.SendTraceTag(5017879U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The site subscription is null. How did we here?");
			return flag;
		}

		// Token: 0x0600F42C RID: 62508 RVA: 0x005FA674 File Offset: 0x005F8874
		private static void SetSubscriptionCacheFlag(SPSiteSubscriptionSettings settings, string key, SubSettingsCache subSetting, ref ulong cacheFlags)
		{
			bool flag = false;
			ulong num = (ulong)((long)subSetting);
			if (!settings.TryGetProperty(key, out flag))
			{
				cacheFlags &= ~num;
				ULS.SendTraceTag(20066577U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Can't find Property: '{0}'", new object[] { key });
				return;
			}
			if (flag)
			{
				cacheFlags |= num;
				return;
			}
			cacheFlags &= ~num;
		}

		// Token: 0x0600F42D RID: 62509 RVA: 0x005FA6CC File Offset: 0x005F88CC
		private static void SetSubscriptionCacheFlag(SPSiteSubscriptionSettings settings, string key, SubSettingsCache subSetting, ref ulong cacheFlags, bool defaultValue)
		{
			bool flag = defaultValue;
			ulong num = (ulong)((long)subSetting);
			if (!settings.TryGetProperty(key, out flag))
			{
				flag = defaultValue;
				ULS.SendTraceTag(24994701U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Can't find Property: '{0}'", new object[] { key });
			}
			if (flag)
			{
				cacheFlags |= num;
				return;
			}
			cacheFlags &= ~num;
		}

		// Token: 0x0600F42E RID: 62510 RVA: 0x005FA720 File Offset: 0x005F8920
		private void SaveFlagsToDatabase(ulong cacheFlags)
		{
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SaveSubSettingsCache(new Guid?(this.m_web.Site.ID), new long?((long)cacheFlags)))
				{
					this.m_web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue == 0)
					{
						ULS.SendTraceTag(5017880U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Success calling proc_SaveSubSettingsCache site: {0} cache: 0x{1}", new object[]
						{
							this.m_web.Site.ID,
							cacheFlags.ToString("X", CultureInfo.InvariantCulture)
						});
					}
					else
					{
						ULS.SendTraceTag(5017881U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed calling proc_SaveSubSettingsCache site: {0} cache: 0x{1} ReturnValue: {2}", new object[]
						{
							this.m_web.Site.ID,
							cacheFlags.ToString("X", CultureInfo.InvariantCulture),
							spsqlCommand.ReturnValue
						});
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5017882U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed updating sub settings cache for site: {0} cache: 0x{1} - {2}", new object[]
				{
					this.m_web.Site.ID,
					cacheFlags.ToString("X", CultureInfo.InvariantCulture),
					ex.ToString()
				});
			}
			this.m_cacheFlags = cacheFlags;
			this.m_cacheAgeMinutes = 0;
		}

		// Token: 0x04009799 RID: 38809
		private SPWeb m_web;

		// Token: 0x0400979A RID: 38810
		private ulong m_cacheFlags;

		// Token: 0x0400979B RID: 38811
		private int m_cacheAgeMinutes = -1;

		// Token: 0x0400979C RID: 38812
		private bool m_isTenantStore;

		// Token: 0x0400979D RID: 38813
		private static readonly Guid ReadOnlyIntentBypassSaveFlagsToDatabase = new Guid("6f01f972-04fc-44dc-9415-b49463988cf2");

		// Token: 0x0400979E RID: 38814
		internal static readonly Guid SPCollaborationTypesHelperForNonAdminCodePathsKillSwitch = new Guid("5d1f79eb-eb48-4668-83ac-84154ca166a4");

		// Token: 0x0400979F RID: 38815
		internal static Guid KillDefaultPoundPercentKeyId = new Guid("44fdf45b-fdde-4d5f-a455-9c9d00e2824f");
	}
}
