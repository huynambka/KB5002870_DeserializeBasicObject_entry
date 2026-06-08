using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Microsoft.Office.Server.Search.Analytics.AzureClient;

public class AzureClientBase
{
	protected const string AnalyticsRoot = "analytics";

	private readonly string serviceTenant;

	private readonly TimeSpan defaultTimeout = TimeSpan.FromMinutes(10.0);

	private string Endpoint { get; set; }

	private ICredentials Credentials { get; set; }

	private string ContentFarm { get; set; }

	private string TestId { get; set; }

	public AzureClientBase(string endpoint, ICredentials credentials, string contentFarm, string serviceTenant)
	{
		Endpoint = endpoint;
		Credentials = credentials;
		ContentFarm = contentFarm;
		this.serviceTenant = serviceTenant;
	}

	public AzureClientBase(AzureConfiguration options)
		: this(options.Endpoint, options.Credentials, options.ContentFarm, options.ServiceTenant)
	{
	}

	public AzureClientBase SetTestId(string testId)
	{
		TestId = testId;
		return this;
	}

	protected HttpClientHandler CreateHttpClientHandler()
	{
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.Credentials = Credentials;
		httpClientHandler.AllowAutoRedirect = true;
		httpClientHandler.PreAuthenticate = true;
		return httpClientHandler;
	}

	protected HttpClient CreateHttpClient(HttpClientHandler handler)
	{
		HttpClient httpClient = new HttpClient(handler);
		httpClient.Timeout = defaultTimeout;
		httpClient.BaseAddress = new Uri(Endpoint);
		HttpClient httpClient2 = httpClient;
		httpClient2.DefaultRequestHeaders.Accept.Clear();
		httpClient2.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		return httpClient2;
	}

	protected HttpRequestMessage CreateRequest(HttpMethod httpMethod, Uri url)
	{
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(httpMethod, url);
		httpRequestMessage.Headers.Add("X-Farm-Label", ContentFarm ?? string.Empty);
		if (TestId != null)
		{
			httpRequestMessage.Headers.Add("X-Test-Id", TestId);
		}
		if (serviceTenant != null && serviceTenant.EndsWith("evo", StringComparison.InvariantCultureIgnoreCase))
		{
			httpRequestMessage.Headers.Add("X-SCS-ForceAuth", "evo");
		}
		else
		{
			httpRequestMessage.Headers.Add("X-SCS-ForceAuth", "acs");
		}
		return httpRequestMessage;
	}
}
