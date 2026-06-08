using System;
using System.Globalization;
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

namespace Microsoft.SharePoint
{
	// Token: 0x02000B75 RID: 2933
	internal sealed class SPServiceContextBehavior : IEndpointBehavior, IClientMessageInspector, ICallContextInitializer
	{
		// Token: 0x06007CD8 RID: 31960 RVA: 0x003935F8 File Offset: 0x003917F8
		private SPServiceContextBehavior()
		{
		}

		// Token: 0x06007CD9 RID: 31961 RVA: 0x00393600 File Offset: 0x00391800
		internal static void Attach(ChannelFactory channelFactory)
		{
			channelFactory.Endpoint.Behaviors.Add(SPServiceContextBehavior.Singleton);
		}

		// Token: 0x06007CDA RID: 31962 RVA: 0x00393618 File Offset: 0x00391818
		internal static void Attach(ServiceHostBase serviceHost)
		{
			foreach (ServiceEndpoint serviceEndpoint in serviceHost.Description.Endpoints)
			{
				serviceEndpoint.Behaviors.Add(SPServiceContextBehavior.Singleton);
			}
		}

		// Token: 0x06007CDB RID: 31963 RVA: 0x00393674 File Offset: 0x00391874
		private static SPRequestUsageEntry CreateMonitoredScopeUsageEntry(IClientChannel channel, Message message)
		{
			SPRequestUsageEntry sprequestUsageEntry = new SPRequestUsageEntry();
			SPServiceContext spserviceContext = SPServiceContext.Current;
			if (null != spserviceContext)
			{
				sprequestUsageEntry.SiteSubscriptionId = spserviceContext.SiteSubscriptionId;
			}
			if (channel != null)
			{
				EndpointAddress localAddress = channel.LocalAddress;
				if (null != localAddress && null != localAddress.Uri)
				{
					sprequestUsageEntry.ServerUrl = localAddress.Uri.GetLeftPart(UriPartial.Authority);
					sprequestUsageEntry.DocNameAndPath = localAddress.Uri.AbsolutePath;
				}
			}
			OperationContext operationContext = OperationContext.Current;
			if (operationContext != null && operationContext.IncomingMessageProperties != null)
			{
				object obj = null;
				if (operationContext.IncomingMessageProperties.TryGetValue(RemoteEndpointMessageProperty.Name, out obj))
				{
					RemoteEndpointMessageProperty remoteEndpointMessageProperty = obj as RemoteEndpointMessageProperty;
					if (remoteEndpointMessageProperty != null)
					{
						sprequestUsageEntry.UserAddress = remoteEndpointMessageProperty.Address;
					}
				}
				if (operationContext.IncomingMessageProperties.TryGetValue(HttpRequestMessageProperty.Name, out obj))
				{
					HttpRequestMessageProperty httpRequestMessageProperty = obj as HttpRequestMessageProperty;
					if (httpRequestMessageProperty != null)
					{
						sprequestUsageEntry.UserAgent = httpRequestMessageProperty.Headers["user-agent"];
					}
				}
			}
			if (message != null && message.Headers != null)
			{
				sprequestUsageEntry.Title = message.Headers.Action;
			}
			ServiceSecurityContext serviceSecurityContext = ServiceSecurityContext.Current;
			if (serviceSecurityContext != null)
			{
				IClaimsIdentity claimsIdentity = serviceSecurityContext.PrimaryIdentity as IClaimsIdentity;
				if (claimsIdentity != null)
				{
					IClaimsIdentity claimsIdentity2 = claimsIdentity;
					IClaimsIdentity actor;
					while ((actor = claimsIdentity2.Actor) != null)
					{
						claimsIdentity2 = actor;
					}
				}
				if (claimsIdentity != null)
				{
					if (!claimsIdentity.IsAuthenticated || string.IsNullOrEmpty(claimsIdentity.Name))
					{
						ULS.SendTraceTag(5006750U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "WcfReceiveRequest: Anonymous user request.");
						sprequestUsageEntry.User = string.Empty;
						sprequestUsageEntry.UserKey = "anonymous";
					}
					else
					{
						sprequestUsageEntry.User = SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim(claimsIdentity);
						sprequestUsageEntry.UserKey = SPUtility.GetFullUserKeyFromIdentityNoThrow(claimsIdentity);
					}
				}
			}
			return sprequestUsageEntry;
		}

