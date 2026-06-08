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

namespace Microsoft.SharePoint.FileSync;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class SyncContext : IDisposable
{
	private SPContext m_context;

	private Guid m_listId;

	private SPList m_list;

	private SPWeb m_web;

	private bool m_isInitialized;

	private SyncRequestContext m_syncRequestContext;

	private RequestType m_requestType;

	private HealthScoreThrottingState m_currentThrottlingState;

	private SyncPolicySettings m_syncPolicySettings;

	private SPSyncClientThrottlingSettings m_syncClientThrottlingSettings;

	private static Guid s_DisableOfficeMain3414335Fix = new Guid("2E33E8F5-CB19-4D02-B67A-12BDADFE24C0");

	private static Guid s_DisableOfficeMain3382233Fix = new Guid("12A8B9E3-3EDE-4009-9702-E7C369B698C1");

	private static Guid s_DisableOfficeMain3388762Fix = new Guid("A5AC6849-ABA5-425B-B2A6-1CCA5813069C");

	public string CurrentUserLoginName { get; set; }

	public int WebTemplateId { get; set; }

	public int ListTemplateId { get; set; }

	public SPList List => m_list;

	public SyncRequestContext SyncRequestContext => m_syncRequestContext;

	public SyncPolicySettings PolicySettings
	{
		get
		{
			if (m_syncPolicySettings == null)
			{
				m_syncPolicySettings = m_context.Web.Site.WebApplication.SyncPolicySettings;
			}
			return m_syncPolicySettings;
		}
		set
		{
			m_syncPolicySettings = value;
		}
	}

	public SPSyncClientThrottlingSettings SyncClientThrottlingSettings
	{
		get
		{
			if (m_syncClientThrottlingSettings == null)
			{
				m_syncClientThrottlingSettings = m_context.Web.Site.WebApplication.SyncClientThrottlingSettings;
			}
			return m_syncClientThrottlingSettings;
		}
	}

	public HealthScoreThrottingState CurrentThrottlingState
	{
		get
		{
			if (m_currentThrottlingState == HealthScoreThrottingState.None)
			{
				SPWebApplication webApplication = m_context.Web.Site.WebApplication;
				m_currentThrottlingState = webApplication.SyncClientThrottlingSettings.GetThrottingState(webApplication);
			}
			return m_currentThrottlingState;
		}
	}

	private static bool DisableOfficeMain3414335Fix => SPKillSwitch.IsActivated(s_DisableOfficeMain3414335Fix, "03/07/2018", "DisableOfficeMain3414335Fix");

	private static bool DisableOfficeMain3382233Fix => SPKillSwitch.IsActivated(s_DisableOfficeMain3382233Fix, "10/05/2017", "DisableOfficeMain3382233Fix");

	private bool IsDBRollbackDetectionDisabled => !m_web.Site.ContentDatabase.SupportsReturningActualChangeNumber;

	private static bool DisableOfficeMain3388762Fix => SPKillSwitch.IsActivated(s_DisableOfficeMain3388762Fix, "09/25/2017", "DisableOfficeMain3388762Fix");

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
		m_context = context;
		m_syncRequestContext = syncRequestContext;
		m_requestType = requestType;
		if (!Guid.TryParse(scope, out m_listId))
		{
			ULS.SendTraceTag(3762081u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Invalid scope id format ('{0}')", scope);
			throw new SyncArgumentOutOfRangeException("scope");
		}
	}

