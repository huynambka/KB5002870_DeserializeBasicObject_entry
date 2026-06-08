using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;

namespace Microsoft.Office.Web.Common;

public class EdgeServiceClient : IEdgeClient
{
	internal class FlightsFromEdge
	{
		public string[] Features { get; set; }

		public string FlightingVersion { get; set; }
	}

	private const string RequestMethod = "GET";

	private const string ImpressionGuidHeaderName = "X-MSEdge-IG";

	private const string CliendIdHeaderName = "X-MSEDGE-ClientId";

	private const string ApplicationIdHeaderName = "X-MSEdge-AppID";

	private const string MarketHeaderName = "X-MSEDGE-Market";

	private const string TrafficTypeHeaderName = "X-MSEDGE-TrafficType";

	private const string DataLocationHeaderName = "X-OCAS-DataLocation";

	private const string OwnerIdHeaderName = "X-OCAS-DocumentOwnerId";

	private const string FirstReleaseHeaderName = "X-OCAS-FirstRelease";

	public IEnumerable<string> GetEdgeFlights(string clientId, string marketFilter, string trafficTypeFilter, string dataLocationFilter, string applicationFilter, string ownerId, string firstRelease)
	{
		string value = Config.GetValue("EdgeEndpointUrl", string.Empty);
		if (!RequiredEdgeEndpointParametersPresent(value, clientId, marketFilter, trafficTypeFilter, dataLocationFilter, applicationFilter, firstRelease))
		{
			return Enumerable.Empty<string>();
		}
		Log.TraceTag(9298977u, (LogCategory)822, Log.Level.Info, "clientId:{0}, ui:{1}, env:{2}, host:{3}, app:{4}, ownerId:{5}, firstRelease:{6}", "IREDACTED", marketFilter, trafficTypeFilter, dataLocationFilter, applicationFilter, "IREDACTED", firstRelease);
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(value);
		httpWebRequest.Timeout = Config.GetValue("EdgeRequestTimeoutInMilliseconds", 500);
		httpWebRequest.Method = "GET";
		httpWebRequest.Headers.Add("X-MSEDGE-Market", marketFilter);
		httpWebRequest.Headers.Add("X-MSEDGE-TrafficType", trafficTypeFilter);
		httpWebRequest.Headers.Add("X-OCAS-DataLocation", dataLocationFilter);
		httpWebRequest.Headers.Add("X-OCAS-FirstRelease", firstRelease);
		httpWebRequest.Headers.Add("X-MSEDGE-ClientId", clientId);
		httpWebRequest.Headers.Add("X-MSEdge-AppID", applicationFilter);
		if (!string.IsNullOrEmpty(ownerId))
		{
			httpWebRequest.Headers.Add("X-OCAS-DocumentOwnerId", ownerId);
		}
		string text = Guid.NewGuid().ToString("N");
		Log.TraceTag(9298976u, (LogCategory)822, Log.Level.Info, "Edge Impression Guid: {0}", text);
		httpWebRequest.Headers.Add("X-MSEdge-IG", text);
		using (PerfMeasurementFactory.StartNew((PerfMeasurementId)93))
		{
			using WebResponse webResponse = httpWebRequest.GetResponse();
			using StreamReader streamReader = new StreamReader(webResponse.GetResponseStream());
			string input = streamReader.ReadToEnd();
			FlightsFromEdge flightsFromEdge = new JavaScriptSerializer().Deserialize<FlightsFromEdge>(input);
			if (Config.GetValue("LogFlightingDeploymentIdIsEnabled", defaultValue: true))
			{
				string value2 = flightsFromEdge?.FlightingVersion ?? string.Empty;
				if (!string.IsNullOrEmpty(value2) && HttpContext.Current != null && !HttpContext.Current.Items.Contains("AfdConfigurationStateId"))
				{
					HttpContext.Current.Items.Add("AfdConfigurationStateId", value2);
				}
			}
			return flightsFromEdge.Features;
		}
	}

	private bool RequiredEdgeEndpointParametersPresent(string edgeEndpointUrl, string clientId, string marketFilter, string trafficTypeFilter, string dataLocationFilter, string applicationFilter, string firstRelease)
	{
		if (string.IsNullOrEmpty(edgeEndpointUrl) || string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(marketFilter) || string.IsNullOrEmpty(trafficTypeFilter) || string.IsNullOrEmpty(dataLocationFilter) || string.IsNullOrEmpty(applicationFilter) || string.IsNullOrEmpty(firstRelease))
		{
			Log.TraceTag(24158598u, (LogCategory)822, Log.Level.Info, "Skip calling EdgeEndpoint due to missing or more parameters. edgePointUrl:{0}, clientId:{1}, ui:{2}, env:{3}, host:{4}, app:{5}, firstRelease:{6}", edgeEndpointUrl ?? string.Empty, "IREDACTED", marketFilter ?? string.Empty, trafficTypeFilter ?? string.Empty, dataLocationFilter ?? string.Empty, applicationFilter ?? string.Empty, firstRelease ?? string.Empty);
			return false;
		}
		return true;
	}
}
