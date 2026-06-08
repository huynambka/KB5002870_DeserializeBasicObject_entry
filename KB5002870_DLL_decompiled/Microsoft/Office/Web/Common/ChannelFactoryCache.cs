using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class ChannelFactoryCache<TService> : IChannelFactoryCache<TService> where TService : class
{
	private volatile ChannelFactory<TService> _factory;

	private readonly object _factoryLock;

	private readonly Lazy<ConcurrentDictionary<int, ChannelFactory<TService>>> _factoryMap = new Lazy<ConcurrentDictionary<int, ChannelFactory<TService>>>(() => new ConcurrentDictionary<int, ChannelFactory<TService>>());

	private readonly string _name;

	private const LogCategory LoggingCategory = (LogCategory)758;

	private static readonly Lazy<ChannelFactoryCache<TService>> ChannelFactoryCacheInstance = new Lazy<ChannelFactoryCache<TService>>(() => new ChannelFactoryCache<TService>());

	public static ChannelFactoryCache<TService> Instance => ChannelFactoryCacheInstance.Value;

	public ConcurrentDictionary<int, ChannelFactory<TService>> FactoryMap => _factoryMap.Value;

	public bool ChannelFactoryCacheIsEnabled => Config.GetValue("ChannelFactoryCacheIsEnabled", defaultValue: true);

	public bool ChannelFactoryCachePromoteStopwatchLogs => Config.GetValue("ChannelFactoryCachePromoteStopwatchLogs", defaultValue: false);

	public bool ChannelFactoryCacheByBindingIdIsEnabled
	{
		get
		{
			if (ChannelFactoryCacheIsEnabled)
			{
				return Config.GetValue("ChannelFactoryCacheByBindingIdIsEnabled", defaultValue: true);
			}
			return false;
		}
	}

	private ChannelFactoryCache()
	{
		_factoryLock = new object();
		_name = typeof(TService).Name;
		Log.TraceTag(6436573u, (LogCategory)758, Log.Level.Verbose, "Created ChannelFactoryCache for service: {0}", _name);
	}

	internal static ChannelFactoryCache<TService> CreateInstanceForUnitTests()
	{
		return new ChannelFactoryCache<TService>();
	}

	internal ChannelFactory<TService> GetChannelFactory(Binding binding)
	{
		return EnsureFactoryOpened(binding);
	}

	internal ChannelFactory<TService> GetChannelFactory(Binding binding, int bindingId)
	{
		return EnsureFactoryOpened(binding, useBindingId: true, bindingId);
	}

	private static ChannelFactory<TService> CreateAndOpenChannelFactory(Binding binding)
	{
		ChannelFactory<TService> channelFactory = null;
		try
		{
			channelFactory = new ChannelFactory<TService>(binding);
			channelFactory.Open();
			return channelFactory;
		}
		catch (Exception ex)
		{
			if (!ex.IsFatal())
			{
				Log.TraceTag(6436574u, (LogCategory)758, Log.Level.Warning, "CreateAndOpenChannelFactory: Failed to create factory. Exception: {0}", ex);
			}
			channelFactory?.Abort();
			throw;
		}
	}

	private ChannelFactory<TService> EnsureFactoryOpened(Binding binding, bool useBindingId = false, int bindingId = 0)
	{
		ChannelFactory<TService> channelFactory = TryFindChannelFactory(useBindingId, bindingId);
		if (channelFactory != null && channelFactory.State == CommunicationState.Opened)
		{
			return channelFactory;
		}
		Log.TraceTag(6436575u, (LogCategory)758, (channelFactory == null) ? Log.Level.Verbose : Log.Level.Warning, "Detected that {0} channel factory{1} is [{2}]", _name, useBindingId ? $" for bindingId {bindingId}" : string.Empty, (channelFactory == null) ? "null" : channelFactory.State.ToString());
		lock (_factoryLock)
		{
			channelFactory = TryFindChannelFactory(useBindingId, bindingId);
			if (channelFactory != null && channelFactory.State == CommunicationState.Opened)
			{
				return channelFactory;
			}
			if (channelFactory != null && channelFactory.State != CommunicationState.Closed)
			{
				channelFactory.Abort();
			}
			Log.TraceTag(6436576u, (LogCategory)758, Log.Level.Info, "Creating and opening new {0} channel factory{1}", _name, useBindingId ? $" for bindingId {bindingId}" : string.Empty);
			channelFactory = CreateAndOpenChannelFactory(binding);
			if (!useBindingId)
			{
				_factory = channelFactory;
			}
			else
			{
				FactoryMap[bindingId] = channelFactory;
			}
			return channelFactory;
		}
	}

	private ChannelFactory<TService> TryFindChannelFactory(bool useBindingId, int bindingId)
	{
		ChannelFactory<TService> value = null;
		if (!useBindingId)
		{
			value = _factory;
		}
		else
		{
			FactoryMap.TryGetValue(bindingId, out value);
		}
		return value;
	}

	public TService CreateChannel(Binding binding, EndpointAddress endpoint)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		checked
		{
			try
			{
				return ChannelFactoryCacheIsEnabled ? CreateAndOpenChannel(GetChannelFactory(binding), endpoint) : ChannelFactory<TService>.CreateChannel(binding, endpoint);
			}
			finally
			{
				stopwatch.Stop();
				Log.Level level = Log.Level.Verbose;
				if (ChannelFactoryCachePromoteStopwatchLogs)
				{
					level = Log.Level.Warning;
				}
				else if ((int)stopwatch.ElapsedMilliseconds > 5)
				{
					level = Log.Level.Info;
				}
				Log.TraceTag(25182539u, (LogCategory)758, level, "ChannelFactoryCache<{0}>.CreateChannel: Elapsed {1}ms", typeof(TService).Name, (int)stopwatch.ElapsedMilliseconds);
			}
		}
	}

	public TService CreateChannel(Binding binding, EndpointAddress endpoint, int bindingId)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			return ChannelFactoryCacheByBindingIdIsEnabled ? CreateAndOpenChannel(GetChannelFactory(binding, bindingId), endpoint) : ChannelFactory<TService>.CreateChannel(binding, endpoint);
		}
		finally
		{
			stopwatch.Stop();
			Log.TraceTag(25182540u, (LogCategory)758, ChannelFactoryCachePromoteStopwatchLogs ? Log.Level.Warning : Log.Level.Info, "ChannelFactoryCache<{0}>.CreateChannel: Elapsed {1}ms", typeof(TService).Name, checked((int)stopwatch.ElapsedMilliseconds));
		}
	}

	private static TService CreateAndOpenChannel(ChannelFactory<TService> factory, EndpointAddress endpoint)
	{
		TService val = factory.CreateChannel(endpoint);
		IServiceChannel serviceChannel = (IServiceChannel)val;
		try
		{
			serviceChannel.Open();
			return val;
		}
		catch (Exception ex)
		{
			if (!ex.IsFatal())
			{
				Log.TraceTag(6436577u, (LogCategory)758, Log.Level.Warning, "CreateAndOpenChannel: Failed to open channel. Exception: {0}", ex);
			}
			serviceChannel.Abort();
			throw;
		}
	}
}
