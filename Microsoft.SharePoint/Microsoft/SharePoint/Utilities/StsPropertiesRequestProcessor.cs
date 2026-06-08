using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.ApplicationServer.Caching;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200114D RID: 4429
	internal class StsPropertiesRequestProcessor : RequestExecutor
	{
		// Token: 0x0600B19C RID: 45468 RVA: 0x0047A080 File Offset: 0x00478280
		public override bool HandlesRequest(Request request)
		{
			return request.RequestCategory == RequestCategory.Properties;
		}

		// Token: 0x0600B19D RID: 45469 RVA: 0x0047A08C File Offset: 0x0047828C
		protected override void OnExecuteRequest(Request request)
		{
			try
			{
				if (request is PropertyGetRequest)
				{
					this.HandleGetRequest((PropertyGetRequest)request);
				}
				else if (request is PropertyEnumerateRequest)
				{
					this.HandleEnumerateRequest((PropertyEnumerateRequest)request);
				}
				else
				{
					if (!(request is GetPriorPerformanceTraceRequest))
					{
						throw new ErrorException(new Error(ErrorValue.RequestNotSupported, 0U), 0U);
					}
					this.HandleGetPriorPerformanceTraceRequest((GetPriorPerformanceTraceRequest)request);
				}
			}
			catch (SPException ex)
			{
				throw new ErrorException(CobaltUtils.MapHResultToCobaltError(ex.ErrorCode, ex.Message, null), 0U);
			}
			catch (Exception ex2)
			{
				throw new ErrorException(CobaltUtils.MapHResultToCobaltError(ex2.HResult, ex2.Message, null), 0U);
			}
		}

		// Token: 0x0600B19E RID: 45470 RVA: 0x0047A13C File Offset: 0x0047833C
		private void HandleGetRequest(PropertyGetRequest getRequest)
		{
			using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "HandleGetRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\PropertiesRequestProcessor.cs", 63))
			{
				using (new SPMonitoredScope("StsPropertiesRequestProcessor: HandleGetRequest", 15000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter()
				}))
				{
					getRequest.Output = new PropertyGetRequest.OutputType
					{
						Values = new Dictionary<string, string>()
					};
					long num = 0L;
					string text = null;
					foreach (string text2 in getRequest.Input.PropertyIds)
					{
						string text3;
						if ((SPGlobal.IsSPO || SPFarm.CheckFlag(ServerDebugFlags.EnableRealTimeTypingInOnPrem)) && (text3 = text2) != null)
						{
							if (!(text3 == "RealtimeTypingEndpointUrl"))
							{
								if (!(text3 == "DocumentAccessToken"))
								{
									if (!(text3 == "DocumentAccessTokenTtl"))
									{
										if (text3 == "DocumentChatEndpointUrl")
										{
											getRequest.Output.Values[text2] = this.GetDocumentChatUrl();
										}
									}
									else
									{
										if (text == null)
										{
											this.GetQuerySignature(out text, out num);
										}
										getRequest.Output.Values[text2] = num.ToString(CultureInfo.InvariantCulture);
									}
								}
								else
								{
									if (text == null)
									{
										this.GetQuerySignature(out text, out num);
									}
									getRequest.Output.Values[text2] = text;
								}
							}
							else
							{
								getRequest.Output.Values[text2] = this.GetRealtimeChannelUrl();
							}
						}
						string text4;
						if ((SPGlobal.IsSPO || SPFarm.CheckFlag(ServerDebugFlags.EnableOcsAndWopiPropertiesInOnPrem)) && (text4 = text2) != null)
						{
							if (!(text4 == "OfficeCollaborationServiceEndpointUrl"))
							{
								if (!(text4 == "WopiSrc"))
								{
									if (text4 == "WopiAccessToken")
									{
										getRequest.Output.Values[text2] = this.GetAccessToken();
									}
								}
								else
								{
									getRequest.Output.Values[text2] = this.GetWopiSrc();
								}
							}
							else
							{
								getRequest.Output.Values[text2] = this.GetOfficeCollaborationServiceUrl();
							}
						}
					}
					getRequest.SetCompletedSuccessfully();
				}
			}
		}

		// Token: 0x0600B19F RID: 45471 RVA: 0x0047A3B0 File Offset: 0x004785B0
		private void HandleGetPriorPerformanceTraceRequest(GetPriorPerformanceTraceRequest request)
		{
			using (new SPMonitoredScope("StsPropertiesRequestProcessor: HandleGetPriorPerformanceTraceRequest", 15000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter()
			}))
			{
				PerformanceTrace performanceTrace = null;
				Error error;
				try
				{
					CobaltVelocityCaches.PerformanceTraceCache performanceTraceCache = CobaltVelocityCaches.PerformanceTraceCache.Create();
					performanceTrace = performanceTraceCache.Get(request.Input.Key, out error);
				}
				catch (Exception ex)
				{
					if (!(ex is SPDistributedCacheException) && !(ex is DataCacheException))
					{
						throw;
					}
					error = new Error(ErrorValue.HostCacheFailure, string.Format("{0}: {1}", ex.GetType(), ex.Message), 0U);
				}
				if (performanceTrace == null)
				{
					request.SetCompletedWithError(error);
				}
				else
				{
					request.EnsureOutputObject();
					request.Output.PerformanceTrace = performanceTrace;
					request.SetCompletedSuccessfully();
				}
			}
		}

		// Token: 0x0600B1A0 RID: 45472 RVA: 0x0047A488 File Offset: 0x00478688
		private string GetRealtimeChannelUrl()
		{
			string extension = Path.GetExtension(this.m_spFile.Name);
			WopiAction wopiAction = SPWOPIHost.GetWopiAction(extension, string.Empty, SPWOPIAction.RealTimeService, WopiAction.View);
			if (wopiAction == WopiAction.View)
			{
				ULS.SendTraceTag(17364485U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "No WOPI action found for RTC");
				throw new ErrorException(ErrorValue.PropertyNotFound, 0U);
			}
			ActionEntry actionEntry = SPWOPIHost.DiscoveryActionEntries.Find(ActionEntry.FindUniqueActionEntry(SPWOPIHost.GetWOPIZone(), wopiAction, extension, ""));
			if (actionEntry == null)
			{
				ULS.SendTraceTag(17364486U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "No action entry found for RTC");
				throw new ErrorException(ErrorValue.PropertyNotFound, 0U);
			}
			return actionEntry.UrlSrc;
		}

		// Token: 0x0600B1A1 RID: 45473 RVA: 0x0047A524 File Offset: 0x00478724
		private string GetOfficeCollaborationServiceUrl()
		{
			string extension = Path.GetExtension(this.m_spFile.Name);
			WopiAction wopiAction = SPWOPIHost.GetWopiAction(extension, string.Empty, SPWOPIAction.Collab, WopiAction.View);
			if (wopiAction == WopiAction.View)
			{
				ULS.SendTraceTag(19736785U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "No WOPI action found for OCS");
				throw new ErrorException(ErrorValue.PropertyNotFound, 0U);
			}
			ActionEntry actionEntry = SPWOPIHost.DiscoveryActionEntries.Find(ActionEntry.FindUniqueActionEntry(SPWOPIHost.GetWOPIZone(), wopiAction, extension, ""));
			if (actionEntry == null)
			{
				ULS.SendTraceTag(19736786U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "No action entry found for OCS");
				throw new ErrorException(ErrorValue.PropertyNotFound, 0U);
			}
			return actionEntry.UrlSrc;
		}

		// Token: 0x0600B1A2 RID: 45474 RVA: 0x0047A5C0 File Offset: 0x004787C0
		private string GetDocumentChatUrl()
		{
			string extension = Path.GetExtension(this.m_spFile.Name);
			WopiAction wopiAction = SPWOPIHost.GetWopiAction(extension, string.Empty, SPWOPIAction.DocumentChat, WopiAction.View);
			if (wopiAction == WopiAction.View)
			{
				ULS.SendTraceTag(20228052U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "No WOPI action found for DocumentChat");
				throw new ErrorException(ErrorValue.PropertyNotFound, 0U);
			}
			ActionEntry actionEntry = SPWOPIHost.DiscoveryActionEntries.Find(ActionEntry.FindUniqueActionEntry(SPWOPIHost.GetWOPIZone(), wopiAction, extension, ""));
			if (actionEntry == null)
			{
				ULS.SendTraceTag(20228053U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "No action entry found for RTC");
				throw new ErrorException(ErrorValue.PropertyNotFound, 0U);
			}
			return actionEntry.UrlSrc;
		}

		// Token: 0x0600B1A3 RID: 45475 RVA: 0x0047A65C File Offset: 0x0047885C
		private string GetWopiSrc()
		{
			string wopiSrc;
			try
			{
				wopiSrc = SPWOPIHost.GetWopiSrc(this.m_spFile);
			}
			catch (NotSupportedException)
			{
				ULS.SendTraceTag(19961420U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "Failed to get wopi source");
				throw new ErrorException(ErrorValue.PropertyNotFound, 0U);
			}
			return wopiSrc;
		}

		// Token: 0x0600B1A4 RID: 45476 RVA: 0x0047A6AC File Offset: 0x004788AC
		private string GetAccessToken()
		{
			string accessToken;
			try
			{
				accessToken = SPWOPIHost.GetAccessToken(this.m_spFile);
			}
			catch (NotSupportedException)
			{
				ULS.SendTraceTag(19961421U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "Failed to get access token");
				throw new ErrorException(ErrorValue.PropertyNotFound, 0U);
			}
			return accessToken;
		}

		// Token: 0x0600B1A5 RID: 45477 RVA: 0x0047A6FC File Offset: 0x004788FC
		private void GetQuerySignature(out string querySignature, out long accessTokenTtl)
		{
			try
			{
				SPWOPIHost.GetQuerySignature(this.m_spFile, out querySignature, out accessTokenTtl);
			}
			catch (NotSupportedException)
			{
				ULS.SendTraceTag(17364487U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "Failed to generate QuerySignature");
				throw new ErrorException(ErrorValue.PropertyNotFound, 0U);
			}
		}

		// Token: 0x0600B1A6 RID: 45478 RVA: 0x0047A74C File Offset: 0x0047894C
		private void HandleEnumerateRequest(PropertyEnumerateRequest enumerateRequest)
		{
			throw new ErrorException(new Error(ErrorValue.RequestNotSupported, 0U), 0U);
		}

		// Token: 0x17003551 RID: 13649
		// (get) Token: 0x0600B1A7 RID: 45479 RVA: 0x0047A75B File Offset: 0x0047895B
		// (set) Token: 0x0600B1A8 RID: 45480 RVA: 0x0047A763 File Offset: 0x00478963
		public SPFile SpFile
		{
			get
			{
				return this.m_spFile;
			}
			set
			{
				this.m_spFile = value;
			}
		}

		// Token: 0x040065B5 RID: 26037
		private SPFile m_spFile;
	}
}
