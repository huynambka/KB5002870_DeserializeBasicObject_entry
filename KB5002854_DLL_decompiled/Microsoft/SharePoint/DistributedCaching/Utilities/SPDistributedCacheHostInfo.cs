using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[Guid("5508DA2A-3B8A-4D00-B824-35A83769E614")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDistributedCacheHostInfo : SPPersistedObject
{
	[Persisted]
	private string _hostName;

	[Persisted]
	private int _cachePort;

	[Persisted]
	private int _clusterPort;

	[Persisted]
	private int _arbitrationPort;

	[Persisted]
	private int _replicationPort;

	[Persisted]
	private string _serviceAccount;

	[Persisted]
	private SPDistributedCacheHostStatus _status;

	[Persisted]
	private uint _cacheSizeInMB;

	[Persisted]
	private double _cacheSizeInPercentageMultiplier = 5.0;

	[Persisted]
	private ulong _totalPhysicalMemoryInBytes;

	public string HostName
	{
		get
		{
			return _hostName;
		}
		internal set
		{
			_hostName = value;
		}
	}

	public int CachePort
	{
		get
		{
			return _cachePort;
		}
		internal set
		{
			_cachePort = value;
		}
	}

	internal int ClusterPort
	{
		get
		{
			return _clusterPort;
		}
		set
		{
			_clusterPort = value;
		}
	}

	internal int ArbitrationPort
	{
		get
		{
			return _arbitrationPort;
		}
		set
		{
			_arbitrationPort = value;
		}
	}

	internal int ReplicationPort
	{
		get
		{
			return _replicationPort;
		}
		set
		{
			_replicationPort = value;
		}
	}

	internal string ServiceAccount
	{
		get
		{
			return _serviceAccount;
		}
		set
		{
			_serviceAccount = value;
		}
	}

	public SPDistributedCacheHostStatus CacheHostStatus
	{
		get
		{
			return _status;
		}
		internal set
		{
			_status = value;
		}
	}

	internal uint CacheSizeInMB
	{
		get
		{
			if (_cacheSizeInMB == 0)
			{
				if (TotalPhysicalMemoryInBytes != 0)
				{
					ulong totalPhysicalMemoryInBytes = TotalPhysicalMemoryInBytes;
					_cacheSizeInMB = Convert.ToUInt32((double)(totalPhysicalMemoryInBytes / 1048576) * (CacheSizeInPercentageMultiplier / 100.0));
				}
				else
				{
					_cacheSizeInMB = 256u;
				}
			}
			return _cacheSizeInMB;
		}
		set
		{
			_cacheSizeInMB = value;
		}
	}

	internal double CacheSizeInPercentageMultiplier
	{
		get
		{
			return _cacheSizeInPercentageMultiplier;
		}
		set
		{
			if (value < 1.0 || value > 50.0)
			{
				throw new ArgumentException("value should be between 1 and 50");
			}
			_cacheSizeInPercentageMultiplier = value;
		}
	}

	internal ulong TotalPhysicalMemoryInBytes
	{
		get
		{
			return _totalPhysicalMemoryInBytes;
		}
		set
		{
			_totalPhysicalMemoryInBytes = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPDistributedCacheHostInfo()
	{
	}

	public SPDistributedCacheHostInfo(string hostName, int cachePort, int clusterPort, int arbitrationPort, int replicationPort, string serviceAccount, SPDistributedCacheHostStatus status, SPDistributedCacheClusterInfo parent)
		: base(hostName.ToUpperInvariant(), parent)
	{
		_hostName = hostName.ToUpperInvariant();
		_cachePort = cachePort;
		_clusterPort = clusterPort;
		_arbitrationPort = arbitrationPort;
		_replicationPort = replicationPort;
		_serviceAccount = serviceAccount;
		_status = status;
		SPFarm local = SPFarm.Local;
		if (local != null)
		{
			SPFarmInitializationSettings initializationSettings = local.InitializationSettings;
			if (initializationSettings != null)
			{
				string text = null;
				text = initializationSettings.GetValueOrDefault<string>("Deployment_TargetEnvironment", null);
				if (text != null && string.Equals(text, "DataCenter", StringComparison.OrdinalIgnoreCase))
				{
					_cacheSizeInPercentageMultiplier = 40.0;
				}
			}
			if (SPServerRoleManager.IsMinRoleFeatureEnabled() && SPServer.Local.Role == SPServerRole.DistributedCache)
			{
				_cacheSizeInPercentageMultiplier = 40.0;
			}
		}
		if (!SPKernel32.TotalPhysicalMemory(out _totalPhysicalMemoryInBytes))
		{
			ULS.SendTraceTag(19804554u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Cannot get physical memory size. Setting TotalPhysicalMemory to default 16 GB");
			_totalPhysicalMemoryInBytes = 17179869184uL;
		}
	}

	public SPDistributedCacheHostInfo(string hostName, int cachePort, int clusterPort, int arbitrationPort, int replicationPort, string serviceAccount, SPDistributedCacheHostStatus status, SPDistributedCacheClusterInfo parent, int cacheHostSizeInMB)
		: this(hostName, cachePort, clusterPort, arbitrationPort, replicationPort, serviceAccount, status, parent)
	{
		if (cacheHostSizeInMB < 0)
		{
			throw new ArgumentException(SPResource.GetString("SPDistributedCacheHostInfoInvalidCacheSizeExceptionMessage"), "cacheHostSiteInMB");
		}
		_cacheSizeInMB = Convert.ToUInt32(cacheHostSizeInMB);
	}
}
