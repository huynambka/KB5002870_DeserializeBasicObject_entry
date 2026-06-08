using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal class ODataServicePoint
{
	private WeakReference servicePointRef;

	private TimeSpan m_MaxIdleTime = TimeSpan.FromSeconds(30.0);

	private int MaxConnections = 32;

	private ConcurrentDictionary<string, DateTime> m_connectionIdleTime = new ConcurrentDictionary<string, DateTime>();

	public ServicePoint ServicePoint
	{
		get
		{
			ServicePoint result = null;
			if (servicePointRef != null && servicePointRef.IsAlive)
			{
				result = servicePointRef.Target as ServicePoint;
			}
			return result;
		}
	}

	public bool IsValid
	{
		get
		{
			if (ServicePoint != null)
			{
				return CurrentConnections > 0;
			}
			return false;
		}
	}

	public int NrConnectionGroups => m_connectionIdleTime.Keys.Count;

	private int CurrentConnections
	{
		get
		{
			if (ServicePoint == null)
			{
				return 0;
			}
			return ServicePoint.CurrentConnections;
		}
	}

	public ODataServicePoint(WeakReference spRef)
	{
		servicePointRef = spRef;
	}

	public bool IsConnectionLimitExceeded()
	{
		return CurrentConnections > MaxConnections;
	}

	public void AddConnectionGroup(string connectionGroup)
	{
		m_connectionIdleTime[connectionGroup] = DateTime.UtcNow;
	}

	public void CleanupConnectionGroup()
	{
		foreach (KeyValuePair<string, DateTime> item in m_connectionIdleTime)
		{
			string key = item.Key;
			if (DateTime.UtcNow - item.Value > m_MaxIdleTime)
			{
				ServicePoint servicePoint = ServicePoint;
				if (servicePoint != null && !servicePoint.CloseConnectionGroup(key))
				{
					ULS.SendTraceTag(2156190u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Failed to close connection group with id '{0}', may not exist for endpoint '{1}'", key, servicePoint.Address);
				}
				m_connectionIdleTime.TryRemove(key, out var _);
			}
		}
	}
}
