using System;
using System.Collections.Concurrent;
using System.ServiceModel;
using System.Threading;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal class ServiceProxyPool<TClient> : IServiceProxyPool<TClient>, IDisposable
{
	private const int TotalRetries = 3;

	public static readonly TimeSpan DefaultInactivityTimeout = TimeSpan.FromMinutes(10.0);

	private static readonly TimeSpan ClientMaximumLifetime = DefaultInactivityTimeout.Subtract(TimeSpan.FromSeconds(30.0));

	private static Func<TClient> mockTestClientFactory = null;

	private readonly ConcurrentStack<WCFConnectionStateTuple<TClient>> pool = new ConcurrentStack<WCFConnectionStateTuple<TClient>>();

	private long outstandingProxies;

	private ExecutionLog logProvider;

	public uint MaxNumberOfClientProxies { get; set; }

	protected ChannelFactory<TClient> ChannelFactory { get; private set; }

	protected string EndpointName { get; private set; }

	protected string TargetInfo { get; private set; }

	public ServiceProxyPool(string endpointName, string hostName, uint maxNumberOfClientProxies, ChannelFactory<TClient> channelFactory, ExecutionLog logProvider)
	{
		ArgumentValidator.ThrowIfNullOrEmpty("endpointName", endpointName);
		ArgumentValidator.ThrowIfNullOrEmpty("hostName", hostName);
		ArgumentValidator.ThrowIfNull("channelFactory", channelFactory);
		ArgumentValidator.ThrowIfNull("logProvider", logProvider);
		ChannelFactory = channelFactory;
		MaxNumberOfClientProxies = maxNumberOfClientProxies;
		EndpointName = endpointName;
		TargetInfo = $"{endpointName} ({hostName})";
		outstandingProxies = 0L;
		this.logProvider = logProvider;
	}

	public void Dispose()
	{
		while (!pool.IsEmpty)
		{
			WCFConnectionStateTuple<TClient> result = null;
			if (pool.TryPop(out result))
			{
				PolicySyncUtils.DisposeWcfClientGracefully((ICommunicationObject)(object)result.Client, logProvider);
			}
		}
		if (ChannelFactory != null)
		{
			PolicySyncUtils.DisposeWcfClientGracefully(ChannelFactory, logProvider);
		}
		GC.SuppressFinalize(this);
	}

	public bool TryCallServiceWithRetryAsyncBegin(Action<IPooledServiceProxy<TClient>> action, string debugMessage, int numberOfRetries, out Exception exception)
	{
		return TryCallServiceWithRetry(action, debugMessage, null, numberOfRetries, doNotReturnProxyOnSuccess: true, out exception);
	}

	public bool TryCallServiceWithRetryAsyncEnd(IPooledServiceProxy<TClient> cachedProxy, Action<IPooledServiceProxy<TClient>> action, string debugMessage, out Exception exception)
	{
		ArgumentValidator.ThrowIfNull("cachedProxy", cachedProxy);
		WCFConnectionStateTuple<TClient> wCFConnectionStateTuple = cachedProxy as WCFConnectionStateTuple<TClient>;
		ArgumentValidator.ThrowIfNull("proxyToUse", wCFConnectionStateTuple);
		return TryCallServiceWithRetry(action, debugMessage, wCFConnectionStateTuple, 1, doNotReturnProxyOnSuccess: false, out exception);
	}

	internal static void SetTestClientFactory(Func<TClient> testFactory)
	{
		mockTestClientFactory = testFactory;
	}

	internal void CallServiceWithRetry(Action<IPooledServiceProxy<TClient>> action, string debugMessage, int numberOfRetries = 3)
	{
		CallServiceWithRetry(action, debugMessage, null, numberOfRetries, doNotReturnProxyOnSuccess: false);
	}

	internal void CallServiceWithRetryAsyncBegin(Action<IPooledServiceProxy<TClient>> action, string debugMessage, int numberOfRetries = 3)
	{
		CallServiceWithRetry(action, debugMessage, null, numberOfRetries, doNotReturnProxyOnSuccess: true);
	}

	internal void CallServiceWithRetryAsyncEnd(IPooledServiceProxy<TClient> cachedProxy, Action<IPooledServiceProxy<TClient>> action, string debugMessage)
	{
		ArgumentValidator.ThrowIfNull("cachedProxy", cachedProxy);
		WCFConnectionStateTuple<TClient> wCFConnectionStateTuple = cachedProxy as WCFConnectionStateTuple<TClient>;
		ArgumentValidator.ThrowIfNull("proxyToUse", wCFConnectionStateTuple);
		CallServiceWithRetry(action, debugMessage, wCFConnectionStateTuple, 1, doNotReturnProxyOnSuccess: false);
	}

	protected SyncAgentTransientException GetTransientWrappedException(FaultException<PolicySyncTransientFault> transientFault)
	{
		ArgumentValidator.ThrowIfNull("transientFault", transientFault);
		return new SyncAgentTransientException(transientFault.Detail.Message, transientFault.InnerException, transientFault.Detail.IsPerObjectException);
	}

	protected SyncAgentPermanentException GetPermanentWrappedException(FaultException<PolicySyncPermanentFault> permanentFault)
	{
		ArgumentValidator.ThrowIfNull("permanentFault", permanentFault);
		return new SyncAgentPermanentException(permanentFault.Detail.Message, permanentFault.InnerException, permanentFault.Detail.IsPerObjectException);
	}

	protected void LogCallServiceError(Exception error, string periodicKey, string debugMessage, int numberOfRetries)
	{
		PolicySyncUtils.ServiceProxyPoolErrorData serviceProxyPoolErrorData = new PolicySyncUtils.ServiceProxyPoolErrorData(periodicKey, debugMessage, numberOfRetries);
		logProvider.LogOneEntry(ToString(), null, ExecutionLog.EventType.Error, serviceProxyPoolErrorData.ToString(), error);
	}

	private static bool IsUsable(CommunicationState clientState)
	{
		if (clientState != CommunicationState.Closing && clientState != CommunicationState.Closed)
		{
			return clientState != CommunicationState.Faulted;
		}
		return false;
	}

	private SyncAgentExceptionBase HandleException(Exception exception, string debugMessage)
	{
		if (exception is FaultException<PolicySyncTransientFault>)
		{
			return GetTransientWrappedException(exception as FaultException<PolicySyncTransientFault>);
		}
		if (exception is FaultException<PolicySyncPermanentFault>)
		{
			return GetPermanentWrappedException(exception as FaultException<PolicySyncPermanentFault>);
		}
		return new SyncAgentPermanentException("Unexpected exception occured, considered by default a permanent exception.", exception);
	}

	private void CallServiceWithRetry(Action<IPooledServiceProxy<TClient>> action, string debugMessage, WCFConnectionStateTuple<TClient> proxyToUse, int numberOfRetries, bool doNotReturnProxyOnSuccess)
	{
		if (!TryCallServiceWithRetry(action, debugMessage, proxyToUse, numberOfRetries, doNotReturnProxyOnSuccess, out var exception))
		{
			throw exception;
		}
	}

	private bool TryCallServiceWithRetry(Action<IPooledServiceProxy<TClient>> action, string debugMessage, WCFConnectionStateTuple<TClient> proxyToUse, int numberOfRetries, bool doNotReturnProxyOnSuccess, out Exception exception)
	{
		ArgumentValidator.ThrowIfNull("action", action);
		exception = null;
		int num = numberOfRetries;
		debugMessage = (string.IsNullOrEmpty(debugMessage) ? string.Empty : debugMessage);
		Exception ex;
		Exception error;
		do
		{
			WCFConnectionStateTuple<TClient> wCFConnectionStateTuple = null;
			ex = null;
			error = null;
			try
			{
				wCFConnectionStateTuple = proxyToUse ?? GetClient((num == numberOfRetries || num > 1) ? true : false);
				action(wCFConnectionStateTuple);
				wCFConnectionStateTuple.LastUsed = DateTime.UtcNow;
			}
			catch (Exception ex2)
			{
				error = ex2;
				ex = HandleException(ex2, debugMessage);
			}
			finally
			{
				if (wCFConnectionStateTuple != null)
				{
					if (ex == null)
					{
						if (!doNotReturnProxyOnSuccess)
						{
							ReturnClientToPool(wCFConnectionStateTuple);
							DecrementOutstandingProxies(debugMessage);
						}
					}
					else
					{
						PolicySyncUtils.DisposeWcfClientGracefully((ICommunicationObject)(object)wCFConnectionStateTuple.Client, logProvider);
						wCFConnectionStateTuple = null;
						DecrementOutstandingProxies(debugMessage);
					}
				}
				num--;
			}
			if (ex == null)
			{
				return true;
			}
		}
		while (0 < num && ex is SyncAgentTransientException);
		LogCallServiceError(error, TargetInfo, debugMessage, num);
		exception = ex;
		return false;
	}

	private WCFConnectionStateTuple<TClient> GetClient(bool useCache = true)
	{
		WCFConnectionStateTuple<TClient> result = null;
		while (useCache && !pool.IsEmpty && pool.TryPop(out result) && !IsWCFClientUsable(result))
		{
			PolicySyncUtils.DisposeWcfClientGracefully((ICommunicationObject)(object)result.Client, logProvider);
			result = null;
		}
		ICommunicationObject communicationObject = null;
		if (result == null)
		{
			result = new WCFConnectionStateTuple<TClient>();
			result.Client = ((mockTestClientFactory == null) ? ChannelFactory.CreateChannel() : mockTestClientFactory());
			communicationObject = (ICommunicationObject)(object)result.Client;
			communicationObject.Open();
		}
		else
		{
			communicationObject = (ICommunicationObject)(object)result.Client;
		}
		if (communicationObject.State != CommunicationState.Opened)
		{
			int num = 3;
			while (communicationObject.State != CommunicationState.Opened)
			{
				Thread.Sleep(500);
				num--;
				if (num == 0)
				{
					break;
				}
			}
		}
		Interlocked.Increment(ref outstandingProxies);
		return result;
	}

	private void ReturnClientToPool(WCFConnectionStateTuple<TClient> clientInfo)
	{
		ArgumentValidator.ThrowIfNull("clientInfo", clientInfo);
		if (IsWCFClientUsable(clientInfo) && pool.Count <= MaxNumberOfClientProxies)
		{
			pool.Push(clientInfo);
		}
		else
		{
			PolicySyncUtils.DisposeWcfClientGracefully((ICommunicationObject)(object)clientInfo.Client, logProvider);
		}
	}

	private bool IsWCFClientUsable(WCFConnectionStateTuple<TClient> clientInfo)
	{
		ArgumentValidator.ThrowIfNull("clientInfo", clientInfo);
		if (DateTime.UtcNow - clientInfo.LastUsed >= ClientMaximumLifetime)
		{
			return false;
		}
		return IsUsable((clientInfo.Client as ICommunicationObject).State);
	}

	private void DecrementOutstandingProxies(string debugMessage)
	{
		Interlocked.Decrement(ref outstandingProxies);
	}
}