	private void EnsureInitialized()
	{
		if (m_isInitialized)
		{
			return;
		}
		using (new SPMonitoredScope("SyncContext.EnsureInitialized"))
		{
			m_web = m_context.Web;
			if (m_web.CurrentUser != null)
			{
				CurrentUserLoginName = m_web.CurrentUser.LoginName;
			}
			if (DisableOfficeMain3414335Fix)
			{
				m_list = m_web.Lists.GetListById(m_listId, bThrowException: false);
			}
			else
			{
				int? num = null;
				try
				{
					num = SyncUtils.GetErrorHandlingHint();
					SyncUtils.SetErrorHandlingHint(2);
					m_list = m_web.Lists.GetListById(m_listId, bThrowException: true);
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
					if (num.HasValue)
					{
						SyncUtils.SetErrorHandlingHint(num.Value);
					}
				}
			}
			if (m_list == null)
			{
				throw new ScopeDoesNotExistException();
			}
			if (SPBaseType.DocumentLibrary != m_list.BaseType)
			{
				throw new SyncResourceNotFoundException("SyncContext.EnsureInitialized: not a document library.");
			}
			ListTemplateId = (int)m_list.BaseTemplate;
			WebTemplateId = m_web.WebTemplateId;
			if (m_syncRequestContext != null)
			{
				m_syncRequestContext.List = m_list;
			}
			m_isInitialized = true;
		}
	}

	public void Validate()
	{
		try
		{
			EnsureInitialized();
		}
		catch (SyncResourceNotFoundException innerException)
		{
			throw new SyncBadRequestException("Invalid sync scope.", innerException);
		}
		if (m_requestType == RequestType.Policy || ((m_requestType == RequestType.SubscriptionGet || m_requestType == RequestType.SubscriptionPost || m_requestType == RequestType.SubscriptionDelete) && !DisableOfficeMain3382233Fix))
		{
			return;
		}
		bool? isMac = m_syncRequestContext != null && m_syncRequestContext.UserAgentType == SyncUserAgentType.SkyDriveSyncMacOS;
		if (HttpContext.Current != null && SPUtility.ShouldRestrictUnmanagedSyncClient(HttpContext.Current.Request, m_web, isMac))
		{
			string text = "SyncContext.Validate: Sync on web with UntrustedSyncClient set is not supported";
			ULS.SendTraceTag(7153687u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, text);
			int errorCode = (SyncUtils.IsMacBetaClient(m_syncRequestContext.UserAgentVersion, m_syncRequestContext.UserAgentType) ? 3030 : 3031);
			throw new SyncNotConfiguredException(errorCode, text);
		}
		if (m_syncRequestContext != null)
		{
			SyncRestrictions syncRestrictions = SyncRestrictions.GetSyncRestrictions(m_list, m_syncRequestContext.ClientInfo, SyncRestrictedFeatureCheckType.RealTime, includeException: true);
			if (syncRestrictions.Exception != null)
			{
				throw syncRestrictions.Exception;
			}
			m_syncRequestContext.SyncRestrictions = syncRestrictions;
		}
	}

	public string GetCurrentUser()
	{
		return CurrentUserLoginName;
	}

	public SyncPolicy GetPolicy()
	{
		EnsureInitialized();
		using (new SPMonitoredScope("GetPolicy"))
		{
			return new SyncPolicy(this);
		}
	}

	public SPSite GetSite()
	{
		EnsureInitialized();
		using (new SPMonitoredScope("GetSite"))
		{
			return m_web.Site;
		}
	}

	public SiteQuota GetSiteQuota()
	{
		EnsureInitialized();
		using (new SPMonitoredScope("GetSiteQuota"))
		{
			return QuotaStateReader.GetSiteQuota(m_web.Site);
		}
	}

