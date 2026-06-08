using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.ContentEngine.Services.Admin;
using Microsoft.Ceres.ContentEngine.Services.ContentPush;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush;

internal sealed class ScsManagementService : IScsManagement
{
	private const string AcsIdentifier = "acs";

	private const string EvoIdentifier = "evo";

	private const string ForceAuthHeader = "X-SCS-ForceAuth";

	public const int ThrottlingHttpStatusCode = 429;

	internal IAzureCredentialsService CredentialsService;

	internal IAzureApiConfiguration Configuration;

	private readonly Random rnd = new Random();

	internal ScsManagementService()
	{
	}

	public GenericScsResponse InvokeGenericRequest(GenericScsRequest request, ScsRequestType requestType = (ScsRequestType)0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		GenericScsResponse val = null;
		for (int i = 0; i < 10; i++)
		{
			val = InvokeGenericRequestInternal(request, requestType);
			if (val.StatusCode != 429)
			{
				break;
			}
			ULS.SendTraceTag(36230598u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Broker: SCS returned throttled result for {0} {1}, retry {2}", new object[3] { request.Uri, requestType, i });
			Thread.Sleep(TimeSpan.FromMilliseconds(rnd.Next(250, (i + 1) * 1000)));
		}
		return val;
	}

	private GenericScsResponse InvokeGenericRequestInternal(GenericScsRequest request, ScsRequestType requestType = (ScsRequestType)0)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected I4, but got Unknown
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Expected O, but got Unknown
		if (CredentialsService == null)
		{
			throw new ArgumentException("CredentialsService was not resolved/injected");
		}
		if (Configuration == null)
		{
			throw new ArgumentException("Configuration was not resolved/injected");
		}
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.Credentials = CredentialsService.GetCredentials(Configuration.ServiceTenant);
		httpClientHandler.AllowAutoRedirect = true;
		httpClientHandler.PreAuthenticate = true;
		HttpClientHandler handler = httpClientHandler;
		string text = "application/json";
		if (!string.IsNullOrEmpty(request.ContentType))
		{
			text = request.ContentType;
		}
		string requestUri;
		switch ((int)requestType)
		{
		case 0:
			requestUri = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { Configuration.EndPointAddress, request.Uri });
			break;
		case 1:
		{
			string text2 = Configuration.EndPointAddress.Replace("backend", "analytics");
			requestUri = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { text2, request.Uri });
			break;
		}
		case 2:
			throw new ArgumentException("Request type Frontend not supported yet");
		default:
			throw new ArgumentException("Unsupported Request type");
		}
		HttpClient httpClient = new HttpClient(handler);
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(new HttpMethod(request.Method), requestUri);
		if (text.Contains("multipart"))
		{
			byte[] bytes = Encoding.UTF8.GetBytes(request.Body);
			httpRequestMessage.Content = new ByteArrayContent(bytes);
			httpRequestMessage.Content.Headers.Remove("Content-Type");
			httpRequestMessage.Content.Headers.TryAddWithoutValidation("Content-Type", text);
		}
		else
		{
			httpRequestMessage.Content = (string.IsNullOrEmpty(request.Body) ? null : new StringContent(request.Body, Encoding.UTF8, text));
		}
		if (request.Headers != null)
		{
			foreach (Header header in request.Headers)
			{
				httpRequestMessage.Headers.Add(header.Name, header.Value);
			}
		}
		if (Configuration.ServiceTenant.EndsWith("evo", StringComparison.InvariantCultureIgnoreCase))
		{
			httpRequestMessage.Headers.Remove("X-SCS-ForceAuth");
			httpRequestMessage.Headers.Add("X-SCS-ForceAuth", "evo");
		}
		else
		{
			httpRequestMessage.Headers.Remove("X-SCS-ForceAuth");
			httpRequestMessage.Headers.Add("X-SCS-ForceAuth", "acs");
		}
		httpRequestMessage.Headers.Add("X-Farm-Label", Configuration.ContentFarmId);
		StringBuilder stringBuilder = new StringBuilder(128);
		foreach (KeyValuePair<string, IEnumerable<string>> header2 in httpRequestMessage.Headers)
		{
			stringBuilder.AppendFormat("[{0}]=['{1}'],", header2.Key, string.Join("', '", header2.Value));
		}
		ULS.SendTraceTag(24974530u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Broker: Calling SCS Management service: {0} with the following headers: {1}. Request type: {2}", new object[3]
		{
			ToStringUtils.SafeUri(httpRequestMessage.RequestUri.AbsoluteUri),
			stringBuilder.ToString(),
			requestType
		});
		HttpResponseMessage result = httpClient.SendAsync(httpRequestMessage).Result;
		List<Header> headers = null;
		if (result.Headers != null)
		{
			headers = result.Headers.Select(ConvertHeader).ToList();
		}
		GenericScsResponse val = new GenericScsResponse();
		val.Content = result.Content.ReadAsStringAsync().Result;
		val.StatusCode = (int)result.StatusCode;
		val.Headers = headers;
		return val;
	}

	private static Header ConvertHeader(KeyValuePair<string, IEnumerable<string>> header)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		List<string> list = ((header.Value != null) ? header.Value.ToList() : new List<string>(0));
		return new Header(header.Key, (IList<string>)list);
	}
}
