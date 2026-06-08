using System.Collections.Generic;
using Microsoft.Office.ServicesInfrastructure.Flighting;
using Microsoft.Office.ServicesInfrastructure.Flighting.Core;

namespace Microsoft.Office.Web.Common;

public class WacExtensibilityFlight : IExtensibilityFlight, IFlight
{
	private readonly string _flightId;

	public string FlightId => _flightId;

	public bool IsExtensibilityFlight => true;

	public WacExtensibilityFlight(string flightId)
	{
		_flightId = flightId;
	}

	public T GetSetting<T>()
	{
		return ClassGenerator.GetNewImplementationInstance<T>();
	}

	public IEnumerable<T> GetPossibleSettings<T>()
	{
		return new List<T> { GetSetting<T>() };
	}
}
