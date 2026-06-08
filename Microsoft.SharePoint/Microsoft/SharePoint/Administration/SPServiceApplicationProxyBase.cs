using System;
using System.Configuration;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B63 RID: 2915
	internal abstract class SPServiceApplicationProxyBase<IServiceApplication> : SPIisWebServiceApplicationProxy
	{
		// Token: 0x06007C35 RID: 31797 RVA: 0x0038FE43 File Offset: 0x0038E043
		public SPServiceApplicationProxyBase()
		{
		}

		// Token: 0x06007C36 RID: 31798 RVA: 0x0038FE56 File Offset: 0x0038E056
		internal SPServiceApplicationProxyBase(string name, SPIisWebServiceProxy serviceProxy, Uri serviceApplicationAddress)
			: base(name, serviceProxy, serviceApplicationAddress)
		{
		}

		// Token: 0x17002423 RID: 9251
		// (get) Token: 0x06007C37 RID: 31799
		protected abstract SPRoundRobinServiceLoadBalancer LoadBalancer { get; }

		// Token: 0x06007C38 RID: 31800 RVA: 0x0038FE6C File Offset: 0x0038E06C
		public override void Provision()
		{
			this.LoadBalancer.Provision();
			base.Provision();
			this.Update();
		}

		// Token: 0x06007C39 RID: 31801 RVA: 0x0038FE85 File Offset: 0x0038E085
		public override void Unprovision(bool deleteData)
		{
			this.LoadBalancer.Unprovision();
			base.Unprovision(deleteData);
			this.Update();
		}

		// Token: 0x06007C3A RID: 31802 RVA: 0x0038FEA0 File Offset: 0x0038E0A0
		protected void ExecuteOnChannel(bool requireDelegation, Action<IServiceApplication> codeBlock)
		{
			SPServiceLoadBalancerContext spserviceLoadBalancerContext = this.LoadBalancer.BeginOperation();
			try
			{
				IChannel channel = (IChannel)((object)this.GetChannel(requireDelegation, spserviceLoadBalancerContext.EndpointAddress));
				try
				{
					codeBlock((IServiceApplication)((object)channel));
					channel.Close();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(295371U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception returned from back end service. {0}", new object[] { ex.ToString() });
					throw this.ProcessServiceCallException(ex, spserviceLoadBalancerContext);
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

		// Token: 0x06007C3B RID: 31803 RVA: 0x0038FF5C File Offset: 0x0038E15C
		private IServiceApplication GetChannel(bool requireDelegation, Uri address)
		{
			EndpointAddress endpointAddress = new EndpointAddress(address, new AddressHeader[0]);
			string endpointConfigurationName = this.GetEndpointConfigurationName(address);
			if (this.m_ChannelFactory == null || !endpointConfigurationName.Equals(this.m_EndpointConfigurationName))
			{
				lock (this.m_ChannelFactoryLock)
				{
					if (this.m_ChannelFactory == null || !endpointConfigurationName.Equals(this.m_EndpointConfigurationName))
					{
						this.m_ChannelFactory = this.CreateChannelFactory<IServiceApplication>(endpointConfigurationName);
						this.m_EndpointConfigurationName = endpointConfigurationName;
					}
				}
			}
			if (requireDelegation)
			{
				return this.m_ChannelFactory.CreateChannelActingAsLoggedOnUser<IServiceApplication>(endpointAddress);
			}
			return this.m_ChannelFactory.CreateChannelAsProcess<IServiceApplication>(endpointAddress);
		}

		// Token: 0x06007C3C RID: 31804 RVA: 0x00390008 File Offset: 0x0038E208
		private ChannelFactory<T> CreateChannelFactory<T>(string endpointConfigurationName)
		{
			string clientConfigurationPath = this.GetClientConfigurationPath();
			Configuration configuration = this.OpenClientConfiguration(clientConfigurationPath);
			ConfigurationChannelFactory<T> configurationChannelFactory = new ConfigurationChannelFactory<T>(endpointConfigurationName, configuration, null);
			configurationChannelFactory.ConfigureCredentials<T>(SPServiceAuthenticationMode.Claims);
			return configurationChannelFactory;
		}

		// Token: 0x06007C3D RID: 31805
		protected abstract string GetEndpointConfigurationName(Uri address);

		// Token: 0x06007C3E RID: 31806 RVA: 0x00390035 File Offset: 0x0038E235
		protected virtual Exception ProcessServiceCallException(Exception ex, SPServiceLoadBalancerContext context)
		{
			return ex;
		}

		// Token: 0x06007C3F RID: 31807
		protected abstract string GetClientConfigurationPath();

		// Token: 0x040045FB RID: 17915
		private string m_EndpointConfigurationName;

		// Token: 0x040045FC RID: 17916
		private ChannelFactory<IServiceApplication> m_ChannelFactory;

		// Token: 0x040045FD RID: 17917
		private object m_ChannelFactoryLock = new object();
	}
}
