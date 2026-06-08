using System;
using System.Collections.Specialized;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033F1 RID: 13297
	internal abstract class SyncRequestProcessorBase : ISyncRequestProcessor
	{
		// Token: 0x1700A03E RID: 41022
		// (get) Token: 0x0601F116 RID: 127254
		public abstract RequestType RequestType { get; }

		// Token: 0x1700A03F RID: 41023
		// (get) Token: 0x0601F117 RID: 127255 RVA: 0x00AB215E File Offset: 0x00AB035E
		// (set) Token: 0x0601F118 RID: 127256 RVA: 0x00AB2166 File Offset: 0x00AB0366
		private protected SyncContext DataRetriever { protected get; private set; }

		// Token: 0x1700A040 RID: 41024
		// (get) Token: 0x0601F119 RID: 127257 RVA: 0x00AB216F File Offset: 0x00AB036F
		// (set) Token: 0x0601F11A RID: 127258 RVA: 0x00AB2177 File Offset: 0x00AB0377
		private protected SyncRequestContext RequestContext { protected get; private set; }

		// Token: 0x1700A041 RID: 41025
		// (get) Token: 0x0601F11B RID: 127259 RVA: 0x00AB2180 File Offset: 0x00AB0380
		// (set) Token: 0x0601F11C RID: 127260 RVA: 0x00AB2188 File Offset: 0x00AB0388
		private protected ISyncRequestValidator RequestValidator { protected get; private set; }

		// Token: 0x0601F11D RID: 127261
		protected abstract SyncResponseContext ProcessSyncRequest();

		// Token: 0x0601F11E RID: 127262 RVA: 0x00AB2191 File Offset: 0x00AB0391
		protected virtual ISyncRequestValidator GetRequestValidator()
		{
			return null;
		}

		// Token: 0x0601F11F RID: 127263 RVA: 0x00AB2194 File Offset: 0x00AB0394
		protected virtual SyncContext GetSyncDataRetriever()
		{
			string text;
			if (this.RequestValidator != null)
			{
				text = this.RequestValidator.SyncScopeID;
			}
			else
			{
				text = SyncUtils.GetUriParameter(UriParameterType.ScopeId, this.RequestContext.UriParameters);
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				throw new ClientSyncBadRequestException("sync scope id is null");
			}
			SyncContext syncContext = new SyncContext(text, SPContext.Current, this.RequestContext, this.RequestType);
			syncContext.Validate();
			return syncContext;
		}

		// Token: 0x0601F120 RID: 127264 RVA: 0x00AB2200 File Offset: 0x00AB0400
		public SyncResponseContext ProcessRequest(SyncRequestContext context)
		{
			SyncResponseContext syncResponseContext2;
			try
			{
				this.RequestContext = context;
				if (this.IsValid())
				{
					this.DataRetriever = this.GetSyncDataRetriever();
					SPSite spsite = null;
					string text = string.Empty;
					SPSyncClientThrottlingSettings spsyncClientThrottlingSettings = null;
					HealthScoreThrottingState healthScoreThrottingState = HealthScoreThrottingState.None;
					ThrottlingOverrideState throttleOverrideState = SkySyncThrottlingHelper.GetThrottleOverrideState(context, HeaderType.XThrottlingOverride);
					if (this.RequestContext != null && this.DataRetriever != null)
					{
						this.RequestContext.ApiTelemetry.AddSyncContext(this.DataRetriever);
						this.DataRetriever.PolicySettings = this.RequestContext.PolicySettings;
						healthScoreThrottingState = this.DataRetriever.CurrentThrottlingState;
						spsyncClientThrottlingSettings = this.DataRetriever.SyncClientThrottlingSettings;
						spsite = this.DataRetriever.GetSite();
						if (spsite != null)
						{
							text = spsite.ID.ToString();
							SPSiteNGSCResourceTallyCache.ApplyToThread(spsite);
						}
					}
					if (!SPKillSwitch.IsActivated(SyncRequestProcessorBase.SkySyncFullThrottling, "9/8/2016", "ContextStore_SkySyncThrottling") && SkySyncThrottlingHelper.ShouldFullThrottle(healthScoreThrottingState, throttleOverrideState, this.RequestType))
					{
						ULS.SendTraceTag(20709463U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottling|RequestProcessor|FullThroltted: Site={0}", new object[] { text });
						SyncResponseContext syncResponseContext = SyncRequestProcessorBase.ProcessInvalidRequest(HttpStatusCode.ServiceUnavailable, null);
						SkySyncThrottlingHelper.AddThrottlingInfo(syncResponseContext, spsyncClientThrottlingSettings.RetrySettings, context);
						if (SPRequestUsageMonitoredScope.Local != null)
						{
							SPRequestUsageMonitoredScope.Local.UsageLimitData = "Type=\"SkyDriveSyncThrottling\", ThrottleState=\"FullThrottlingState\"";
						}
						syncResponseContext2 = syncResponseContext;
					}
					else
					{
						SyncResponseContext syncResponseContext3 = this.ProcessSyncRequest();
						if (!SPKillSwitch.IsActivated(SyncConstants.SkySyncVerificationThrottling, "02/01/2018", "SkySyncVerificationThrottling") && this.IsRequestThrottled)
						{
							syncResponseContext2 = syncResponseContext3;
						}
						else
						{
							if (!SPKillSwitch.IsActivated(SyncRequestProcessorBase.SkySyncBudgetedThrottling, "9/8/2016", "ContextStore_SkySyncThrottling"))
							{
								if (SkySyncThrottlingHelper.ShouldBudgetedThrottle(spsite, healthScoreThrottingState, throttleOverrideState))
								{
									ULS.SendTraceTag(20709464U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottling|RequestProcessor|BudgetedThrottled: Site={0}", new object[] { text });
									SkySyncThrottlingHelper.AddThrottlingInfo(syncResponseContext3, spsyncClientThrottlingSettings.RetrySettings, context);
								}
								else
								{
									if (SkySyncThrottlingHelper.IsPreviousThrottled(context))
									{
										ULS.SendTraceTag(20709465U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottling|RequestProcessor|SendEmptyXThrottingState: Site={0}", new object[] { text });
										SkySyncThrottlingHelper.AddHeaderInfo(syncResponseContext3, "X-ThrottlingState", string.Empty);
									}
									ULS.SendTraceTag(20709466U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "SkySyncThrottling|RequestProcessor|HealthyRequest: Site={0}", new object[] { text });
								}
							}
							if (context != null && context.IsFrequentUpdateDetected && syncResponseContext3.Headers["Retry-After"] == null)
							{
								string text2 = "60";
								if (SPFarm.CheckFlag(ServerDebugFlags.SpecialFolderThrottlingLongerThreshold))
								{
									text2 = "180";
								}
								syncResponseContext3.Headers.Add("Retry-After", text2);
								ULS.SendTraceTag(33940100U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Retry after {0} due to frequent update.", new object[] { text2 });
							}
							syncResponseContext2 = syncResponseContext3;
						}
					}
				}
				else
				{
					syncResponseContext2 = SyncRequestProcessorBase.ProcessInvalidRequest(this.RequestValidator.StatusCode, this.RequestValidator.ClientErrorCode);
				}
			}
			catch (ClientSyncResoureNotFoundException ex)
			{
				ULS.SendTraceTag(4031385U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "SyncRequestProcessorBase.ProcessRequest: Exception: {0}", new object[] { ex });
				syncResponseContext2 = SyncRequestProcessorBase.ProcessInvalidRequest(HttpStatusCode.BadRequest, null);
			}
			return syncResponseContext2;
		}

		// Token: 0x1700A042 RID: 41026
		// (get) Token: 0x0601F121 RID: 127265 RVA: 0x00AB251C File Offset: 0x00AB071C
		public virtual bool IsRequestThrottled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601F122 RID: 127266 RVA: 0x00AB2520 File Offset: 0x00AB0720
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

		// Token: 0x0601F123 RID: 127267 RVA: 0x00AB2558 File Offset: 0x00AB0758
		private bool IsValid()
		{
			this.RequestValidator = this.GetRequestValidator();
			return this.RequestValidator == null || this.RequestValidator.IsValid(this.RequestContext);
		}

		// Token: 0x040199E2 RID: 104930
		private static Guid SkySyncBudgetedThrottling = new Guid("1bbe26f7-660c-4352-ae49-4e30ce84bb14");

		// Token: 0x040199E3 RID: 104931
		private static Guid SkySyncFullThrottling = new Guid("52bfcde7-2fcb-428a-a249-c20b817fdfb1");
	}
}
