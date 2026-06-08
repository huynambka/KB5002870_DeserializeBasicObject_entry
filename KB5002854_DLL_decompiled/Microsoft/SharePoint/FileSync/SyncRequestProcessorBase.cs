using System;
using System.Collections.Specialized;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.FileSync;

internal abstract class SyncRequestProcessorBase : ISyncRequestProcessor
{
	private static Guid SkySyncBudgetedThrottling = new Guid("1bbe26f7-660c-4352-ae49-4e30ce84bb14");

	private static Guid SkySyncFullThrottling = new Guid("52bfcde7-2fcb-428a-a249-c20b817fdfb1");

	public abstract RequestType RequestType { get; }

	protected SyncContext DataRetriever { get; private set; }

	protected SyncRequestContext RequestContext { get; private set; }

	protected ISyncRequestValidator RequestValidator { get; private set; }

	public virtual bool IsRequestThrottled => false;

	protected abstract SyncResponseContext ProcessSyncRequest();

	protected virtual ISyncRequestValidator GetRequestValidator()
	{
		return null;
	}

	protected virtual SyncContext GetSyncDataRetriever()
	{
		string text = null;
		text = ((RequestValidator == null) ? SyncUtils.GetUriParameter(UriParameterType.ScopeId, RequestContext.UriParameters) : RequestValidator.SyncScopeID);
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new ClientSyncBadRequestException("sync scope id is null");
		}
		SyncContext syncContext = new SyncContext(text, SPContext.Current, RequestContext, RequestType);
		syncContext.Validate();
		return syncContext;
	}

	public SyncResponseContext ProcessRequest(SyncRequestContext context)
	{
		try
		{
			RequestContext = context;
			if (IsValid())
			{
				DataRetriever = GetSyncDataRetriever();
				SPSite sPSite = null;
				string text = string.Empty;
				SPSyncClientThrottlingSettings sPSyncClientThrottlingSettings = null;
				HealthScoreThrottingState currentThrottingState = HealthScoreThrottingState.None;
				ThrottlingOverrideState throttleOverrideState = SkySyncThrottlingHelper.GetThrottleOverrideState(context);
				if (RequestContext != null && DataRetriever != null)
				{
					RequestContext.ApiTelemetry.AddSyncContext(DataRetriever);
					DataRetriever.PolicySettings = RequestContext.PolicySettings;
					currentThrottingState = DataRetriever.CurrentThrottlingState;
					sPSyncClientThrottlingSettings = DataRetriever.SyncClientThrottlingSettings;
					sPSite = DataRetriever.GetSite();
					if (sPSite != null)
					{
						text = sPSite.ID.ToString();
						SPSiteNGSCResourceTallyCache.ApplyToThread(sPSite);
					}
				}
				if (!SPKillSwitch.IsActivated(SkySyncFullThrottling, "9/8/2016", "ContextStore_SkySyncThrottling") && SkySyncThrottlingHelper.ShouldFullThrottle(currentThrottingState, throttleOverrideState, RequestType))
				{
					ULS.SendTraceTag(20709463u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottling|RequestProcessor|FullThroltted: Site={0}", text);
					SyncResponseContext syncResponseContext = ProcessInvalidRequest(HttpStatusCode.ServiceUnavailable, null);
					SkySyncThrottlingHelper.AddThrottlingInfo(syncResponseContext, sPSyncClientThrottlingSettings.RetrySettings, context);
					if (SPRequestUsageMonitoredScope.Local != null)
					{
						SPRequestUsageMonitoredScope.Local.UsageLimitData = "Type=\"SkyDriveSyncThrottling\", ThrottleState=\"FullThrottlingState\"";
					}
					return syncResponseContext;
				}
				SyncResponseContext syncResponseContext2 = ProcessSyncRequest();
				if (!SPKillSwitch.IsActivated(SyncConstants.SkySyncVerificationThrottling, "02/01/2018", "SkySyncVerificationThrottling") && IsRequestThrottled)
				{
					return syncResponseContext2;
				}
				if (!SPKillSwitch.IsActivated(SkySyncBudgetedThrottling, "9/8/2016", "ContextStore_SkySyncThrottling"))
				{
					if (SkySyncThrottlingHelper.ShouldBudgetedThrottle(sPSite, currentThrottingState, throttleOverrideState))
					{
						ULS.SendTraceTag(20709464u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottling|RequestProcessor|BudgetedThrottled: Site={0}", text);
						SkySyncThrottlingHelper.AddThrottlingInfo(syncResponseContext2, sPSyncClientThrottlingSettings.RetrySettings, context);
					}
					else
					{
						if (SkySyncThrottlingHelper.IsPreviousThrottled(context))
						{
							ULS.SendTraceTag(20709465u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottling|RequestProcessor|SendEmptyXThrottingState: Site={0}", text);
							SkySyncThrottlingHelper.AddHeaderInfo(syncResponseContext2, "X-ThrottlingState", string.Empty);
						}
						ULS.SendTraceTag(20709466u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "SkySyncThrottling|RequestProcessor|HealthyRequest: Site={0}", text);
					}
				}
				if (context != null && context.IsFrequentUpdateDetected && syncResponseContext2.Headers["Retry-After"] == null)
				{
					string text2 = "60";
					if (SPFarm.CheckFlag((ServerDebugFlags)34109))
					{
						text2 = "180";
					}
					syncResponseContext2.Headers.Add("Retry-After", text2);
					ULS.SendTraceTag(33940100u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Retry after {0} due to frequent update.", text2);
				}
				return syncResponseContext2;
			}
			return ProcessInvalidRequest(RequestValidator.StatusCode, RequestValidator.ClientErrorCode);
		}
		catch (ClientSyncResoureNotFoundException ex)
		{
			ULS.SendTraceTag(4031385u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "SyncRequestProcessorBase.ProcessRequest: Exception: {0}", ex);
			return ProcessInvalidRequest(HttpStatusCode.BadRequest, null);
		}
	}

	private static SyncResponseContext ProcessInvalidRequest(HttpStatusCode statusCode, string clientErrorCode)
	{
		NameValueCollection nameValueCollection = null;
		if (!string.IsNullOrEmpty(clientErrorCode))
		{
			nameValueCollection = new NameValueCollection();
			nameValueCollection.Add("X-ClientErrorCode", clientErrorCode);
		}
		SyncResponseBuilder syncResponseBuilder = new SyncResponseBuilder(statusCode, nameValueCollection);
		return syncResponseBuilder.BuildResponse(null);
	}

	private bool IsValid()
	{
		RequestValidator = GetRequestValidator();
		if (RequestValidator == null)
		{
			return true;
		}
		return RequestValidator.IsValid(RequestContext);
	}
}