		// Token: 0x06007CDC RID: 31964 RVA: 0x00393824 File Offset: 0x00391A24
		object ICallContextInitializer.BeforeInvoke(InstanceContext instanceContext, IClientChannel channel, Message message)
		{
			SPServiceContextScope spserviceContextScope = null;
			SPServiceContextHeaderInfo spserviceContextHeaderInfo = null;
			using (new SPMonitoredScope(true, "InitializeWcfServerOperation", 100U, new ISPScopedPerformanceMonitor[0]))
			{
				int num = message.Headers.FindHeader("ServiceContext", "http://schemas.microsoft.com/sharepoint/servicecontext");
				if (num >= 0)
				{
					spserviceContextHeaderInfo = message.Headers.GetHeader<SPServiceContextHeaderInfo>(num);
					if (spserviceContextHeaderInfo != null)
					{
						Utility.SetThreadCulture(spserviceContextHeaderInfo.RegionCultureInfo, spserviceContextHeaderInfo.LanguageCultureInfo, true);
						SPIisWebServiceApplication spiisWebServiceApplication = SPIisWebServiceApplication.Current;
						if (null != spiisWebServiceApplication && spserviceContextHeaderInfo.SiteSubscriptionId != null)
						{
							SPSiteSubscriptionIdentifier spsiteSubscriptionIdentifier = new SPSiteSubscriptionIdentifier(spserviceContextHeaderInfo.SiteSubscriptionId.Value);
							SPServiceContext context = SPServiceContext.GetContext(spiisWebServiceApplication.ServiceApplicationProxyGroup, spsiteSubscriptionIdentifier);
							spserviceContextScope = new SPServiceContextScope(context);
						}
					}
				}
				OperationContext operationContext = OperationContext.Current;
				if (operationContext != null)
				{
					operationContext.Extensions.Add(new SPServiceDiagnosticsContext());
				}
			}
			SPMonitoredScope spmonitoredScope2;
			if (spserviceContextHeaderInfo != null)
			{
				string text = ((channel == null) ? string.Empty : (" (" + channel.LocalAddress.ToString() + ")"));
				spmonitoredScope2 = new SPRequestUsageMonitoredScope(spserviceContextHeaderInfo, "ExecuteWcfServerOperation" + text);
				SPRequestUsageEntry sprequestUsageEntry = SPServiceContextBehavior.CreateMonitoredScopeUsageEntry(channel, message);
				((SPRequestUsageMonitoredScope)spmonitoredScope2).CollectUsageData(sprequestUsageEntry);
			}
			else
			{
				spmonitoredScope2 = new SPMonitoredScope("ExecuteWcfServerOperation");
			}
			if (message.Headers != null && channel != null)
			{
				ULS.SendTraceTag(1698000226U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WcfReceiveRequest: LocalAddress: '{0}' Channel: '{1}' Action: '{2}' MessageId: '{3}'", new object[]
				{
					channel.LocalAddress,
					channel.GetType().FullName,
					message.Headers.Action,
					message.Headers.MessageId
				});
			}
			return new SPServiceContextBehavior.SPServiceContextCorrelationState(spmonitoredScope2, spserviceContextScope);
		}

