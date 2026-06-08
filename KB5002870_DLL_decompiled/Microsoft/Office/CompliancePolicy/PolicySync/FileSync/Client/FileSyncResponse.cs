using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

internal class FileSyncResponse : IFileSyncResponse
{
	private string content;

	private ISyncFileEnvelope envelope;

	private FileSyncResponseType responseType;

	private Exception fileParseException;

	public IEnumerable<IHttpResponseData> IndividualHttpResponses { get; private set; }

	public Exception FileParseException => fileParseException;

	public FileSyncResponseType ResponseType => responseType;

	public ISyncFileEnvelope Envelope => envelope;

	public string Content => content;

	public Uri NewSyncSvcUrl { get; private set; }

	public TimeSpan Latency { get; private set; }

	public FileSyncResponse(IEnumerable<IHttpResponseData> individualHttpResponses)
	{
		List<IHttpResponseData> list = null;
		if (individualHttpResponses == null || (list = individualHttpResponses.ToList()).Count <= 0)
		{
			throw new FileSyncClientException("No responses available meaning no retries were done, which is incorrect.");
		}
		IndividualHttpResponses = individualHttpResponses;
		Latency = CalculateTotalLatency(list);
		NewSyncSvcUrl = CalculateNewUrl(list);
		SetEnvelopeAndContentAndResponseType(list, ref envelope, ref content, out responseType, ref fileParseException);
	}

	internal static TimeSpan CalculateTotalLatency(List<IHttpResponseData> responses)
	{
		return responses[responses.Count - 1].EndTimeUtc - responses[0].StartTimeUtc;
	}

	internal static Uri CalculateNewUrl(List<IHttpResponseData> responses)
	{
		for (int num = responses.Count - 1; num >= 0; num--)
		{
			if (responses[num].SyncSvcUrl != null)
			{
				return responses[num].SyncSvcUrl;
			}
		}
		return null;
	}

	internal static void SetEnvelopeAndContentAndResponseType(List<IHttpResponseData> responses, ref ISyncFileEnvelope envelope, ref string content, out FileSyncResponseType responseType, ref Exception fileParseException)
	{
		responseType = GetResponseType(responses[responses.Count - 1]);
		if (responseType == FileSyncResponseType.NewFileAvailable)
		{
			Tuple<SyncFileEnvelope, string> tuple = null;
			try
			{
				tuple = SyncFileParser.ParseSyncFile(responses[responses.Count - 1].ResponseContent);
			}
			catch (FileParseException ex)
			{
				fileParseException = ex;
				responseType = FileSyncResponseType.InvalidFile;
				return;
			}
			envelope = tuple.Item1;
			content = tuple.Item2;
			if (responses[responses.Count - 1] is HttpResponseData httpResponseData)
			{
				httpResponseData.ResponseContent = null;
			}
		}
	}

	internal static FileSyncResponseType GetResponseType(IHttpResponseData response)
	{
		if (response.FileSyncException != null)
		{
			if (response.FileSyncException is OperationCanceledException)
			{
				return FileSyncResponseType.OperationCancelled;
			}
			return FileSyncResponseType.Failed;
		}
		if (response.Status == HttpStatusCode.OK)
		{
			return FileSyncResponseType.NewFileAvailable;
		}
		if (response.Status == HttpStatusCode.NotFound)
		{
			return FileSyncResponseType.TenantNotFound;
		}
		if (response.Status == HttpStatusCode.NotModified)
		{
			return FileSyncResponseType.FileNotModified;
		}
		if (response.Status == HttpStatusCode.NoContent)
		{
			return FileSyncResponseType.FileNotFound;
		}
		if (response.Status == HttpStatusCode.Unauthorized || response.Status == HttpStatusCode.Forbidden)
		{
			return FileSyncResponseType.AuthFailed;
		}
		return FileSyncResponseType.Failed;
	}
}
