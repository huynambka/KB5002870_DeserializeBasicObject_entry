using System;
using System.IO;
using System.IdentityModel.Tokens;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Newtonsoft.Json;

namespace Microsoft.Vroom.Helpers;

public class HttpRequestExecutor : IWebRequestExecutor
{
	private readonly IAnalyticsHttpClientFactory clientFactory;

	private static readonly JsonSerializer Serializer = new JsonSerializer();

	public HttpRequestExecutor(IAnalyticsHttpClientFactory clientFactory)
	{
		this.clientFactory = clientFactory;
	}

	public Task<T> ExecuteRequestAndDeserializeJsonAsync<T>(Request request, CancellationToken cancellationToken = default(CancellationToken))
	{
		return ExecuteRequestAndParseResult(request, ReadContentAs<T>, cancellationToken);
	}

	public Task<byte[]> ExecuteRequestAndGetBytesAsync(Request request, CancellationToken cancellationToken = default(CancellationToken))
	{
		return ExecuteRequestAndParseResult(request, ReadContentAsByteArray, cancellationToken);
	}

	public Task<T> ExecuteRequestAndGetBytesWithCallbackAsync<T>(Request request, Func<HttpWebResponse, byte[], T> onSuccess, Func<T> onExpectedFailure = null)
	{
		throw new NotImplementedException();
	}

	public Task<HttpResponseMessage> ExecuteRequestAndGetRawResponseAsync(Request request, CancellationToken cancellationToken = default(CancellationToken))
	{
		return ExecuteRequestAndParseResult<HttpResponseMessage>(request, null, cancellationToken);
	}

	public Task<string> ExecuteRequestAndGetStringAsync(Request request, CancellationToken cancellationToken = default(CancellationToken))
	{
		return ExecuteRequestAndParseResult(request, ReadContentAsString, cancellationToken);
	}

	public Task<XDocument> ExecuteRequestAndParseXDocumentAsync(Request request, CancellationToken cancellationToken = default(CancellationToken))
	{
		return ExecuteRequestAndParseResult(request, ReadContentAsXDocument, cancellationToken);
	}

	public Task<bool> ExecuteRequestWithNoResponseBody(Request request, CancellationToken cancellationToken = default(CancellationToken))
	{
		return ExecuteRequestAndParseResult(request, NoOp, cancellationToken);
	}

	private static Task<bool> NoOp(HttpResponseMessage response)
	{
		return Task.FromResult(result: true);
	}

	private static async Task<T> ReadContentAs<T>(HttpResponseMessage response)
	{
		using Stream responseStream = await response.Content.ReadAsStreamAsync().ConfigureAwait(continueOnCapturedContext: false);
		using StreamReader streamReader = new StreamReader(responseStream);
		JsonReader val = (JsonReader)new JsonTextReader((TextReader)streamReader);
		try
		{
			T val2 = Serializer.Deserialize<T>(val);
			if (val2 is ICustomResponseHandler customResponseHandler)
			{
				customResponseHandler.HandleResponse(response);
			}
			return val2;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static async Task<byte[]> ReadContentAsByteArray(HttpResponseMessage response)
	{
		using Stream responseStream = await response.Content.ReadAsStreamAsync().ConfigureAwait(continueOnCapturedContext: false);
		using MemoryStream resultStream = new MemoryStream();
		if (responseStream != null)
		{
			await responseStream.CopyToAsync(resultStream).ConfigureAwait(continueOnCapturedContext: false);
		}
		return resultStream.ToArray();
	}

	private static Task<string> ReadContentAsString(HttpResponseMessage response)
	{
		return response.Content.ReadAsStringAsync();
	}

	private static async Task<XDocument> ReadContentAsXDocument(HttpResponseMessage response)
	{
		using Stream responseStream = await response.Content.ReadAsStreamAsync().ConfigureAwait(continueOnCapturedContext: false);
		return (responseStream == null) ? null : XDocument.Load(responseStream);
	}

	private async Task<T> ExecuteRequestAndParseResult<T>(Request request, Func<HttpResponseMessage, Task<T>> parseFunc, CancellationToken cancellationToken)
	{
		HttpResponseMessage response = await ExecuteRequestWithMonitorAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (response == null || !response.IsSuccessStatusCode)
		{
			response?.Dispose();
			return default(T);
		}
		if (parseFunc != null)
		{
			T result = await parseFunc(response).ConfigureAwait(continueOnCapturedContext: false);
			response.Dispose();
			return result;
		}
		return (T)(object)response;
	}

	private async Task<HttpResponseMessage> ExecuteRequestWithMonitorAsync(Request request, CancellationToken cancellationToken)
	{
		HttpResponseMessage response = null;
		try
		{
			IAnalyticsHttpClient client = await clientFactory.CreateHttpClientForRequest(request).ConfigureAwait(continueOnCapturedContext: false);
			response = await client.SendAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			client.GetMonitoringProperties(response);
			return response;
		}
		catch (AnalyticsWebRequestException ex)
		{
			ex.HasBeenQoSLogged = true;
			response?.Dispose();
			throw;
		}
		catch (AuthException)
		{
			response?.Dispose();
			throw;
		}
		catch (AnalyticsException ex3)
		{
			ex3.HasBeenQoSLogged = true;
			response?.Dispose();
			throw;
		}
		catch (SecurityTokenExpiredException)
		{
			response?.Dispose();
			throw;
		}
		catch (SecurityTokenException)
		{
			response?.Dispose();
			throw new AnalyticsException(ErrorCodes.SecurityTokenException);
		}
		catch (Exception ex6)
		{
			response?.Dispose();
			throw new AnalyticsWebRequestException(ex6.Message);
		}
		finally
		{
		}
	}
}
