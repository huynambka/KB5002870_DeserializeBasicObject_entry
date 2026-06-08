using System;
using System.Collections.Generic;
using System.Threading;
using System.Web;

namespace Microsoft.Office.Web.Common;

public static class ProcessLevelLoadBalancerManager
{
	private const LogCategory LogCategory = (LogCategory)390;

	private static readonly TimeSpan LockTimeout = TimeSpan.FromSeconds(5.0);

	private static readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim();

	private static readonly Dictionary<OfficeServiceType, ServiceLoadBalancer> _balancers = new Dictionary<OfficeServiceType, ServiceLoadBalancer>();

	private static readonly Dictionary<OfficeServiceType, ServiceLoadBalancer> _balancersExcludingScaleUnit = new Dictionary<OfficeServiceType, ServiceLoadBalancer>();

	public static ServiceLoadBalancer GetBalancer(OfficeServiceType serviceType)
	{
		return GetBalancerInternal(serviceType, excludeCurrentScaleUnit: false);
	}

	public static ServiceLoadBalancer GetBalancerExcludingCurrentScaleUnit(OfficeServiceType serviceType)
	{
		return GetBalancerInternal(serviceType, excludeCurrentScaleUnit: true);
	}

	private static ServiceLoadBalancer GetBalancerInternal(OfficeServiceType serviceType, bool excludeCurrentScaleUnit)
	{
		Dictionary<OfficeServiceType, ServiceLoadBalancer> dictionary = (excludeCurrentScaleUnit ? _balancersExcludingScaleUnit : _balancers);
		if (!_lock.TryEnterReadLock(LockTimeout))
		{
			Log.TraceTag(4847776u, (LogCategory)390, Log.Level.Error, "Timeout on EnterReadLock for ProcessLevelLoadBalancerManager.GetBalancer [Agent: {0}]", serviceType);
			return null;
		}
		ServiceLoadBalancer value;
		try
		{
			if (!Config.IsProductionEnvironment() && HttpContext.Current != null)
			{
				string text = HttpContext.Current.Request.QueryString["machinefilter"];
				if (!string.IsNullOrEmpty(text))
				{
					return new GlobalListLoadBalancer(serviceType, text, excludeCurrentScaleUnit);
				}
			}
			dictionary.TryGetValue(serviceType, out value);
			if (value != null)
			{
				return value;
			}
		}
		finally
		{
			_lock.ExitReadLock();
		}
		if (!_lock.TryEnterWriteLock(LockTimeout))
		{
			Log.TraceTag(4847777u, (LogCategory)390, Log.Level.Error, "Timeout on EnterWriteLock for ProcessLevelLoadBalancerManager.GetBalancer [Agent: {0}]", serviceType);
			return null;
		}
		using (new TimerThresholdLogger("ProcessLevelLoadBalancer.GetBalancer holding write lock"))
		{
			try
			{
				dictionary.TryGetValue(serviceType, out value);
				if (value == null)
				{
					value = new GlobalListLoadBalancer(serviceType, excludeCurrentScaleUnit);
					dictionary.Add(serviceType, value);
				}
			}
			finally
			{
				_lock.ExitWriteLock();
			}
		}
		return value;
	}
}
