using System;
using System.Globalization;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Diagnostics.Service;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

internal sealed class SPServiceContextBehavior : IEndpointBehavior, IClientMessageInspector, ICallContextInitializer
{
	private sealed class SPServiceContextCorrelationState : IDisposable
	{
		private SPMonitoredScope m_MonitoredScope;

		private SPServiceCallUsageEntry m_ServiceCallUsageEntry;

		private SPServiceContextScope m_ServiceContextScope;

		internal SPMonitoredScope MonitoredScope => m_MonitoredScope;

		internal SPServiceCallUsageEntry ServiceCallUsageEntry => m_ServiceCallUsageEntry;

		internal SPServiceContextCorrelationState(SPMonitoredScope monitoredScope, SPServiceCallUsageEntry serviceCallUsageEntry)
		{
			m_MonitoredScope = monitoredScope;
			m_ServiceCallUsageEntry = serviceCallUsageEntry;
		}

		internal SPServiceContextCorrelationState(SPMonitoredScope monitoredScope, SPServiceContextScope serviceContextScope)
		{
			m_MonitoredScope = monitoredScope;
			m_ServiceContextScope = serviceContextScope;
		}

		public void Dispose()
		{
			if (m_MonitoredScope != null)
			{
				m_MonitoredScope.Dispose();
				m_MonitoredScope = null;
			}
			if (m_ServiceContextScope != null)
			{
				m_ServiceContextScope.Dispose();
				m_ServiceContextScope = null;
			}
		}
	}

	private const uint MonitoredScopeExecutionTimeThresholdInMsecs = 100u;

	private const string UserAgentHeaderName = "user-agent";

	private const string ClientRequestIDParameterName = "client-request-id";

	private static readonly SPServiceContextBehavior Singleton = new SPServiceContextBehavior();

	private SPServiceContextBehavior()
	{
	}

	internal static void Attach(ChannelFactory channelFactory)
	{
		channelFactory.Endpoint.Behaviors.Add(Singleton);
	}

	internal static void Attach(ServiceHostBase serviceHost)
	{
		foreach (ServiceEndpoint endpoint in serviceHost.Description.Endpoints)
		{
			endpoint.Behaviors.Add(Singleton);
		}
	}

	private static SPRequestUsageEntry CreateMonitoredScopeUsageEntry(IClientChannel channel, Message message)
	{
		SPRequestUsageEntry sPRequestUsageEntry = new SPRequestUsageEntry();
		SPServiceContext current = SPServiceContext.Current;
		if (null != current)
		{
			sPRequestUsageEntry.SiteSubscriptionId = current.SiteSubscriptionId;
		}
		if (channel != null)
		{
			EndpointAddress localAddress = channel.LocalAddress;
			if (null != localAddress && null != localAddress.Uri)
			{
				sPRequestUsageEntry.ServerUrl = localAddress.Uri.GetLeftPart(UriPartial.Authority);
				sPRequestUsageEntry.DocNameAndPath = localAddress.Uri.AbsolutePath;
			}
		}
		OperationContext current2 = OperationContext.Current;
		if (current2 != null && current2.IncomingMessageProperties != null)
		{
			object value = null;
			if (current2.IncomingMessageProperties.TryGetValue(RemoteEndpointMessageProperty.Name, out value) && value is RemoteEndpointMessageProperty remoteEndpointMessageProperty)
			{
				sPRequestUsageEntry.UserAddress = remoteEndpointMessageProperty.Address;
			}
			if (current2.IncomingMessageProperties.TryGetValue(HttpRequestMessageProperty.Name, out value) && value is HttpRequestMessageProperty httpRequestMessageProperty)
			{
				sPRequestUsageEntry.UserAgent = httpRequestMessageProperty.Headers["user-agent"];
			}
		}
		if (message != null && message.Headers != null)
		{
			sPRequestUsageEntry.Title = message.Headers.Action;
		}
		ServiceSecurityContext current3 = ServiceSecurityContext.Current;
		if (current3 != null)
		{
			IIdentity primaryIdentity = current3.PrimaryIdentity;
			IClaimsIdentity val = (IClaimsIdentity)((primaryIdentity is IClaimsIdentity) ? primaryIdentity : null);
			if (val != null)
			{
				IClaimsIdentity val2 = val;
				IClaimsIdentity val3 = null;
				while ((val3 = val2.Actor) != null)
				{
					val2 = val3;
				}
			}
			if (val != null)
			{
				if (!((IIdentity)val).IsAuthenticated || string.IsNullOrEmpty(((IIdentity)val).Name))
				{
					ULS.SendTraceTag(5006750u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "WcfReceiveRequest: Anonymous user request.");
					sPRequestUsageEntry.User = string.Empty;
					sPRequestUsageEntry.UserKey = "anonymous";
				}
				else
				{
					sPRequestUsageEntry.User = SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim((IIdentity)val);
					sPRequestUsageEntry.UserKey = SPUtility.GetFullUserKeyFromIdentityNoThrow(val);
				}
			}
		}
		return sPRequestUsageEntry;
	}

