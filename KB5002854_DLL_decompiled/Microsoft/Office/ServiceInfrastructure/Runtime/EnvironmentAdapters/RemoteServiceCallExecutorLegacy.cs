using System;
using System.ServiceModel;
using System.Threading;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

internal class RemoteServiceCallExecutorLegacy<TService> : IRemoteServiceCallExecutor<TService>, IDisposable where TService : class
{
	private ChannelFactory<TService> _factory;

	private TService _openChannel;

	private readonly ReaderWriterLock _channelLock;

	private readonly string _name;

	private readonly LogCategory _loggingCategory;

	private readonly ILogAdapter _logAdapter;

	private readonly IAssertAdapter _assertAdapter;

	public RemoteServiceCallExecutorLegacy(LogCategory category)
		: this(category, HostEnvironment.LogAdapter, HostEnvironment.AssertAdapter)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public RemoteServiceCallExecutorLegacy(LogCategory category, ILogAdapter logAdapter, IAssertAdapter assertAdapter)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (logAdapter == null)
		{
			throw new ArgumentNullException("logAdapter");
		}
		if (assertAdapter == null)
		{
			throw new ArgumentNullException("assertAdapter");
		}
		_logAdapter = logAdapter;
		_assertAdapter = assertAdapter;
		_name = typeof(TService).Name;
		_loggingCategory = category;
		_logAdapter.TraceTag(6091676u, _loggingCategory, Log.Level.Verbose, "Initializing {0} adapter.", _name);
		InitializeChannel();
		_channelLock = new ReaderWriterLock();
	}

	private void EnsureOpenChannel()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (_factory.State != CommunicationState.Created)
		{
			return;
		}
		_logAdapter.TraceTag(6091677u, _loggingCategory, Log.Level.Verbose, "Detected unopened {0} channel factory", _name);
		_assertAdapter.DebugAssertTag(6091678u, _loggingCategory, _channelLock.IsReaderLockHeld, "EnsureOpenChannel must be called within a reader lock scope");
		LockCookie lockCookie = _channelLock.UpgradeToWriterLock(-1);
		try
		{
			if (_factory.State == CommunicationState.Created)
			{
				_logAdapter.TraceTag(6091679u, _loggingCategory, Log.Level.Verbose, "Opening {0} channel factory and creating new channel", _name);
				_factory.Open();
				_openChannel = _factory.CreateChannel();
				((ICommunicationObject)_openChannel).Faulted += ChannelFaulted;
			}
		}
		finally
		{
			_channelLock.DowngradeFromWriterLock(ref lockCookie);
		}
	}

	public TResult RemoteCall<TResult>(Func<TService, TResult> targetCall, int maxRetries)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (_factory == null)
		{
			throw new ObjectDisposedException(GetType().Name);
		}
		try
		{
			_channelLock.AcquireReaderLock(-1);
			while (true)
			{
				try
				{
					EnsureOpenChannel();
					return targetCall(_openChannel);
				}
				catch (CommunicationException ex)
				{
					_logAdapter.TraceTag(6091712u, _loggingCategory, (maxRetries <= 0) ? Log.Level.Error : Log.Level.Info, "CommunicationException in RemoteCall. {0} more retries: {1}", maxRetries, ex);
					if (maxRetries <= 0)
					{
						throw;
					}
					maxRetries = checked(maxRetries - 1);
					Thread.Sleep(1000);
				}
			}
		}
		finally
		{
			_channelLock.ReleaseReaderLock();
		}
	}

	public TResult RemoteCall<TResult>(Func<TService, TResult> targetCall)
	{
		return RemoteCall(targetCall, 0);
	}

	public void RemoteCall(Action<TService> targetCall, int maxRetries)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (_factory == null)
		{
			throw new ObjectDisposedException(GetType().Name);
		}
		try
		{
			_channelLock.AcquireReaderLock(-1);
			while (true)
			{
				try
				{
					EnsureOpenChannel();
					targetCall(_openChannel);
					break;
				}
				catch (CommunicationException ex)
				{
					_logAdapter.TraceTag(6091713u, _loggingCategory, (maxRetries <= 0) ? Log.Level.Error : Log.Level.Info, "CommunicationException in RemoteCall. {0} more retries: {1}", maxRetries, ex);
					if (maxRetries <= 0)
					{
						throw;
					}
					maxRetries = checked(maxRetries - 1);
					Thread.Sleep(1000);
				}
			}
		}
		finally
		{
			_channelLock.ReleaseReaderLock();
		}
	}

	public void RemoteCall(Action<TService> targetCall)
	{
		RemoteCall(targetCall, 0);
	}

	private void ChannelFaulted(object sender, EventArgs e)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		LockCookie? lockCookie = null;
		try
		{
			if (_channelLock.IsReaderLockHeld)
			{
				lockCookie = _channelLock.UpgradeToWriterLock(-1);
			}
			else
			{
				_channelLock.AcquireWriterLock(-1);
			}
			_logAdapter.TraceTag(6091714u, _loggingCategory, Log.Level.Info, "Resetting {0} channel after fault detected from the {1}.", _name, (sender == _factory) ? "factory" : "channel");
			_factory.Abort();
			InitializeChannel();
		}
		finally
		{
			if (lockCookie.HasValue)
			{
				LockCookie lockCookie2 = lockCookie.Value;
				_channelLock.DowngradeFromWriterLock(ref lockCookie2);
			}
			else
			{
				_channelLock.ReleaseWriterLock();
			}
		}
	}

	private void InitializeChannel()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		_logAdapter.TraceTag(6091715u, _loggingCategory, Log.Level.Info, "Initializing {0} client channel factory", _name);
		_factory = new ChannelFactory<TService>("*");
		_factory.Faulted += ChannelFaulted;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (_openChannel != null)
		{
			((ICommunicationObject)_openChannel).Abort();
			_openChannel = null;
		}
		if (_factory != null)
		{
			_factory.Abort();
			_factory = null;
		}
	}
}
