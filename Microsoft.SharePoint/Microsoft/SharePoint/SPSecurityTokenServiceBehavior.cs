using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001B71 RID: 7025
	internal sealed class SPSecurityTokenServiceBehavior : IEndpointBehavior, IClientMessageInspector, ICallContextInitializer
	{
		// Token: 0x0601179B RID: 71579 RVA: 0x006CAD60 File Offset: 0x006C8F60
		private SPSecurityTokenServiceBehavior()
		{
		}

		// Token: 0x0601179C RID: 71580 RVA: 0x006CAD68 File Offset: 0x006C8F68
		internal static void Attach(ChannelFactory channelFactory)
		{
			if (channelFactory != null)
			{
				channelFactory.Endpoint.Behaviors.Add(SPSecurityTokenServiceBehavior.s_Singleton);
			}
		}

		// Token: 0x0601179D RID: 71581 RVA: 0x006CAD84 File Offset: 0x006C8F84
		internal static void Attach(ServiceHostBase serviceHost)
		{
			if (serviceHost != null)
			{
				foreach (ServiceEndpoint serviceEndpoint in serviceHost.Description.Endpoints)
				{
					serviceEndpoint.Behaviors.Add(SPSecurityTokenServiceBehavior.s_Singleton);
				}
			}
		}

		// Token: 0x0601179E RID: 71582 RVA: 0x006CADE4 File Offset: 0x006C8FE4
		internal static bool EnableHeaderBehaviour()
		{
			return !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenUseNewSecurityTokenServiceHeader) || !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenIncludeNewSecurityTokenServiceHeader);
		}

		// Token: 0x0601179F RID: 71583 RVA: 0x006CAE18 File Offset: 0x006C9018
		internal static bool HasBehaviour(ChannelFactory channelFactory)
		{
			bool flag = false;
			if (channelFactory != null && channelFactory.Endpoint != null && channelFactory.Endpoint.Behaviors != null)
			{
				SPSecurityTokenServiceBehavior spsecurityTokenServiceBehavior = channelFactory.Endpoint.Behaviors.Find<SPSecurityTokenServiceBehavior>();
				if (spsecurityTokenServiceBehavior != null)
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060117A0 RID: 71584 RVA: 0x006CAE58 File Offset: 0x006C9058
		internal static bool AttacheBhaviour()
		{
			return !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenExcluseOldSecurityTokenServiceHeader) || !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenIncludeNewSecurityTokenServiceHeader) || !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenIncludeNewSecurityTokenServiceHeader);
		}

		// Token: 0x060117A1 RID: 71585 RVA: 0x006CAE9C File Offset: 0x006C909C
		object ICallContextInitializer.BeforeInvoke(InstanceContext instanceContext, IClientChannel channel, Message message)
		{
			if (SPSecurityTokenServiceBehavior.EnableHeaderBehaviour())
			{
				bool flag = false;
				using (new SPMonitoredScope(true, "InitializeSecurityTokenServiceOperationServer", 100U, new ISPScopedPerformanceMonitor[0]))
				{
					if (message != null && message.Headers != null)
					{
						int num = message.Headers.FindHeader("SecurityTokenService", "http://schemas.microsoft.com/sharepoint/securitytokenservice");
						if (num >= 0)
						{
							SPSecurityTokenServiceHeaderInfo header = message.Headers.GetHeader<SPSecurityTokenServiceHeaderInfo>(num);
							if (header != null)
							{
								ULS.CorrelationStart(header.CorrelationId);
								flag = true;
							}
						}
						else
						{
							ULS.SendTraceTag(1050082U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Getting SecurityTokenService Headers failed, no correlation ID flow.");
						}
						if (channel != null)
						{
							ULS.SendTraceTag(1050083U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SecurityTokenServiceReceiveRequest: LocalAddress: '{0}' Channel: '{1}' Action: '{2}' MessageId: '{3}'", new object[]
							{
								channel.LocalAddress,
								channel.GetType().FullName,
								message.Headers.Action,
								message.Headers.MessageId
							});
						}
					}
				}
				SPRequestUsageMonitoredScope sprequestUsageMonitoredScope = new SPRequestUsageMonitoredScope(false, "ExecuteSecurityTokenServiceOperationServer");
				return new SPSecurityTokenServiceBehavior.SPSecurityTokenServiceCorrelationState(sprequestUsageMonitoredScope, flag);
			}
			ULS.SendTraceTag(25031364U, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Medium, "The V1 behaviour is not enabled so doing nothing.");
			return null;
		}

		// Token: 0x060117A2 RID: 71586 RVA: 0x006CAFD0 File Offset: 0x006C91D0
		void ICallContextInitializer.AfterInvoke(object correlationState)
		{
			if (SPSecurityTokenServiceBehavior.EnableHeaderBehaviour())
			{
				if (correlationState == null)
				{
					return;
				}
				using (new SPMonitoredScope("CleanUpSecurityTokenServiceOperation", 100U, new ISPScopedPerformanceMonitor[0]))
				{
					SPSecurityTokenServiceBehavior.SPSecurityTokenServiceCorrelationState spsecurityTokenServiceCorrelationState = correlationState as SPSecurityTokenServiceBehavior.SPSecurityTokenServiceCorrelationState;
					if (spsecurityTokenServiceCorrelationState != null)
					{
						spsecurityTokenServiceCorrelationState.Dispose();
					}
					else
					{
						ULS.SendTraceTag(1050112U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Not a valid SecurityTokenServiceCorrelationState, Dispose failed in AfterInvoke.");
					}
					return;
				}
			}
			ULS.SendTraceTag(25031365U, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Medium, "The V1 behaviour is not enabled so doing nothing.");
		}

		// Token: 0x060117A3 RID: 71587 RVA: 0x006CB054 File Offset: 0x006C9254
		void IEndpointBehavior.ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
		{
			if (clientRuntime != null)
			{
				clientRuntime.MessageInspectors.Add(this);
			}
		}

		// Token: 0x060117A4 RID: 71588 RVA: 0x006CB068 File Offset: 0x006C9268
		void IEndpointBehavior.ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
		{
			if (endpointDispatcher != null)
			{
				foreach (DispatchOperation dispatchOperation in endpointDispatcher.DispatchRuntime.Operations)
				{
					dispatchOperation.CallContextInitializers.Add(this);
				}
			}
		}

		// Token: 0x060117A5 RID: 71589 RVA: 0x006CB0C4 File Offset: 0x006C92C4
		void IEndpointBehavior.AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
		{
		}

		// Token: 0x060117A6 RID: 71590 RVA: 0x006CB0C6 File Offset: 0x006C92C6
		void IEndpointBehavior.Validate(ServiceEndpoint endpoint)
		{
		}

		// Token: 0x060117A7 RID: 71591 RVA: 0x006CB0C8 File Offset: 0x006C92C8
		object IClientMessageInspector.BeforeSendRequest(ref Message request, IClientChannel channel)
		{
			if (SPSecurityTokenServiceBehavior.EnableHeaderBehaviour())
			{
				if (request != null && request.Headers != null && channel != null)
				{
					ULS.SendTraceTag(1050113U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SecurityTokenServiceSendRequest: RemoteAddress: '{0}' Channel: '{1}' Action: '{2}' MessageId: '{3}'", new object[]
					{
						channel.RemoteAddress,
						channel.GetType().FullName,
						request.Headers.Action,
						request.Headers.MessageId
					});
					using (new SPMonitoredScope("InitializeSecurityTokenServiceOperationCaller", 100U, new ISPScopedPerformanceMonitor[0]))
					{
						SPSecurityTokenServiceHeaderInfo spsecurityTokenServiceHeaderInfo = SPSecurityTokenServiceHeaderInfo.Create();
						if (spsecurityTokenServiceHeaderInfo != null)
						{
							MessageHeader messageHeader = MessageHeader.CreateHeader("SecurityTokenService", "http://schemas.microsoft.com/sharepoint/securitytokenservice", spsecurityTokenServiceHeaderInfo);
							request.Headers.Add(messageHeader);
							ULS.SendTraceTag(1050114U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The SecurityTokenServiceHeaderInfo including the correlation ID was added.");
						}
					}
				}
				SPMonitoredScope spmonitoredScope2 = new SPMonitoredScope("ExecuteSecurityTokenServiceOperationCaller:" + ((request.Headers == null) ? "" : request.Headers.Action));
				return new SPSecurityTokenServiceBehavior.SPSecurityTokenServiceCorrelationState(spmonitoredScope2);
			}
			ULS.SendTraceTag(25031366U, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Medium, "The V1 behaviour is not enabled so doing nothing.");
			return null;
		}

		// Token: 0x060117A8 RID: 71592 RVA: 0x006CB204 File Offset: 0x006C9404
		void IClientMessageInspector.AfterReceiveReply(ref Message reply, object correlationState)
		{
			if (SPSecurityTokenServiceBehavior.EnableHeaderBehaviour())
			{
				if (correlationState == null)
				{
					return;
				}
				using (new SPMonitoredScope("CleanUpSecurityTokenServiceOperation", 100U, new ISPScopedPerformanceMonitor[0]))
				{
					SPSecurityTokenServiceBehavior.SPSecurityTokenServiceCorrelationState spsecurityTokenServiceCorrelationState = correlationState as SPSecurityTokenServiceBehavior.SPSecurityTokenServiceCorrelationState;
					if (spsecurityTokenServiceCorrelationState != null)
					{
						spsecurityTokenServiceCorrelationState.Dispose();
					}
					else
					{
						ULS.SendTraceTag(1050115U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Not a valid SecurityTokenServiceCorrelationState, Dispose failed in AfterReceiveReply.");
					}
					return;
				}
			}
			ULS.SendTraceTag(25031367U, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Medium, "The V1 behaviour is not enabled so doing nothing.");
		}

		// Token: 0x0400B7D5 RID: 47061
		private const uint MonitoredScopeExecutionTimeThresholdInMsecs = 100U;

		// Token: 0x0400B7D6 RID: 47062
		private static readonly SPSecurityTokenServiceBehavior s_Singleton = new SPSecurityTokenServiceBehavior();

		// Token: 0x02001B72 RID: 7026
		private sealed class SPSecurityTokenServiceCorrelationState : IDisposable
		{
			// Token: 0x060117AA RID: 71594 RVA: 0x006CB294 File Offset: 0x006C9494
			internal SPSecurityTokenServiceCorrelationState(SPMonitoredScope monitoredScope)
				: this(monitoredScope, false)
			{
			}

			// Token: 0x060117AB RID: 71595 RVA: 0x006CB29E File Offset: 0x006C949E
			internal SPSecurityTokenServiceCorrelationState(SPMonitoredScope monitoredScope, bool endUlsCorrelation)
			{
				if (monitoredScope != null)
				{
					this.m_MonitoredScope = monitoredScope;
				}
				this.m_EndUlsCorrelation = endUlsCorrelation;
			}

			// Token: 0x060117AC RID: 71596 RVA: 0x006CB2B7 File Offset: 0x006C94B7
			public void Dispose()
			{
				if (this.m_MonitoredScope != null)
				{
					this.m_MonitoredScope.Dispose();
					SPServiceCallCounter.IncrementValue(this.m_MonitoredScope);
					this.m_MonitoredScope = null;
				}
				if (this.m_EndUlsCorrelation)
				{
					ULS.CorrelationEnd();
				}
			}

			// Token: 0x0400B7D7 RID: 47063
			private SPMonitoredScope m_MonitoredScope;

			// Token: 0x0400B7D8 RID: 47064
			private bool m_EndUlsCorrelation;
		}
	}
}
