using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

internal static class Extensions
{
	public static string ToLogString(string oAuthToken, IFileSyncRequest fileSyncRequest, CancellationToken cancellationToken, bool enableRetry)
	{
		return $"[EnableRetry:{enableRetry}|ActiveCancellationToken:{cancellationToken != CancellationToken.None}|FileSyncReq:{fileSyncRequest.ToLogString()}|OAuthToken:{oAuthToken}]";
	}

	public static string ToLogString(this IFileSyncRequest fileSyncRequest)
	{
		if (fileSyncRequest == null)
		{
			return string.Empty;
		}
		return $"[TenantId:{fileSyncRequest.TenantId}|FileType:{fileSyncRequest.FileType}|SyncSvcUrl:{fileSyncRequest.SyncSvcUrl}|FileId:{fileSyncRequest.FileId}|FileSyncDiagnosticsHeader:{fileSyncRequest.FileSyncDiagnosticsHeader ?? string.Empty}|AppAgent:{fileSyncRequest.ApplicationUserAgent}|CorrelationId:{fileSyncRequest.ClientCorrelationId}]";
	}

	public static string ToLogString(this IFileSyncResponse fileSyncResponse)
	{
		if (fileSyncResponse == null)
		{
			return string.Empty;
		}
		return $"[ResponseType:{fileSyncResponse.ResponseType}|NewSyncSvcUrl:{((fileSyncResponse.NewSyncSvcUrl != null) ? fileSyncResponse.NewSyncSvcUrl.ToString() : string.Empty)}|Latency:{fileSyncResponse.Latency}|Envelope:{fileSyncResponse.Envelope.ToLogString()}|Content:{((fileSyncResponse.Content == null) ? string.Empty : ((fileSyncResponse.ResponseType == FileSyncResponseType.NewFileAvailable) ? fileSyncResponse.Content.Length.ToString() : fileSyncResponse.Content))}|IndividualHttpResponsesCount:{((fileSyncResponse.IndividualHttpResponses != null) ? fileSyncResponse.IndividualHttpResponses.ToList().Count : 0)}|FileParseEx:{fileSyncResponse.FileParseException.ToLogString()}]";
	}

	public static string ToLogString(this ISyncFileEnvelope envelope)
	{
		if (envelope == null)
		{
			return string.Empty;
		}
		return $"[TenantId:{envelope.TenantId}|FileType:{envelope.FileType}|TimeStamp:{envelope.TimeStamp}|FileId:{envelope.FileId}]";
	}

	public static string ToLogStringGeneric<T>(this T data)
	{
		if (data == null)
		{
			return string.Empty;
		}
		if (data is IHttpResponseData response)
		{
			return response.ToLogString();
		}
		return $"Unknown Type: {typeof(T)}.";
	}

	public static string ToLogString(this IHttpResponseData response)
	{
		if (response == null)
		{
			return string.Empty;
		}
		return $"[Status:{response.Status}|SyncSvcUrl:{response.SyncSvcUrl}|Headers:{response.ResponseHeaders}|ReasonPhrase:{response.ReasonPhrase}|Content:{((response.ResponseContent == null) ? string.Empty : ((response.Status == HttpStatusCode.OK) ? response.ResponseContent.Length.ToString() : response.ResponseContent))}|StartTime:{response.StartTimeUtc}|EndTime:{response.EndTimeUtc}|FileSyncExMessage:{((response.FileSyncException == null) ? string.Empty : response.FileSyncException.GetType().ToString())}-{((response.FileSyncException == null) ? string.Empty : response.FileSyncException.Message)}]";
	}

	public static string ToLogString(this Exception exception)
	{
		if (exception == null)
		{
			return string.Empty;
		}
		List<string> types = null;
		List<string> messages = null;
		string chain = null;
		GetExceptionTypeAndDetails(exception, out types, out messages, out chain, chainOnly: false);
		return $"[OuterExType:{types[0]}|OuterExMsg:{messages[0]}|InnerMostExType:{((types.Count > 1) ? types[types.Count - 1] : string.Empty)}|InnerMostExMsg:{((messages.Count > 1) ? messages[messages.Count - 1] : string.Empty)}|ExChain:{chain}]";
	}

	private static void GetExceptionTypeAndDetails(Exception e, out List<string> types, out List<string> messages, out string chain, bool chainOnly)
	{
		Exception ex = e;
		chain = string.Empty;
		types = null;
		messages = null;
		types = new List<string>();
		messages = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		int num = 1;
		while (true)
		{
			string text = ex.GetType().ToString();
			string message = ex.Message;
			types.Add(text);
			messages.Add(message);
			stringBuilder.Append("[Type:");
			stringBuilder.Append(text);
			stringBuilder.Append("]");
			stringBuilder.Append("[Message:");
			stringBuilder.Append(message);
			stringBuilder.Append("]");
			stringBuilder.Append("[Stack:");
			stringBuilder.Append(string.IsNullOrEmpty(ex.StackTrace) ? string.Empty : ex.StackTrace.Replace("\r\n", string.Empty));
			stringBuilder.Append("]");
			if (ex.InnerException == null || num > 10)
			{
				break;
			}
			ex = ex.InnerException;
			num++;
		}
		chain = stringBuilder.ToString();
	}
}
