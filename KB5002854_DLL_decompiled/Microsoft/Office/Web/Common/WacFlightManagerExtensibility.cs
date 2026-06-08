using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using Microsoft.Office.ServicesInfrastructure.Flighting;

namespace Microsoft.Office.Web.Common;

public class WacFlightManagerExtensibility : IFlightManagerExtensibility, IDisposable
{
	private readonly IEdgeClient _edgeClient;

	private MemoryCache _edgeFlightsCache = new MemoryCache(typeof(WacFlightManagerExtensibility).FullName);

	private bool _disposed;

	public bool IsEdgeFlightsEnabled
	{
		get
		{
			if (Config.GetValue("EdgeFlightsIsEnabled", defaultValue: false))
			{
				return IsDatacenterAllowedForEdgeFlighting;
			}
			return false;
		}
	}

	public bool IsDatacenterAllowedForEdgeFlighting
	{
		get
		{
			if (WacFlighting.Env != DeploymentEnvironment.Production)
			{
				return true;
			}
			string value = Config.GetValue("WacDatacenterGoLocalUrlPrefixes", string.Empty);
			if (!string.IsNullOrEmpty(value))
			{
				IEnumerable<string> source = from s in value.Split(',')
					select s.ToLower();
				string value2 = ((!string.IsNullOrEmpty(ServiceInstanceFinder.MachineCluster)) ? ServiceInstanceFinder.MachineCluster.ToLower() : string.Empty);
				return !source.Contains(value2);
			}
			return false;
		}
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
			if (disposing && _edgeFlightsCache != null)
			{
				_edgeFlightsCache.Dispose();
				_edgeFlightsCache = null;
			}
			_disposed = true;
		}
	}

	public WacFlightManagerExtensibility(IEdgeClient edgeClient)
	{
		_edgeClient = edgeClient;
	}

	public IEnumerable<IExtensibilityFlight> AdjustFlightSelection(string idString, IReadOnlyDictionary<string, string> characteristics, IEnumerable<IExtensibilityFlight> coreSelectedFlights)
	{
		WacEdgeServicePropertyBag wacEdgeServicePropertyBag = null;
		if (!IsEdgeFlightsEnabled || string.IsNullOrEmpty(idString) || characteristics == null)
		{
			if (characteristics != null)
			{
				wacEdgeServicePropertyBag = new WacEdgeServicePropertyBag(idString, characteristics);
			}
			Log.TraceTag(38094341u, (LogCategory)822, Log.Level.Info, $"Unable to call Control Tower. Values from StandardFlightManager:: IsEdgeFlightsEnabled: {IsEdgeFlightsEnabled}, " + string.Format("idString: {0}", string.IsNullOrEmpty(idString) ? "<>" : "<IREDACTED>") + string.Format("edgeProperties: {0}", (wacEdgeServicePropertyBag == null) ? "null" : wacEdgeServicePropertyBag.LoggableEdgeCacheKey));
			return coreSelectedFlights;
		}
		List<IExtensibilityFlight> list = new List<IExtensibilityFlight>(coreSelectedFlights ?? new List<IExtensibilityFlight>());
		wacEdgeServicePropertyBag = new WacEdgeServicePropertyBag(idString, characteristics);
		List<IExtensibilityFlight> list2 = (List<IExtensibilityFlight>)_edgeFlightsCache.Get(wacEdgeServicePropertyBag.EdgeCacheKey);
		if (list2 == null)
		{
			list2 = new List<IExtensibilityFlight>();
			List<string> list3;
			try
			{
				list3 = _edgeClient.GetEdgeFlights(wacEdgeServicePropertyBag.ClientId, wacEdgeServicePropertyBag.UICulture, wacEdgeServicePropertyBag.Environment, wacEdgeServicePropertyBag.Host, wacEdgeServicePropertyBag.Application, wacEdgeServicePropertyBag.OwnerId, wacEdgeServicePropertyBag.FirstRelease).ToList();
			}
			catch (Exception ex)
			{
				Log.TraceTag(9298978u, (LogCategory)822, Log.Level.Error, ex.Message);
				list3 = null;
			}
			if (list3 != null)
			{
				Log.TraceTag(9298979u, (LogCategory)822, Log.Level.Info, "Flights from Edge: {0}", string.Join(";", list3));
				foreach (string item2 in list3)
				{
					IExtensibilityFlight item = (IExtensibilityFlight)(object)new WacExtensibilityFlight(item2);
					list.Add(item);
					list2.Add(item);
				}
				int value = Config.GetValue("EdgeCacheDurationInMinutes", 15);
				CacheItemPolicy policy = new CacheItemPolicy
				{
					AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(value)
				};
				_edgeFlightsCache.AddOrGetExisting(wacEdgeServicePropertyBag.EdgeCacheKey, list2, policy);
			}
		}
		else
		{
			Log.TraceTag(9299009u, (LogCategory)822, Log.Level.Info, "Flights in cache (key:{0}, value:{1})", wacEdgeServicePropertyBag.LoggableEdgeCacheKey, string.Join(";", list2.Select((IExtensibilityFlight flight) => ((IFlight)flight).FlightId)));
			foreach (IExtensibilityFlight item3 in list2)
			{
				if (!list.Contains(item3))
				{
					list.Add(item3);
				}
			}
		}
		return list;
	}

	public IEnumerable<IExtensibilityFlight> AdjustFlightSelection(string flightId, bool mayBeReassigned, IEnumerable<IExtensibilityFlight> coreSelectedFlights)
	{
		if (!IsEdgeFlightsEnabled || string.IsNullOrEmpty(flightId))
		{
			return coreSelectedFlights;
		}
		List<IExtensibilityFlight> list = ((coreSelectedFlights != null) ? coreSelectedFlights.ToList() : new List<IExtensibilityFlight>());
		HashSet<string> hashSet = new HashSet<string>();
		foreach (IExtensibilityFlight item in list)
		{
			hashSet.Add(((IFlight)item).FlightId);
		}
		string[] array = flightId.Split(';');
		foreach (string text in array)
		{
			if (!hashSet.Contains(text))
			{
				list.Add((IExtensibilityFlight)(object)new WacExtensibilityFlight(text));
			}
		}
		return list;
	}

	public IEnumerable<IExtensibilityFlight> AdjustFlightSelectionForTest(string flightId, IEnumerable<IExtensibilityFlight> coreSelectedFlights)
	{
		return coreSelectedFlights;
	}

	public string CreateCombinedFlightId(IEnumerable<string> containedFlightIds)
	{
		if (!IsEdgeFlightsEnabled)
		{
			return null;
		}
		if (containedFlightIds == null)
		{
			return string.Empty;
		}
		return string.Join(";", containedFlightIds);
	}

	public IEnumerable<string> ExtractNonExtensibilityFlights(string flightId)
	{
		return null;
	}
}
