using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class RawEventStoreLocationCollection : IEnumerable
{
	private const string defaultShareName = "Analytics";

	private const string EventStoreFolderName = "EventStore";

	private static readonly TimeSpan RetryTimeout = new TimeSpan(1, 0, 0);

	private readonly object _lock = new object();

	private readonly List<RawEventStoreLocation> _locationList;

	private readonly SearchServiceApplication _ssa;

	private int _index;

	private int _validLocationsNum;

	public int Count => _locationList.Count;

	internal bool HasValidLocations
	{
		get
		{
			lock (_lock)
			{
				return Count > 0 && _validLocationsNum > 0;
			}
		}
	}

	public RawEventStoreLocationCollection(SearchServiceApplication serviceApplication)
	{
		_ssa = serviceApplication;
		_locationList = new List<RawEventStoreLocation>();
		Initialize();
	}

	internal static string GetEventStoreShare(string serverName, string ssaApplicationName)
	{
		string path = "\\\\" + serverName + "\\Analytics_" + ssaApplicationName;
		return Path.Combine(path, "EventStore");
	}

	private void Initialize()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		_index = 0;
		_validLocationsNum = 0;
		foreach (Component component in _ssa.AnalyticsTopology.GetComponents())
		{
			Component val = component;
			AnalyticsProcessingComponent val2 = (AnalyticsProcessingComponent)(object)((val is AnalyticsProcessingComponent) ? val : null);
			if (val2 != null)
			{
				RawEventStoreLocation item = new RawEventStoreLocation(GetEventStoreShare(((Component)val2).ServerName, _ssa.ApplicationName), ((Component)val2).ServerName);
				_locationList.Add(item);
				_validLocationsNum++;
			}
		}
	}

	private RawEventStoreLocation GetLocalLocation()
	{
		string machineName = Environment.MachineName;
		return _locationList.FirstOrDefault((RawEventStoreLocation loc) => machineName.Equals(loc.MachineName));
	}

	public IEnumerator GetEnumerator()
	{
		return _locationList.GetEnumerator();
	}

	internal bool ResetLocations()
	{
		lock (_lock)
		{
			if (_validLocationsNum > 0 && _validLocationsNum == Count)
			{
				return true;
			}
			return ResetLocationsWithTimeout();
		}
	}

	private bool ResetLocationsWithTimeout()
	{
		DateTime utcNow = DateTime.UtcNow;
		_validLocationsNum = 0;
		foreach (RawEventStoreLocation location in _locationList)
		{
			if (!location.IsOnline && location.MarkedOffline.Add(RetryTimeout) <= utcNow)
			{
				location.IsOnline = true;
			}
			if (location.IsOnline)
			{
				_validLocationsNum++;
			}
		}
		return _validLocationsNum > 0;
	}

	internal RawEventStoreLocation GetRoundRobinedLocation(bool preferLocal)
	{
		lock (_lock)
		{
			if (!HasValidLocations)
			{
				return null;
			}
			RawEventStoreLocation rawEventStoreLocation = null;
			if (preferLocal)
			{
				rawEventStoreLocation = GetLocalLocation();
			}
			int count = _locationList.Count;
			int num = 0;
			while (num < count && (rawEventStoreLocation == null || !rawEventStoreLocation.IsOnline))
			{
				num++;
				_index %= count;
				rawEventStoreLocation = _locationList[_index++];
			}
			ULS.ShipAssertTag(1337301u, ULSCat.msoulscat_SEARCH_Analytics, rawEventStoreLocation.IsOnline);
			return rawEventStoreLocation;
		}
	}

	internal void MarkLocationDown(RawEventStoreLocation location)
	{
		if (location == null || !location.IsOnline)
		{
			return;
		}
		lock (_lock)
		{
			if (location.IsOnline)
			{
				location.IsOnline = false;
				_validLocationsNum--;
			}
		}
	}

	public static RawEventStoreLocationCollection GetLocal(SearchServiceApplication serviceApplication)
	{
		if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
		{
			return null;
		}
		return new RawEventStoreLocationCollection(serviceApplication);
	}
}