		// Token: 0x06007CDD RID: 31965 RVA: 0x003939DC File Offset: 0x00391BDC
		void ICallContextInitializer.AfterInvoke(object correlationState)
		{
			SPServiceContextBehavior.SPServiceContextCorrelationState spserviceContextCorrelationState = correlationState as SPServiceContextBehavior.SPServiceContextCorrelationState;
			if (spserviceContextCorrelationState != null)
			{
				ULS.FlushMicroTrace();
				SPRequestUsageMonitoredScope sprequestUsageMonitoredScope = spserviceContextCorrelationState.MonitoredScope as SPRequestUsageMonitoredScope;
				spserviceContextCorrelationState.Dispose();
				if (sprequestUsageMonitoredScope != null)
				{
					this.SetResourceConsumptionHeader(sprequestUsageMonitoredScope);
				}
			}
		}

		// Token: 0x06007CDE RID: 31966 RVA: 0x00393A15 File Offset: 0x00391C15
		void IEndpointBehavior.ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
		{
			clientRuntime.MessageInspectors.Add(this);
		}

		// Token: 0x06007CDF RID: 31967 RVA: 0x00393A24 File Offset: 0x00391C24
		void IEndpointBehavior.ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
		{
			foreach (DispatchOperation dispatchOperation in endpointDispatcher.DispatchRuntime.Operations)
			{
				dispatchOperation.CallContextInitializers.Add(this);
			}
		}

		// Token: 0x06007CE0 RID: 31968 RVA: 0x00393A7C File Offset: 0x00391C7C
		void IEndpointBehavior.AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
		{
		}

		// Token: 0x06007CE1 RID: 31969 RVA: 0x00393A7E File Offset: 0x00391C7E
		void IEndpointBehavior.Validate(ServiceEndpoint endpoint)
		{
		}

		// Token: 0x06007CE2 RID: 31970 RVA: 0x00393A80 File Offset: 0x00391C80
		object IClientMessageInspector.BeforeSendRequest(ref Message request, IClientChannel channel)
		{
			if (request.Headers != null && channel != null)
			{
				ULS.SendTraceTag(1698000227U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WcfSendRequest: RemoteAddress: '{0}' Channel: '{1}' Action: '{2}' MessageId: '{3}'", new object[]
				{
					channel.RemoteAddress,
					channel.GetType().FullName,
					request.Headers.Action,
					request.Headers.MessageId
				});
			}
			SPMonitoredScope spmonitoredScope = new SPMonitoredScope("ExecuteWcfOperation:" + ((request.Headers == null) ? "" : request.Headers.Action));
			SPServiceContextHeaderInfo spserviceContextHeaderInfo = SPServiceContextHeaderInfo.Create();
			SPServiceCallUsageEntry spserviceCallUsageEntry = null;
			using (new SPMonitoredScope("InitializeWcfOperation", 100U, new ISPScopedPerformanceMonitor[0]))
			{
				try
				{
					spserviceCallUsageEntry = SPServiceCallUsageEntry.Create(request);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2369095U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to create the service call usage entry.  Exception details: {0}", new object[] { ex.ToString() });
				}
				MessageHeader messageHeader = MessageHeader.CreateHeader("ServiceContext", "http://schemas.microsoft.com/sharepoint/servicecontext", spserviceContextHeaderInfo);
				request.Headers.Add(messageHeader);
				this.SetUserAgent(request);
			}
			return new SPServiceContextBehavior.SPServiceContextCorrelationState(spmonitoredScope, spserviceCallUsageEntry);
		}

