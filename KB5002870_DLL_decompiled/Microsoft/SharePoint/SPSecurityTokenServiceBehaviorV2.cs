using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

internal sealed class SPSecurityTokenServiceBehaviorV2 : IEndpointBehavior, IClientMessageInspector, ICallContextInitializer
{
	private sealed class SPSecurityTokenServiceCorrelationStateV2 : IDisposable
	{
		private SPMonitoredScope m_MonitoredScope;

		private bool m_EndUlsCorrelation;

		internal SPSecurityTokenServiceCorrelationStateV2(SPMonitoredScope monitoredScope)
			: this(monitoredScope, endUlsCorrelation: false)
		{
		}

		internal SPSecurityTokenServiceCorrelationStateV2(SPMonitoredScope monitoredScope, bool endUlsCorrelation)
		{
			if (monitoredScope != null)
			{
				m_MonitoredScope = monitoredScope;
			}
			m_EndUlsCorrelation = endUlsCorrelation;
		}

		public void Dispose()
		{
			if (m_MonitoredScope != null)
			{
				m_MonitoredScope.Dispose();
				SPServiceCallCounter.IncrementValue(m_MonitoredScope);
				m_MonitoredScope = null;
			}
			if (m_EndUlsCorrelation)
			{
				ULS.CorrelationEnd();
			}
		}
	}

	private const uint MonitoredScopeExecutionTimeThresholdInMsecs = 100u;

	private static readonly SPSecurityTokenServiceBehaviorV2 s_Singleton = new SPSecurityTokenServiceBehaviorV2();

	private SPSecurityTokenServiceBehaviorV2()
	{
	}

	internal static void Attach(ChannelFactory channelFactory)
	{
		channelFactory?.Endpoint.Behaviors.Add(s_Singleton);
	}

	internal static void Attach(ServiceHostBase serviceHost)
	{
		if (serviceHost == null)
		{
			return;
		}
		foreach (ServiceEndpoint endpoint in serviceHost.Description.Endpoints)
		{
			endpoint.Behaviors.Add(s_Singleton);
		}
	}

	private static bool EnableHeaderBehaviour()
	{
		return !SPSecurityTokenServiceBehavior.EnableHeaderBehaviour();
	}

	internal static bool HasBehaviour(ChannelFactory channelFactory)
	{
		bool result = false;
		if (channelFactory != null && channelFactory.Endpoint != null && channelFactory.Endpoint.Behaviors != null)
		{
			SPSecurityTokenServiceBehaviorV2 sPSecurityTokenServiceBehaviorV = channelFactory.Endpoint.Behaviors.Find<SPSecurityTokenServiceBehaviorV2>();
			if (sPSecurityTokenServiceBehaviorV != null)
			{
				result = true;
			}
		}
		return result;
	}

