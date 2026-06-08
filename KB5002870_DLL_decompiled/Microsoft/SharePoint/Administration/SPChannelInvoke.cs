using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPChannelInvoke<TChannel> : IDisposable where TChannel : class
{
	private object syncRoot = new object();

	private bool hasBeenDisposed;

	private Dictionary<string, ChannelFactory<TChannel>> channelFactories;

	internal SPChannelInvokeSettings Settings { get; private set; }

	internal SPChannelInvoke(SPChannelInvokeSettings channelInvokeSettings)
	{
		if (channelInvokeSettings == null)
		{
			throw new ArgumentNullException("channelInvokeSettings");
		}
		Settings = channelInvokeSettings;
	}

	public void Dispose()
	{
		if (hasBeenDisposed)
		{
			return;
		}
		lock (syncRoot)
		{
			if (hasBeenDisposed || channelFactories == null)
			{
				return;
			}
			foreach (ChannelFactory<TChannel> value in channelFactories.Values)
			{
				CloseOrAbortCommunicationObject(value);
			}
			channelFactories = null;
			hasBeenDisposed = true;
		}
	}

	internal void ExecuteOnChannel(Action<TChannel> codeBlock)
	{
		ExecuteOnChannel("Execute", codeBlock, Settings);
	}

	internal void ExecuteOnChannel(string operationName, Action<TChannel> codeBlock)
	{
		ExecuteOnChannel(operationName, codeBlock, Settings);
	}

	internal void ExecuteOnChannel(string operationName, Action<TChannel> codeBlock, SPChannelInvokeSettings channelInvokeSettings)
	{
		ValidateNotDisposed();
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
		SPServiceLoadBalancerContext sPServiceLoadBalancerContext = null;
		TChannel val = null;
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
					sPServiceLoadBalancerContext = channelInvokeSettings.ServiceLoadBalancer.BeginOperation();
					uri = sPServiceLoadBalancerContext.EndpointAddress;
					if (uri == null)
					{
						ULS.SendTraceTag(4543048u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPChannelInvoke::{0}::{1} -- Load balancer context returned a NULL endpoint address.", operationName, num);
						throw new InvalidOperationException(SPResource.GetString("InvalidArgumentText", "loadBalancerContext.EndpointAddress"));
					}
					uri = channelInvokeSettings.EndpointAddressModifier(uri);
					if (hashSet.Contains(uri))
					{
						num = 3;
						ULS.SendTraceTag(4543049u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPChannelInvoke::{0}::{1} -- Load balancer returned a PREVIOUS endpoint [{2}]. Getting channel for one last retry.", operationName, num, uri);
					}
					else
					{
						num = 1;
						ULS.SendTraceTag(4543050u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPChannelInvoke::{0}::{1} -- Getting channel from NEW endpoint [{2}].", operationName, num, uri);
					}
					val = GetChannel(uri, channelInvokeSettings.ClientConfiguration, channelInvokeSettings.RequireDelegation);
					ULS.SendTraceTag(4543051u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPChannelInvoke::{0}::{1} -- Executing code block on endpoint [{2}].", operationName, num, uri);
					long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
					codeBlock(val);
					flag = false;
					stopwatch.Stop();
					long num2 = stopwatch.ElapsedMilliseconds - elapsedMilliseconds;
					ULS.SendTraceTag(4543052u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPChannelInvoke::{0}::{1} -- Code block executed on endpoint [{2}]. CurrentElapsedTime(ms): {3} TotalElapsedTime(ms): {4}", operationName, num, uri, num2, stopwatch.ElapsedMilliseconds);
				}
			}
			catch (TimeoutException ex)
			{
				ULS.SendTraceTag(4543053u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPChannelInvoke::{0}::{1} -- TimeoutException occurred: {2}", operationName, num, ex.ToString());
				if (sPServiceLoadBalancerContext != null)
				{
					sPServiceLoadBalancerContext.Status = SPServiceLoadBalancerStatus.Failed;
				}
				flag = true;
				if (num >= 2)
				{
					throw;
				}
			}
			catch (FaultException ex2)
			{
				ULS.SendTraceTag(4543054u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPChannelInvoke::{0}::{1} -- FaultException occurred: {2}", operationName, num, ex2.ToString());
				throw;
			}
			catch (CommunicationException ex3)
			{
				ULS.SendTraceTag(4543055u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPChannelInvoke::{0}::{1} -- CommunicationException occurred: {2}", operationName, num, ex3.ToString());
				if (sPServiceLoadBalancerContext != null)
				{
					sPServiceLoadBalancerContext.Status = SPServiceLoadBalancerStatus.Failed;
				}
				flag = ex3 is ChannelTerminatedException || ex3 is EndpointNotFoundException || ex3 is ServerTooBusyException;
				if (!flag || num >= 2)
				{
					throw;
				}
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(4543056u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "SPChannelInvoke::{0}::{1} -- Exception occurred: {2}", operationName, num, ex4.ToString());
				if (sPServiceLoadBalancerContext != null)
				{
					sPServiceLoadBalancerContext.Status = SPServiceLoadBalancerStatus.Failed;
				}
				throw;
			}
			finally
			{
				num++;
				CloseOrAbortCommunicationObject(val as IChannel);
				hashSet.Add(uri);
				sPServiceLoadBalancerContext?.EndOperation();
			}
		}
		while (flag && num <= 2);
	}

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
		TChannel val = null;
		string endpointConfigurationName = GetEndpointConfigurationName(address);
		ChannelFactory<TChannel> channelFactory = GetChannelFactory(endpointConfigurationName, clientConfiguration);
		EndpointAddress address2 = new EndpointAddress(address);
		try
		{
			if (requireDelegation)
			{
				ULS.SendTraceTag(4543057u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPChannelInvoke::GetChannel -- Creating channel for current user on endpoint [{0}].", address);
				val = channelFactory.CreateChannelActingAsLoggedOnUser(address2);
			}
			else
			{
				ULS.SendTraceTag(4543058u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPChannelInvoke::GetChannel -- Creating channel for current process on endpoint [{0}].", address);
				val = channelFactory.CreateChannelAsProcess(address2);
			}
			ULS.SendTraceTag(4543059u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPChannelInvoke::GetChannel -- Created channel on endpoint [{0}].", address);
			return val;
		}
		catch
		{
			lock (syncRoot)
			{
				channelFactories.Remove(endpointConfigurationName);
			}
			throw;
		}
	}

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
		if (channelFactories == null)
		{
			lock (syncRoot)
			{
				if (channelFactories == null)
				{
					channelFactories = new Dictionary<string, ChannelFactory<TChannel>>();
				}
			}
		}
		ChannelFactory<TChannel> value = null;
		if (!channelFactories.TryGetValue(configurationName, out value))
		{
			lock (syncRoot)
			{
				if (!channelFactories.TryGetValue(configurationName, out value))
				{
					using (new SPMonitoredScope("SPChannelInvoke::GetChannelFactory -- Creating channel factory for client configuration named:" + configurationName))
					{
						value = new ConfigurationChannelFactory<TChannel>(configurationName, clientConfiguration, null);
						value.ConfigureCredentials(SPServiceAuthenticationMode.Claims);
					}
					channelFactories.Add(configurationName, value);
				}
			}
		}
		return value;
	}

	private static string GetEndpointConfigurationName(Uri address)
	{
		if (address == null)
		{
			throw new ArgumentNullException("address");
		}
		string text = null;
		if (address.Scheme == Uri.UriSchemeHttp)
		{
			return "http";
		}
		if (address.Scheme == Uri.UriSchemeHttps)
		{
			return "https";
		}
		throw new ArgumentOutOfRangeException("address", address.Scheme, null);
	}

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

	private void ValidateNotDisposed()
	{
		if (!hasBeenDisposed)
		{
			return;
		}
		lock (syncRoot)
		{
			if (hasBeenDisposed)
			{
				throw new ObjectDisposedException(typeof(SPChannelInvoke<TChannel>).ToString());
			}
		}
	}
}
