using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B84 RID: 2948
	[Guid("F32CA51C-739F-49B9-980E-B1339CB29051")]
	internal class SPTopologyWebServiceApplicationProxy : SPIisWebServiceApplicationProxy, ITopologyWebServiceApplication
	{
		// Token: 0x06007D3B RID: 32059 RVA: 0x00395068 File Offset: 0x00393268
		public SPTopologyWebServiceApplicationProxy()
		{
		}

		// Token: 0x06007D3C RID: 32060 RVA: 0x0039507B File Offset: 0x0039327B
		internal SPTopologyWebServiceApplicationProxy(string name, SPTopologyWebServiceProxy proxy, SPLoadBalancedUri serviceApplicationAddress)
			: base(name, proxy, serviceApplicationAddress.TopologyServiceUri)
		{
			this.m_ApplicationId = serviceApplicationAddress.TopologyId;
		}

		// Token: 0x17002473 RID: 9331
		// (get) Token: 0x06007D3D RID: 32061 RVA: 0x003950A2 File Offset: 0x003932A2
		internal Guid ApplicationId
		{
			get
			{
				return this.m_ApplicationId;
			}
		}

		// Token: 0x17002474 RID: 9332
		// (get) Token: 0x06007D3E RID: 32062 RVA: 0x003950AC File Offset: 0x003932AC
		public override string DisplayName
		{
			get
			{
				return string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("TopologyServiceAppProxyDisplayName", new object[0]), new object[] { this.Name });
			}
		}

		// Token: 0x17002475 RID: 9333
		// (get) Token: 0x06007D3F RID: 32063 RVA: 0x003950E4 File Offset: 0x003932E4
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("TopologyServiceApplicationProxyTypeName", new object[0]);
			}
		}

		// Token: 0x06007D40 RID: 32064 RVA: 0x00395114 File Offset: 0x00393314
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public ReadOnlyCollection<Uri> GetEndPoints(Guid serviceId)
		{
			if (serviceId.Equals(Guid.Empty))
			{
				throw new ArgumentNullException("serviceId");
			}
			ReadOnlyCollection<Uri> endpointList = null;
			SPFarm farm = base.Farm;
			if (null == farm)
			{
				throw new InvalidOperationException();
			}
			SPTopologyWebServiceApplication sptopologyWebServiceApplication = farm.GetObject(this.m_ApplicationId) as SPTopologyWebServiceApplication;
			IServiceEndpoint serviceEndpoint = null;
			ISharedServiceApplication sharedServiceApplication = farm.GetObject(serviceId) as ISharedServiceApplication;
			if (sharedServiceApplication != null)
			{
				serviceEndpoint = sharedServiceApplication.DefaultEndpoint;
				if (serviceEndpoint == null)
				{
					ULS.SendTraceTag(1668101496U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The application with id '{0}' has been found, but the default endpoint is null.", new object[] { serviceId.ToString() });
					throw new InvalidOperationException(SPResource.GetString("ApplicationDefaultEndpointNull", new object[0]));
				}
			}
			if (null != sptopologyWebServiceApplication && serviceEndpoint != null)
			{
				List<Uri> list = new List<Uri>(serviceEndpoint.ListenUris);
				endpointList = new ReadOnlyCollection<Uri>(list);
			}
			else
			{
				for (int i = 0; i < 5; i++)
				{
					try
					{
						this.ExecuteOnChannel("SPTopologyWebServiceApplicationProxy.GetEndPoints", delegate(ITopologyWebServiceApplication channel)
						{
							endpointList = channel.GetEndPoints(serviceId);
						});
						break;
					}
					catch
					{
						if (4 <= i)
						{
							throw;
						}
					}
				}
			}
			return endpointList;
		}

		// Token: 0x06007D41 RID: 32065 RVA: 0x0039526C File Offset: 0x0039346C
		public ReadOnlyCollection<SPSharedServiceApplicationInfo> EnumerateSharedServiceApplications()
		{
			ReadOnlyCollection<SPSharedServiceApplicationInfo> readOnlyCollection2;
			using (new SPMonitoredScope("ExecuteOnChannel: SPTopologyWebServiceApplicationProxy.EnumerateSharedServiceApplications"))
			{
				SPServiceLoadBalancerContext spserviceLoadBalancerContext = this.m_LoadBalancer.BeginOperation();
				ReadOnlyCollection<SPSharedServiceApplicationInfo> readOnlyCollection = SPTopologyWebServiceApplicationProxy.EnumerateSharedServiceApplications(spserviceLoadBalancerContext.EndpointAddress, spserviceLoadBalancerContext);
				readOnlyCollection2 = readOnlyCollection;
			}
			return readOnlyCollection2;
		}

		// Token: 0x06007D42 RID: 32066 RVA: 0x003952C0 File Offset: 0x003934C0
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		internal static ReadOnlyCollection<SPSharedServiceApplicationInfo> EnumerateSharedServiceApplications(Uri endpointAddress, SPServiceLoadBalancerContext loadBalancerContext)
		{
			ReadOnlyCollection<SPSharedServiceApplicationInfo> readOnlyCollection = null;
			try
			{
				IChannel channel = (IChannel)SPTopologyWebServiceApplicationProxy.StaticGetChannel(endpointAddress);
				try
				{
					readOnlyCollection = ((ITopologyWebServiceApplication)channel).EnumerateSharedServiceApplications();
					channel.Close();
				}
				catch (Exception ex)
				{
					SPTopologyWebServiceApplicationProxy.ProcessCommonExceptions(endpointAddress, "SPTopologyWebServiceApplicationProxy.EnumerateSharedServiceApplications", ex, loadBalancerContext);
					throw;
				}
				finally
				{
					if (channel.State != CommunicationState.Closed)
					{
						channel.Abort();
					}
				}
			}
			finally
			{
				if (loadBalancerContext != null)
				{
					loadBalancerContext.EndOperation();
				}
			}
			return readOnlyCollection;
		}

		// Token: 0x06007D43 RID: 32067 RVA: 0x00395348 File Offset: 0x00393548
		private void ExecuteOnChannel(string operationName, SPTopologyWebServiceApplicationProxy.CodeBlock codeBlock)
		{
			using (new SPMonitoredScope("ExecuteOnChannel:" + operationName))
			{
				SPServiceLoadBalancerContext spserviceLoadBalancerContext = this.m_LoadBalancer.BeginOperation();
				try
				{
					IChannel channel = (IChannel)this.GetChannel(spserviceLoadBalancerContext.EndpointAddress);
					try
					{
						codeBlock((ITopologyWebServiceApplication)channel);
						channel.Close();
					}
					catch (Exception ex)
					{
						SPTopologyWebServiceApplicationProxy.ProcessCommonExceptions(spserviceLoadBalancerContext.EndpointAddress, operationName, ex, spserviceLoadBalancerContext);
						throw;
					}
					finally
					{
						if (channel.State != CommunicationState.Closed)
						{
							channel.Abort();
						}
					}
				}
				finally
				{
					spserviceLoadBalancerContext.EndOperation();
				}
			}
		}

		// Token: 0x06007D44 RID: 32068 RVA: 0x00395404 File Offset: 0x00393604
		private static ITopologyWebServiceApplication StaticGetChannel(Uri address)
		{
			EndpointAddress endpointAddress = new EndpointAddress(address, new AddressHeader[0]);
			ChannelFactory<ITopologyWebServiceApplication> channelFactory = SPTopologyWebServiceApplicationProxy.CreateChannelFactory<ITopologyWebServiceApplication>("");
			return channelFactory.CreateChannelActingAsLoggedOnUser<ITopologyWebServiceApplication>(endpointAddress);
		}

		// Token: 0x06007D45 RID: 32069 RVA: 0x00395430 File Offset: 0x00393630
		private ITopologyWebServiceApplication GetChannel(Uri address)
		{
			EndpointAddress endpointAddress = new EndpointAddress(address, new AddressHeader[0]);
			if (this.m_ChannelFactory == null)
			{
				lock (this.m_ChannelFactoryLock)
				{
					if (this.m_ChannelFactory == null)
					{
						this.m_ChannelFactory = SPTopologyWebServiceApplicationProxy.CreateChannelFactory<ITopologyWebServiceApplication>("");
					}
				}
			}
			return this.m_ChannelFactory.CreateChannelActingAsLoggedOnUser<ITopologyWebServiceApplication>(endpointAddress);
		}

		// Token: 0x06007D46 RID: 32070 RVA: 0x003954A4 File Offset: 0x003936A4
		private static ChannelFactory<T> CreateChannelFactory<T>(string endpointConfigurationName)
		{
			string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\Topology");
			Configuration configuration = ClientConfigurationManager.OpenClientConfiguration(currentGenericSetupPath);
			ConfigurationChannelFactory<T> configurationChannelFactory = new ConfigurationChannelFactory<T>(endpointConfigurationName, configuration, null);
			configurationChannelFactory.ConfigureCredentials<T>(SPServiceAuthenticationMode.Claims);
			return configurationChannelFactory;
		}

		// Token: 0x06007D47 RID: 32071 RVA: 0x003954D4 File Offset: 0x003936D4
		private static void ProcessCommonExceptions(Uri endpointAddress, string operationName, Exception ex, SPServiceLoadBalancerContext context)
		{
			FaultException<SPTopologyWebServiceApplicationFault> faultException = ex as FaultException<SPTopologyWebServiceApplicationFault>;
			if (faultException != null)
			{
				string faultReason = faultException.Detail.FaultReason;
				ULS.SendTraceTag(1702261300U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An exception occurred when calling {0} on service {1} : {2}", new object[] { operationName, endpointAddress, faultReason });
				throw new InvalidOperationException(faultReason);
			}
			ULS.SendTraceTag(1702261301U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An exception occurred when calling {0} on service {1} : {2}", new object[]
			{
				operationName,
				endpointAddress,
				ex.ToString()
			});
			if (ex is FaultException)
			{
				return;
			}
			if (ex is CommunicationException || ex is TimeoutException)
			{
				context.Status = SPServiceLoadBalancerStatus.Failed;
			}
		}

		// Token: 0x06007D48 RID: 32072 RVA: 0x00395578 File Offset: 0x00393778
		public override void Provision()
		{
			ULS.SendTraceTag(862746681U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning the topology web service application proxy");
			base.Provision();
			SPConnectedServiceApplicationCollection spconnectedServiceApplicationCollection = new SPConnectedServiceApplicationCollection(this);
			SPConnectedServiceApplication spconnectedServiceApplication = new SPConnectedServiceApplication(this.m_ApplicationId.ToString(), this.m_ApplicationId, this.ServiceEndpointUri, this);
			spconnectedServiceApplication = spconnectedServiceApplicationCollection.Ensure(spconnectedServiceApplication);
			this.m_LoadBalancer = new SPRoundRobinServiceLoadBalancer(this.ServiceEndpointUri, spconnectedServiceApplication.Id);
			this.m_LoadBalancer.Provision();
			this.Update();
			ULS.SendTraceTag(862746723U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully provisioned the topology web service application proxy");
		}

		// Token: 0x06007D49 RID: 32073 RVA: 0x00395614 File Offset: 0x00393814
		public override void Unprovision(bool deleteData)
		{
			SPConnectedServiceApplicationCollection spconnectedServiceApplicationCollection = new SPConnectedServiceApplicationCollection(this);
			if (spconnectedServiceApplicationCollection.Count > 1)
			{
				throw new InvalidOperationException(SPResource.GetString("SystemServiceApplicationProxyCannotBeDeleted", new object[0]));
			}
			ULS.SendTraceTag(862746730U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning the topology web service application proxy");
			this.m_LoadBalancer.Unprovision();
			base.Unprovision(deleteData);
			ULS.SendTraceTag(862746982U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully unprovisioned the topology web service application proxy");
		}

		// Token: 0x06007D4A RID: 32074 RVA: 0x00395688 File Offset: 0x00393888
		public override void Delete()
		{
			SPConnectedServiceApplicationCollection spconnectedServiceApplicationCollection = new SPConnectedServiceApplicationCollection(this);
			if (spconnectedServiceApplicationCollection.Count > 1)
			{
				throw new InvalidOperationException(SPResource.GetString("SystemServiceApplicationProxyCannotBeDeleted", new object[0]));
			}
			base.Delete();
		}

		// Token: 0x0400466A RID: 18026
		private const string EndpointConfigurationName = "";

		// Token: 0x0400466B RID: 18027
		[Persisted]
		private SPRoundRobinServiceLoadBalancer m_LoadBalancer;

		// Token: 0x0400466C RID: 18028
		[Persisted]
		private Guid m_ApplicationId;

		// Token: 0x0400466D RID: 18029
		private ChannelFactory<ITopologyWebServiceApplication> m_ChannelFactory;

		// Token: 0x0400466E RID: 18030
		private object m_ChannelFactoryLock = new object();

		// Token: 0x02000B85 RID: 2949
		// (Invoke) Token: 0x06007D4C RID: 32076
		private delegate void CodeBlock(ITopologyWebServiceApplication serviceApplication);
	}
}
