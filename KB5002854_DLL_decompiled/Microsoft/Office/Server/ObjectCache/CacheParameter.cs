using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ObjectCache;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public struct CacheParameter
{
	internal string _serviceName;

	internal string _objectType;

	internal ulong _maxCacheSize;

	internal PriorityType _priority;

	internal TimeSpan _lifetime;

	public string serviceName => _serviceName;

	public string objectType => _objectType;

	public ulong maxCacheSize
	{
		get
		{
			return _maxCacheSize;
		}
		set
		{
			_maxCacheSize = value;
		}
	}

	public PriorityType priority
	{
		get
		{
			return _priority;
		}
		set
		{
			_priority = value;
		}
	}

	public TimeSpan lifetime
	{
		get
		{
			return _lifetime;
		}
		set
		{
			_lifetime = value;
		}
	}

	public CacheParameter(string serviceName, string objectType, ulong maxCacheSize, PriorityType priority, TimeSpan lifetime)
	{
		_serviceName = serviceName;
		_objectType = objectType;
		_maxCacheSize = maxCacheSize;
		_priority = priority;
		_lifetime = lifetime;
	}
}
