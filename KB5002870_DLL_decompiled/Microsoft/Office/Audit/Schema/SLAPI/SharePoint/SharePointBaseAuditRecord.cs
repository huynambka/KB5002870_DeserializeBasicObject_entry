using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Threading;
using Cil;
using Cil.Events.Internal.Activity;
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

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

[DataContract]
public abstract class SharePointBaseAuditRecord : AuditRecord
{
	private const string MsoTenantId = "MsoTenantId";

	private const string EmptyUserId = "(empty)";

	private static readonly Guid s_UseEnhancedUserKeyPipeline = new Guid("88D08A9D-059A-43DC-A8D2-4C578BA7E98F");

	private bool userKeyExplicitlyPassedIn;

	private static readonly HashSet<string> SPWellknownLoggingAppPrincipals = new HashSet<string>
	{
		"00000002-0000-0ff1-ce00-000000000000", "00000007-0000-0000-c000-000000000000", "00000006-0000-0ff1-ce00-000000000000", "67e3df25-268a-4324-a550-0de1c7f97287", "00000015-0000-0000-c000-000000000000", "00000007-0000-0ff1-ce00-000000000000", "2d4d3d8e-2be3-4bef-9f87-7875a61c29de", "00000005-0000-0ff1-ce00-000000000000", "80ccca67-54bd-44ab-8625-4b79c4dc7775", "00000003-0000-0000-c000-000000000000",
		"00000004-0000-0ff1-ce00-000000000000", "00000009-0000-0000-c000-000000000000", "fc4979e5-0aa5-429f-b13a-5d1365be5566", "3ab4b783-69c8-4af2-b6b3-7bb6d4bcff21", "9e4a5442-a5c9-4f6f-b03f-5b9fcaaf24b1", "fdcc4bb8-c7a1-469c-87a5-bce687a5fdf9", "fe217466-5583-431c-9531-14ff7268b7b3", "eaf8a961-f56e-47eb-9ffd-936e22a554ef", "cc15fd57-2c6c-4117-a88c-83b1d56b4bbe", "5e3ce6c0-2b1f-4285-8d4b-75ee78787346",
		"166f1b03-5b19-416f-a94b-1d7aa2d247dc", "b97b6bd4-a49f-4a0c-af18-af507d1da76c", "3138fe80-4087-4b04-80a6-8866c738028a", "05a65629-4c1b-48c1-a78b-804c4abdd4af", "dcad865d-9257-4521-ad4d-bae3e137b345", "94c63fef-13a3-47bc-8074-75af8c65887a", "394866fc-eedb-4f01-8536-3ff84b16be2a", "944f0bd1-117b-4b1c-af26-804ed95e767e", "0cd196ee-71bf-4fd6-a57c-b491ffd4fb1e", "0bf30f3b-4a52-48df-9a82-234910c4a086",
		"475226c6-020e-4fb2-8a90-7a972cbfc1d4", "66a88757-258c-4c72-893c-3e8bed4d6899", "ec156f81-f23a-47bd-b16f-9fb2c66420f9", "48af08dc-f6d2-435f-b2a7-069abd99c086", "71a7c376-13e6-4100-968e-92ce98c5d3d2", "3c896ded-22c5-450f-91f6-3d1ef0848f6e", "1dc3210d-facc-40a1-88bc-0aa5df687d30", "09abbdfd-ed23-44ee-a2d9-a627aa1c90f3", "00000003-0000-0ff1-ce00-000000000000"
	};

