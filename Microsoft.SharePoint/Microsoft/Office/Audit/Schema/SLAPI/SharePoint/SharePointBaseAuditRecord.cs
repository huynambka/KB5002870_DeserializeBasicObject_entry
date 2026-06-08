using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Threading;
using Cil.Events.SharepointOnline.Activity;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Instrumentation.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x02000299 RID: 665
	[DataContract]
	public abstract class SharePointBaseAuditRecord : AuditRecord
	{
		// Token: 0x060020B9 RID: 8377 RVA: 0x001D7688 File Offset: 0x001D5888
		private void Ctor()
		{
			try
			{
				this.ItemType = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.ItemType.Invalid.ToString();
				this.EventSource = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.EventSource.SharePoint.ToString();
				this.SetOrganizationId();
				this.SetHttpHeaderData();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6882457U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Exception in SharePointAuditRecord ctor: {0};Operation={1}", new object[] { ex.Message, base.Operation });
			}
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x001D7708 File Offset: 0x001D5908
		internal void SetCurrentUserFromCurrentThread()
		{
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.LogAnonymousRequest);
			SPSecurity.IdentityLoggingInfo currentIdentityLoggingInfo = SPSecurity.GetCurrentIdentityLoggingInfo(flag);
			if (currentIdentityLoggingInfo != null && !string.IsNullOrEmpty(currentIdentityLoggingInfo.Name))
			{
				this.SetUserProperties(currentIdentityLoggingInfo.Name, currentIdentityLoggingInfo.UserKey);
				if (string.IsNullOrEmpty(currentIdentityLoggingInfo.UserKey))
				{
					ULS.SendTraceTag(17400133U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Failed to get current user key while we found the login name: '{0}'.", new object[] { currentIdentityLoggingInfo.Name });
				}
			}
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x001D7780 File Offset: 0x001D5980
		internal static bool TryGetCurrentUser(out string loginName, out string userKey)
		{
			bool flag = false;
			loginName = string.Empty;
			userKey = string.Empty;
			try
			{
				if (Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity != null)
				{
					SPSecurity.IdentityLoggingInfo loggingInfoFromIdentity = SPUtility.GetLoggingInfoFromIdentity(Thread.CurrentPrincipal.Identity);
					if (loggingInfoFromIdentity != null && !string.IsNullOrEmpty(loggingInfoFromIdentity.Name))
					{
						flag = true;
						loginName = loggingInfoFromIdentity.Name;
						userKey = loggingInfoFromIdentity.UserKey;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17326208U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "TryGetCurrentUser: Exception encountered: '{0}'.", new object[] { ex.ToString() });
			}
			return flag;
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x001D7820 File Offset: 0x001D5A20
		internal void SetUserProperties(SPWeb web, bool ignoreSystemAccount = false)
		{
			if (web == null || web.CurrentUser == null)
			{
				return;
			}
			if (ignoreSystemAccount && SPSecurity.IsSystemAccountName(web.CurrentUser.LoginName))
			{
				ULS.SendTraceTag(17847651U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SetUserProperties: web.CurrentUser is system account. Ignoring, but thread identity will be set later.");
				return;
			}
			string loginName = web.CurrentUser.LoginName;
			string systemUserKey = web.CurrentUser.SystemUserKey;
			this.SetUserProperties(loginName, systemUserKey);
		}

		// Token: 0x060020BD RID: 8381 RVA: 0x001D7888 File Offset: 0x001D5A88
		public void SetUserProperties(string encodedLoginName, string encodedUserKey)
		{
			this.SetApplicationPropertiesIfPresent();
			if (string.IsNullOrEmpty(encodedUserKey))
			{
				ULS.SendTraceTag(18366991U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetUserProperties: EncodedUserKey is null/empty. Skipping.");
				return;
			}
			string text = encodedUserKey;
			this.userKeyExplicitlyPassedIn = true;
			string text2 = string.Empty;
			if (!string.IsNullOrEmpty(encodedLoginName))
			{
				text2 = this.ConvertSpLoginToUserId(encodedLoginName);
				if (!this.userKeyExplicitlyPassedIn)
				{
					ULS.SendTraceTag(17400134U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "SetUserProperties: Did not get an explicit userkey passed in: '{0}'.", new object[] { encodedLoginName });
					text = this.ConvertSpUserLoginToUserKey(encodedLoginName);
				}
			}
			if (text2 != null && text != null)
			{
				SPUtility.ModifyTOAAUserInfoForLogging(ref text2, ref text);
			}
			base.UserKey = text;
			base.UserId = text2;
		}

		// Token: 0x060020BE RID: 8382 RVA: 0x001D7928 File Offset: 0x001D5B28
		public void SetApplicationPropertiesIfPresent()
		{
			try
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPUnifiedAuditIncludeAppInfo))
				{
					SPAppRequestContext spappRequestContext = SPAppRequestContext.PeekCurrent();
					if (spappRequestContext != null && !string.IsNullOrEmpty(spappRequestContext.ClientId) && spappRequestContext.ClientId != Guid.Empty.ToString())
					{
						this.ApplicationId = spappRequestContext.ClientId;
						if (SharePointBaseAuditRecord.SPWellknownLoggingAppPrincipals.Contains(this.ApplicationId))
						{
							if (spappRequestContext.TenantPermissionsInited && SPServiceContext.Current != null)
							{
								SPAppPrincipalInfo appPrincipalInfo = spappRequestContext.GetAppPrincipalInfo(SPServiceContext.Current);
								if (appPrincipalInfo != null && !string.IsNullOrEmpty(appPrincipalInfo.Title))
								{
									this.ApplicationDisplayName = appPrincipalInfo.Title;
								}
							}
							else
							{
								ULS.SendTraceTag(36475484U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetAppProperties: Trying to log app name, but EnsureTenantPermissions hasn't run for app: {0}; skip logging app info", new object[] { this.ApplicationId });
							}
						}
						else
						{
							ULS.SendTraceTag(36475485U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SetAppProperties: app not in SPWellknownLoggingAppPrincipals, not logging app name for App: {0}", new object[] { this.ApplicationId });
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36475486U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception was thrown while checking appContext or fetching appId/title. Exception: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x060020BF RID: 8383 RVA: 0x001D7A84 File Offset: 0x001D5C84
		internal void OverwriteUserProperties(string userName, string userSid, UserType userType, string subscriptionId)
		{
			if (!string.IsNullOrEmpty(userName) && !string.IsNullOrEmpty(userSid))
			{
				base.UserKey = userSid;
				this.userKeyExplicitlyPassedIn = true;
				base.UserId = userName;
				base.UserType = userType;
				if (!string.IsNullOrEmpty(subscriptionId))
				{
					Guid empty = Guid.Empty;
					if (Guid.TryParse(subscriptionId, out empty))
					{
						this.SetOrganizationId(empty, true);
					}
				}
			}
		}

		// Token: 0x060020C0 RID: 8384 RVA: 0x001D7AE0 File Offset: 0x001D5CE0
		internal void SetUserProperties(Guid siteSubscriptionId, string encodedLoginName)
		{
			if (Guid.Empty == siteSubscriptionId)
			{
				ULS.SendTraceTag(18366992U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetUserProperties: Invalid site subscription id. Skipping.");
				return;
			}
			if (string.IsNullOrEmpty(encodedLoginName))
			{
				ULS.SendTraceTag(18366993U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetUserProperties: Invalid encodedLoginName. Skipping.");
				return;
			}
			ULS.SendTraceTag(18366994U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "SetUserProperties: Calling using SiteSubscriptionId: '{0}'. LoginName: <name>{1}</name>.", new object[] { siteSubscriptionId, encodedLoginName });
			try
			{
				base.UserId = this.ConvertSpLoginToUserId(encodedLoginName);
				using (SPClaimsOperationContextScope.Create(SPClaimsOperationContext.CreateFromSiteSubscriptionId(siteSubscriptionId), null))
				{
					base.UserKey = this.ConvertSpUserLoginToUserKey(encodedLoginName);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18366995U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetUserProperties: Exception encountered. Will use thread identity instead. Exception: '{0}'.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x060020C1 RID: 8385 RVA: 0x001D7BE4 File Offset: 0x001D5DE4
		private void SetHttpHeaderData()
		{
			string text;
			string text2;
			SPUtility.GetAuditingSpecificHttpHeaderData(true, out text, out text2);
			this.UserAgent = text;
			base.ClientIP = text2;
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x001D7C0C File Offset: 0x001D5E0C
		internal void SetOrganizationId(SPWeb web)
		{
			if (Guid.Empty != base.OrganizationId)
			{
				return;
			}
			if (web == null || web.Site == null || web.Site.SiteSubscription == null || null == web.Site.SiteSubscription.Id || Guid.Empty == web.Site.SiteSubscription.Id.Id)
			{
				ULSTraceLevel ulstraceLevel = (SPGlobal.IsSPO ? ULSTraceLevel.Unexpected : ULSTraceLevel.Verbose);
				ULS.SendTraceTag(17400135U, ULSCat.msoulscat_WSS_UnifiedAudit, ulstraceLevel, "SetOrganizationId: Could not extract site subscription id from given web: '{0}'.", new object[] { (web != null) ? web.ID.ToString() : string.Empty });
				return;
			}
			this.SetOrganizationId(web.Site.SiteSubscription.Id.Id);
		}

		// Token: 0x060020C3 RID: 8387 RVA: 0x001D7CE5 File Offset: 0x001D5EE5
		internal void SetOrganizationId(Guid siteSubscriptionId)
		{
			this.SetOrganizationId(siteSubscriptionId, false);
		}

		// Token: 0x060020C4 RID: 8388 RVA: 0x001D7CF0 File Offset: 0x001D5EF0
		internal void SetOrganizationId(Guid siteSubscriptionId, bool useFarmRealmAsDefault)
		{
			if (Guid.Empty != base.OrganizationId)
			{
				return;
			}
			if (Guid.Empty == siteSubscriptionId && !useFarmRealmAsDefault)
			{
				ULSTraceLevel ulstraceLevel = (SPGlobal.IsSPO ? ULSTraceLevel.Unexpected : ULSTraceLevel.Verbose);
				ULS.SendTraceTag(17400136U, ULSCat.msoulscat_WSS_UnifiedAudit, ulstraceLevel, "SetOrganizationId: Invalid subscription id.");
				return;
			}
			string empty = string.Empty;
			Guid guid;
			if (SPAuthenticationRealmCache.Current.TryGetOrRefreshAuthenticationRealm(siteSubscriptionId, out empty) && !string.IsNullOrEmpty(empty) && Guid.TryParse(empty, out guid) && Guid.Empty != guid)
			{
				base.OrganizationId = guid;
				return;
			}
			ULS.SendTraceTag(17400137U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetOrganizationId: Failed to get realm for subscriptionId: '{0}'. Realm: '{1}'.", new object[] { siteSubscriptionId, empty });
		}

		// Token: 0x060020C5 RID: 8389 RVA: 0x001D7DAC File Offset: 0x001D5FAC
		private void SetOrganizationId()
		{
			base.OrganizationId = Guid.Empty;
			string text = null;
			if (SPServiceContext.Current != null && !SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(SPServiceContext.Current, out text))
			{
				text = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(SPServiceContext.Current);
			}
			if (string.IsNullOrEmpty(text))
			{
				if (null == SPServiceContext.Current)
				{
					ULS.SendTraceTag(19985239U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SetOrganizationId: Null-valued ServiceContext for getting realm: Operation='{0}'.", new object[] { base.Operation });
				}
				ULS.SendTraceTag(19985240U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetOrganizationId: NullOrEmpty AuthenticationRealm: Operation='{0}'.", new object[] { base.Operation });
			}
			Guid guid;
			if (Guid.TryParse(text, out guid))
			{
				base.OrganizationId = guid;
			}
		}

		// Token: 0x060020C6 RID: 8390 RVA: 0x001D7E6C File Offset: 0x001D606C
		internal string ConvertSpLoginToUserId(string encodedClaim)
		{
			if (string.IsNullOrEmpty(encodedClaim))
			{
				ULS.SendTraceTag(6902599U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "NullOrEmpty UserLoginName in SharePointAuditRecord: {0}; Operation={1}", new object[] { encodedClaim, base.Operation });
				return null;
			}
			if (SPUtility.IsWindowsAuthenticationModeLoginName(encodedClaim))
			{
				return encodedClaim;
			}
			try
			{
				return SPClaimEncodingManager.DecodeClaim(encodedClaim).Value;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6882459U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Exception in DecodeClaim: '{0}'; Claim: '{1}'; Operation={2}", new object[] { ex.Message, encodedClaim, base.Operation });
			}
			return encodedClaim;
		}

		// Token: 0x060020C7 RID: 8391 RVA: 0x001D7F10 File Offset: 0x001D6110
		private string ConvertSpUserLoginToUserKey(string spUserLogin)
		{
			string text;
			try
			{
				if (!SPKillSwitch.IsActivated(SharePointBaseAuditRecord.s_UseEnhancedUserKeyPipeline, "6/28/2017", "Replacing flight with killswitch.") && SPUtility.IsWindowsNT4StyleAccountName(spUserLogin))
				{
					ULS.SendTraceTag(9192354U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "No user key to get for NT4 style user {0};Operation={1}.", new object[] { spUserLogin, base.Operation });
					text = "(empty)";
				}
				else
				{
					text = SPUtility.GetFullUserKeyFromFullName(spUserLogin);
				}
			}
			catch (Exception)
			{
				ULS.SendTraceTag(6882462U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Failed to retrive UserKey from {0};Operation={1}.", new object[] { spUserLogin, base.Operation });
				text = "(empty)";
			}
			return text;
		}

		// Token: 0x060020C8 RID: 8392 RVA: 0x001D7FBC File Offset: 0x001D61BC
		internal static void FillInActivityRecord(ActivityEvent activityEvent, SharePointBaseAuditRecord sharePointBaseAuditRecord)
		{
			if (sharePointBaseAuditRecord == null)
			{
				return;
			}
			BaseActivityRecord baseActivityRecord = activityEvent.SerializedData as BaseActivityRecord;
			if (baseActivityRecord == null)
			{
				return;
			}
			baseActivityRecord.Site = sharePointBaseAuditRecord.Site ?? Guid.Empty;
			baseActivityRecord.ItemType = sharePointBaseAuditRecord.ItemType ?? string.Empty;
			baseActivityRecord.EventSource = sharePointBaseAuditRecord.EventSource ?? string.Empty;
			baseActivityRecord.SourceName = sharePointBaseAuditRecord.SourceName ?? string.Empty;
			baseActivityRecord.UserAgent = sharePointBaseAuditRecord.UserAgent ?? string.Empty;
			baseActivityRecord.MachineDomainInfo = sharePointBaseAuditRecord.MachineDomainInfo ?? string.Empty;
			baseActivityRecord.MachineId = sharePointBaseAuditRecord.MachineId ?? string.Empty;
			baseActivityRecord.WebId = sharePointBaseAuditRecord.WebId ?? Guid.Empty;
			baseActivityRecord.ListItemUniqueId = sharePointBaseAuditRecord.ListItemUniqueId ?? Guid.Empty;
			baseActivityRecord.ListId = sharePointBaseAuditRecord.ListId ?? Guid.Empty;
			baseActivityRecord.ApplicationId = sharePointBaseAuditRecord.ApplicationId ?? string.Empty;
			baseActivityRecord.ApplicationDisplayName = sharePointBaseAuditRecord.ApplicationDisplayName ?? string.Empty;
			baseActivityRecord.CustomUniqueId = sharePointBaseAuditRecord.CustomUniqueId ?? false;
			baseActivityRecord.UiVersion = string.Empty;
			activityEvent.NormalizedUserAgent = ActivityEventHelper.GetNormalizedUserAgent(baseActivityRecord.UserAgent);
			if (!SPKillSwitch.IsActivated(SPAuditLog.CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch, "2017/12/21", "CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch"))
			{
				baseActivityRecord.CorrelationId = sharePointBaseAuditRecord.CorrelationId ?? Guid.Empty;
				activityEvent.CorrelationId = baseActivityRecord.CorrelationId;
			}
		}

		// Token: 0x060020C9 RID: 8393 RVA: 0x001D81A4 File Offset: 0x001D63A4
		protected SharePointBaseAuditRecord()
		{
			base.Workload = WorkloadType.SharePoint.ToString();
			this.Ctor();
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x060020CA RID: 8394 RVA: 0x001D81C3 File Offset: 0x001D63C3
		// (set) Token: 0x060020CB RID: 8395 RVA: 0x001D81CB File Offset: 0x001D63CB
		[DataMember(EmitDefaultValue = false)]
		public Guid? Site { get; set; }

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x060020CC RID: 8396 RVA: 0x001D81D4 File Offset: 0x001D63D4
		// (set) Token: 0x060020CD RID: 8397 RVA: 0x001D81DC File Offset: 0x001D63DC
		[DataMember(EmitDefaultValue = false)]
		public string ItemType { get; set; }

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x060020CE RID: 8398 RVA: 0x001D81E5 File Offset: 0x001D63E5
		// (set) Token: 0x060020CF RID: 8399 RVA: 0x001D81ED File Offset: 0x001D63ED
		[DataMember(EmitDefaultValue = false)]
		public string EventSource { get; set; }

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x060020D0 RID: 8400 RVA: 0x001D81F6 File Offset: 0x001D63F6
		// (set) Token: 0x060020D1 RID: 8401 RVA: 0x001D81FE File Offset: 0x001D63FE
		[DataMember(EmitDefaultValue = false)]
		public string SourceName { get; set; }

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x060020D2 RID: 8402 RVA: 0x001D8207 File Offset: 0x001D6407
		// (set) Token: 0x060020D3 RID: 8403 RVA: 0x001D820F File Offset: 0x001D640F
		[DataMember(EmitDefaultValue = false)]
		public string UserAgent { get; set; }

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x060020D4 RID: 8404 RVA: 0x001D8218 File Offset: 0x001D6418
		// (set) Token: 0x060020D5 RID: 8405 RVA: 0x001D8220 File Offset: 0x001D6420
		[DataMember(EmitDefaultValue = false, Name = "<MachineDomainInfo>")]
		public string MachineDomainInfo { get; set; }

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x060020D6 RID: 8406 RVA: 0x001D8229 File Offset: 0x001D6429
		// (set) Token: 0x060020D7 RID: 8407 RVA: 0x001D8231 File Offset: 0x001D6431
		[DataMember(EmitDefaultValue = false, Name = "<MachineId>")]
		public string MachineId { get; set; }

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x060020D8 RID: 8408 RVA: 0x001D823A File Offset: 0x001D643A
		// (set) Token: 0x060020D9 RID: 8409 RVA: 0x001D8242 File Offset: 0x001D6442
		[DataMember(EmitDefaultValue = false)]
		public Guid? WebId { get; set; }

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x060020DA RID: 8410 RVA: 0x001D824B File Offset: 0x001D644B
		// (set) Token: 0x060020DB RID: 8411 RVA: 0x001D8253 File Offset: 0x001D6453
		[DataMember(EmitDefaultValue = false)]
		public Guid? ListItemUniqueId { get; set; }

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x060020DC RID: 8412 RVA: 0x001D825C File Offset: 0x001D645C
		// (set) Token: 0x060020DD RID: 8413 RVA: 0x001D8264 File Offset: 0x001D6464
		[DataMember(EmitDefaultValue = false)]
		public bool? CustomUniqueId { get; set; }

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x060020DE RID: 8414 RVA: 0x001D826D File Offset: 0x001D646D
		// (set) Token: 0x060020DF RID: 8415 RVA: 0x001D8275 File Offset: 0x001D6475
		[DataMember(EmitDefaultValue = false)]
		public Guid? ListId { get; set; }

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x060020E0 RID: 8416 RVA: 0x001D827E File Offset: 0x001D647E
		// (set) Token: 0x060020E1 RID: 8417 RVA: 0x001D8286 File Offset: 0x001D6486
		[DataMember(EmitDefaultValue = false)]
		public Guid? CorrelationId { get; set; }

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x060020E2 RID: 8418 RVA: 0x001D828F File Offset: 0x001D648F
		// (set) Token: 0x060020E3 RID: 8419 RVA: 0x001D8297 File Offset: 0x001D6497
		[DataMember(EmitDefaultValue = false)]
		public string ApplicationId { get; set; }

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x060020E4 RID: 8420 RVA: 0x001D82A0 File Offset: 0x001D64A0
		// (set) Token: 0x060020E5 RID: 8421 RVA: 0x001D82A8 File Offset: 0x001D64A8
		[DataMember(EmitDefaultValue = false)]
		public string ApplicationDisplayName { get; set; }

		// Token: 0x060020E6 RID: 8422 RVA: 0x001D82B1 File Offset: 0x001D64B1
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060020E7 RID: 8423 RVA: 0x001D82BC File Offset: 0x001D64BC
		public override void Validate()
		{
			base.Validate();
			SharePointAuditOperation sharePointAuditOperation;
			if (!Enum.TryParse<SharePointAuditOperation>(base.Operation, false, out sharePointAuditOperation))
			{
				throw new InvalidAuditOperationException(base.RecordType, base.Operation);
			}
		}

		// Token: 0x0400167C RID: 5756
		private const string MsoTenantId = "MsoTenantId";

		// Token: 0x0400167D RID: 5757
		private const string EmptyUserId = "(empty)";

		// Token: 0x0400167E RID: 5758
		private static readonly Guid s_UseEnhancedUserKeyPipeline = new Guid("88D08A9D-059A-43DC-A8D2-4C578BA7E98F");

		// Token: 0x0400167F RID: 5759
		private bool userKeyExplicitlyPassedIn;

		// Token: 0x04001680 RID: 5760
		private static readonly HashSet<string> SPWellknownLoggingAppPrincipals = new HashSet<string>
		{
			"00000002-0000-0ff1-ce00-000000000000", "00000007-0000-0000-c000-000000000000", "00000006-0000-0ff1-ce00-000000000000", "67e3df25-268a-4324-a550-0de1c7f97287", "00000015-0000-0000-c000-000000000000", "00000007-0000-0ff1-ce00-000000000000", "2d4d3d8e-2be3-4bef-9f87-7875a61c29de", "00000005-0000-0ff1-ce00-000000000000", "80ccca67-54bd-44ab-8625-4b79c4dc7775", "00000003-0000-0000-c000-000000000000",
			"00000004-0000-0ff1-ce00-000000000000", "00000009-0000-0000-c000-000000000000", "fc4979e5-0aa5-429f-b13a-5d1365be5566", "3ab4b783-69c8-4af2-b6b3-7bb6d4bcff21", "9e4a5442-a5c9-4f6f-b03f-5b9fcaaf24b1", "fdcc4bb8-c7a1-469c-87a5-bce687a5fdf9", "fe217466-5583-431c-9531-14ff7268b7b3", "eaf8a961-f56e-47eb-9ffd-936e22a554ef", "cc15fd57-2c6c-4117-a88c-83b1d56b4bbe", "5e3ce6c0-2b1f-4285-8d4b-75ee78787346",
			"166f1b03-5b19-416f-a94b-1d7aa2d247dc", "b97b6bd4-a49f-4a0c-af18-af507d1da76c", "3138fe80-4087-4b04-80a6-8866c738028a", "05a65629-4c1b-48c1-a78b-804c4abdd4af", "dcad865d-9257-4521-ad4d-bae3e137b345", "94c63fef-13a3-47bc-8074-75af8c65887a", "394866fc-eedb-4f01-8536-3ff84b16be2a", "944f0bd1-117b-4b1c-af26-804ed95e767e", "0cd196ee-71bf-4fd6-a57c-b491ffd4fb1e", "0bf30f3b-4a52-48df-9a82-234910c4a086",
			"475226c6-020e-4fb2-8a90-7a972cbfc1d4", "66a88757-258c-4c72-893c-3e8bed4d6899", "ec156f81-f23a-47bd-b16f-9fb2c66420f9", "48af08dc-f6d2-435f-b2a7-069abd99c086", "71a7c376-13e6-4100-968e-92ce98c5d3d2", "3c896ded-22c5-450f-91f6-3d1ef0848f6e", "1dc3210d-facc-40a1-88bc-0aa5df687d30", "09abbdfd-ed23-44ee-a2d9-a627aa1c90f3", "00000003-0000-0ff1-ce00-000000000000"
		};
	}
}
