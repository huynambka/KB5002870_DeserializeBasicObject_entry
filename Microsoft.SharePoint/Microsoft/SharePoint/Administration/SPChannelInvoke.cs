using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B2A RID: 2858
	internal class SPChannelInvoke<TChannel> : IDisposable where TChannel : class
	{
		// Token: 0x06007A5E RID: 31326 RVA: 0x00386388 File Offset: 0x00384588
		internal SPChannelInvoke(SPChannelInvokeSettings channelInvokeSettings)
		{
			if (channelInvokeSettings == null)
			{
				throw new ArgumentNullException("channelInvokeSettings");
			}
			this.Settings = channelInvokeSettings;
		}

		// Token: 0x1700239D RID: 9117
		// (get) Token: 0x06007A5F RID: 31327 RVA: 0x003863B0 File Offset: 0x003845B0
		// (set) Token: 0x06007A60 RID: 31328 RVA: 0x003863B8 File Offset: 0x003845B8
		internal SPChannelInvokeSettings Settings { get; private set; }

		// Token: 0x06007A61 RID: 31329 RVA: 0x003863C4 File Offset: 0x003845C4
		public void Dispose()
		{
			if (!this.hasBeenDisposed)
			{
				lock (this.syncRoot)
				{
					if (!this.hasBeenDisposed && this.channelFactories != null)
					{
						foreach (ChannelFactory<TChannel> channelFactory in this.channelFactories.Values)
						{
							SPChannelInvoke<TChannel>.CloseOrAbortCommunicationObject(channelFactory);
						}
						this.channelFactories = null;
						this.hasBeenDisposed = true;
					}
				}
			}
		}

		// Token: 0x06007A62 RID: 31330 RVA: 0x0038646C File Offset: 0x0038466C
		internal void ExecuteOnChannel(Action<TChannel> codeBlock)
		{
			this.ExecuteOnChannel("Execute", codeBlock, this.Settings);
		}

		// Token: 0x06007A63 RID: 31331 RVA: 0x00386480 File Offset: 0x00384680
		internal void ExecuteOnChannel(string operationName, Action<TChannel> codeBlock)
		{
			this.ExecuteOnChannel(operationName, codeBlock, this.Settings);
		}

		// Token: 0x06007A64 RID: 31332 RVA: 0x00386490 File Offset: 0x00384690
		internal void ExecuteOnChannel(string operationName, Action<TChannel> codeBlock, SPChannelInvokeSettings channelInvokeSettings)
		{
			this.ValidateNotDisposed();
			if (string.IsNullOrWhiteSpace(operationName))
			{
				throw new ArgumentNullException("operationName");
			}
			if (codeBlock == null)
			{
				throw new ArgumentNullException("codeBlock");
			}
			if (channelInvokeSettings == null)
			{
				throw new ArgumentNullException("channelInvokeSettings");
			}
			if (channelInvokeSettings.ClientConfiguration == null)
			{
				throw new ArgumentNullException("channelInvokeSettings", typeof(Configuration).ToString());
			}
			if (channelInvokeSettings.ServiceLoadBalancer == null)
			{
				throw new ArgumentNullException("channelInvokeSettings", typeof(SPServiceLoadBalancer).ToString());
			}
			SPServiceLoadBalancerContext spserviceLoadBalancerContext = null;
			TChannel tchannel = default(TChannel);
			bool flag = false;
			HashSet<Uri> hashSet = new HashSet<Uri>();
			Uri uri = null;
			int num = 0;
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			do
			{
				try
				{
					using (new SPMonitoredScope("SPChannelInvoke::" + operationName))
					{
						spserviceLoadBalancerContext = channelInvokeSettings.ServiceLoadBalancer.BeginOperation();
						uri = spserviceLoadBalancerContext.EndpointAddress;
						if (uri == null)
						{
							ULS.SendTraceTag(4543048U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPChannelInvoke::{0}::{1} -- Load balancer context returned a NULL endpoint address.", new object[] { operationName, num });
							throw new InvalidOperationException(SPResource.GetString("InvalidArgumentText", new object[] { "loadBalancerContext.EndpointAddress" }));
						}
						uri = channelInvokeSettings.EndpointAddressModifier(uri);
						if (hashSet.Contains(uri))
						{
							num = 3;
							ULS.SendTraceTag(4543049U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPChannelInvoke::{0}::{1} -- Load balancer returned a PREVIOUS endpoint [{2}]. Getting channel for one last retry.", new object[] { operationName, num, uri });
						}
						else
						{
							num = 1;
							ULS.SendTraceTag(4543050U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPChannelInvoke::{0}::{1} -- Getting channel from NEW endpoint [{2}].", new object[] { operationName, num, uri });
						}
						tchannel = this.GetChannel(uri, channelInvokeSettings.ClientConfiguration, channelInvokeSettings.RequireDelegation);
						ULS.SendTraceTag(4543051U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPChannelInvoke::{0}::{1} -- Executing code block on endpoint [{2}].", new object[] { operationName, num, uri });
						long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
						codeBlock(tchannel);
						flag = false;
						stopwatch.Stop();
						long num2 = stopwatch.ElapsedMilliseconds - elapsedMilliseconds;
						ULS.SendTraceTag(4543052U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPChannelInvoke::{0}::{1} -- Code block executed on endpoint [{2}]. CurrentElapsedTime(ms): {3} TotalElapsedTime(ms): {4}", new object[] { operationName, num, uri, num2, stopwatch.ElapsedMilliseconds });
					}
				}
				catch (TimeoutException ex)
				{
					ULS.SendTraceTag(4543053U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPChannelInvoke::{0}::{1} -- TimeoutException occurred: {2}", new object[]
					{
						operationName,
						num,
						ex.ToString()
					});
					if (spserviceLoadBalancerContext != null)
					{
						spserviceLoadBalancerContext.Status = SPServiceLoadBalancerStatus.Failed;
					}
					flag = true;
					if (num >= 2)
					{
						throw;
					}
				}
				catch (FaultException ex2)
				{
					ULS.SendTraceTag(4543054U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPChannelInvoke::{0}::{1} -- FaultException occurred: {2}", new object[]
					{
						operationName,
						num,
						ex2.ToString()
					});
					throw;
				}
				catch (CommunicationException ex3)
				{
					ULS.SendTraceTag(4543055U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPChannelInvoke::{0}::{1} -- CommunicationException occurred: {2}", new object[]
					{
						operationName,
						num,
						ex3.ToString()
					});
					if (spserviceLoadBalancerContext != null)
					{
						spserviceLoadBalancerContext.Status = SPServiceLoadBalancerStatus.Failed;
					}
					flag = ex3 is ChannelTerminatedException || ex3 is EndpointNotFoundException || ex3 is ServerTooBusyException;
					if (!flag || num >= 2)
					{
						throw;
					}
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(4543056U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "SPChannelInvoke::{0}::{1} -- Exception occurred: {2}", new object[]
					{
						operationName,
						num,
						ex4.ToString()
					});
					if (spserviceLoadBalancerContext != null)
					{
						spserviceLoadBalancerContext.Status = SPServiceLoadBalancerStatus.Failed;
					}
					throw;
				}
				finally
				{
					num++;
					SPChannelInvoke<TChannel>.CloseOrAbortCommunicationObject(tchannel as IChannel);
					hashSet.Add(uri);
					if (spserviceLoadBalancerContext != null)
					{
						spserviceLoadBalancerContext.EndOperation();
					}
				}
			}
			while (flag && num <= 2);
		}

		// Token: 0x06007A65 RID: 31333 RVA: 0x0038693C File Offset: 0x00384B3C
		private TChannel GetChannel(Uri address, Configuration clientConfiguration, bool requireDelegation)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			if (clientConfiguration == null)
			{
				throw new ArgumentNullException("clientConfiguration");
			}
			TChannel tchannel = default(TChannel);
			string endpointConfigurationName = SPChannelInvoke<TChannel>.GetEndpointConfigurationName(address);
			ChannelFactory<TChannel> channelFactory = this.GetChannelFactory(endpointConfigurationName, clientConfiguration);
			EndpointAddress endpointAddress = new EndpointAddress(address, new AddressHeader[0]);
			try
			{
				if (requireDelegation)
				{
					ULS.SendTraceTag(4543057U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPChannelInvoke::GetChannel -- Creating channel for current user on endpoint [{0}].", new object[] { address });
					tchannel = channelFactory.CreateChannelActingAsLoggedOnUser<TChannel>(endpointAddress);
				}
				else
				{
					ULS.SendTraceTag(4543058U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPChannelInvoke::GetChannel -- Creating channel for current process on endpoint [{0}].", new object[] { address });
					tchannel = channelFactory.CreateChannelAsProcess<TChannel>(endpointAddress);
				}
				ULS.SendTraceTag(4543059U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPChannelInvoke::GetChannel -- Created channel on endpoint [{0}].", new object[] { address });
			}
			catch
			{
				lock (this.syncRoot)
				{
					this.channelFactories.Remove(endpointConfigurationName);
				}
				throw;
			}
			return tchannel;
		}

		// Token: 0x06007A66 RID: 31334 RVA: 0x00386A64 File Offset: 0x00384C64
		private ChannelFactory<TChannel> GetChannelFactory(string configurationName, Configuration clientConfiguration)
		{
			if (string.IsNullOrEmpty(configurationName))
			{
				throw new ArgumentNullException("configurationName");
			}
			if (clientConfiguration == null)
			{
				throw new ArgumentNullException("clientConfiguration");
			}
			if (this.channelFactories == null)
			{
				lock (this.syncRoot)
				{
					if (this.channelFactories == null)
					{
						this.channelFactories = new Dictionary<string, ChannelFactory<TChannel>>();
					}
				}
			}
			ChannelFactory<TChannel> channelFactory = null;
			if (!this.channelFactories.TryGetValue(configurationName, out channelFactory))
			{
				lock (this.syncRoot)
				{
					if (!this.channelFactories.TryGetValue(configurationName, out channelFactory))
					{
						using (new SPMonitoredScope("SPChannelInvoke::GetChannelFactory -- Creating channel factory for client configuration named:" + configurationName))
						{
							channelFactory = new ConfigurationChannelFactory<TChannel>(configurationName, clientConfiguration, null);
							channelFactory.ConfigureCredentials<TChannel>(SPServiceAuthenticationMode.Claims);
						}
						this.channelFactories.Add(configurationName, channelFactory);
					}
				}
			}
			return channelFactory;
		}

		// Token: 0x06007A67 RID: 31335 RVA: 0x00386B70 File Offset: 0x00384D70
		private static string GetEndpointConfigurationName(Uri address)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			string text;
			if (address.Scheme == Uri.UriSchemeHttp)
			{
				text = "http";
			}
			else
			{
				if (!(address.Scheme == Uri.UriSchemeHttps))
				{
					throw new ArgumentOutOfRangeException("address", address.Scheme, null);
				}
				text = "https";
			}
			return text;
		}

		// Token: 0x06007A68 RID: 31336 RVA: 0x00386BDC File Offset: 0x00384DDC
		private static void CloseOrAbortCommunicationObject(ICommunicationObject communicationObject)
		{
			if (communicationObject == null)
			{
				return;
			}
			try
			{
				if (communicationObject.State != CommunicationState.Closed)
				{
					if (communicationObject.State == CommunicationState.Opened)
					{
						communicationObject.Close();
					}
					else
					{
						communicationObject.Abort();
					}
				}
			}
			catch (TimeoutException)
			{
				communicationObject.Abort();
			}
			catch (CommunicationException)
			{
				communicationObject.Abort();
			}
			catch (ObjectDisposedException)
			{
			}
		}

		// Token: 0x06007A69 RID: 31337 RVA: 0x00386C4C File Offset: 0x00384E4C
		private void ValidateNotDisposed()
		{
			if (this.hasBeenDisposed)
			{
				lock (this.syncRoot)
				{
					if (this.hasBeenDisposed)
					{
						throw new ObjectDisposedException(typeof(SPChannelInvoke<TChannel>).ToString());
					}
				}
			}
		}

		// Token: 0x04004552 RID: 17746
		private object syncRoot = new object();

		// Token: 0x04004553 RID: 17747
		private bool hasBeenDisposed;

		// Token: 0x04004554 RID: 17748
		private Dictionary<string, ChannelFactory<TChannel>> channelFactories;
	}
}