	[DataMember(EmitDefaultValue = false)]
	public Guid? Site { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ItemType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string EventSource { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SourceName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string UserAgent { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<MachineDomainInfo>")]
	public string MachineDomainInfo { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<MachineId>")]
	public string MachineId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? WebId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? ListItemUniqueId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? CustomUniqueId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? ListId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? CorrelationId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ApplicationId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ApplicationDisplayName { get; set; }

	private void Ctor()
	{
		try
		{
			ItemType = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.ItemType.Invalid.ToString();
			EventSource = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.EventSource.SharePoint.ToString();
			SetOrganizationId();
			SetHttpHeaderData();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6882457u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Exception in SharePointAuditRecord ctor: {0};Operation={1}", ex.Message, base.Operation);
		}
	}

	internal void SetCurrentUserFromCurrentThread()
	{
		bool useAnonymousLoggingInfo = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.LogAnonymousRequest);
		SPSecurity.IdentityLoggingInfo currentIdentityLoggingInfo = SPSecurity.GetCurrentIdentityLoggingInfo(useAnonymousLoggingInfo);
		if (currentIdentityLoggingInfo != null && !string.IsNullOrEmpty(currentIdentityLoggingInfo.Name))
		{
			SetUserProperties(currentIdentityLoggingInfo.Name, currentIdentityLoggingInfo.UserKey);
			if (string.IsNullOrEmpty(currentIdentityLoggingInfo.UserKey))
			{
				ULS.SendTraceTag(17400133u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Failed to get current user key while we found the login name: '{0}'.", currentIdentityLoggingInfo.Name);
			}
		}
	}

	internal static bool TryGetCurrentUser(out string loginName, out string userKey)
	{
		bool result = false;
		loginName = string.Empty;
		userKey = string.Empty;
		try
		{
			if (Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity != null)
			{
				SPSecurity.IdentityLoggingInfo loggingInfoFromIdentity = SPUtility.GetLoggingInfoFromIdentity(Thread.CurrentPrincipal.Identity);
				if (loggingInfoFromIdentity != null && !string.IsNullOrEmpty(loggingInfoFromIdentity.Name))
				{
					result = true;
					loginName = loggingInfoFromIdentity.Name;
					userKey = loggingInfoFromIdentity.UserKey;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17326208u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "TryGetCurrentUser: Exception encountered: '{0}'.", ex.ToString());
		}
		return result;
	}

	internal void SetUserProperties(SPWeb web, bool ignoreSystemAccount = false)
	{
		if (web != null && web.CurrentUser != null)
		{
			if (ignoreSystemAccount && SPSecurity.IsSystemAccountName(web.CurrentUser.LoginName))
			{
				ULS.SendTraceTag(17847651u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SetUserProperties: web.CurrentUser is system account. Ignoring, but thread identity will be set later.");
				return;
			}
			string loginName = web.CurrentUser.LoginName;
			string systemUserKey = web.CurrentUser.SystemUserKey;
			SetUserProperties(loginName, systemUserKey);
		}
	}

	public void SetUserProperties(string encodedLoginName, string encodedUserKey)
	{
		SetApplicationPropertiesIfPresent();
		if (string.IsNullOrEmpty(encodedUserKey))
		{
			ULS.SendTraceTag(18366991u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetUserProperties: EncodedUserKey is null/empty. Skipping.");
			return;
		}
		string userKey = encodedUserKey;
		userKeyExplicitlyPassedIn = true;
		string userName = string.Empty;
		if (!string.IsNullOrEmpty(encodedLoginName))
		{
			userName = ConvertSpLoginToUserId(encodedLoginName);
			if (!userKeyExplicitlyPassedIn)
			{
				ULS.SendTraceTag(17400134u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "SetUserProperties: Did not get an explicit userkey passed in: '{0}'.", encodedLoginName);
				userKey = ConvertSpUserLoginToUserKey(encodedLoginName);
			}
		}
		if (userName != null && userKey != null)
		{
			SPUtility.ModifyTOAAUserInfoForLogging(ref userName, ref userKey);
		}
		base.UserKey = userKey;
		base.UserId = userName;
	}

	public void SetApplicationPropertiesIfPresent()
	{
		try
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPUnifiedAuditIncludeAppInfo))
			{
				return;
			}
			SPAppRequestContext sPAppRequestContext = SPAppRequestContext.PeekCurrent();
			if (sPAppRequestContext == null || string.IsNullOrEmpty(sPAppRequestContext.ClientId) || !(sPAppRequestContext.ClientId != Guid.Empty.ToString()))
			{
				return;
			}
			ApplicationId = sPAppRequestContext.ClientId;
			if (SPWellknownLoggingAppPrincipals.Contains(ApplicationId))
			{
				if (sPAppRequestContext.TenantPermissionsInited && SPServiceContext.Current != null)
				{
					SPAppPrincipalInfo appPrincipalInfo = sPAppRequestContext.GetAppPrincipalInfo(SPServiceContext.Current);
					if (appPrincipalInfo != null && !string.IsNullOrEmpty(appPrincipalInfo.Title))
					{
						ApplicationDisplayName = appPrincipalInfo.Title;
					}
				}
				else
				{
					ULS.SendTraceTag(36475484u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetAppProperties: Trying to log app name, but EnsureTenantPermissions hasn't run for app: {0}; skip logging app info", ApplicationId);
				}
			}
			else
			{
				ULS.SendTraceTag(36475485u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SetAppProperties: app not in SPWellknownLoggingAppPrincipals, not logging app name for App: {0}", ApplicationId);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36475486u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception was thrown while checking appContext or fetching appId/title. Exception: {0}", ex.ToString());
		}
	}

	internal void OverwriteUserProperties(string userName, string userSid, UserType userType, string subscriptionId)
	{
		if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(userSid))
		{
			return;
		}
		base.UserKey = userSid;
		userKeyExplicitlyPassedIn = true;
		base.UserId = userName;
		base.UserType = userType;
		if (!string.IsNullOrEmpty(subscriptionId))
		{
			Guid result = Guid.Empty;
			if (Guid.TryParse(subscriptionId, out result))
			{
				SetOrganizationId(result, useFarmRealmAsDefault: true);
			}
		}
	}

	internal void SetUserProperties(Guid siteSubscriptionId, string encodedLoginName)
	{
		if (Guid.Empty == siteSubscriptionId)
		{
			ULS.SendTraceTag(18366992u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetUserProperties: Invalid site subscription id. Skipping.");
			return;
		}
		if (string.IsNullOrEmpty(encodedLoginName))
		{
			ULS.SendTraceTag(18366993u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetUserProperties: Invalid encodedLoginName. Skipping.");
			return;
		}
		ULS.SendTraceTag(18366994u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "SetUserProperties: Calling using SiteSubscriptionId: '{0}'. LoginName: <name>{1}</name>.", siteSubscriptionId, encodedLoginName);
		try
		{
			base.UserId = ConvertSpLoginToUserId(encodedLoginName);
			using (SPClaimsOperationContextScope.Create(SPClaimsOperationContext.CreateFromSiteSubscriptionId(siteSubscriptionId), null))
			{
				base.UserKey = ConvertSpUserLoginToUserKey(encodedLoginName);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18366995u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetUserProperties: Exception encountered. Will use thread identity instead. Exception: '{0}'.", ex.ToString());
		}
	}

	private void SetHttpHeaderData()
	{
		SPUtility.GetAuditingSpecificHttpHeaderData(fallbackToRUMonitoredScope: true, out var userAgent, out var clientIP);
		UserAgent = userAgent;
		base.ClientIP = clientIP;
	}

	internal void SetOrganizationId(SPWeb web)
	{
		if (!(Guid.Empty != base.OrganizationId))
		{
			if (web == null || web.Site == null || web.Site.SiteSubscription == null || null == web.Site.SiteSubscription.Id || Guid.Empty == web.Site.SiteSubscription.Id.Id)
			{
				ULSTraceLevel level = (SPGlobal.IsSPO ? ULSTraceLevel.Unexpected : ULSTraceLevel.Verbose);
				ULS.SendTraceTag(17400135u, ULSCat.msoulscat_WSS_UnifiedAudit, level, "SetOrganizationId: Could not extract site subscription id from given web: '{0}'.", (web != null) ? web.ID.ToString() : string.Empty);
			}
			else
			{
				SetOrganizationId(web.Site.SiteSubscription.Id.Id);
			}
		}
	}

	internal void SetOrganizationId(Guid siteSubscriptionId)
	{
		SetOrganizationId(siteSubscriptionId, useFarmRealmAsDefault: false);
	}

	internal void SetOrganizationId(Guid siteSubscriptionId, bool useFarmRealmAsDefault)
	{
		if (Guid.Empty != base.OrganizationId)
		{
			return;
		}
		if (Guid.Empty == siteSubscriptionId && !useFarmRealmAsDefault)
		{
			ULSTraceLevel level = (SPGlobal.IsSPO ? ULSTraceLevel.Unexpected : ULSTraceLevel.Verbose);
			ULS.SendTraceTag(17400136u, ULSCat.msoulscat_WSS_UnifiedAudit, level, "SetOrganizationId: Invalid subscription id.");
			return;
		}
		string authenticationRealm = string.Empty;
		if (SPAuthenticationRealmCache.Current.TryGetOrRefreshAuthenticationRealm(siteSubscriptionId, out authenticationRealm) && !string.IsNullOrEmpty(authenticationRealm) && Guid.TryParse(authenticationRealm, out var result) && Guid.Empty != result)
		{
			base.OrganizationId = result;
			return;
		}
		ULS.SendTraceTag(17400137u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetOrganizationId: Failed to get realm for subscriptionId: '{0}'. Realm: '{1}'.", siteSubscriptionId, authenticationRealm);
	}

	private void SetOrganizationId()
	{
		base.OrganizationId = Guid.Empty;
		string authenticationRealm = null;
		if (SPServiceContext.Current != null && !SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(SPServiceContext.Current, out authenticationRealm))
		{
			authenticationRealm = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(SPServiceContext.Current);
		}
		if (string.IsNullOrEmpty(authenticationRealm))
		{
			if (null == SPServiceContext.Current)
			{
				ULS.SendTraceTag(19985239u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SetOrganizationId: Null-valued ServiceContext for getting realm: Operation='{0}'.", base.Operation);
			}
			ULS.SendTraceTag(19985240u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetOrganizationId: NullOrEmpty AuthenticationRealm: Operation='{0}'.", base.Operation);
		}
		if (Guid.TryParse(authenticationRealm, out var result))
		{
			base.OrganizationId = result;
		}
	}

	internal string ConvertSpLoginToUserId(string encodedClaim)
	{
		if (string.IsNullOrEmpty(encodedClaim))
		{
			ULS.SendTraceTag(6902599u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "NullOrEmpty UserLoginName in SharePointAuditRecord: {0}; Operation={1}", encodedClaim, base.Operation);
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
			ULS.SendTraceTag(6882459u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Exception in DecodeClaim: '{0}'; Claim: '{1}'; Operation={2}", ex.Message, encodedClaim, base.Operation);
			return encodedClaim;
		}
	}

	private string ConvertSpUserLoginToUserKey(string spUserLogin)
	{
		try
		{
			if (!SPKillSwitch.IsActivated(s_UseEnhancedUserKeyPipeline, "6/28/2017", "Replacing flight with killswitch.") && SPUtility.IsWindowsNT4StyleAccountName(spUserLogin))
			{
				ULS.SendTraceTag(9192354u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "No user key to get for NT4 style user {0};Operation={1}.", spUserLogin, base.Operation);
				return "(empty)";
			}
			return SPUtility.GetFullUserKeyFromFullName(spUserLogin);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(6882462u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Failed to retrive UserKey from {0};Operation={1}.", spUserLogin, base.Operation);
			return "(empty)";
		}
	}

	internal static void FillInActivityRecord(ActivityEvent activityEvent, SharePointBaseAuditRecord sharePointBaseAuditRecord)
	{
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		if (sharePointBaseAuditRecord == null)
		{
			return;
		}
		BasicActivityRecord serializedData = ((ActivityEvent)activityEvent).SerializedData;
		BaseActivityRecord val = (BaseActivityRecord)(object)((serializedData is BaseActivityRecord) ? serializedData : null);
		if (val != null)
		{
			val.Site = sharePointBaseAuditRecord.Site ?? Guid.Empty;
			val.ItemType = sharePointBaseAuditRecord.ItemType ?? string.Empty;
			val.EventSource = sharePointBaseAuditRecord.EventSource ?? string.Empty;
			val.SourceName = sharePointBaseAuditRecord.SourceName ?? string.Empty;
			val.UserAgent = sharePointBaseAuditRecord.UserAgent ?? string.Empty;
			val.MachineDomainInfo = sharePointBaseAuditRecord.MachineDomainInfo ?? string.Empty;
			val.MachineId = sharePointBaseAuditRecord.MachineId ?? string.Empty;
			val.WebId = sharePointBaseAuditRecord.WebId ?? Guid.Empty;
			val.ListItemUniqueId = sharePointBaseAuditRecord.ListItemUniqueId ?? Guid.Empty;
			val.ListId = sharePointBaseAuditRecord.ListId ?? Guid.Empty;
			val.ApplicationId = sharePointBaseAuditRecord.ApplicationId ?? string.Empty;
			val.ApplicationDisplayName = sharePointBaseAuditRecord.ApplicationDisplayName ?? string.Empty;
			val.CustomUniqueId = sharePointBaseAuditRecord.CustomUniqueId ?? false;
			val.UiVersion = string.Empty;
			activityEvent.NormalizedUserAgent = NullableEnum.op_Implicit((Enum)(object)ActivityEventHelper.GetNormalizedUserAgent(val.UserAgent));
			if (!SPKillSwitch.IsActivated(SPAuditLog.CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch, "2017/12/21", "CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch"))
			{
				val.CorrelationId = sharePointBaseAuditRecord.CorrelationId ?? Guid.Empty;
				activityEvent.CorrelationId = val.CorrelationId;
			}
		}
	}

	protected SharePointBaseAuditRecord()
	{
		base.Workload = WorkloadType.SharePoint.ToString();
		Ctor();
	}

	public override void Initialize()
	{
		base.Initialize();
	}

	public override void Validate()
	{
		base.Validate();
		if (!Enum.TryParse<SharePointAuditOperation>(base.Operation, ignoreCase: false, out var _))
		{
			throw new InvalidAuditOperationException(base.RecordType, base.Operation);
		}
	}
}
