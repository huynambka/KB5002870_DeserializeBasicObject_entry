using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.Server.Search.DelveEmbed;

internal static class Extensions
{
	private const string ResponseEndedKey = "ResponseEnded";

	private const string ApplicationJson = "application/json";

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

	internal static void CreateExceptionResponseAndLogIt(HttpContext context, HttpStatusCode statusCode, string message, DelveEmbedErrorCode errorCode)
	{
		Guid guid = ULS.CorrelationGet();
		DelveEmbedError delveEmbedError = new DelveEmbedError();
		delveEmbedError.ErrorCategory = statusCode.ToString();
		delveEmbedError.ErrorMessage = message;
		delveEmbedError.ErrorCode = errorCode;
		delveEmbedError.ErrorId = errorCode.ToString();
		delveEmbedError.CorrelationId = guid.ToString("D", CultureInfo.InvariantCulture);
		DelveEmbedError responseContent = delveEmbedError;
		ULS.SendTraceTag(8409745u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "DelveEmbed Exception Response is created with message: {0}, Status code: {1}, DelveEmbed Error code: {2}.", message, statusCode, errorCode);
		CreateResponse(context, responseContent, statusCode);
	}

	internal static void CreateResponse(HttpContext context, object responseContent, HttpStatusCode statusCode)
	{
		HttpResponse response = context.Response;
		object obj = context.Items["ResponseEnded"];
		if (obj == null || !(bool)obj)
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(responseContent.GetType());
			context.Items["ResponseEnded"] = true;
			context.ClearError();
			response.Clear();
			response.StatusCode = (int)statusCode;
			response.Headers["X-DelveEmbed-LatestApiVersion"] = 1.ToString(CultureInfo.InvariantCulture);
			response.ContentType = "application/json";
			using (MemoryStream memoryStream = new MemoryStream())
			{
				dataContractJsonSerializer.WriteObject(memoryStream, responseContent);
				response.Write(Encoding.UTF8.GetString(memoryStream.ToArray()));
			}
			response.End();
		}
	}

	internal static void DelveEmbedFailure(this SPReliabilityMonitor monitor, Exception e, uint expectedTag, uint unexpectedTag)
	{
		if (e is DelveEmbedException)
		{
			if (e is DelveEmbedInternalServerErrorException)
			{
				monitor.UnexpectedFailure(unexpectedTag, e);
			}
			else
			{
				monitor.ExpectedFailure(expectedTag, e);
			}
		}
		else
		{
			monitor.UnexpectedFailure(unexpectedTag, e);
		}
	}
}