	object ICallContextInitializer.BeforeInvoke(InstanceContext instanceContext, IClientChannel channel, Message message)
	{
		SPMonitoredScope sPMonitoredScope = null;
		SPServiceContextScope serviceContextScope = null;
		SPServiceContextHeaderInfo sPServiceContextHeaderInfo = null;
		using (new SPMonitoredScope(true, "InitializeWcfServerOperation", 100u))
		{
			int num = message.Headers.FindHeader("ServiceContext", "http://schemas.microsoft.com/sharepoint/servicecontext");
			if (num >= 0)
			{
				sPServiceContextHeaderInfo = message.Headers.GetHeader<SPServiceContextHeaderInfo>(num);
				if (sPServiceContextHeaderInfo != null)
				{
					Utility.SetThreadCulture(sPServiceContextHeaderInfo.RegionCultureInfo, sPServiceContextHeaderInfo.LanguageCultureInfo, force: true);
					SPIisWebServiceApplication current = SPIisWebServiceApplication.Current;
					if (null != current && sPServiceContextHeaderInfo.SiteSubscriptionId.HasValue)
					{
						SPSiteSubscriptionIdentifier siteSubscriptionId = new SPSiteSubscriptionIdentifier(sPServiceContextHeaderInfo.SiteSubscriptionId.Value);
						SPServiceContext context = SPServiceContext.GetContext(current.ServiceApplicationProxyGroup, siteSubscriptionId);
						serviceContextScope = new SPServiceContextScope(context);
					}
				}
			}
			OperationContext.Current?.Extensions.Add(new SPServiceDiagnosticsContext());
		}
		if (sPServiceContextHeaderInfo != null)
		{
			string text = ((channel == null) ? string.Empty : (" (" + channel.LocalAddress.ToString() + ")"));
			sPMonitoredScope = new SPRequestUsageMonitoredScope(sPServiceContextHeaderInfo, "ExecuteWcfServerOperation" + text);
			SPRequestUsageEntry requestEntry = CreateMonitoredScopeUsageEntry(channel, message);
			((SPRequestUsageMonitoredScope)sPMonitoredScope).CollectUsageData(requestEntry);
		}
		else
		{
			sPMonitoredScope = new SPMonitoredScope("ExecuteWcfServerOperation");
		}
		if (message.Headers != null && channel != null)
		{
			ULS.SendTraceTag(1698000226u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WcfReceiveRequest: LocalAddress: '{0}' Channel: '{1}' Action: '{2}' MessageId: '{3}'", channel.LocalAddress, channel.GetType().FullName, message.Headers.Action, message.Headers.MessageId);
		}
		return new SPServiceContextCorrelationState(sPMonitoredScope, serviceContextScope);
	}

	void ICallContextInitializer.AfterInvoke(object correlationState)
	{
		if (correlationState is SPServiceContextCorrelationState sPServiceContextCorrelationState)
		{
			ULS.FlushMicroTrace();
			SPRequestUsageMonitoredScope sPRequestUsageMonitoredScope = sPServiceContextCorrelationState.MonitoredScope as SPRequestUsageMonitoredScope;
			sPServiceContextCorrelationState.Dispose();
			if (sPRequestUsageMonitoredScope != null)
			{
				SetResourceConsumptionHeader(sPRequestUsageMonitoredScope);
			}
		}
	}

	void IEndpointBehavior.ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
	{
		clientRuntime.MessageInspectors.Add(this);
	}

