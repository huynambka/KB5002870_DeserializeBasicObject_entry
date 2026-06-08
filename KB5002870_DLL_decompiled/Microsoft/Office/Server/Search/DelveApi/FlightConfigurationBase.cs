using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.Utils;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Server.Search.DelveApi;

public abstract class FlightConfigurationBase : IFlightConfiguration
{
	private readonly string queryFlightString;

	private string[] queryFlights;

	internal FlightConfigurationBase(HttpContext context)
	{
		queryFlightString = context.Request.QueryString["flights"];
	}

	public abstract bool IsFlightEnabled(ExpFeatureId featureId);

	public abstract bool IsServerFlightEnabled(ExpFeatureId featureId);

	public bool IsQueryOverrideFlightEnabled(string featureId)
	{
		bool isEnabled;
		bool flag = IsFlightOverriddenInQueryString(featureId, out isEnabled) && isEnabled;
		LogFlightStatus(featureId, flag);
		return flag;
	}

	protected bool IsFlightOverriddenInQueryString(ExpFeatureId featureId, out bool isEnabled)
	{
		return IsFlightOverriddenInQueryString(featureId.ToString(), out isEnabled);
	}

	protected void LogFlightStatus(string featureId, bool status)
	{
		ULS.SendTraceTag(17598241u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Flight Status for Feature: {0}, Enabled: {1}", featureId, status);
	}

	private bool IsFlightOverriddenInQueryString(string featureId, out bool isEnabled)
	{
		IEnumerable<string> flightsFromQueryString = GetFlightsFromQueryString();
		if (flightsFromQueryString != null)
		{
			IEnumerable<string> source = flightsFromQueryString.Select((string x) => x.ToLower());
			isEnabled = source.Contains(featureId.ToLower());
			return true;
		}
		isEnabled = false;
		return false;
	}

	private IEnumerable<string> GetFlightsFromQueryString()
	{
		if (queryFlights != null)
		{
			return queryFlights;
		}
		if (string.IsNullOrEmpty(queryFlightString))
		{
			return null;
		}
		queryFlights = MiddleTierUtils.ConvertQueryStringParameterToArray(queryFlightString);
		return queryFlights;
	}
}
