using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.ServicesInfrastructure.Flighting;

namespace Microsoft.Office.Web.Common;

public class WacFlightManagerExtensibilityForDefaultFlights : IFlightManagerExtensibility, IDisposable
{
	private IWacDefaultFlightsReader _defaultFlightsReader;

	private bool _disposed;

	public WacFlightManagerExtensibilityForDefaultFlights(IWacDefaultFlightsReader defaultFlightsReader)
	{
		_defaultFlightsReader = defaultFlightsReader;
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
			if (disposing)
			{
				_defaultFlightsReader?.Dispose();
				_defaultFlightsReader = null;
			}
			_disposed = true;
		}
	}

	public IEnumerable<IExtensibilityFlight> AdjustFlightSelection(string idString, IReadOnlyDictionary<string, string> characteristics, IEnumerable<IExtensibilityFlight> coreSelectedFlights)
	{
		List<IExtensibilityFlight> list = new List<IExtensibilityFlight>(coreSelectedFlights ?? new List<IExtensibilityFlight>());
		IEnumerable<string> defaultFlights = _defaultFlightsReader.GetDefaultFlights();
		if (defaultFlights != null)
		{
			Log.TraceTag(21251918u, (LogCategory)822, Log.Level.Info, "Flights from default list: {0}", string.Join(";", defaultFlights));
			foreach (string item2 in defaultFlights)
			{
				IExtensibilityFlight item = (IExtensibilityFlight)(object)new WacExtensibilityFlight(item2);
				list.Add(item);
			}
		}
		return list;
	}

	public IEnumerable<IExtensibilityFlight> AdjustFlightSelection(string flightId, bool mayBeReassigned, IEnumerable<IExtensibilityFlight> coreSelectedFlights)
	{
		if (WacFlighting.Env != DeploymentEnvironment.Test || string.IsNullOrEmpty(flightId))
		{
			return coreSelectedFlights;
		}
		List<IExtensibilityFlight> list = coreSelectedFlights?.ToList() ?? new List<IExtensibilityFlight>();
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
		if (containedFlightIds != null)
		{
			return string.Join(";", containedFlightIds);
		}
		return string.Empty;
	}

	public IEnumerable<string> ExtractNonExtensibilityFlights(string flightId)
	{
		return null;
	}
}
