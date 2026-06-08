using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001B74 RID: 7028
	internal sealed class SPSecurityTokenServiceBehaviorV2 : IEndpointBehavior, IClientMessageInspector, ICallContextInitializer
	{
		// Token: 0x060117B1 RID: 71601 RVA: 0x006CB36C File Offset: 0x006C956C
		private SPSecurityTokenServiceBehaviorV2()
		{
		}

		// Token: 0x060117B2 RID: 71602 RVA: 0x006CB374 File Offset: 0x006C9574
		internal static void Attach(ChannelFactory channelFactory)
		{
			if (channelFactory != null)
			{
				channelFactory.Endpoint.Behaviors.Add(SPSecurityTokenServiceBehaviorV2.s_Singleton);
			}
		}

		// Token: 0x060117B3 RID: 71603 RVA: 0x006CB390 File Offset: 0x006C9590
		internal static void Attach(ServiceHostBase serviceHost)
		{
			if (serviceHost != null)
			{
				foreach (ServiceEndpoint serviceEndpoint in serviceHost.Description.Endpoints)
				{
					serviceEndpoint.Behaviors.Add(SPSecurityTokenServiceBehaviorV2.s_Singleton);
				}
			}
		}

		// Token: 0x060117B4 RID: 71604 RVA: 0x006CB3F0 File Offset: 0x006C95F0
		private static bool EnableHeaderBehaviour()
		{
			return !SPSecurityTokenServiceBehavior.EnableHeaderBehaviour();
		}

		// Token: 0x060117B5 RID: 71605 RVA: 0x006CB408 File Offset: 0x006C9608
		internal static bool HasBehaviour(ChannelFactory channelFactory)
		{
			bool flag = false;
			if (channelFactory != null && channelFactory.Endpoint != null && channelFactory.Endpoint.Behaviors != null)
			{
				SPSecurityTokenServiceBehaviorV2 spsecurityTokenServiceBehaviorV = channelFactory.Endpoint.Behaviors.Find<SPSecurityTokenServiceBehaviorV2>();
				if (spsecurityTokenServiceBehaviorV != null)
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060117B6 RID: 71606 RVA: 0x006CB448 File Offset: 0x006C9648
		object ICallContextInitializer.BeforeInvoke(InstanceContext instanceContext, IClientChannel channel, Message message)
		{
			if (SPSecurityTokenServiceBehaviorV2.EnableHeaderBehaviour())
			{
				bool flag = false;
				bool flag2 = false;
				using (new SPMonitoredScope(true, "InitializeSecurityTokenServiceOperationServer", 100U, new ISPScopedPerformanceMonitor[0]))
				{
					if (message != null && message.Headers != null)
					{
						int num = message.Headers.FindHeader("SecurityTokenServiceV2", "http://schemas.microsoft.com/sharepoint/securitytokenservice");
						if (num >= 0)
						{
							SPSecurityTokenServiceHeaderInfoV2 header = message.Headers.GetHeader<SPSecurityTokenServiceHeaderInfoV2>(num);
							if (header != null)
							{
								ULS.CorrelationStart(header.CorrelationId);
								flag = true;
								flag2 = header.DeveloperDashboardIsEnabled;
							}
						}
						else
						{
							ULS.SendTraceTag(25031369U, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Verbose, "Getting SecurityTokenService Headers failed, no correlation ID flow.");
						}
						if (channel != null)
						{
							ULS.SendTraceTag(25031370U, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Medium, "SecurityTokenServiceReceiveRequest: LocalAddress: '{0}' Channel: '{1}' Action: '{2}' MessageId: '{3}'", new object[]
							{
								channel.LocalAddress,
								channel.GetType().FullName,
								message.Headers.Action,
								message.Headers.MessageId
							});
						}
					}
				}
				ULS.SendTraceTag(25031371U, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Medium, "Setting developer dashboard to incoming state. Incoming: '{0}', Current: '{1}'.", new object[]
				{
					flag2,
					DeveloperDashboard.IsEnabled
				});
				SPRequestUsageMonitoredScope sprequestUsageMonitoredScope = new SPRequestUsageMonitoredScope(false, "ExecuteSecurityTokenServiceOperationServer", flag2);
				return new SPSecurityTokenServiceBehaviorV2.SPSecurityTokenServiceCorrelationStateV2(sprequestUsageMonitoredScope, flag);
			}
			ULS.SendTraceTag(25031372U, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Medium, "The V2 behaviour is not enabled so doing nothing.");
			return null;
		}

		// Token: 0x060117B7 RID: 71607 RVA: 0x006CB5C4 File Offset: 0x006C97C4
		void ICallContextInitializer.AfterInvoke(object correlationState)
		{
			if (SPSecurityTokenServiceBehaviorV2.EnableHeaderBehaviour())
			{
				if (correlationState == null)
				{
					return;
				}
				using (new SPMonitoredScope("CleanUpSecurityTokenServiceOperation", 100U, new ISPScopedPerformanceMonitor[0]))
				{
					SPSecurityTokenServiceBehaviorV2.SPSecurityTokenServiceCorrelationStateV2 spsecurityTokenServiceCorrelationStateV = correlationState as SPSecurityTokenServiceBehaviorV2.SPSecurityTokenServiceCorrelationStateV2;
					if (spsecurityTokenServiceCorrelationStateV != null)
					{
						spsecurityTokenServiceCorrelationStateV.Dispose();
					}
					else
					{
						ULS.SendTraceTag(25031373U, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.High, "Not a valid SecurityTokenServiceCorrelationState, Dispose failed in AfterInvoke.");
					}
					return;
				}
			}
			ULS.SendTraceTag(25031374U, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Medium, "The V2 behaviour is not enabled so doing nothing.");
		}

		// Token: 0x060117B8 RID: 71608 RVA: 0x006CB648 File Offset: 0x006C9848
		void IEndpointBehavior.ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
		{
			if (clientRuntime != null)
			{
				clientRuntime.MessageInspectors.Add(this);
			}
		}

		// Token: 0x060117B9 RID: 71609 RVA: 0x006CB65C File Offset: 0x006C985C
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

		// Token: 0x060117BA RID: 71610 RVA: 0x006CB6B8 File Offset: 0x006C98B8
		void IEndpointBehavior.AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
		{
		}

		// Token: 0x060117BB RID: 71611 RVA: 0x006CB6BA File Offset: 0x006C98BA
		void IEndpointBehavior.Validate(ServiceEndpoint endpoint)
		{
		}

		// Token: 0x060117BC RID: 71612 RVA: 0x006CB6BC File Offset: 0x006C98BC
		object IClientMessageInspector.BeforeSendRequest(ref Message request, IClientChannel channel)
		{
			if (SPSecurityTokenServiceBehaviorV2.EnableHeaderBehaviour())
			{
				if (request != null && request.Headers != null && channel != null)
				{
					ULS.SendTraceTag(25031375U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "SecurityTokenServiceSendRequest: RemoteAddress: '{0}' Channel: '{1}' Action: '{2}' MessageId: '{3}'", new object[]
					{
						channel.RemoteAddress,
						channel.GetType().FullName,
						request.Headers.Action,
						request.Headers.MessageId
					});
					using (new SPMonitoredScope("InitializeSecurityTokenServiceOperationCaller", 100U, new ISPScopedPerformanceMonitor[0]))
					{
						SPSecurityTokenServiceHeaderInfoV2 spsecurityTokenServiceHeaderInfoV = SPSecurityTokenServiceHeaderInfoV2.Create();
						if (spsecurityTokenServiceHeaderInfoV != null)
						{
							MessageHeader messageHeader = MessageHeader.CreateHeader("SecurityTokenServiceV2", "http://schemas.microsoft.com/sharepoint/securitytokenservice", spsecurityTokenServiceHeaderInfoV);
							request.Headers.Add(messageHeader);
							ULS.SendTraceTag(25031376U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "The SPSecurityTokenServiceHeaderInfoV2 including the correlation ID was added.");
						}
					}
				}
				SPMonitoredScope spmonitoredScope2 = new SPMonitoredScope("ExecuteSecurityTokenServiceOperationCaller:" + ((request.Headers == null) ? "" : request.Headers.Action));
				return new SPSecurityTokenServiceBehaviorV2.SPSecurityTokenServiceCorrelationStateV2(spmonitoredScope2);
			}
			ULS.SendTraceTag(25031377U, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Medium, "The V2 behaviour is not enabled so doing nothing.");
			return null;
		}

		// Token: 0x060117BD RID: 71613 RVA: 0x006CB7F8 File Offset: 0x006C99F8
		void IClientMessageInspector.AfterReceiveReply(ref Message reply, object correlationState)
		{
			if (SPSecurityTokenServiceBehaviorV2.EnableHeaderBehaviour())
			{
				if (correlationState == null)
				{
					return;
				}
				using (new SPMonitoredScope("CleanUpSecurityTokenServiceOperation", 100U, new ISPScopedPerformanceMonitor[0]))
				{
					SPSecurityTokenServiceBehaviorV2.SPSecurityTokenServiceCorrelationStateV2 spsecurityTokenServiceCorrelationStateV = correlationState as SPSecurityTokenServiceBehaviorV2.SPSecurityTokenServiceCorrelationStateV2;
					if (spsecurityTokenServiceCorrelationStateV != null)
					{
						spsecurityTokenServiceCorrelationStateV.Dispose();
					}
					else
					{
						ULS.SendTraceTag(25031378U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.High, "Not a valid SecurityTokenServiceCorrelationState, Dispose failed in AfterReceiveReply.");
					}
					return;
				}
			}
			ULS.SendTraceTag(25031379U, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Medium, "The V2 behaviour is not enabled so doing nothing.");
		}

		// Token: 0x0400B7DD RID: 47069
		private const uint MonitoredScopeExecutionTimeThresholdInMsecs = 100U;

		// Token: 0x0400B7DE RID: 47070
		private static readonly SPSecurityTokenServiceBehaviorV2 s_Singleton = new SPSecurityTokenServiceBehaviorV2();

		// Token: 0x02001B75 RID: 7029
		private sealed class SPSecurityTokenServiceCorrelationStateV2 : IDisposable
		{
			// Token: 0x060117BF RID: 71615 RVA: 0x006CB888 File Offset: 0x006C9A88
			internal SPSecurityTokenServiceCorrelationStateV2(SPMonitoredScope monitoredScope)
				: this(monitoredScope, false)
			{
			}

			// Token: 0x060117C0 RID: 71616 RVA: 0x006CB892 File Offset: 0x006C9A92
			internal SPSecurityTokenServiceCorrelationStateV2(SPMonitoredScope monitoredScope, bool endUlsCorrelation)
			{
				if (monitoredScope != null)
				{
					this.m_MonitoredScope = monitoredScope;
				}
				this.m_EndUlsCorrelation = endUlsCorrelation;
			}

			// Token: 0x060117C1 RID: 71617 RVA: 0x006CB8AB File Offset: 0x006C9AAB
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

			// Token: 0x0400B7DF RID: 47071
			private SPMonitoredScope m_MonitoredScope;

			// Token: 0x0400B7E0 RID: 47072
			private bool m_EndUlsCorrelation;
		}
	}
}
