using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Microsoft.Vroom.Helpers;

public static class ODataBatchRequestUtils
{
	public const string HeaderSeparatorRfc2616 = "\r\n\r\n";

	public const string ContentTypeMultipartMixed = "multipart/mixed";

	private const string RequestSuccessPrefix = "HTTP/1.1 20";

	public static string GetBatchSeparator(Guid guid)
	{
		return $"batch_{guid}";
	}

	public static string GetBatchContentTypeString(string separator)
	{
		return "multipart/mixed" + $"; boundary={separator}; " + "charset=utf-8";
	}

	public static string CreateBatchRequestContent(IList<Request> requests, string batchBoundaryString)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("--" + batchBoundaryString);
		foreach (Request request in requests)
		{
			stringBuilder.AppendLine();
			AppendInfoForSingleRequest(stringBuilder, request, batchBoundaryString);
		}
		stringBuilder.AppendLine("--");
		return stringBuilder.ToString();
	}

	public static async Task<MultipartMemoryStreamProvider> ExecuteBatchRequest(Request batchRequest, IWebRequestExecutor requestExecutor, TimeSpan batchTimeout, string tag)
	{
		HttpResponseMessage batchRawResponse;
		using (CancellationTokenSource cancelTokenSource = new CancellationTokenSource())
		{
			cancelTokenSource.CancelAfter(batchTimeout);
			try
			{
				batchRawResponse = await requestExecutor.ExecuteRequestAndGetRawResponseAsync(batchRequest, cancelTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				throw new AnalyticsException(new ErrorCode(tag + "Timeout"), "Batch timeout. Was requested: " + cancelTokenSource.Token.IsCancellationRequested);
			}
		}
		if (!batchRawResponse.IsSuccessStatusCode || !HttpContentMultipartExtensions.IsMimeMultipartContent(batchRawResponse.Content))
		{
			throw new AnalyticsException(new ErrorCode(tag + "Failed_" + batchRawResponse.StatusCode));
		}
		MultipartMemoryStreamProvider batchResponseContent = await HttpContentMultipartExtensions.ReadAsMultipartAsync(batchRawResponse.Content).ConfigureAwait(continueOnCapturedContext: false);
		if (((MultipartStreamProvider)batchResponseContent).Contents.Count < 1)
		{
			throw new AnalyticsException(new ErrorCode(tag + "FirstResponse_" + batchRawResponse.StatusCode));
		}
		return batchResponseContent;
	}

	public static T GetContent<T>(string payload, string tag, Func<JsonReader, T> func)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		int num = payload.IndexOf("\r\n\r\n", StringComparison.Ordinal) + "\r\n\r\n".Length;
		using MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(payload));
		if (num > 0)
		{
			memoryStream.Position = num;
			using StreamReader streamReader = new StreamReader(memoryStream);
			JsonReader val = (JsonReader)new JsonTextReader((TextReader)streamReader);
			try
			{
				return func(val);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		throw new AnalyticsException(new ErrorCode("NoContentIn" + tag + "BatchPayload"), "No content in batch payload");
	}

	public static void ThrowIfBatchOperationFailed(string batchOperation, string payload, string acceptedError = null)
	{
		if (string.IsNullOrWhiteSpace(payload))
		{
			return;
		}
		int num = payload.IndexOf("HTTP/1.1 20", StringComparison.InvariantCulture);
		if (num >= 0)
		{
			return;
		}
		if (!string.IsNullOrWhiteSpace(acceptedError))
		{
			int num2 = payload.IndexOf(acceptedError, StringComparison.InvariantCulture);
			if (num2 > 0)
			{
				return;
			}
		}
		throw new AnalyticsException(new ErrorCode(batchOperation + "BatchOperationFailed"));
	}

	public static bool BatchOperationSucceeded(string payload)
	{
		if (payload == null)
		{
			return false;
		}
		return payload.IndexOf("HTTP/1.1 20", StringComparison.InvariantCulture) >= 0;
	}

	private static void AppendInfoForSingleRequest(StringBuilder sb, Request request, string batchBoundaryString)
	{
		string arg = (request.Method ?? HttpMethod.Get).ToString();
		string text = request.ContentType ?? "application/json";
		sb.AppendLine("Content-Type: application/http");
		sb.AppendLine("Content-Transfer-Encoding: binary");
		sb.AppendLine();
		sb.AppendLine(string.Format("{0} {1} HTTP/1.1", arg, request.Uri.ToString().Replace(" ", "%20")));
		sb.AppendLine("Content-Type: " + text);
		sb.AppendLine("Accept: " + request.Accept);
		if (request.ExtraHeaders != null)
		{
			foreach (KeyValuePair<string, string> extraHeader in request.ExtraHeaders)
			{
				sb.Append(extraHeader.Key).Append(": ").AppendLine(extraHeader.Value);
			}
		}
		sb.AppendLine();
		if (!string.IsNullOrEmpty(request.Body))
		{
			sb.AppendLine(request.Body);
		}
		sb.Append("--" + batchBoundaryString);
	}
}