		// Token: 0x06007CE3 RID: 31971 RVA: 0x00393BCC File Offset: 0x00391DCC
		void IClientMessageInspector.AfterReceiveReply(ref Message reply, object correlationState)
		{
			SPServiceContextBehavior.SPServiceContextCorrelationState spserviceContextCorrelationState = correlationState as SPServiceContextBehavior.SPServiceContextCorrelationState;
			if (reply != null && spserviceContextCorrelationState != null && spserviceContextCorrelationState.MonitoredScope != null)
			{
				SPServiceCallCounter.IncrementValue(spserviceContextCorrelationState.MonitoredScope);
				this.ProcessResourceConsumptionHeader(reply, spserviceContextCorrelationState);
				if (spserviceContextCorrelationState.ServiceCallUsageEntry != null)
				{
					SPExecutionTimeCounter monitor = spserviceContextCorrelationState.MonitoredScope.GetMonitor<SPExecutionTimeCounter>();
					if (monitor != null)
					{
						spserviceContextCorrelationState.ServiceCallUsageEntry.ClientDuration = (int)monitor.ElapsedTime.TotalMilliseconds;
					}
					SPServiceCallUsageManager.WriteUsageEntry(spserviceContextCorrelationState.ServiceCallUsageEntry);
				}
			}
			if (spserviceContextCorrelationState != null)
			{
				spserviceContextCorrelationState.Dispose();
			}
		}

		// Token: 0x06007CE4 RID: 31972 RVA: 0x00393C48 File Offset: 0x00391E48
		private void ProcessResourceConsumptionHeader(Message reply, SPServiceContextBehavior.SPServiceContextCorrelationState correlationState)
		{
			int num = reply.Headers.FindHeader("ServiceResourceConsumption", "http://schemas.microsoft.com/sharepoint/servicecontext");
			if (num >= 0)
			{
				SPServiceResourceConsumptionHeaderInfo header = reply.Headers.GetHeader<SPServiceResourceConsumptionHeaderInfo>(num);
				SPFarm local = SPFarm.Local;
				if (local == null || !local.Properties.ContainsKey("DontAttributeSharedServiceResourcesToCaller"))
				{
					SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
					if (spmonitoredScope != null)
					{
						SPSqlQueryCounter.AddDataToScope(header.TotalSqlQueryCount, header.TotalSqlQueryDuration, spmonitoredScope);
						SPCPUCycleData.AddDataToScope(header.CPUMCycles >> 20, spmonitoredScope);
						SPMemoryData.AddDataToScope(spmonitoredScope, header.ManagedMemoryBytes, header.ManagedMemoryBytesLOH, null);
					}
				}
				if (correlationState.ServiceCallUsageEntry != null)
				{
					correlationState.ServiceCallUsageEntry.ServerDuration = (int)header.ServerDuration;
					correlationState.ServiceCallUsageEntry.ServerName = header.ServerName;
				}
			}
		}

		// Token: 0x06007CE5 RID: 31973 RVA: 0x00393D14 File Offset: 0x00391F14
		private void SetResourceConsumptionHeader(SPRequestUsageMonitoredScope scope)
		{
			if (scope != null && scope.UsageEntry != null)
			{
				SPServiceResourceConsumptionHeaderInfo spserviceResourceConsumptionHeaderInfo = SPServiceResourceConsumptionHeaderInfo.Create(scope.UsageEntry);
				MessageHeader messageHeader = MessageHeader.CreateHeader("ServiceResourceConsumption", "http://schemas.microsoft.com/sharepoint/servicecontext", spserviceResourceConsumptionHeaderInfo);
				if (OperationContext.Current != null && OperationContext.Current.OutgoingMessageHeaders != null)
				{
					int num = OperationContext.Current.OutgoingMessageHeaders.FindHeader("ServiceResourceConsumption", "http://schemas.microsoft.com/sharepoint/servicecontext");
					if (num == -1)
					{
						OperationContext.Current.OutgoingMessageHeaders.Add(messageHeader);
					}
				}
			}
		}

