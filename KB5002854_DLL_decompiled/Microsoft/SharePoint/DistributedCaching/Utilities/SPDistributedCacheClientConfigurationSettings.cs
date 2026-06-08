using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[Guid("58EDCD9C-5FB3-4AC2-A386-A3DD7ADC56AD")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDistributedCacheClientConfigurationSettings : SPAutoSerializingObject
{
	[Persisted]
	private TimeSpan _channelInitializationTimeout = TimeSpan.FromMilliseconds(60000.0);

	[Persisted]
	private int _connectionBufferSize = 131072;

	[Persisted]
	private long _maxBufferPoolSize = 268435456L;

	[Persisted]
	private int _maxBufferSize = 8388608;

	[Persisted]
	private TimeSpan _maxOutputDelay = TimeSpan.FromMilliseconds(2.0);

	[Persisted]
	private TimeSpan _receiveTimeout = TimeSpan.FromMilliseconds(60000.0);

	[Persisted]
	private TimeSpan _channelOpenTimeOut = TimeSpan.FromMilliseconds(3000.0);

	[Persisted]
	private TimeSpan _requestTimeout = TimeSpan.FromMilliseconds(3000.0);

	[Persisted]
	private int _maxConnectionsToServer = SPDataCacheClientConfigDefaultSettings.MaxConnectionsToServer;

	public TimeSpan ChannelInitializationTimeout
	{
		get
		{
			return _channelInitializationTimeout;
		}
		internal set
		{
			_channelInitializationTimeout = value;
		}
	}

	public int ConnectionBufferSize
	{
		get
		{
			return _connectionBufferSize;
		}
		internal set
		{
			_connectionBufferSize = value;
		}
	}

	public long MaxBufferPoolSize
	{
		get
		{
			return _maxBufferPoolSize;
		}
		internal set
		{
			_maxBufferPoolSize = value;
		}
	}

	public int MaxBufferSize
	{
		get
		{
			return _maxBufferSize;
		}
		internal set
		{
			_maxBufferSize = value;
		}
	}

	public TimeSpan MaxOutputDelay
	{
		get
		{
			return _maxOutputDelay;
		}
		internal set
		{
			_maxOutputDelay = value;
		}
	}

	public TimeSpan ReceiveTimeout
	{
		get
		{
			return _receiveTimeout;
		}
		internal set
		{
			_receiveTimeout = value;
		}
	}

	public TimeSpan ChannelOpenTimeOut
	{
		get
		{
			return _channelOpenTimeOut;
		}
		internal set
		{
			_channelOpenTimeOut = value;
		}
	}

	public TimeSpan RequestTimeout
	{
		get
		{
			return _requestTimeout;
		}
		internal set
		{
			_requestTimeout = value;
		}
	}

	public int MaxConnectionsToServer
	{
		get
		{
			return _maxConnectionsToServer;
		}
		internal set
		{
			_maxConnectionsToServer = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPDistributedCacheClientConfigurationSettings()
	{
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is SPDistributedCacheClientConfigurationSettings sPDistributedCacheClientConfigurationSettings))
		{
			return false;
		}
		if (_connectionBufferSize == sPDistributedCacheClientConfigurationSettings.ConnectionBufferSize && _maxBufferSize == sPDistributedCacheClientConfigurationSettings.MaxBufferSize && _maxBufferPoolSize == sPDistributedCacheClientConfigurationSettings.MaxBufferPoolSize && _channelInitializationTimeout == sPDistributedCacheClientConfigurationSettings.ChannelInitializationTimeout && _channelOpenTimeOut == sPDistributedCacheClientConfigurationSettings.ChannelOpenTimeOut && _maxOutputDelay == sPDistributedCacheClientConfigurationSettings.MaxOutputDelay && _receiveTimeout == sPDistributedCacheClientConfigurationSettings.ReceiveTimeout && _requestTimeout == sPDistributedCacheClientConfigurationSettings.RequestTimeout)
		{
			return _maxConnectionsToServer == sPDistributedCacheClientConfigurationSettings.MaxConnectionsToServer;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return GetHashCode();
	}
}
