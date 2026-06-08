using System;
using System.Globalization;
using System.Reflection;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Security;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

internal class RemoteServiceCallExecutorSlim<TService> : IRemoteServiceCallExecutor<TService>, IDisposable where TService : class
{
	private const int MonitorTimeoutInMilliseconds = 60000;

	private const int RetryIntervalInMilliseconds = 1000;

	private volatile ChannelFactory<TService> _factory;

	private volatile IServiceChannel _channel;

	private readonly object _factoryAndChannelLock;

	private readonly string _name;

	private readonly string _serviceClientName;

	private readonly LogCategory _loggingCategory;

	private readonly ILogAdapter _logAdapter;

	private volatile bool _disposed;

	public RemoteServiceCallExecutorSlim(LogCategory category)
		: this(category, HostEnvironment.LogAdapter, (string)null)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public RemoteServiceCallExecutorSlim(LogCategory category, ILogAdapter logAdapter, string serviceName)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (logAdapter == null)
		{
			throw new ArgumentNullException("logAdapter");
		}
		_factoryAndChannelLock = new object();
		_name = typeof(TService).Name;
		_loggingCategory = category;
		_logAdapter = logAdapter;
		_serviceClientName = (Config.GetValue("AppContainersEnabled", defaultValue: false) ? Sandbox.GetSandboxClientNameFromServiceName(serviceName) : null);
		_logAdapter.TraceTag(6091716u, _loggingCategory, Log.Level.Verbose, "Created {0} adapter", _name);
	}

	private static ChannelFactory<TService> CreateAndOpenChannelFactory(string serviceClientName)
	{
		ChannelFactory<TService> channelFactory = new ChannelFactory<TService>("*");
		if (!string.IsNullOrEmpty(serviceClientName))
		{
			FieldInfo field = channelFactory.Endpoint.Binding.GetType().GetField("namedPipe", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field != null)
			{
				NamedPipeTransportBindingElement obj = field.GetValue(channelFactory.Endpoint.Binding) as NamedPipeTransportBindingElement;
				obj.PipeSettings.ApplicationContainerSettings.SessionId = 0;
				obj.PipeSettings.ApplicationContainerSettings.PackageFullName = serviceClientName;
			}
		}
		try
		{
			channelFactory.Open();
			return channelFactory;
		}
		catch
		{
			channelFactory.Abort();
			throw;
		}
	}

	private static IServiceChannel CreateAndOpenChannel(ChannelFactory<TService> factory)
	{
		IServiceChannel serviceChannel = (IServiceChannel)factory.CreateChannel();
		try
		{
			serviceChannel.Open();
			return serviceChannel;
		}
		catch
		{
			serviceChannel.Abort();
			throw;
		}
	}

	private void EnsureFactoryAndChannelOpened()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		ChannelFactory<TService> factory = _factory;
		IServiceChannel channel = _channel;
		if (_disposed)
		{
			throw new ObjectDisposedException(GetType().ToString());
		}
		if (factory != null && factory.State == CommunicationState.Opened && channel != null && channel.State == CommunicationState.Opened)
		{
			return;
		}
		_logAdapter.TraceTag(6091717u, _loggingCategory, Log.Level.Verbose, "Detected that {0} channel factory is [{1}] and channel is [{2}]", _name, (factory == null) ? "null" : factory.State.ToString(), (channel == null) ? "null" : channel.State.ToString());
		if (!Monitor.TryEnter(_factoryAndChannelLock, 60000))
		{
			throw new TimeoutException(string.Format(CultureInfo.InvariantCulture, "Failed to acquire channel factory and channel lock in {0} ms.", new object[1] { 60000 }));
		}
		try
		{
			factory = _factory;
			channel = _channel;
			if (_disposed)
			{
				throw new ObjectDisposedException(GetType().ToString());
			}
			if (factory != null && factory.State == CommunicationState.Opened && channel != null && channel.State == CommunicationState.Opened)
			{
				return;
			}
			if (factory == null || factory.State != CommunicationState.Opened)
			{
				if (factory != null && factory.State != CommunicationState.Closed)
				{
					factory.Abort();
				}
				_logAdapter.TraceTag(6091718u, _loggingCategory, Log.Level.Verbose, "Creating and opening new {0} channel factory", _name);
				factory = (_factory = CreateAndOpenChannelFactory(_serviceClientName));
			}
			if (channel == null || channel.State != CommunicationState.Opened)
			{
				if (channel != null && channel.State != CommunicationState.Closed)
				{
					channel.Abort();
				}
				_logAdapter.TraceTag(6091719u, _loggingCategory, Log.Level.Verbose, "Creating and opening new {0} channel", _name);
				channel = (_channel = CreateAndOpenChannel(factory));
			}
		}
		finally
		{
			Monitor.Exit(_factoryAndChannelLock);
		}
	}

	private void InvokeWithOpenChannel(Action<TService> callback, int maxRetries)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		while (true)
		{
			try
			{
				EnsureFactoryAndChannelOpened();
				callback((TService)_channel);
				break;
			}
			catch (Exception ex)
			{
				if (IsIntermittentException(ex) && maxRetries > 0)
				{
					_logAdapter.TraceTag(6091720u, _loggingCategory, Log.Level.Info, "Exception in RemoteCall to {0}. {1} retries left. Retrying after {2} ms. {3}", _name, maxRetries, 1000, ex);
					maxRetries = checked(maxRetries - 1);
					Thread.Sleep(1000);
					continue;
				}
				_logAdapter.TraceTag(6091721u, _loggingCategory, Log.Level.Error, "Exception in RemoteCall to {0}. {1} retries left. Not retrying. {2}", _name, maxRetries, ex);
				throw;
			}
		}
	}

	public TResult RemoteCall<TResult>(Func<TService, TResult> callback, int maxRetries = 0)
	{
		TResult result = default(TResult);
		InvokeWithOpenChannel(delegate(TService channel)
		{
			result = callback(channel);
		}, maxRetries);
		return result;
	}

	public void RemoteCall(Action<TService> callback, int maxRetries = 0)
	{
		InvokeWithOpenChannel(callback, maxRetries);
	}

	private static bool IsIntermittentException(Exception e)
	{
		if (!(e is CommunicationException) || e is FaultException)
		{
			return e is InvalidOperationException;
		}
		return true;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing)
			{
				ChannelFactory<TService> factory = _factory;
				IServiceChannel channel = _channel;
				factory?.Abort();
				channel?.Abort();
			}
		}
	}
}