	object ICallContextInitializer.BeforeInvoke(InstanceContext instanceContext, IClientChannel channel, Message message)
	{
		if (EnableHeaderBehaviour())
		{
			SPRequestUsageMonitoredScope sPRequestUsageMonitoredScope = null;
			bool endUlsCorrelation = false;
			bool flag = false;
			using (new SPMonitoredScope(true, "InitializeSecurityTokenServiceOperationServer", 100u))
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
							endUlsCorrelation = true;
							flag = header.DeveloperDashboardIsEnabled;
						}
					}
					else
					{
						ULS.SendTraceTag(25031369u, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Verbose, "Getting SecurityTokenService Headers failed, no correlation ID flow.");
					}
					if (channel != null)
					{
						ULS.SendTraceTag(25031370u, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Medium, "SecurityTokenServiceReceiveRequest: LocalAddress: '{0}' Channel: '{1}' Action: '{2}' MessageId: '{3}'", channel.LocalAddress, channel.GetType().FullName, message.Headers.Action, message.Headers.MessageId);
					}
				}
			}
			ULS.SendTraceTag(25031371u, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Medium, "Setting developer dashboard to incoming state. Incoming: '{0}', Current: '{1}'.", flag, DeveloperDashboard.IsEnabled);
			sPRequestUsageMonitoredScope = new SPRequestUsageMonitoredScope(clearCorrelationId: false, "ExecuteSecurityTokenServiceOperationServer", flag);
			return new SPSecurityTokenServiceCorrelationStateV2(sPRequestUsageMonitoredScope, endUlsCorrelation);
		}
		ULS.SendTraceTag(25031372u, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Medium, "The V2 behaviour is not enabled so doing nothing.");
		return null;
	}

	void ICallContextInitializer.AfterInvoke(object correlationState)
	{
		if (EnableHeaderBehaviour())
		{
			if (correlationState == null)
			{
				return;
			}
			using (new SPMonitoredScope("CleanUpSecurityTokenServiceOperation", 100u))
			{
				if (correlationState is SPSecurityTokenServiceCorrelationStateV2 sPSecurityTokenServiceCorrelationStateV)
				{
					sPSecurityTokenServiceCorrelationStateV.Dispose();
				}
				else
				{
					ULS.SendTraceTag(25031373u, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.High, "Not a valid SecurityTokenServiceCorrelationState, Dispose failed in AfterInvoke.");
				}
				return;
			}
		}
		ULS.SendTraceTag(25031374u, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Medium, "The V2 behaviour is not enabled so doing nothing.");
	}

	void IEndpointBehavior.ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
	{
		clientRuntime?.MessageInspectors.Add(this);
	}

	void IEndpointBehavior.ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
	{
		if (endpointDispatcher == null)
		{
			return;
		}
		foreach (DispatchOperation operation in endpointDispatcher.DispatchRuntime.Operations)
		{
			operation.CallContextInitializers.Add(this);
		}
	}

	void IEndpointBehavior.AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
	{
	}

	void IEndpointBehavior.Validate(ServiceEndpoint endpoint)
	{
	}

	object IClientMessageInspector.BeforeSendRequest(ref Message request, IClientChannel channel)
	{
		if (EnableHeaderBehaviour())
		{
			if (request != null && request.Headers != null && channel != null)
			{
				ULS.SendTraceTag(25031375u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Medium, "SecurityTokenServiceSendRequest: RemoteAddress: '{0}' Channel: '{1}' Action: '{2}' MessageId: '{3}'", channel.RemoteAddress, channel.GetType().FullName, request.Headers.Action, request.Headers.MessageId);
				using (new SPMonitoredScope("InitializeSecurityTokenServiceOperationCaller", 100u))
				{
					SPSecurityTokenServiceHeaderInfoV2 sPSecurityTokenServiceHeaderInfoV = SPSecurityTokenServiceHeaderInfoV2.Create();
					if (sPSecurityTokenServiceHeaderInfoV != null)
					{
						MessageHeader header = MessageHeader.CreateHeader("SecurityTokenServiceV2", "http://schemas.microsoft.com/sharepoint/securitytokenservice", sPSecurityTokenServiceHeaderInfoV);
						request.Headers.Add(header);
						ULS.SendTraceTag(25031376u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "The SPSecurityTokenServiceHeaderInfoV2 including the correlation ID was added.");
					}
				}
			}
			SPMonitoredScope monitoredScope = new SPMonitoredScope("ExecuteSecurityTokenServiceOperationCaller:" + ((request.Headers == null) ? "" : request.Headers.Action));
			return new SPSecurityTokenServiceCorrelationStateV2(monitoredScope);
		}
		ULS.SendTraceTag(25031377u, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Medium, "The V2 behaviour is not enabled so doing nothing.");
		return null;
	}

	void IClientMessageInspector.AfterReceiveReply(ref Message reply, object correlationState)
	{
		if (EnableHeaderBehaviour())
		{
			if (correlationState == null)
			{
				return;
			}
			using (new SPMonitoredScope("CleanUpSecurityTokenServiceOperation", 100u))
			{
				if (correlationState is SPSecurityTokenServiceCorrelationStateV2 sPSecurityTokenServiceCorrelationStateV)
				{
					sPSecurityTokenServiceCorrelationStateV.Dispose();
				}
				else
				{
					ULS.SendTraceTag(25031378u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.High, "Not a valid SecurityTokenServiceCorrelationState, Dispose failed in AfterReceiveReply.");
				}
				return;
			}
		}
		ULS.SendTraceTag(25031379u, ULSCat.msoulscat_WSS_SecurityTokenService, ULSTraceLevel.Medium, "The V2 behaviour is not enabled so doing nothing.");
	}
}
