using System;
using System.Collections.Specialized;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;

internal sealed class HttpRequestExecutor<T>
{
	private readonly IHttpClient httpClient;

	private readonly DelveApiErrorContext errorContext;

	private readonly NameValueCollection extraHeaders;

	private readonly Func<HttpResponseMessage, Task<MiddleTierException>> internalServerErrorHandler;

	public HttpRequestExecutor(IHttpClient httpClient, DelveApiErrorContext errorContext, Func<HttpResponseMessage, Task<MiddleTierException>> internalServerErrorHandler = null, NameValueCollection extraHeaders = null)
	{
		this.httpClient = httpClient;
		this.errorContext = errorContext;
		this.extraHeaders = extraHeaders;
		this.internalServerErrorHandler = internalServerErrorHandler;
	}

	public Task<T> PerformPostRequestAsync(Uri requestUri, HttpContent content)
	{
		return ProcessRequestContentsAsync(requestUri, content, HttpMethod.Post);
	}

	public Task<T> PerformPatchRequestAsync(Uri requestUri, HttpContent content)
	{
		return ProcessRequestContentsAsync(requestUri, content, new HttpMethod("PATCH"));
	}

	public Task<T> PerformGetRequestAsync(Uri requestUri)
	{
		return ProcessRequestAsync(requestUri, HttpMethod.Get, delegate
		{
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, requestUri);
			AddExtraHeaders(httpRequestMessage);
			if (!httpRequestMessage.Headers.Contains("Accept"))
			{
				httpRequestMessage.Headers.Add("Accept", "application/json;odata=verbose;charset=utf-8");
			}
			return httpRequestMessage;
		});
	}

	private Task<T> ProcessRequestContentsAsync(Uri requestUri, HttpContent content, HttpMethod httpMethod)
	{
		return ProcessRequestAsync(requestUri, httpMethod, delegate
		{
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage(httpMethod, requestUri);
			AddExtraHeaders(httpRequestMessage);
			httpRequestMessage.Headers.Add("Accept", "application/json;odata=verbose;charset=utf-8");
			httpRequestMessage.Content = content;
			httpRequestMessage.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json;odata=verbose");
			return httpRequestMessage;
		});
	}

	private void AddExtraHeaders(HttpRequestMessage request)
	{
		if (extraHeaders == null)
		{
			return;
		}
		foreach (string key in extraHeaders.Keys)
		{
			request.Headers.Add(key, extraHeaders.Get(key));
		}
	}

	private async Task<T> ProcessRequestAsync(Uri requestUri, HttpMethod httpMethod, Func<HttpRequestMessage> requestMaker)
	{
		Guid originalCorrelationId = ULS.CorrelationGet();
		string errorCaseDescription = string.Empty;
		try
		{
			using HttpResponseMessage response = await BaseHttpClient.SendAsync(httpClient, requestUri, requestMaker).ConfigureAwait(continueOnCapturedContext: false);
			if (response.IsSuccessStatusCode)
			{
				if (typeof(T) == typeof(string))
				{
					return (T)(object)(await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false));
				}
				return await HttpContentExtensions.ReadAsAsync<T>(response.Content).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (internalServerErrorHandler != null)
			{
				MiddleTierException exception = null;
				try
				{
					exception = await internalServerErrorHandler(response).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
				}
				if (exception != null)
				{
					throw exception;
				}
			}
			if (response.StatusCode == HttpStatusCode.Unauthorized)
			{
				string methodName = errorContext.MethodName;
				errorCaseDescription = GetScenarioDescription(null, "External endpoint returned 'Unauthorized'.", methodName, requestUri.AbsoluteUri);
				throw new MiddleTierInternalServerErrorException(errorContext.AuthError, "External endpoint returned 'Unauthorized'.", response.StatusCode);
			}
			if (response.StatusCode == HttpStatusCode.Forbidden)
			{
				string methodName2 = errorContext.MethodName;
				errorCaseDescription = GetScenarioDescription(null, "External endpoint returned 'Forbidden'.", methodName2, requestUri.AbsoluteUri);
				throw new MiddleTierInternalServerErrorException(errorContext.ForbiddenError, "External endpoint returned 'Forbidden'.", response.StatusCode);
			}
			errorCaseDescription = GetScenarioDescription(await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false), "Internal error.", errorContext.MethodName, requestUri.AbsoluteUri);
			throw CreateInternalException(requestUri, httpMethod, errorContext.InternalServerErrorCode, response);
		}
		catch (Exception ex)
		{
			ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
			originalCorrelationId = Guid.Empty;
			ULS.SendTraceTag(8754582u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "External request for [{0}] failed with the following description: {1}. Exception: {2}", errorContext.MethodName, errorCaseDescription, ex);
			if (ex is MiddleTierException)
			{
				throw;
			}
			throw CreateInternalException(requestUri, httpMethod, errorContext.InternalServerErrorCode, null, ex.Message);
		}
		finally
		{
			if (originalCorrelationId != Guid.Empty)
			{
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
			}
		}
	}

	private static MiddleTierException CreateInternalException(Uri requestUri, HttpMethod httpMethod, DelveApiErrorCode errorCode, HttpResponseMessage response = null, string exceptionMessage = null)
	{
		string text = "Failed to call external endpoint.";
		if (!string.IsNullOrEmpty(exceptionMessage))
		{
			text = text + " Exception: " + exceptionMessage;
		}
		MiddleTierInternalServerErrorException ex = new MiddleTierInternalServerErrorException(errorCode, text);
		ex.InnerRequestMethod = httpMethod;
		ex.InnerRequestUri = requestUri;
		ex.InnerRequestStatusCode = response?.StatusCode;
		return ex;
	}

	private static string GetScenarioDescription(string content = null, string exceptionMessage = null, string method = null, string requestUri = null)
	{
		string text = "Failed to call external endpoint.";
		if (!string.IsNullOrEmpty(requestUri))
		{
			text = text + " Uri: " + requestUri;
		}
		if (!string.IsNullOrEmpty(method))
		{
			text = text + " Method: " + method;
		}
		if (!string.IsNullOrEmpty(exceptionMessage))
		{
			text = text + " Exception: " + exceptionMessage;
		}
		if (!string.IsNullOrEmpty(content))
		{
			text = text + " Server returned: " + content;
		}
		return text;
	}
}
