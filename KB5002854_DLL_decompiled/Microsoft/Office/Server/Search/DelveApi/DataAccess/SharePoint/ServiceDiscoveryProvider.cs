using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal sealed class ServiceDiscoveryProvider : IServiceDiscoveryProvider
{
	public class ServiceEndpoint
	{
		public Uri ServiceEndpointUri { get; set; }

		public Uri ServiceResourceId { get; set; }
	}

	private const string ServiceDiscoveryAuthorityPpe = "https://api.officeppe.com";

	private const string ServiceDiscoveryAuthorityProd = "https://api.office.com";

	private const string ServiceDiscoveryQueryTemplate = "/discovery/v1.0/me/services?$filter=entityKey%20eq%20{0}";

	private readonly string[] servicesToDiscover = new string[4] { "'Mail@O365_EXCHANGE'", "'RootSite@O365_SHAREPOINT'", "'MyFiles@O365_SHAREPOINT'", "'Directory@AZURE'" };

	private readonly IDelveApiContext apiContext;

	private readonly IHttpClient client;

	private string serviceDiscoveryQueryString;

	public ServiceDiscoveryProvider(IDelveApiContext apiContext, IHttpClient client)
	{
		if (apiContext == null)
		{
			throw new ArgumentNullException("apiContext");
		}
		this.client = client;
		this.apiContext = apiContext;
		Initialize();
	}

	public async Task<Dictionary<string, ServiceEndpoint>> GetServiceEndpoints()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			Guid originalCorrelationId = ULS.CorrelationGet();
			HttpResponseMessage response;
			try
			{
				response = await client.GetAsync(serviceDiscoveryQueryString).ConfigureAwait(continueOnCapturedContext: false);
				if (response.IsSuccessStatusCode)
				{
					return ParseServiceEndpoints(await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false));
				}
			}
			finally
			{
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
			}
			if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden)
			{
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.ServiceDiscoveryAuthorizationError, "Failed to authorize with the discovery service.");
			}
			string errorResponse = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
			ULS.SendTraceTag(8714400u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Could not perform service discovery. Response code: {0}. Response body: {1}", response.StatusCode, errorResponse);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.ServiceDiscoveryFailed, "Could not perform service discovery.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7698248u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Could not find the mail server hostname: {0}", ex);
			if (ex is MiddleTierException)
			{
				throw;
			}
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Could not perform service discovery.");
		}
		finally
		{
			ULS.SendTraceTag(7698249u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "ServiceDiscovery finished in {0} ms", stopwatch.ElapsedMilliseconds);
		}
	}

	private void Initialize()
	{
		string host = apiContext.RequestContext.Request.Url.Host;
		bool flag = !apiContext.ForceProdDiscoveryOverride && (host.EndsWith(".spoppe.com", StringComparison.OrdinalIgnoreCase) || host.EndsWith(".officeppe.com", StringComparison.OrdinalIgnoreCase) || host.Equals("localhost", StringComparison.OrdinalIgnoreCase) || host.EndsWith(".spgrid.com", StringComparison.OrdinalIgnoreCase) || host.EndsWith(".cloudapp.net", StringComparison.OrdinalIgnoreCase));
		serviceDiscoveryQueryString = (flag ? "https://api.officeppe.com" : "https://api.office.com");
		serviceDiscoveryQueryString += string.Format(CultureInfo.InvariantCulture, "/discovery/v1.0/me/services?$filter=entityKey%20eq%20{0}", new object[1] { WebUtility.UrlEncode(string.Join(" or entityKey eq ", servicesToDiscover)) });
	}

	private Dictionary<string, ServiceEndpoint> ParseServiceEndpoints(string responseString)
	{
		Dictionary<string, ServiceEndpoint> dictionary = new Dictionary<string, ServiceEndpoint>(servicesToDiscover.Length);
		JObject val = JObject.Parse(responseString);
		JToken val2 = ((JToken)val).SelectToken("value");
		foreach (JToken item in (IEnumerable<JToken>)val2)
		{
			string key = ((object)item.SelectToken("entityKey")).ToString();
			string text = ((object)item.SelectToken("serviceEndpointUri")).ToString();
			string text2 = ((object)item.SelectToken("serviceResourceId")).ToString();
			ValidateHostname(text);
			ValidateHostname(text2);
			ServiceEndpoint serviceEndpoint = new ServiceEndpoint();
			serviceEndpoint.ServiceEndpointUri = new Uri(text, UriKind.Absolute);
			serviceEndpoint.ServiceResourceId = new Uri(text2, UriKind.Absolute);
			ServiceEndpoint value = serviceEndpoint;
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	private static void ValidateHostname(string hostname)
	{
		if (string.IsNullOrEmpty(hostname) || !hostname.StartsWith("https://", StringComparison.InvariantCultureIgnoreCase))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Discovery service returned an URI that was either null or uses non-HTTPS scheme: {0}", new object[1] { hostname }));
		}
	}
}