	void IEndpointBehavior.ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
	{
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
		if (request.Headers != null && channel != null)
		{
			ULS.SendTraceTag(1698000227u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WcfSendRequest: RemoteAddress: '{0}' Channel: '{1}' Action: '{2}' MessageId: '{3}'", channel.RemoteAddress, channel.GetType().FullName, request.Headers.Action, request.Headers.MessageId);
		}
		SPMonitoredScope monitoredScope = new SPMonitoredScope("ExecuteWcfOperation:" + ((request.Headers == null) ? "" : request.Headers.Action));
		SPServiceContextHeaderInfo value = SPServiceContextHeaderInfo.Create();
		SPServiceCallUsageEntry serviceCallUsageEntry = null;
		using (new SPMonitoredScope("InitializeWcfOperation", 100u))
		{
			try
			{
				serviceCallUsageEntry = SPServiceCallUsageEntry.Create(request);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2369095u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to create the service call usage entry.  Exception details: {0}", ex.ToString());
			}
			MessageHeader header = MessageHeader.CreateHeader("ServiceContext", "http://schemas.microsoft.com/sharepoint/servicecontext", value);
			request.Headers.Add(header);
			SetUserAgent(request);
		}
		return new SPServiceContextCorrelationState(monitoredScope, serviceCallUsageEntry);
	}

	void IClientMessageInspector.AfterReceiveReply(ref Message reply, object correlationState)
	{
		SPServiceContextCorrelationState sPServiceContextCorrelationState = correlationState as SPServiceContextCorrelationState;
		if (reply != null && sPServiceContextCorrelationState != null && sPServiceContextCorrelationState.MonitoredScope != null)
		{
			SPServiceCallCounter.IncrementValue(sPServiceContextCorrelationState.MonitoredScope);
			ProcessResourceConsumptionHeader(reply, sPServiceContextCorrelationState);
			if (sPServiceContextCorrelationState.ServiceCallUsageEntry != null)
			{
				SPExecutionTimeCounter monitor = sPServiceContextCorrelationState.MonitoredScope.GetMonitor<SPExecutionTimeCounter>();
				if (monitor != null)
				{
					sPServiceContextCorrelationState.ServiceCallUsageEntry.ClientDuration = (int)monitor.ElapsedTime.TotalMilliseconds;
				}
				SPServiceCallUsageManager.WriteUsageEntry(sPServiceContextCorrelationState.ServiceCallUsageEntry);
			}
		}
		sPServiceContextCorrelationState?.Dispose();
	}

	private void ProcessResourceConsumptionHeader(Message reply, SPServiceContextCorrelationState correlationState)
	{
		int num = reply.Headers.FindHeader("ServiceResourceConsumption", "http://schemas.microsoft.com/sharepoint/servicecontext");
		if (num < 0)
		{
			return;
		}
		SPServiceResourceConsumptionHeaderInfo header = reply.Headers.GetHeader<SPServiceResourceConsumptionHeaderInfo>(num);
		SPFarm local = SPFarm.Local;
		if (local == null || !local.Properties.ContainsKey("DontAttributeSharedServiceResourcesToCaller"))
		{
			SPMonitoredScope current = SPMonitoredScope.Current;
			if (current != null)
			{
				SPSqlQueryCounter.AddDataToScope(header.TotalSqlQueryCount, header.TotalSqlQueryDuration, current);
				SPCPUCycleData.AddDataToScope(header.CPUMCycles >> 20, current);
				SPMemoryData.AddDataToScope(current, header.ManagedMemoryBytes, header.ManagedMemoryBytesLOH);
			}
		}
		if (correlationState.ServiceCallUsageEntry != null)
		{
			correlationState.ServiceCallUsageEntry.ServerDuration = (int)header.ServerDuration;
			correlationState.ServiceCallUsageEntry.ServerName = header.ServerName;
		}
	}

	private void SetResourceConsumptionHeader(SPRequestUsageMonitoredScope scope)
	{
		if (scope == null || scope.UsageEntry == null)
		{
			return;
		}
		SPServiceResourceConsumptionHeaderInfo value = SPServiceResourceConsumptionHeaderInfo.Create(scope.UsageEntry);
		MessageHeader header = MessageHeader.CreateHeader("ServiceResourceConsumption", "http://schemas.microsoft.com/sharepoint/servicecontext", value);
		if (OperationContext.Current != null && OperationContext.Current.OutgoingMessageHeaders != null)
		{
			int num = OperationContext.Current.OutgoingMessageHeaders.FindHeader("ServiceResourceConsumption", "http://schemas.microsoft.com/sharepoint/servicecontext");
			if (num == -1)
			{
				OperationContext.Current.OutgoingMessageHeaders.Add(header);
			}
		}
	}

	private void SetUserAgent(Message request)
	{
		if (request == null)
		{
			return;
		}
		object value = null;
		if (request.Properties.TryGetValue(HttpRequestMessageProperty.Name, out value))
		{
			if (value is HttpRequestMessageProperty { Headers: not null } httpRequestMessageProperty)
			{
				string existingUserAgent = httpRequestMessageProperty.Headers["user-agent"];
				string value2 = BuildUserAgent(existingUserAgent);
				httpRequestMessageProperty.Headers["user-agent"] = value2;
			}
		}
		else
		{
			HttpRequestMessageProperty httpRequestMessageProperty2 = new HttpRequestMessageProperty();
			string value3 = BuildUserAgent(string.Empty);
			httpRequestMessageProperty2.Headers["user-agent"] = value3;
			request.Properties.Add(HttpRequestMessageProperty.Name, httpRequestMessageProperty2);
		}
	}

	private string BuildUserAgent(string existingUserAgent)
	{
		Guid guid = ULS.CorrelationGetVisibleID();
		string text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
		{
			"client-request-id",
			guid.ToString()
		});
		if (!string.IsNullOrEmpty(existingUserAgent))
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2] { existingUserAgent, text });
		}
		return text;
	}
}
