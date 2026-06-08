using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003456 RID: 13398
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class SyncContext : IDisposable
	{
		// Token: 0x1700A105 RID: 41221
		// (get) Token: 0x0601F3D2 RID: 127954 RVA: 0x00ABF230 File Offset: 0x00ABD430
		// (set) Token: 0x0601F3D3 RID: 127955 RVA: 0x00ABF238 File Offset: 0x00ABD438
		public string CurrentUserLoginName { get; set; }

		// Token: 0x1700A106 RID: 41222
		// (get) Token: 0x0601F3D4 RID: 127956 RVA: 0x00ABF241 File Offset: 0x00ABD441
		// (set) Token: 0x0601F3D5 RID: 127957 RVA: 0x00ABF249 File Offset: 0x00ABD449
		public int WebTemplateId { get; set; }

		// Token: 0x1700A107 RID: 41223
		// (get) Token: 0x0601F3D6 RID: 127958 RVA: 0x00ABF252 File Offset: 0x00ABD452
		// (set) Token: 0x0601F3D7 RID: 127959 RVA: 0x00ABF25A File Offset: 0x00ABD45A
		public int ListTemplateId { get; set; }

		// Token: 0x1700A108 RID: 41224
		// (get) Token: 0x0601F3D8 RID: 127960 RVA: 0x00ABF263 File Offset: 0x00ABD463
		public SPList List
		{
			get
			{
				return this.m_list;
			}
		}

		// Token: 0x1700A109 RID: 41225
		// (get) Token: 0x0601F3D9 RID: 127961 RVA: 0x00ABF26B File Offset: 0x00ABD46B
		public SyncRequestContext SyncRequestContext
		{
			get
			{
				return this.m_syncRequestContext;
			}
		}

		// Token: 0x1700A10A RID: 41226
		// (get) Token: 0x0601F3DA RID: 127962 RVA: 0x00ABF273 File Offset: 0x00ABD473
		// (set) Token: 0x0601F3DB RID: 127963 RVA: 0x00ABF2A9 File Offset: 0x00ABD4A9
		public SyncPolicySettings PolicySettings
		{
			get
			{
				if (this.m_syncPolicySettings == null)
				{
					this.m_syncPolicySettings = this.m_context.Web.Site.WebApplication.SyncPolicySettings;
				}
				return this.m_syncPolicySettings;
			}
			set
			{
				this.m_syncPolicySettings = value;
			}
		}

		// Token: 0x1700A10B RID: 41227
		// (get) Token: 0x0601F3DC RID: 127964 RVA: 0x00ABF2B2 File Offset: 0x00ABD4B2
		public SPSyncClientThrottlingSettings SyncClientThrottlingSettings
		{
			get
			{
				if (this.m_syncClientThrottlingSettings == null)
				{
					this.m_syncClientThrottlingSettings = this.m_context.Web.Site.WebApplication.SyncClientThrottlingSettings;
				}
				return this.m_syncClientThrottlingSettings;
			}
		}

		// Token: 0x1700A10C RID: 41228
		// (get) Token: 0x0601F3DD RID: 127965 RVA: 0x00ABF2E8 File Offset: 0x00ABD4E8
		public HealthScoreThrottingState CurrentThrottlingState
		{
			get
			{
				if (this.m_currentThrottlingState == HealthScoreThrottingState.None)
				{
					SPWebApplication webApplication = this.m_context.Web.Site.WebApplication;
					this.m_currentThrottlingState = webApplication.SyncClientThrottlingSettings.GetThrottingState(webApplication);
				}
				return this.m_currentThrottlingState;
			}
		}

		// Token: 0x0601F3DE RID: 127966 RVA: 0x00ABF32C File Offset: 0x00ABD52C
		public SyncContext(string scope, SPContext context, SyncRequestContext syncRequestContext = null, RequestType requestType = RequestType.None)
		{
			Killswitch.Global.Test();
			if (scope == null)
			{
				throw new SyncArgumentNullException("scope");
			}
			if (context == null)
			{
				throw new SyncArgumentNullException("context");
			}
			this.m_context = context;
			this.m_syncRequestContext = syncRequestContext;
			this.m_requestType = requestType;
			if (!Guid.TryParse(scope, out this.m_listId))
			{
				ULS.SendTraceTag(3762081U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Invalid scope id format ('{0}')", new object[] { scope });
				throw new SyncArgumentOutOfRangeException("scope");
			}
		}

		// Token: 0x0601F3DF RID: 127967 RVA: 0x00ABF3B8 File Offset: 0x00ABD5B8
		private void EnsureInitialized()
		{
			if (this.m_isInitialized)
			{
				return;
			}
			using (new SPMonitoredScope("SyncContext.EnsureInitialized"))
			{
				this.m_web = this.m_context.Web;
				if (this.m_web.CurrentUser != null)
				{
					this.CurrentUserLoginName = this.m_web.CurrentUser.LoginName;
				}
				if (SyncContext.DisableOfficeMain3414335Fix)
				{
					this.m_list = this.m_web.Lists.GetListById(this.m_listId, false);
				}
				else
				{
					int? num = null;
					try
					{
						num = SyncUtils.GetErrorHandlingHint();
						SyncUtils.SetErrorHandlingHint(2);
						this.m_list = this.m_web.Lists.GetListById(this.m_listId, true);
					}
					catch (SPException ex)
					{
						if (ex.ErrorCode == -2130575324)
						{
							throw new ServiceUnavailableException();
						}
						if (ex.ErrorCode != -2130575322)
						{
							throw;
						}
					}
					finally
					{
						if (num != null)
						{
							SyncUtils.SetErrorHandlingHint(num.Value);
						}
					}
				}
				if (this.m_list == null)
				{
					throw new ScopeDoesNotExistException();
				}
				if (SPBaseType.DocumentLibrary != this.m_list.BaseType)
				{
					throw new SyncResourceNotFoundException("SyncContext.EnsureInitialized: not a document library.");
				}
				this.ListTemplateId = (int)this.m_list.BaseTemplate;
				this.WebTemplateId = this.m_web.WebTemplateId;
				if (this.m_syncRequestContext != null)
				{
					this.m_syncRequestContext.List = this.m_list;
				}
				this.m_isInitialized = true;
			}
		}

		// Token: 0x1700A10D RID: 41229
		// (get) Token: 0x0601F3E0 RID: 127968 RVA: 0x00ABF564 File Offset: 0x00ABD764
		private static bool DisableOfficeMain3414335Fix
		{
			get
			{
				return SPKillSwitch.IsActivated(SyncContext.s_DisableOfficeMain3414335Fix, "03/07/2018", "DisableOfficeMain3414335Fix");
			}
		}

		// Token: 0x0601F3E1 RID: 127969 RVA: 0x00ABF57C File Offset: 0x00ABD77C
		public void Validate()
		{
			try
			{
				this.EnsureInitialized();
			}
			catch (SyncResourceNotFoundException ex)
			{
				throw new SyncBadRequestException("Invalid sync scope.", ex);
			}
			if (this.m_requestType == RequestType.Policy || ((this.m_requestType == RequestType.SubscriptionGet || this.m_requestType == RequestType.SubscriptionPost || this.m_requestType == RequestType.SubscriptionDelete) && !SyncContext.DisableOfficeMain3382233Fix))
			{
				return;
			}
			bool? flag = new bool?(this.m_syncRequestContext != null && this.m_syncRequestContext.UserAgentType == SyncUserAgentType.SkyDriveSyncMacOS);
			if (HttpContext.Current != null && SPUtility.ShouldRestrictUnmanagedSyncClient(HttpContext.Current.Request, this.m_web, flag))
			{
				string text = "SyncContext.Validate: Sync on web with UntrustedSyncClient set is not supported";
				ULS.SendTraceTag(7153687U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, text);
				int num = (SyncUtils.IsMacBetaClient(this.m_syncRequestContext.UserAgentVersion, this.m_syncRequestContext.UserAgentType) ? 3030 : 3031);
				throw new SyncNotConfiguredException(num, text);
			}
			if (this.m_syncRequestContext != null)
			{
				SyncRestrictions syncRestrictions = SyncRestrictions.GetSyncRestrictions(this.m_list, this.m_syncRequestContext.ClientInfo, SyncRestrictedFeatureCheckType.RealTime, true);
				if (syncRestrictions.Exception != null)
				{
					throw syncRestrictions.Exception;
				}
				this.m_syncRequestContext.SyncRestrictions = syncRestrictions;
			}
		}

		// Token: 0x1700A10E RID: 41230
		// (get) Token: 0x0601F3E2 RID: 127970 RVA: 0x00ABF6A8 File Offset: 0x00ABD8A8
		private static bool DisableOfficeMain3382233Fix
		{
			get
			{
				return SPKillSwitch.IsActivated(SyncContext.s_DisableOfficeMain3382233Fix, "10/05/2017", "DisableOfficeMain3382233Fix");
			}
		}

		// Token: 0x0601F3E3 RID: 127971 RVA: 0x00ABF6BE File Offset: 0x00ABD8BE
		public string GetCurrentUser()
		{
			return this.CurrentUserLoginName;
		}

		// Token: 0x0601F3E4 RID: 127972 RVA: 0x00ABF6C8 File Offset: 0x00ABD8C8
		public SyncPolicy GetPolicy()
		{
			this.EnsureInitialized();
			SyncPolicy syncPolicy;
			using (new SPMonitoredScope("GetPolicy"))
			{
				syncPolicy = new SyncPolicy(this);
			}
			return syncPolicy;
		}

		// Token: 0x0601F3E5 RID: 127973 RVA: 0x00ABF70C File Offset: 0x00ABD90C
		public SPSite GetSite()
		{
			this.EnsureInitialized();
			SPSite site;
			using (new SPMonitoredScope("GetSite"))
			{
				site = this.m_web.Site;
			}
			return site;
		}

		// Token: 0x0601F3E6 RID: 127974 RVA: 0x00ABF754 File Offset: 0x00ABD954
		public SiteQuota GetSiteQuota()
		{
			this.EnsureInitialized();
			SiteQuota siteQuota2;
			using (new SPMonitoredScope("GetSiteQuota"))
			{
				SiteQuota siteQuota = QuotaStateReader.GetSiteQuota(this.m_web.Site);
				siteQuota2 = siteQuota;
			}
			return siteQuota2;
		}

		// Token: 0x1700A10F RID: 41231
		// (get) Token: 0x0601F3E7 RID: 127975 RVA: 0x00ABF7A4 File Offset: 0x00ABD9A4
		private bool IsDBRollbackDetectionDisabled
		{
			get
			{
				return !this.m_web.Site.ContentDatabase.SupportsReturningActualChangeNumber;
			}
		}

		// Token: 0x0601F3E8 RID: 127976 RVA: 0x00ABF7C0 File Offset: 0x00ABD9C0
		public SyncQueryResults ExecuteQuery(ISyncQuery query)
		{
			if (query == null)
			{
				throw new SyncArgumentNullException("query");
			}
			this.EnsureInitialized();
			SyncQueryResults syncQueryResults2;
			using (new SPMonitoredScope("ExecuteQuery: Type=" + query.QueryType.ToString()))
			{
				SyncQueryResults syncQueryResults;
				try
				{
					syncQueryResults = QueryExecutor.ExecuteQuery(this.m_list, query, this.m_syncRequestContext);
					syncQueryResults.SiteQuota = this.GetSiteQuota();
					QuotaDataPoint quotaDataPoint = SyncTelemetry.Quota();
					quotaDataPoint.AddDataPoints(QuotaDataPoint.Key.UserName, quotaDataPoint.UserName());
					quotaDataPoint.AddDataPoints(QuotaDataPoint.Key.ListID, SyncUtils.ToString(this.m_listId));
					quotaDataPoint.AddDataPoints(QuotaDataPoint.Key.QuotaState, syncQueryResults.QuotaState.ToString());
					quotaDataPoint.WriteDataPointToLog();
				}
				catch (SyncUnableToProcessQueryResultsException ex)
				{
					ULS.SendTraceTag(5608781U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "Deterministic SyncQueryResyncRequiredException(ErrorCode={0}, Deterministic={1}) thrown. Ex={2}", new object[] { ex.ErrorCode, ex.IsDeterministic, ex });
					if ((!ex.IsDeterministic || !query.ResyncSupport.HasFlag(ResyncSupportFlags.Deterministic)) && (ex.IsDeterministic || !query.ResyncSupport.HasFlag(ResyncSupportFlags.NonDeterministic)))
					{
						ULS.SendTraceTag(5608783U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "Query does not support this type of Resync response (QueryType={0}, ErrorCode={1}) Ex={2}", new object[] { query.QueryType, ex.ErrorCode, ex });
						throw new SyncBadRequestException(3025, "This query does not support the requested resync type", ex);
					}
					syncQueryResults = SyncQueryResults.ResyncNeeded;
					syncQueryResults.ResyncNeededType = ex.ResyncNeededType;
					if (this.IsDBRollbackDetectionDisabled)
					{
						syncQueryResults.ResyncNeededType = ResyncNeededType.Reupload;
					}
					if (this.m_syncRequestContext != null)
					{
						syncQueryResults.SyncRestrictions = this.m_syncRequestContext.SyncRestrictions.ReadOnlyFeatures;
						if (this.m_syncRequestContext.IrmSettings != null && !SyncContext.DisableOfficeMain3388762Fix)
						{
							syncQueryResults.IrmState = new IrmState(this.m_list, this.m_syncRequestContext.IrmSettings);
						}
					}
					syncQueryResults.ResyncReason = this.GetResyncReason(ex);
					ULS.SendTraceTag(5608782U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "Returning SyncStatus=ResyncNeeded, ResyncNeededType={0}", new object[] { syncQueryResults.ResyncNeededType });
				}
				catch (SPQueryThrottledException ex2)
				{
					throw new SyncServerException(3026, ex2);
				}
				catch (SyncException)
				{
					throw;
				}
				catch (SqlException ex3)
				{
					throw new SyncServerException(3029, ex3);
				}
				catch (SPException ex4)
				{
					ULS.SendTraceTag(5837659U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Sync Query exception. SPError={0} Ex={1}", new object[] { ex4.ErrorCode, ex4 });
					throw new SyncServerException(3027, ex4);
				}
				catch (Exception ex5)
				{
					throw new SyncServerException(3028, ex5);
				}
				syncQueryResults.FinalizeCollection();
				syncQueryResults2 = syncQueryResults;
			}
			return syncQueryResults2;
		}

		// Token: 0x1700A110 RID: 41232
		// (get) Token: 0x0601F3E9 RID: 127977 RVA: 0x00ABFB30 File Offset: 0x00ABDD30
		private static bool DisableOfficeMain3388762Fix
		{
			get
			{
				return SPKillSwitch.IsActivated(SyncContext.s_DisableOfficeMain3388762Fix, "09/25/2017", "DisableOfficeMain3388762Fix");
			}
		}

		// Token: 0x0601F3EA RID: 127978 RVA: 0x00ABFB48 File Offset: 0x00ABDD48
		private string GetResyncReason(SyncUnableToProcessQueryResultsException ex)
		{
			int syncError = ex.SyncError;
			if (syncError <= 3037)
			{
				if (syncError == 3006)
				{
					return "QueryExceededThreshold";
				}
				switch (syncError)
				{
				case 3021:
					return "ChildTombstoneFetchFailure";
				case 3022:
					return "ChangeTokenExpired";
				case 3023:
					break;
				case 3024:
					return "MissingOrInvalidData";
				default:
					if (syncError == 3037)
					{
						return "ChangeTokenFromFuture";
					}
					break;
				}
			}
			else
			{
				switch (syncError)
				{
				case 3042:
					return ex.SecurityResyncReason.ToString();
				case 3043:
					return "ListSchemaChange";
				default:
					if (syncError == 4017)
					{
						return "InvalidSyncToken";
					}
					if (syncError == 4024)
					{
						return "ResyncRequested";
					}
					break;
				}
			}
			string text = "Unknown";
			ULS.SendTraceTag(21594196U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Unknown resync reason");
			return text;
		}

		// Token: 0x0601F3EB RID: 127979 RVA: 0x00ABFC40 File Offset: 0x00ABDE40
		public SyncRecordCollection ExecuteChangeBatch(SyncChangeBatch changeList, SyncRequestContext requestContext = null)
		{
			if (changeList == null)
			{
				throw new SyncArgumentNullException("changeList");
			}
			this.EnsureInitialized();
			List<SyncChange> list = (from item in changeList
				where item is SyncChange
				select item as SyncChange).ToList<SyncChange>();
			SyncRecordCollection syncRecordCollection;
			using (new SPMonitoredScope("ExecuteChangeBatch"))
			{
				SyncQueryResults syncQueryResults = CrudExecutor.ExecuteChangeBatchOperation(this.m_list, list, requestContext);
				CrudHelper.ValidateChangeBatchOrderOfOperations(list, syncQueryResults.ToList<SyncRecordBase>());
				if (requestContext != null)
				{
					syncQueryResults.EmitPermissions = requestContext.EmitPermissions;
					syncQueryResults.EmitIrm = requestContext.EmitIrm;
				}
				syncQueryResults.IsReadOnly = true;
				syncRecordCollection = syncQueryResults;
			}
			return syncRecordCollection;
		}

		// Token: 0x0601F3EC RID: 127980 RVA: 0x00ABFD14 File Offset: 0x00ABDF14
		public SyncSubscriptionResult CreateSubscription(SyncSubscriptionCreationParameters subscriptionCreationParams)
		{
			if (subscriptionCreationParams == null)
			{
				throw new SyncArgumentNullException("subscriptionCreationParams");
			}
			this.EnsureInitialized();
			SyncSubscriptionResult syncSubscriptionResult2;
			using (new SPMonitoredScope("CreateSubscription"))
			{
				SyncSubscriptionResult syncSubscriptionResult = SyncSubscriptions.Subscribe(this.m_list, subscriptionCreationParams);
				NotificationDataPoint notificationDataPoint = SyncTelemetry.Notification();
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.NotificationOp, NotificationDataPoint.NotificationOperation.Subscribe.ToString());
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.UserName, notificationDataPoint.UserName());
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ListID, SyncUtils.ToString(this.m_listId));
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.SubscriptionID, syncSubscriptionResult.SubscriptionId);
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ScenarioType, syncSubscriptionResult.DestinationType.ToString());
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ChannelUri, syncSubscriptionResult.ChannelUri);
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.StartTime, syncSubscriptionResult.Submitted.ToString());
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ExpiryTime, syncSubscriptionResult.Expires.ToString());
				notificationDataPoint.WriteDataPointToLog();
				syncSubscriptionResult2 = syncSubscriptionResult;
			}
			return syncSubscriptionResult2;
		}

		// Token: 0x0601F3ED RID: 127981 RVA: 0x00ABFE14 File Offset: 0x00ABE014
		public SyncSubscriptionResult GetSubscription(string SubscriptionId)
		{
			if (string.IsNullOrEmpty(SubscriptionId))
			{
				throw new SyncArgumentNullException("SubscriptionId");
			}
			this.EnsureInitialized();
			SyncSubscriptionResult syncSubscriptionResult;
			using (new SPMonitoredScope("GetSubscription"))
			{
				SyncSubscriptionResult subscription = SyncSubscriptions.GetSubscription(this.m_list, SubscriptionId);
				NotificationDataPoint notificationDataPoint = SyncTelemetry.Notification();
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.NotificationOp, NotificationDataPoint.NotificationOperation.GetSubscription.ToString());
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.UserName, notificationDataPoint.UserName());
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ListID, SyncUtils.ToString(this.m_listId));
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.SubscriptionID, SubscriptionId);
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ScenarioType, subscription.DestinationType.ToString());
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ChannelUri, subscription.ChannelUri);
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.StartTime, subscription.Submitted.ToString());
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ExpiryTime, subscription.Expires.ToString());
				notificationDataPoint.WriteDataPointToLog();
				syncSubscriptionResult = subscription;
			}
			return syncSubscriptionResult;
		}

		// Token: 0x0601F3EE RID: 127982 RVA: 0x00ABFF14 File Offset: 0x00ABE114
		public void DeleteSubscription(string SubscriptionId, bool deleteAll)
		{
			if (string.IsNullOrEmpty(SubscriptionId))
			{
				throw new SyncArgumentNullException("SubscriptionId");
			}
			this.EnsureInitialized();
			using (new SPMonitoredScope("UnSubscribe"))
			{
				SyncSubscriptions.UnSubscribe(this.m_list, SubscriptionId, deleteAll);
				NotificationDataPoint notificationDataPoint = SyncTelemetry.Notification();
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.NotificationOp, NotificationDataPoint.NotificationOperation.UnSubscribe.ToString());
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.UserName, notificationDataPoint.UserName());
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ListID, SyncUtils.ToString(this.m_listId));
				notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.SubscriptionID, SubscriptionId);
				notificationDataPoint.WriteDataPointToLog();
			}
		}

		// Token: 0x0601F3EF RID: 127983 RVA: 0x00ABFFB4 File Offset: 0x00ABE1B4
		public void Dispose()
		{
		}

		// Token: 0x04019B17 RID: 105239
		private SPContext m_context;

		// Token: 0x04019B18 RID: 105240
		private Guid m_listId;

		// Token: 0x04019B19 RID: 105241
		private SPList m_list;

		// Token: 0x04019B1A RID: 105242
		private SPWeb m_web;

		// Token: 0x04019B1B RID: 105243
		private bool m_isInitialized;

		// Token: 0x04019B1C RID: 105244
		private SyncRequestContext m_syncRequestContext;

		// Token: 0x04019B1D RID: 105245
		private RequestType m_requestType;

		// Token: 0x04019B1E RID: 105246
		private HealthScoreThrottingState m_currentThrottlingState;

		// Token: 0x04019B1F RID: 105247
		private SyncPolicySettings m_syncPolicySettings;

		// Token: 0x04019B20 RID: 105248
		private SPSyncClientThrottlingSettings m_syncClientThrottlingSettings;

		// Token: 0x04019B21 RID: 105249
		private static Guid s_DisableOfficeMain3414335Fix = new Guid("2E33E8F5-CB19-4D02-B67A-12BDADFE24C0");

		// Token: 0x04019B22 RID: 105250
		private static Guid s_DisableOfficeMain3382233Fix = new Guid("12A8B9E3-3EDE-4009-9702-E7C369B698C1");

		// Token: 0x04019B23 RID: 105251
		private static Guid s_DisableOfficeMain3388762Fix = new Guid("A5AC6849-ABA5-425B-B2A6-1CCA5813069C");
	}
}
