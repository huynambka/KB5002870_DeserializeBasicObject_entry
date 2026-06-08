using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Query.Ims.LoadBalancer;

public sealed class LoadBalancedUriEndpoint
{
	public enum QueryProgress
	{
		Reset,
		Begin,
		End
	}

	private int _queries_in_progress;

	private readonly Uri _uri;

	private DateTime _lastSuccessfulProbe = DateTime.MinValue;

	private IDictionary<string, string> _serviceProperties;

	private ReadOnlyDictionary<string, string> _servicePropertiesReadOnly;

	private readonly object _lastSuccessfulProbeLock = new object();

	public LoadBalancerStatus Status { get; private set; }

	public Uri Address => _uri;

	internal DateTime LastSuccessfulProbe
	{
		get
		{
			lock (_lastSuccessfulProbeLock)
			{
				return _lastSuccessfulProbe;
			}
		}
		set
		{
			lock (_lastSuccessfulProbeLock)
			{
				_lastSuccessfulProbe = value;
			}
		}
	}

	internal IDictionary<string, string> ServiceProperties
	{
		get
		{
			lock (_lastSuccessfulProbeLock)
			{
				if (_servicePropertiesReadOnly == null)
				{
					if (_serviceProperties == null)
					{
						_serviceProperties = (IDictionary<string, string>)new EmptyDictionary<string, string>();
					}
					_servicePropertiesReadOnly = new ReadOnlyDictionary<string, string>(_serviceProperties);
				}
				return (IDictionary<string, string>)_servicePropertiesReadOnly;
			}
		}
		set
		{
			lock (_lastSuccessfulProbeLock)
			{
				_serviceProperties = value;
				_servicePropertiesReadOnly = null;
			}
		}
	}

	public LoadBalancedUriEndpoint(Uri uri)
	{
		_uri = uri;
		Reset();
		Status = LoadBalancerStatus.Succeeded;
	}

	public void Update(LoadBalancerStatus loadBalancerStatus, QueryProgress progressOpLog)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		switch (progressOpLog)
		{
		case QueryProgress.Reset:
			Reset();
			Status = LoadBalancerStatus.Succeeded;
			break;
		case QueryProgress.Begin:
			Interlocked.Increment(ref _queries_in_progress);
			break;
		case QueryProgress.End:
		{
			int num = Interlocked.Decrement(ref _queries_in_progress);
			if (num < 0)
			{
				Reset();
			}
			break;
		}
		}
		if (loadBalancerStatus == LoadBalancerStatus.Succeeded)
		{
			Status = LoadBalancerStatus.Succeeded;
			return;
		}
		if (LoadBalancerStatus.Failed != loadBalancerStatus)
		{
			throw new SPException(SPResource.GetString("InvalidLoadBalancerStatusValue", new object[0]));
		}
		Status = LoadBalancerStatus.Failed;
	}

	public int GetNumInProgress()
	{
		return _queries_in_progress;
	}

	public bool Equals(LoadBalancedUriEndpoint other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return object.Equals(other._uri, _uri);
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj.GetType() != typeof(LoadBalancedUriEndpoint))
		{
			return false;
		}
		return Equals((LoadBalancedUriEndpoint)obj);
	}

	public override int GetHashCode()
	{
		return _uri.GetHashCode();
	}

	private void Reset()
	{
		Interlocked.Exchange(ref _queries_in_progress, 0);
	}
}
