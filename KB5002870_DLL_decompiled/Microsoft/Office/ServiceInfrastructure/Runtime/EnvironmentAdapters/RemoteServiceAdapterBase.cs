using System;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public abstract class RemoteServiceAdapterBase<TService> : IDisposable where TService : class
{
	private IRemoteServiceCallExecutor<TService> _executor;

	protected RemoteServiceAdapterBase(LogCategory category)
		: this(category, HostEnvironment.LogAdapter, HostEnvironment.AssertAdapter, HostEnvironment.ConfigAdapter, (string)null)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	protected RemoteServiceAdapterBase(LogCategory category, string serviceName)
		: this(category, HostEnvironment.LogAdapter, HostEnvironment.AssertAdapter, HostEnvironment.ConfigAdapter, serviceName)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	protected RemoteServiceAdapterBase(LogCategory category, ILogAdapter logAdapter, IAssertAdapter assertAdapter)
		: this(category, logAdapter, assertAdapter, HostEnvironment.ConfigAdapter, (string)null)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	protected RemoteServiceAdapterBase(LogCategory category, ILogAdapter logAdapter, IAssertAdapter assertAdapter, IConfigAdapter configAdapter, string serviceName)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		bool currentValue = RuntimeSettings.Instance.UseRemoteServiceCallExecutorLegacy.CurrentValue;
		InitializeExecutor(category, logAdapter, assertAdapter, currentValue, serviceName);
	}

	protected RemoteServiceAdapterBase(LogCategory category, ILogAdapter logAdapter, IAssertAdapter assertAdapter, bool useRemoteServiceCallExecutorLegacy, string serviceName)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		InitializeExecutor(category, logAdapter, assertAdapter, useRemoteServiceCallExecutorLegacy, serviceName);
	}

	private void InitializeExecutor(LogCategory category, ILogAdapter logAdapter, IAssertAdapter assertAdapter, bool useRemoteServiceCallExecutorLegacy, string serviceName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (useRemoteServiceCallExecutorLegacy)
		{
			_executor = new RemoteServiceCallExecutorLegacy<TService>(category, logAdapter, assertAdapter);
		}
		else
		{
			_executor = new RemoteServiceCallExecutorSlim<TService>(category, logAdapter, serviceName);
		}
	}

	protected TResult RemoteCall<TResult>(Func<TService, TResult> callback, int maxRetries)
	{
		return _executor.RemoteCall(callback, maxRetries);
	}

	protected TResult RemoteCall<TResult>(Func<TService, TResult> callback)
	{
		return _executor.RemoteCall(callback, 0);
	}

	protected void RemoteCall(Action<TService> callback, int maxRetries)
	{
		_executor.RemoteCall(callback, maxRetries);
	}

	protected void RemoteCall(Action<TService> callback)
	{
		_executor.RemoteCall(callback, 0);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			_executor.Dispose();
		}
	}
}