	public SyncQueryResults ExecuteQuery(ISyncQuery query)
	{
		if (query == null)
		{
			throw new SyncArgumentNullException("query");
		}
		EnsureInitialized();
		using (new SPMonitoredScope("ExecuteQuery: Type=" + query.QueryType))
		{
			SyncQueryResults syncQueryResults;
			try
			{
				syncQueryResults = QueryExecutor.ExecuteQuery(m_list, query, m_syncRequestContext);
				syncQueryResults.SiteQuota = GetSiteQuota();
				QuotaDataPoint quotaDataPoint = SyncTelemetry.Quota();
				quotaDataPoint.AddDataPoints(QuotaDataPoint.Key.UserName, quotaDataPoint.UserName());
				quotaDataPoint.AddDataPoints(QuotaDataPoint.Key.ListID, SyncUtils.ToString(m_listId));
				quotaDataPoint.AddDataPoints(QuotaDataPoint.Key.QuotaState, syncQueryResults.QuotaState.ToString());
				quotaDataPoint.WriteDataPointToLog();
			}
			catch (SyncUnableToProcessQueryResultsException ex)
			{
				ULS.SendTraceTag(5608781u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "Deterministic SyncQueryResyncRequiredException(ErrorCode={0}, Deterministic={1}) thrown. Ex={2}", ex.ErrorCode, ex.IsDeterministic, ex);
				if ((!ex.IsDeterministic || !query.ResyncSupport.HasFlag(ResyncSupportFlags.Deterministic)) && (ex.IsDeterministic || !query.ResyncSupport.HasFlag(ResyncSupportFlags.NonDeterministic)))
				{
					ULS.SendTraceTag(5608783u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "Query does not support this type of Resync response (QueryType={0}, ErrorCode={1}) Ex={2}", query.QueryType, ex.ErrorCode, ex);
					throw new SyncBadRequestException(3025, "This query does not support the requested resync type", ex);
				}
				syncQueryResults = SyncQueryResults.ResyncNeeded;
				syncQueryResults.ResyncNeededType = ex.ResyncNeededType;
				if (IsDBRollbackDetectionDisabled)
				{
					syncQueryResults.ResyncNeededType = ResyncNeededType.Reupload;
				}
				if (m_syncRequestContext != null)
				{
					syncQueryResults.SyncRestrictions = m_syncRequestContext.SyncRestrictions.ReadOnlyFeatures;
					if (m_syncRequestContext.IrmSettings != null && !DisableOfficeMain3388762Fix)
					{
						syncQueryResults.IrmState = new IrmState(m_list, m_syncRequestContext.IrmSettings);
					}
				}
				syncQueryResults.ResyncReason = GetResyncReason(ex);
				ULS.SendTraceTag(5608782u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "Returning SyncStatus=ResyncNeeded, ResyncNeededType={0}", syncQueryResults.ResyncNeededType);
			}
			catch (SPQueryThrottledException innerException)
			{
				throw new SyncServerException(3026, innerException);
			}
			catch (SyncException)
			{
				throw;
			}
			catch (SqlException innerException2)
			{
				throw new SyncServerException(3029, innerException2);
			}
			catch (SPException ex3)
			{
				ULS.SendTraceTag(5837659u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Sync Query exception. SPError={0} Ex={1}", ex3.ErrorCode, ex3);
				throw new SyncServerException(3027, ex3);
			}
			catch (Exception innerException3)
			{
				throw new SyncServerException(3028, innerException3);
			}
			syncQueryResults.FinalizeCollection();
			return syncQueryResults;
		}
	}

	private string GetResyncReason(SyncUnableToProcessQueryResultsException ex)
	{
		string text = null;
		switch (ex.SyncError)
		{
		case 3042:
			text = ex.SecurityResyncReason.ToString();
			break;
		case 3006:
			text = "QueryExceededThreshold";
			break;
		case 4017:
			text = "InvalidSyncToken";
			break;
		case 3021:
			text = "ChildTombstoneFetchFailure";
			break;
		case 3037:
			text = "ChangeTokenFromFuture";
			break;
		case 3022:
			text = "ChangeTokenExpired";
			break;
		case 3043:
			text = "ListSchemaChange";
			break;
		case 3024:
			text = "MissingOrInvalidData";
			break;
		case 4024:
			text = "ResyncRequested";
			break;
		default:
			text = "Unknown";
			ULS.SendTraceTag(21594196u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Unknown resync reason");
			break;
		}
		return text;
	}

	public SyncRecordCollection ExecuteChangeBatch(SyncChangeBatch changeList, SyncRequestContext requestContext = null)
	{
		if (changeList == null)
		{
			throw new SyncArgumentNullException("changeList");
		}
		EnsureInitialized();
		List<SyncChange> list = (from item in changeList
			where item is SyncChange
			select item as SyncChange).ToList();
		using (new SPMonitoredScope("ExecuteChangeBatch"))
		{
			SyncQueryResults syncQueryResults = CrudExecutor.ExecuteChangeBatchOperation(m_list, list, requestContext);
			CrudHelper.ValidateChangeBatchOrderOfOperations(list, syncQueryResults.ToList());
			if (requestContext != null)
			{
				syncQueryResults.EmitPermissions = requestContext.EmitPermissions;
				syncQueryResults.EmitIrm = requestContext.EmitIrm;
			}
			syncQueryResults.IsReadOnly = true;
			return syncQueryResults;
		}
	}

	public SyncSubscriptionResult CreateSubscription(SyncSubscriptionCreationParameters subscriptionCreationParams)
	{
		if (subscriptionCreationParams == null)
		{
			throw new SyncArgumentNullException("subscriptionCreationParams");
		}
		EnsureInitialized();
		using (new SPMonitoredScope("CreateSubscription"))
		{
			SyncSubscriptionResult syncSubscriptionResult = SyncSubscriptions.Subscribe(m_list, subscriptionCreationParams);
			NotificationDataPoint notificationDataPoint = SyncTelemetry.Notification();
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.NotificationOp, NotificationDataPoint.NotificationOperation.Subscribe.ToString());
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.UserName, notificationDataPoint.UserName());
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ListID, SyncUtils.ToString(m_listId));
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.SubscriptionID, syncSubscriptionResult.SubscriptionId);
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ScenarioType, syncSubscriptionResult.DestinationType.ToString());
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ChannelUri, syncSubscriptionResult.ChannelUri);
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.StartTime, syncSubscriptionResult.Submitted.ToString());
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ExpiryTime, syncSubscriptionResult.Expires.ToString());
			notificationDataPoint.WriteDataPointToLog();
			return syncSubscriptionResult;
		}
	}

	public SyncSubscriptionResult GetSubscription(string SubscriptionId)
	{
		if (string.IsNullOrEmpty(SubscriptionId))
		{
			throw new SyncArgumentNullException("SubscriptionId");
		}
		EnsureInitialized();
		using (new SPMonitoredScope("GetSubscription"))
		{
			SyncSubscriptionResult subscription = SyncSubscriptions.GetSubscription(m_list, SubscriptionId);
			NotificationDataPoint notificationDataPoint = SyncTelemetry.Notification();
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.NotificationOp, NotificationDataPoint.NotificationOperation.GetSubscription.ToString());
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.UserName, notificationDataPoint.UserName());
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ListID, SyncUtils.ToString(m_listId));
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.SubscriptionID, SubscriptionId);
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ScenarioType, subscription.DestinationType.ToString());
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ChannelUri, subscription.ChannelUri);
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.StartTime, subscription.Submitted.ToString());
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ExpiryTime, subscription.Expires.ToString());
			notificationDataPoint.WriteDataPointToLog();
			return subscription;
		}
	}

	public void DeleteSubscription(string SubscriptionId, bool deleteAll)
	{
		if (string.IsNullOrEmpty(SubscriptionId))
		{
			throw new SyncArgumentNullException("SubscriptionId");
		}
		EnsureInitialized();
		using (new SPMonitoredScope("UnSubscribe"))
		{
			SyncSubscriptions.UnSubscribe(m_list, SubscriptionId, deleteAll);
			NotificationDataPoint notificationDataPoint = SyncTelemetry.Notification();
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.NotificationOp, NotificationDataPoint.NotificationOperation.UnSubscribe.ToString());
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.UserName, notificationDataPoint.UserName());
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.ListID, SyncUtils.ToString(m_listId));
			notificationDataPoint.AddDataPoints(NotificationDataPoint.Key.SubscriptionID, SubscriptionId);
			notificationDataPoint.WriteDataPointToLog();
		}
	}

	public void Dispose()
	{
	}
}
