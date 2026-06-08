using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Newtonsoft.Json;

namespace Microsoft.SharePoint
{
	// Token: 0x02001EDF RID: 7903
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPSiteSubscriptionSharingSettings
	{
		// Token: 0x17005ED7 RID: 24279
		// (get) Token: 0x06013985 RID: 80261 RVA: 0x00797EEC File Offset: 0x007960EC
		private string SiteSubscriptionSharingSettingsCacheKey
		{
			get
			{
				if (this.siteSubscriptionSharingSettingsCacheKey == null)
				{
					this.siteSubscriptionSharingSettingsCacheKey = SPSiteSubscriptionSharingSettings.GetSiteSubscriptionSharingSettingsCacheKey(this.m_siteSubscription.Id.Id);
				}
				return this.siteSubscriptionSharingSettingsCacheKey;
			}
		}

		// Token: 0x06013986 RID: 80262 RVA: 0x00797F17 File Offset: 0x00796117
		public SPSiteSubscriptionSharingSettings(SPSiteSubscription siteSubscription)
		{
			if (siteSubscription == null)
			{
				ULS.SendTraceTag(19961371U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSiteSubscriptionSharingSettings: siteSubscription is null.");
				throw new ArgumentNullException("siteSubscription");
			}
			this.m_siteSubscription = siteSubscription;
		}

		// Token: 0x17005ED8 RID: 24280
		// (get) Token: 0x06013987 RID: 80263 RVA: 0x00797F58 File Offset: 0x00796158
		internal SPSiteSubscriptionSettings SiteSubscriptionSettings
		{
			get
			{
				if (SPSiteSubscriptionSharingSettings.s_useTenantStoreCache)
				{
					ULS.SendTraceTag(23131545U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSiteSubscriptionSharingSettings.SiteSubscriptionSettings: Start using tenant store cache sharing settings for site subscription: {0} in thread: {1}.", new object[]
					{
						this.m_siteSubscription.Id.Id.ToString(),
						Thread.CurrentThread.ManagedThreadId
					});
					return SPSiteSubscriptionSettings.GetSettings(this.m_siteSubscription, true);
				}
				this.EnsureInit();
				ULS.SendTraceTag(23131546U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSiteSubscriptionSharingSettings.SiteSubscriptionSettings: Start using per request cache sharing settings for site subscription: {0} in thread: {1}.", new object[]
				{
					this.m_siteSubscription.Id.Id.ToString(),
					Thread.CurrentThread.ManagedThreadId
				});
				return this.m_siteSubscriptionSettings;
			}
		}

		// Token: 0x17005ED9 RID: 24281
		// (get) Token: 0x06013988 RID: 80264 RVA: 0x00798028 File Offset: 0x00796228
		internal string WhoCanShareAclsSetting
		{
			get
			{
				if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAWhoCanShareSetting))
				{
					this.m_whoCanShareAclsSetting = this.GetSiteSubscriptionProperty("WhoCanShareAllowList", "");
					ULS.SendTraceTag(19961373U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.WhoCanShareAclsSetting: who can share settings fetched for site subscription: {0}", new object[] { this.m_siteSubscription.Id.Id.ToString() });
				}
				return this.m_whoCanShareAclsSetting;
			}
		}

		// Token: 0x17005EDA RID: 24282
		// (get) Token: 0x06013989 RID: 80265 RVA: 0x007980A8 File Offset: 0x007962A8
		internal string GuestSharingGroupAclsSetting
		{
			get
			{
				if (this.m_guestSharingGroupAclsSetting == null)
				{
					if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
					{
						this.m_guestSharingGroupAclsSetting = this.GetSiteSubscriptionProperty("GuestSharingGroupAllowList", "");
						ULS.SendTraceTag(22848389U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.GuestSharingGroupAclsSetting: guest sharing group settings fetched for site subscription: {0}", new object[] { this.m_siteSubscription.Id.Id.ToString() });
					}
					else
					{
						this.m_guestSharingGroupAclsSetting = "";
						ULS.SendTraceTag(22848390U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.GuestSharingGroupAclsSetting: flight TAGroupExternalSharingPolicy is not enabled, return default value for guest sharing group settings for site subscription: {0}", new object[] { this.m_siteSubscription.Id.Id.ToString() });
					}
				}
				return this.m_guestSharingGroupAclsSetting;
			}
		}

		// Token: 0x17005EDB RID: 24283
		// (get) Token: 0x0601398A RID: 80266 RVA: 0x00798180 File Offset: 0x00796380
		internal SPAcl<SPShareRights> GuestSharingGroupAcls
		{
			get
			{
				if (this.m_guestSharingGroupAcls == null && !string.IsNullOrEmpty(this.GuestSharingGroupAclsSetting))
				{
					this.m_guestSharingGroupAcls = SPSharingUtility.GetAcls(this.GuestSharingGroupAclsSetting);
					ULS.SendTraceTag(22848391U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.GuestSharingGroupAcls: guest sharing group acls fetched for site subscription: {0}", new object[] { this.m_siteSubscription.Id.Id.ToString() });
				}
				return this.m_guestSharingGroupAcls;
			}
		}

		// Token: 0x17005EDC RID: 24284
		// (get) Token: 0x0601398B RID: 80267 RVA: 0x007981F8 File Offset: 0x007963F8
		internal string AllowSGsAccessToODBSetting
		{
			get
			{
				if (VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.AllowSelectUsersAccessToODBSetting, this.m_siteSubscription.Id))
				{
					this.m_allowSGsAccessToODBSetting = this.GetSiteSubscriptionProperty("AllowedSecurityGroupsForODBList", "");
					ULS.SendTraceTag(36235102U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.AllowSGsAccessToODBSetting: Allowed security groups access to ODB setting fetched for site subscription {0}.", new object[] { this.m_siteSubscription.Id.Id.ToString() });
				}
				return this.m_allowSGsAccessToODBSetting;
			}
		}

		// Token: 0x17005EDD RID: 24285
		// (get) Token: 0x0601398C RID: 80268 RVA: 0x0079827C File Offset: 0x0079647C
		internal List<string> AllowSGsAccessToODBList
		{
			get
			{
				if (!string.IsNullOrEmpty(this.AllowSGsAccessToODBSetting) && this.m_allowSGsAccessToODBList == null && VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.AllowSelectUsersAccessToODBSetting, this.m_siteSubscription.Id))
				{
					this.m_allowSGsAccessToODBList = JsonConvert.DeserializeObject<List<string>>(this.AllowSGsAccessToODBSetting);
					ULS.SendTraceTag(36235103U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "AllowSGsAccessToODBSetting: Updated list  of security group principals allowed access to ODB for site subscription: {0}.", new object[] { this.m_siteSubscription.Id.Id.ToString() });
				}
				return this.m_allowSGsAccessToODBList;
			}
		}

		// Token: 0x17005EDE RID: 24286
		// (get) Token: 0x0601398D RID: 80269 RVA: 0x00798310 File Offset: 0x00796510
		internal int AnonymousLinkExpirationInDays
		{
			get
			{
				this.anonymousLinkExpirationInDays = this.GetSiteSubscriptionProperty("RequireAnonymousLinksExpireInDays", 0);
				if (!SPCollaborationTypesHelper.IsRequireAnonymousLinksExpireInDaysValid(this.anonymousLinkExpirationInDays))
				{
					return -1;
				}
				return this.anonymousLinkExpirationInDays;
			}
		}

		// Token: 0x17005EDF RID: 24287
		// (get) Token: 0x0601398E RID: 80270 RVA: 0x00798339 File Offset: 0x00796539
		internal string AnonymousLinksExpirationModifiedDateStringValue
		{
			get
			{
				this.anonymousLinksExpirationModifiedDateStringValue = this.GetSiteSubscriptionProperty("AnonymousLinksExpirationModifiedDate", null);
				return this.anonymousLinksExpirationModifiedDateStringValue;
			}
		}

		// Token: 0x17005EE0 RID: 24288
		// (get) Token: 0x0601398F RID: 80271 RVA: 0x00798354 File Offset: 0x00796554
		internal DateTime AnonymousLinksExpirationModifiedDate
		{
			get
			{
				DateTime dateTime = DateTime.UtcNow;
				if (string.IsNullOrWhiteSpace(this.AnonymousLinksExpirationModifiedDateStringValue) || !DateTime.TryParse(this.AnonymousLinksExpirationModifiedDateStringValue, CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
				{
					dateTime = DateTime.UtcNow;
				}
				return dateTime;
			}
		}

		// Token: 0x17005EE1 RID: 24289
		// (get) Token: 0x06013990 RID: 80272 RVA: 0x00798390 File Offset: 0x00796590
		internal SharingLinkKind DefaultLinkType
		{
			get
			{
				this.defaultLinkType = this.GetSiteSubscriptionProperty<SharingLinkKind>("DefaultSharingLinkType", SharingLinkKind.Uninitialized);
				return this.defaultLinkType;
			}
		}

		// Token: 0x17005EE2 RID: 24290
		// (get) Token: 0x06013991 RID: 80273 RVA: 0x007983AA File Offset: 0x007965AA
		internal SharingLinkKind FileAnonymousLinkPermission
		{
			get
			{
				this.fileAnonymousLinkPermission = this.GetSiteSubscriptionProperty<SharingLinkKind>("FileAnonymousLinkPermission", SharingLinkKind.AnonymousEdit);
				return this.fileAnonymousLinkPermission;
			}
		}

		// Token: 0x17005EE3 RID: 24291
		// (get) Token: 0x06013992 RID: 80274 RVA: 0x007983C4 File Offset: 0x007965C4
		internal SharingLinkKind FolderAnonymousLinkPermission
		{
			get
			{
				this.folderAnonymousLinkPermission = this.GetSiteSubscriptionProperty<SharingLinkKind>("FolderAnonymousLinkPermission", SharingLinkKind.AnonymousEdit);
				return this.folderAnonymousLinkPermission;
			}
		}

		// Token: 0x17005EE4 RID: 24292
		// (get) Token: 0x06013993 RID: 80275 RVA: 0x007983DE File Offset: 0x007965DE
		internal SPCollaborationTypes CollaborationType
		{
			get
			{
				this.collaborationType = this.GetSiteSubscriptionProperty<SPCollaborationTypes>("CollaborationTypeKey", SPCollaborationTypes.None);
				return this.collaborationType;
			}
		}

		// Token: 0x17005EE5 RID: 24293
		// (get) Token: 0x06013994 RID: 80276 RVA: 0x007983F8 File Offset: 0x007965F8
		internal bool ExternalSharingTipsEnabled
		{
			get
			{
				this.externalSharingTipsEnabled = this.GetSiteSubscriptionProperty("ShowExternalSharingTips", false);
				return this.externalSharingTipsEnabled;
			}
		}

		// Token: 0x17005EE6 RID: 24294
		// (get) Token: 0x06013995 RID: 80277 RVA: 0x00798412 File Offset: 0x00796612
		internal string ExternalSharingHelpLinkUrl
		{
			get
			{
				this.externalSharingHelpLinkUrl = this.GetSiteSubscriptionProperty("ExternalSharingHelpLink", SPSiteSubscriptionSharingSettings.ExternalSharingHelpLinkUrlDefault);
				return this.externalSharingHelpLinkUrl;
			}
		}

		// Token: 0x17005EE7 RID: 24295
		// (get) Token: 0x06013996 RID: 80278 RVA: 0x00798430 File Offset: 0x00796630
		internal bool PreventExternalUsersFromResharing
		{
			get
			{
				this.preventExternalUsersFromResharing = this.GetSiteSubscriptionProperty("PreventExternalUsersFromResharing", false);
				return this.preventExternalUsersFromResharing;
			}
		}

		// Token: 0x06013997 RID: 80279 RVA: 0x0079844C File Offset: 0x0079664C
		internal SharingState GetODBAccessRequests(SPWeb web)
		{
			if (!SPKillSwitch.IsActivated(new Guid("35DB6F12-DF82-480F-B3C1-30B85F932C95"), "05/09/2017", "Sharing_ODBMCSKillSwitch"))
			{
				this.odbAccessRequestsSharingState = this.GetSiteSubscriptionProperty<SharingState>("ODBAccessRequests", SharingState.Unspecified);
			}
			else
			{
				this.odbAccessRequestsSharingState = SPSharingUtility.GetODBAccessRequestsStateFromTenantAdmin(web);
			}
			ULS.SendTraceTag(20316564U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.GetODBAccessRequests: State of property ODBAccessRequests: {0} for web: {1}", new object[]
			{
				this.odbAccessRequestsSharingState.ToString(),
				web.ID.ToString()
			});
			return this.odbAccessRequestsSharingState;
		}

		// Token: 0x17005EE8 RID: 24296
		// (get) Token: 0x06013998 RID: 80280 RVA: 0x007984E2 File Offset: 0x007966E2
		internal bool RequireAcceptingAccountMatchInvitedAccountEnabled
		{
			get
			{
				this.requireAcceptingAccountMatchInvitedAccountEnabled = this.GetSiteSubscriptionProperty("RequireAcceptingAccountMatchInvitedAccount", false);
				return this.requireAcceptingAccountMatchInvitedAccountEnabled;
			}
		}

		// Token: 0x17005EE9 RID: 24297
		// (get) Token: 0x06013999 RID: 80281 RVA: 0x007984FC File Offset: 0x007966FC
		internal bool GenerateMobileFriendlyUrls
		{
			get
			{
				this.generateMobileFriendlyUrls = new bool?(this.GetSiteSubscriptionProperty("GenerateMobileFriendlyUrls", true));
				return this.generateMobileFriendlyUrls.Value;
			}
		}

		// Token: 0x17005EEA RID: 24298
		// (get) Token: 0x0601399A RID: 80282 RVA: 0x00798520 File Offset: 0x00796720
		public bool OwnerNotificationReshare
		{
			get
			{
				string siteSubscriptionProperty = this.GetSiteSubscriptionProperty("OwnerNotificationReshare", null);
				if (siteSubscriptionProperty == null)
				{
					this.ownerNotificationReshare = true;
				}
				else
				{
					this.ownerNotificationReshare = Convert.ToBoolean(siteSubscriptionProperty);
				}
				return this.ownerNotificationReshare;
			}
		}

		// Token: 0x17005EEB RID: 24299
		// (get) Token: 0x0601399B RID: 80283 RVA: 0x0079855C File Offset: 0x0079675C
		public bool OwnerNotificationAccept
		{
			get
			{
				string siteSubscriptionProperty = this.GetSiteSubscriptionProperty("OwnerNotificationAccept", null);
				if (siteSubscriptionProperty == null)
				{
					this.ownerNotificationAccept = true;
				}
				else
				{
					this.ownerNotificationAccept = Convert.ToBoolean(siteSubscriptionProperty);
				}
				return this.ownerNotificationAccept;
			}
		}

		// Token: 0x17005EEC RID: 24300
		// (get) Token: 0x0601399C RID: 80284 RVA: 0x00798598 File Offset: 0x00796798
		public bool OwnerNotificationAnonymous
		{
			get
			{
				string siteSubscriptionProperty = this.GetSiteSubscriptionProperty("OwnerNotificationAnonymous", null);
				if (siteSubscriptionProperty == null)
				{
					this.ownerNotificationAnonymous = true;
				}
				else
				{
					this.ownerNotificationAnonymous = Convert.ToBoolean(siteSubscriptionProperty);
				}
				return this.ownerNotificationAnonymous;
			}
		}

		// Token: 0x17005EED RID: 24301
		// (get) Token: 0x0601399D RID: 80285 RVA: 0x007985D2 File Offset: 0x007967D2
		public bool EmailAttestationRequired
		{
			get
			{
				this.emailAttestation = this.GetSiteSubscriptionProperty("EmailAttestationRequired", false);
				return this.emailAttestation;
			}
		}

		// Token: 0x17005EEE RID: 24302
		// (get) Token: 0x0601399E RID: 80286 RVA: 0x007985EC File Offset: 0x007967EC
		public TimeSpan EmailAttestationReAuthTime
		{
			get
			{
				string siteSubscriptionProperty = this.GetSiteSubscriptionProperty("EmailAttestationReAuthTime", SPCollaborationTypesHelper.DefaultEmailAttestationTimeSpan);
				if (!TimeSpan.TryParse(siteSubscriptionProperty, out this.emailAttestationReAuthTime))
				{
					this.emailAttestationReAuthTime = TimeSpan.FromDays(30.0);
					ULS.SendTraceTag(23352079U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSiteSubscriptionSharingSettings.EmailAttestationReAuthTime: failed to parse stored TimeSpan. value: {0}", new object[] { siteSubscriptionProperty });
				}
				return this.emailAttestationReAuthTime;
			}
		}

		// Token: 0x17005EEF RID: 24303
		// (get) Token: 0x0601399F RID: 80287 RVA: 0x00798654 File Offset: 0x00796854
		public bool EmailAuthGuestsDisabled
		{
			get
			{
				this.emailAuthGuestsDisabled = this.GetSiteSubscriptionProperty("EmailAuthGuestsDisabled", false);
				return this.emailAuthGuestsDisabled;
			}
		}

		// Token: 0x17005EF0 RID: 24304
		// (get) Token: 0x060139A0 RID: 80288 RVA: 0x0079866E File Offset: 0x0079686E
		internal Role DefaultLinkPermission
		{
			get
			{
				this.defaultLinkPermission = this.GetSiteSubscriptionProperty<Role>("DefaultLinkPermission", Role.None);
				return this.defaultLinkPermission;
			}
		}

		// Token: 0x17005EF1 RID: 24305
		// (get) Token: 0x060139A1 RID: 80289 RVA: 0x00798688 File Offset: 0x00796888
		// (set) Token: 0x060139A2 RID: 80290 RVA: 0x00798704 File Offset: 0x00796904
		internal int ExternalUsersLimitPerEmailSharing
		{
			get
			{
				if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle))
				{
					if (this.externalUsersLimitPerEmailSharing == null)
					{
						this.externalUsersLimitPerEmailSharing = new int?(this.GetSiteSubscriptionProperty("ExternalUsersLimitPerEmailSharing", 100));
					}
				}
				else
				{
					ULS.SendTraceTag(36487586U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSiteSubscriptionSharingSettings.ExternalUsersLimitPerEmailSharing: flight is not enabled yet.");
					this.externalUsersLimitPerEmailSharing = new int?(0);
				}
				return this.externalUsersLimitPerEmailSharing.Value;
			}
			set
			{
				if (!SPContext.IsCurrentContextInitialized || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle))
				{
					ULS.SendTraceTag(36487616U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.ExternalUsersLimitPerEmailSharing: flight is not enabled yet.");
					return;
				}
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value should not be less than:" + 1);
				}
				SPCollaborationTypesHelper.SetSiteSubscriptionSetting(this.m_siteSubscription, "ExternalUsersLimitPerEmailSharing", value);
				ULS.SendTraceTag(36487587U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.ExternalUsersLimitPerEmailSharing: new value:{0} is set.", new object[] { value });
			}
		}

		// Token: 0x17005EF2 RID: 24306
		// (get) Token: 0x060139A3 RID: 80291 RVA: 0x00798794 File Offset: 0x00796994
		// (set) Token: 0x060139A4 RID: 80292 RVA: 0x0079880C File Offset: 0x00796A0C
		internal int ExternalSharingInvitationEmailsTenantOverride
		{
			get
			{
				if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle))
				{
					if (this.externalSharingInvitationEmailsTenantOverride == null)
					{
						this.externalSharingInvitationEmailsTenantOverride = new int?(this.GetSiteSubscriptionProperty("ExternalSharingInvitationEmailsTenantOverride", 0));
					}
				}
				else
				{
					ULS.SendTraceTag(36487617U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.ExternalSharingInvitationEmailsTenantOverride: flight is not enabled yet.");
					this.externalSharingInvitationEmailsTenantOverride = new int?(0);
				}
				return this.externalSharingInvitationEmailsTenantOverride.Value;
			}
			set
			{
				if (!SPContext.IsCurrentContextInitialized || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle))
				{
					ULS.SendTraceTag(36487619U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.ExternalSharingInvitationEmailsTenantOverride: flight is not enabled yet.");
					return;
				}
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value should not be less than:" + 1);
				}
				SPCollaborationTypesHelper.SetSiteSubscriptionSetting(this.m_siteSubscription, "ExternalSharingInvitationEmailsTenantOverride", value);
				ULS.SendTraceTag(36487618U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.ExternalSharingInvitationEmailsTenantOverride: new value:{0} is set.", new object[] { value });
			}
		}

		// Token: 0x17005EF3 RID: 24307
		// (get) Token: 0x060139A5 RID: 80293 RVA: 0x0079889C File Offset: 0x00796A9C
		internal bool UserAllowedByWhoCanShareSetting
		{
			get
			{
				this.m_userAllowedByWhoCanShareSetting = SPSharingSettingsManager.IsCurrentUserAllowedByWhoCanShareSetting(this.m_siteSubscription);
				ULS.SendTraceTag(19961372U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.UserAllowedByWhoCanShareSetting: who can share setting allowed? {0} on site subscription:{1}", new object[]
				{
					this.m_userAllowedByWhoCanShareSetting.ToString(),
					this.m_siteSubscription.Id.Id.ToString()
				});
				return this.m_userAllowedByWhoCanShareSetting;
			}
		}

		// Token: 0x17005EF4 RID: 24308
		// (get) Token: 0x060139A6 RID: 80294 RVA: 0x00798910 File Offset: 0x00796B10
		internal SPAcl<SPShareRights> WhoCanShareAcls
		{
			get
			{
				if (!string.IsNullOrEmpty(this.WhoCanShareAclsSetting))
				{
					this.m_whoCanShareAcls = SPSharingUtility.GetAcls(this.WhoCanShareAclsSetting);
					ULS.SendTraceTag(19961374U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.WhoCanShareAcls: who can share acls fetched for site subscription: {0}", new object[] { this.m_siteSubscription.Id.Id.ToString() });
				}
				return this.m_whoCanShareAcls;
			}
		}

		// Token: 0x17005EF5 RID: 24309
		// (get) Token: 0x060139A7 RID: 80295 RVA: 0x00798980 File Offset: 0x00796B80
		internal static string ExternalSharingHelpLinkUrlDefault
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "http://office.microsoft.com/{0}/redir/HA102894713.aspx", new object[] { CultureInfo.CurrentUICulture.Name });
			}
		}

		// Token: 0x060139A8 RID: 80296 RVA: 0x007989B4 File Offset: 0x00796BB4
		internal static bool ValidateWithTenantStoreCache(SPSharedObjectInfo sharedObjectInfo, out SharingSettingValidationResult result, SPSiteSubscriptionSharingSettings.ValidateSharingSettingsCallback callback, [CallerMemberName] string tag = "")
		{
			result = new SharingSettingValidationResult();
			if (sharedObjectInfo == null)
			{
				throw new ArgumentNullException("sharedObjectInfo");
			}
			Guid guid = Guid.Empty;
			try
			{
				guid = sharedObjectInfo.Site.SiteSubscription.Id.Id;
			}
			catch
			{
				ULS.SendTraceTag(23131547U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSiteSubscriptionSharingSettings.ValidateWithTenantStoreCache: Can not get site subscription id.");
			}
			bool flag;
			try
			{
				SPSiteSubscriptionSharingSettings.SwitchToTenantStoreCache(guid, tag);
				flag = callback(out result);
			}
			catch
			{
				throw;
			}
			finally
			{
				SPSiteSubscriptionSharingSettings.RevertToRequestCache(guid, tag);
			}
			return flag;
		}

		// Token: 0x060139A9 RID: 80297 RVA: 0x00798A54 File Offset: 0x00796C54
		private void EnsureInit()
		{
			this.InitSettingsFromCache();
			if (this.m_siteSubscriptionSettings == null)
			{
				ULS.SendTraceTag(20523235U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.EnsureInit: site subscription settings: {0} is not in request cache.", new object[] { this.m_siteSubscription.Id.Id.ToString() });
				this.InitSettingsFromStore();
				return;
			}
			ULS.SendTraceTag(20525056U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSiteSubscriptionSharingSettings.EnsureInit: site subscription settings: {0} is retrieved from request cache.", new object[] { this.m_siteSubscription.Id.Id.ToString() });
		}

		// Token: 0x060139AA RID: 80298 RVA: 0x00798AF4 File Offset: 0x00796CF4
		private void InitSettingsFromCache()
		{
			HttpContext httpContext = HttpContext.Current;
			this.m_siteSubscriptionSettings = ((httpContext == null) ? null : ((SPSiteSubscriptionSettings)httpContext.Items[this.SiteSubscriptionSharingSettingsCacheKey]));
		}

		// Token: 0x060139AB RID: 80299 RVA: 0x00798B2C File Offset: 0x00796D2C
		private void SetSettingsInCache()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.Items[this.SiteSubscriptionSharingSettingsCacheKey] = this.m_siteSubscriptionSettings;
				ULS.SendTraceTag(20525057U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.SetSettingsInCache: site subscription settings: {0} is set in request cache.", new object[] { this.m_siteSubscription.Id.Id.ToString() });
				return;
			}
			ULS.SendTraceTag(20525058U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSiteSubscriptionSharingSettings.SetSettingsInCache: HttpContext is null.");
		}

		// Token: 0x060139AC RID: 80300 RVA: 0x00798BB0 File Offset: 0x00796DB0
		private void InitSettingsFromStore()
		{
			this.m_siteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(this.m_siteSubscription, false);
			this.SetSettingsInCache();
			ULS.SendTraceTag(20525059U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.InitSettingsFromStore: site subscription settings: {0} retrieved from store.", new object[] { this.m_siteSubscription.Id.Id.ToString() });
		}

		// Token: 0x060139AD RID: 80301 RVA: 0x00798C14 File Offset: 0x00796E14
		internal static void ClearCache(Guid siteSubscriptionId)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				ULS.SendTraceTag(20592797U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSiteSubscriptionSharingSettings.ClearCache: HttpContext is null.");
				return;
			}
			string text = SPSiteSubscriptionSharingSettings.GetSiteSubscriptionSharingSettingsCacheKey(siteSubscriptionId);
			if (!string.IsNullOrEmpty(text))
			{
				httpContext.Items[text] = null;
				ULS.SendTraceTag(20592795U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSiteSubscriptionSharingSettings.ClearCache: site subscription settings: {0} in request cache is cleared.", new object[] { siteSubscriptionId.ToString() });
				return;
			}
			ULS.SendTraceTag(20592796U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSiteSubscriptionSharingSettings.ClearCache: cache key is not valid for tenant:{0}.", new object[] { siteSubscriptionId.ToString() });
		}

		// Token: 0x060139AE RID: 80302 RVA: 0x00798CBC File Offset: 0x00796EBC
		private static string GetSiteSubscriptionSharingSettingsCacheKey(Guid siteSubscriptionId)
		{
			if (siteSubscriptionId == Guid.Empty)
			{
				ULS.SendTraceTag(20592798U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSiteSubscriptionSharingSettings.GetSiteSubscriptionSharingSettingsCacheKey: siteSubscriptionId is empty guid. This should be on premise setup.");
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
			{
				"Microsoft.SharePoint.SPSiteSubscriptionSharingSettings",
				siteSubscriptionId.ToString("N")
			});
		}

		// Token: 0x060139AF RID: 80303 RVA: 0x00798D1C File Offset: 0x00796F1C
		internal SharingState GetODBMembersCanShare(SPWeb web)
		{
			if (!SPKillSwitch.IsActivated(new Guid("30033CA9-21FA-41A7-A937-6822B077E669"), "05/09/2017", "Sharing_ODBARKillswitch"))
			{
				this.m_SharingState = this.GetSiteSubscriptionProperty<SharingState>("ODBMembersCanShare", SharingState.Unspecified);
			}
			else
			{
				this.m_SharingState = SPMembersCanShareUtility.GetODBMembersCanShareStateFromTenantAdmin(web);
			}
			ULS.SendTraceTag(20050648U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSiteSubscriptionSharingSettings.ODBMembersCanShare: State of property ODBMembersCanShare {0} for web {1}", new object[]
			{
				this.m_SharingState.ToString(),
				web.ID.ToString()
			});
			return this.m_SharingState;
		}

		// Token: 0x060139B0 RID: 80304 RVA: 0x00798DB4 File Offset: 0x00796FB4
		private string GetSiteSubscriptionProperty(string propertyName, string defaultValue)
		{
			string text = defaultValue;
			if (!this.SiteSubscriptionSettings.TryGetProperty(propertyName, out text))
			{
				text = defaultValue;
				SPSiteSubscriptionSharingSettings.LogAbsentTenantSettingsProperty(propertyName);
			}
			else
			{
				SPSiteSubscriptionSharingSettings.LogTenantSettingsPropertyValue(propertyName, text);
			}
			return text;
		}

		// Token: 0x060139B1 RID: 80305 RVA: 0x00798DE8 File Offset: 0x00796FE8
		private int GetSiteSubscriptionProperty(string propertyName, int defaultValue)
		{
			int num = defaultValue;
			if (!this.SiteSubscriptionSettings.TryGetProperty(propertyName, out num))
			{
				num = defaultValue;
				SPSiteSubscriptionSharingSettings.LogAbsentTenantSettingsProperty(propertyName);
			}
			else
			{
				SPSiteSubscriptionSharingSettings.LogTenantSettingsPropertyValue(propertyName, num);
			}
			return num;
		}

		// Token: 0x060139B2 RID: 80306 RVA: 0x00798E20 File Offset: 0x00797020
		private bool GetSiteSubscriptionProperty(string propertyName, bool defaultValue)
		{
			bool flag = defaultValue;
			if (!this.SiteSubscriptionSettings.TryGetProperty(propertyName, out flag))
			{
				flag = defaultValue;
				SPSiteSubscriptionSharingSettings.LogAbsentTenantSettingsProperty(propertyName);
			}
			else
			{
				SPSiteSubscriptionSharingSettings.LogTenantSettingsPropertyValue(propertyName, flag);
			}
			return flag;
		}

		// Token: 0x060139B3 RID: 80307 RVA: 0x00798E58 File Offset: 0x00797058
		private T GetSiteSubscriptionProperty<T>(string propertyName, T defaultValue) where T : struct, IConvertible
		{
			T t = defaultValue;
			string text;
			if (this.SiteSubscriptionSettings.TryGetProperty(propertyName, out text))
			{
				if (!Enum.TryParse<T>(text, true, out t))
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "The collaboration key {0} stored in Subscription property bag is not of String Type.", new object[] { propertyName });
					ULS.SendTraceTag(20256671U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, text2);
				}
				else
				{
					SPSiteSubscriptionSharingSettings.LogTenantSettingsPropertyValue(propertyName, text);
				}
			}
			else
			{
				SPSiteSubscriptionSharingSettings.LogAbsentTenantSettingsProperty(propertyName);
			}
			return t;
		}

		// Token: 0x060139B4 RID: 80308 RVA: 0x00798EC4 File Offset: 0x007970C4
		private static void LogAbsentTenantSettingsProperty(string propertyName)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "'{0}' property in tenant cannot be retrieved, because the tenant settings don't exist, or property doesn't exist, or it's not of the intended type.", new object[] { propertyName });
			ULS.SendTraceTag(20256672U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, text);
		}

		// Token: 0x060139B5 RID: 80309 RVA: 0x00798F00 File Offset: 0x00797100
		private static void LogTenantSettingsPropertyValue(string propertyName, object propertyValue)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "'{0}' property in tenant is being retrieved as: {1}.", new object[] { propertyName, propertyValue });
			ULS.SendTraceTag(20256673U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, text);
		}

		// Token: 0x060139B6 RID: 80310 RVA: 0x00798F40 File Offset: 0x00797140
		private static void SwitchToTenantStoreCache(Guid siteSubscriptionId, [CallerMemberName] string tag = "")
		{
			SPSiteSubscriptionSharingSettings.s_useTenantStoreCache = true;
			ULS.SendTraceTag(23131548U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSiteSubscriptionSharingSettings.SwitchToTenantStoreCache: Switch to Tenant Store Cache for scenario: {0} in thread: {1}, site subscription:{2}.", new object[]
			{
				(tag == null) ? "" : tag,
				Thread.CurrentThread.ManagedThreadId,
				siteSubscriptionId.ToString()
			});
		}

		// Token: 0x060139B7 RID: 80311 RVA: 0x00798FA4 File Offset: 0x007971A4
		private static void RevertToRequestCache(Guid siteSubscriptionId, [CallerMemberName] string tag = "")
		{
			SPSiteSubscriptionSharingSettings.s_useTenantStoreCache = false;
			ULS.SendTraceTag(23131549U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSiteSubscriptionSharingSettings.RevertToRequestCache: Revert back to Request Cache for scenario: {0} in thread: {1}, site subscription:{2}.", new object[]
			{
				(tag == null) ? "" : tag,
				Thread.CurrentThread.ManagedThreadId,
				siteSubscriptionId.ToString()
			});
		}

		// Token: 0x0400CC5C RID: 52316
		private const string SiteSubscriptionSharingSettingsCacheKeyPrefix = "Microsoft.SharePoint.SPSiteSubscriptionSharingSettings";

		// Token: 0x0400CC5D RID: 52317
		[ThreadStatic]
		private static bool s_useTenantStoreCache;

		// Token: 0x0400CC5E RID: 52318
		private SPSiteSubscription m_siteSubscription;

		// Token: 0x0400CC5F RID: 52319
		private SPSiteSubscriptionSettings m_siteSubscriptionSettings;

		// Token: 0x0400CC60 RID: 52320
		private string siteSubscriptionSharingSettingsCacheKey;

		// Token: 0x0400CC61 RID: 52321
		private string m_whoCanShareAclsSetting = "";

		// Token: 0x0400CC62 RID: 52322
		private string m_guestSharingGroupAclsSetting;

		// Token: 0x0400CC63 RID: 52323
		private SPAcl<SPShareRights> m_guestSharingGroupAcls;

		// Token: 0x0400CC64 RID: 52324
		private string m_allowSGsAccessToODBSetting;

		// Token: 0x0400CC65 RID: 52325
		private List<string> m_allowSGsAccessToODBList;

		// Token: 0x0400CC66 RID: 52326
		private int anonymousLinkExpirationInDays;

		// Token: 0x0400CC67 RID: 52327
		private string anonymousLinksExpirationModifiedDateStringValue;

		// Token: 0x0400CC68 RID: 52328
		private SharingLinkKind defaultLinkType;

		// Token: 0x0400CC69 RID: 52329
		private SharingLinkKind fileAnonymousLinkPermission;

		// Token: 0x0400CC6A RID: 52330
		private SharingLinkKind folderAnonymousLinkPermission;

		// Token: 0x0400CC6B RID: 52331
		private SPCollaborationTypes collaborationType;

		// Token: 0x0400CC6C RID: 52332
		private bool externalSharingTipsEnabled;

		// Token: 0x0400CC6D RID: 52333
		private string externalSharingHelpLinkUrl;

		// Token: 0x0400CC6E RID: 52334
		private bool preventExternalUsersFromResharing;

		// Token: 0x0400CC6F RID: 52335
		private SharingState odbAccessRequestsSharingState;

		// Token: 0x0400CC70 RID: 52336
		private bool requireAcceptingAccountMatchInvitedAccountEnabled;

		// Token: 0x0400CC71 RID: 52337
		private bool? generateMobileFriendlyUrls;

		// Token: 0x0400CC72 RID: 52338
		private bool ownerNotificationReshare;

		// Token: 0x0400CC73 RID: 52339
		private bool ownerNotificationAccept;

		// Token: 0x0400CC74 RID: 52340
		private bool ownerNotificationAnonymous;

		// Token: 0x0400CC75 RID: 52341
		private bool emailAttestation;

		// Token: 0x0400CC76 RID: 52342
		private TimeSpan emailAttestationReAuthTime;

		// Token: 0x0400CC77 RID: 52343
		private bool emailAuthGuestsDisabled;

		// Token: 0x0400CC78 RID: 52344
		private Role defaultLinkPermission;

		// Token: 0x0400CC79 RID: 52345
		private int? externalUsersLimitPerEmailSharing;

		// Token: 0x0400CC7A RID: 52346
		private int? externalSharingInvitationEmailsTenantOverride;

		// Token: 0x0400CC7B RID: 52347
		private bool m_userAllowedByWhoCanShareSetting;

		// Token: 0x0400CC7C RID: 52348
		private SPAcl<SPShareRights> m_whoCanShareAcls;

		// Token: 0x0400CC7D RID: 52349
		private SharingState m_SharingState;

		// Token: 0x02001EE0 RID: 7904
		// (Invoke) Token: 0x060139BA RID: 80314
		internal delegate bool ValidateSharingSettingsCallback(out SharingSettingValidationResult validationResult);
	}
}
