using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.DelveApi.Utils;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.Server.Search.DelveApi;

internal static class Extensions
{
	public static IList<T> GetNonNullElements<T>(this IEnumerable<T> items) where T : class
	{
		return items?.Where((T item) => item != null).ToList();
	}

	internal static HttpResponseMessage CreateExceptionResponseMessage(this HttpRequestMessage request, Exception exception)
	{
		ULS.SendTraceTag(7201032u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "Delve API request exception: {0}", exception);
		string message = string.Empty;
		DelveApiErrorCode errorCode = DelveApiErrorCode.UnknownError;
		string absolutePath = request.RequestUri.AbsolutePath;
		HttpStatusCode httpStatusCode;
		if (exception == null)
		{
			httpStatusCode = HttpStatusCode.InternalServerError;
			ULS.SendTraceTag(7201033u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Unexpected, "Internal error, no exception. API Endpoint: {0}", absolutePath);
		}
		else
		{
			if (exception is HttpResponseException)
			{
				throw exception;
			}
			message = exception.Message;
			if (exception is MiddleTierException ex)
			{
				httpStatusCode = ex.HttpStatusCode;
				errorCode = ex.ErrorCode;
				if (ex.InnerRequestUri != null)
				{
					ULS.SendTraceTag(7201034u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Inner request failed: {0}. API Endpoint: {1}, Method: {2}, Status: {3}, Uri: {4}", ex.Message, absolutePath, ex.InnerRequestMethod, ex.InnerRequestStatusCode, ex.InnerRequestUri);
				}
				else if (httpStatusCode != HttpStatusCode.NotFound)
				{
					ULS.SendTraceTag(7201035u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Request failed. API Endpoint: {0}, Exception: {1}", absolutePath, ex);
				}
			}
			else if (exception is UnauthorizedAccessException)
			{
				httpStatusCode = HttpStatusCode.Unauthorized;
				ULS.SendTraceTag(7201036u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Unauthorized. API Endpoint: {0}, Excpetion: {1}", absolutePath, exception);
			}
			else
			{
				httpStatusCode = HttpStatusCode.InternalServerError;
				ULS.SendTraceTag(7201037u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Internal error. API Endpoint: {0}, Exception: {1}", absolutePath, exception);
				errorCode = DelveApiErrorCode.InternalApiError;
				message = string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[2]
				{
					exception.GetType().Name,
					exception.Message
				});
			}
		}
		return request.CreateExceptionResponseMessage(httpStatusCode, message, errorCode);
	}

	internal static HttpResponseMessage CreateExceptionResponseMessage(this HttpRequestMessage request, HttpStatusCode statusCode, string message, DelveApiErrorCode errorCode)
	{
		Guid guid = ULS.CorrelationGet();
		DelveApiError delveApiError = new DelveApiError();
		delveApiError.ErrorCategory = statusCode.ToString();
		delveApiError.ErrorMessage = message;
		delveApiError.ErrorCode = errorCode;
		delveApiError.ErrorId = errorCode.ToString();
		delveApiError.CorrelationId = guid.ToString("D", CultureInfo.InvariantCulture);
		DelveApiError delveApiError2 = delveApiError;
		HttpResponseMessage httpResponseMessage = HttpRequestMessageExtensions.CreateResponse<DelveApiError>(request, statusCode, delveApiError2);
		httpResponseMessage.Headers.Add("X-Delve-LatestApiVersion", 1.ToString(CultureInfo.InvariantCulture));
		return httpResponseMessage;
	}

	internal static void DelveApiFailure(this SPReliabilityMonitor monitor, Exception e, uint expectedTag, uint unexpectedTag)
	{
		if (e is MiddleTierException ex)
		{
			if (ex.ExpectedError)
			{
				monitor.ExpectedFailure(expectedTag, e);
			}
			else
			{
				monitor.UnexpectedFailure(unexpectedTag, e);
			}
		}
		else
		{
			monitor.UnexpectedFailure(unexpectedTag, e);
		}
	}

	public static string CreateDelveClientTypeString(this HttpContext context)
	{
		string delveClientType = context.GetDelveClientType();
		if (string.IsNullOrEmpty(delveClientType))
		{
			return "DelveApi";
		}
		return delveClientType.Trim('\'');
	}

	public static string GetDelveClientVersionString(this HttpContext context)
	{
		return context.GetRequestHeaderValue("X-Delve-ClientVersion");
	}

	public static ClientPlatform GetDelveClientPlatform(this HttpContext context, bool throwIfNotSet = false)
	{
		string requestHeaderValue = context.GetRequestHeaderValue("X-Delve-ClientPlatform");
		if (string.IsNullOrEmpty(requestHeaderValue))
		{
			if (throwIfNotSet)
			{
				throw new MiddleTierBadRequestException(DelveApiErrorCode.MissingRequiredRequestHeader, "Missing required request header.");
			}
			return ClientPlatform.Unknown;
		}
		if (requestHeaderValue.StartsWith("Windows", StringComparison.OrdinalIgnoreCase))
		{
			if (!requestHeaderValue.Equals("Windows-Mobile", StringComparison.OrdinalIgnoreCase))
			{
				return ClientPlatform.Windows;
			}
			return ClientPlatform.WindowsMobile;
		}
		if (Enum.TryParse<ClientPlatform>(requestHeaderValue, ignoreCase: true, out var result))
		{
			return result;
		}
		return ClientPlatform.Unknown;
	}

	public static bool IsWebClient(this ClientPlatform platform)
	{
		if (platform != ClientPlatform.DelveWeb)
		{
			return platform == ClientPlatform.DelveWebTNarrow;
		}
		return true;
	}

	public static bool IsAndroidOrIosMobileClient(this ClientPlatform platform)
	{
		if (platform != ClientPlatform.Android)
		{
			return platform == ClientPlatform.iOS;
		}
		return true;
	}

	public static bool IsWindowsClient(this ClientPlatform platform)
	{
		if (platform != ClientPlatform.Windows)
		{
			return platform == ClientPlatform.WindowsMobile;
		}
		return true;
	}

	public static string GetDelveClientType(this HttpContext context)
	{
		return context.GetRequestQueryParameter("clienttype");
	}

	public static string GetRequestHeaderValue(this HttpContext context, string headerName)
	{
		return context?.Request.Headers[headerName];
	}

	public static async Task<TResult> ExecuteWithTimeout<TResult>(this Task<TResult> task, int millicesondsTimeout)
	{
		if (millicesondsTimeout == -1 || task.IsCompleted || (millicesondsTimeout > 0 && await Task.WhenAny(task, Task.Delay(millicesondsTimeout)) == task))
		{
			return await task.ConfigureAwait(continueOnCapturedContext: false);
		}
		TaskCompletionSource<TResult> tcs = new TaskCompletionSource<TResult>();
		tcs.TrySetException(new TimeoutException(string.Format(CultureInfo.InvariantCulture, "Task execution was timed out after {0}ms", new object[1] { millicesondsTimeout })));
		return await tcs.Task.ConfigureAwait(continueOnCapturedContext: false);
	}

	private static string GetRequestQueryParameter(this HttpContext context, string queryParameterName)
	{
		return context?.Request.QueryString[queryParameterName];
	}

	public static string GetStringFindByPrefixAndReturnRemainder(this IList<string> list, string property)
	{
		string text = list.FirstOrDefault((string x) => x.StartsWith(property));
		if (text == null)
		{
			return string.Empty;
		}
		return text.Substring(property.Length);
	}

	public static Guid ValidateAndParseGuid(this string stringGuid, string param, DelveApiErrorCode errorCode)
	{
		if (string.IsNullOrEmpty(stringGuid))
		{
			throw MiddleTierUtils.InvalidArgumentException(stringGuid, param);
		}
		if (!Guid.TryParse(stringGuid, out var result))
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Invalid parameter '{0}' specified.", new object[1] { param });
			throw new MiddleTierBadRequestException(errorCode, message);
		}
		return result;
	}

	public static TResult WaitAndUnwrapException<TResult>(this Task<TResult> task, int millisecondsTimeout = -1, CancellationToken cancellationToken = default(CancellationToken))
	{
		try
		{
			task.Wait(millisecondsTimeout, cancellationToken);
			return task.Result;
		}
		catch (AggregateException ex)
		{
			ULS.SendTraceTag(8781832u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Task wait failed with exception: {0}", ex);
			throw ex.InnerException;
		}
	}
}