		// Token: 0x06007CE6 RID: 31974 RVA: 0x00393D8C File Offset: 0x00391F8C
		private void SetUserAgent(Message request)
		{
			if (request == null)
			{
				return;
			}
			object obj = null;
			if (request.Properties.TryGetValue(HttpRequestMessageProperty.Name, out obj))
			{
				HttpRequestMessageProperty httpRequestMessageProperty = obj as HttpRequestMessageProperty;
				if (httpRequestMessageProperty != null && httpRequestMessageProperty.Headers != null)
				{
					string text = httpRequestMessageProperty.Headers["user-agent"];
					string text2 = this.BuildUserAgent(text);
					httpRequestMessageProperty.Headers["user-agent"] = text2;
					return;
				}
			}
			else
			{
				HttpRequestMessageProperty httpRequestMessageProperty2 = new HttpRequestMessageProperty();
				string text3 = this.BuildUserAgent(string.Empty);
				httpRequestMessageProperty2.Headers["user-agent"] = text3;
				request.Properties.Add(HttpRequestMessageProperty.Name, httpRequestMessageProperty2);
			}
		}

		// Token: 0x06007CE7 RID: 31975 RVA: 0x00393E2C File Offset: 0x0039202C
		private string BuildUserAgent(string existingUserAgent)
		{
			Guid guid = ULS.CorrelationGetVisibleID();
			string text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
			{
				"client-request-id",
				guid.ToString()
			});
			if (!string.IsNullOrEmpty(existingUserAgent))
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[] { existingUserAgent, text });
			}
			return text;
		}

		// Token: 0x04004644 RID: 17988
		private const uint MonitoredScopeExecutionTimeThresholdInMsecs = 100U;

		// Token: 0x04004645 RID: 17989
		private const string UserAgentHeaderName = "user-agent";

		// Token: 0x04004646 RID: 17990
		private const string ClientRequestIDParameterName = "client-request-id";

		// Token: 0x04004647 RID: 17991
		private static readonly SPServiceContextBehavior Singleton = new SPServiceContextBehavior();

		// Token: 0x02000B76 RID: 2934
		private sealed class SPServiceContextCorrelationState : IDisposable
		{
			// Token: 0x17002452 RID: 9298
			// (get) Token: 0x06007CE9 RID: 31977 RVA: 0x00393EA4 File Offset: 0x003920A4
			internal SPMonitoredScope MonitoredScope
			{
				get
				{
					return this.m_MonitoredScope;
				}
			}

			// Token: 0x17002453 RID: 9299
			// (get) Token: 0x06007CEA RID: 31978 RVA: 0x00393EAC File Offset: 0x003920AC
			internal SPServiceCallUsageEntry ServiceCallUsageEntry
			{
				get
				{
					return this.m_ServiceCallUsageEntry;
				}
			}

			// Token: 0x06007CEB RID: 31979 RVA: 0x00393EB4 File Offset: 0x003920B4
			internal SPServiceContextCorrelationState(SPMonitoredScope monitoredScope, SPServiceCallUsageEntry serviceCallUsageEntry)
			{
				this.m_MonitoredScope = monitoredScope;
				this.m_ServiceCallUsageEntry = serviceCallUsageEntry;
			}

			// Token: 0x06007CEC RID: 31980 RVA: 0x00393ECA File Offset: 0x003920CA
			internal SPServiceContextCorrelationState(SPMonitoredScope monitoredScope, SPServiceContextScope serviceContextScope)
			{
				this.m_MonitoredScope = monitoredScope;
				this.m_ServiceContextScope = serviceContextScope;
			}

			// Token: 0x06007CED RID: 31981 RVA: 0x00393EE0 File Offset: 0x003920E0
			public void Dispose()
			{
				if (this.m_MonitoredScope != null)
				{
					this.m_MonitoredScope.Dispose();
					this.m_MonitoredScope = null;
				}
				if (this.m_ServiceContextScope != null)
				{
					this.m_ServiceContextScope.Dispose();
					this.m_ServiceContextScope = null;
				}
			}

			// Token: 0x04004648 RID: 17992
			private SPMonitoredScope m_MonitoredScope;

			// Token: 0x04004649 RID: 17993
			private SPServiceCallUsageEntry m_ServiceCallUsageEntry;

			// Token: 0x0400464A RID: 17994
			private SPServiceContextScope m_ServiceContextScope;
		}
	}
}
