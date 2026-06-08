using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.OData;

namespace System.Web.OData.Batch;

public abstract class ODataBatchResponseItem : IDisposable
{
	public static Task WriteMessageAsync(ODataBatchWriter writer, HttpResponseMessage response)
	{
		return WriteMessageAsync(writer, response, CancellationToken.None);
	}

	public static async Task WriteMessageAsync(ODataBatchWriter writer, HttpResponseMessage response, CancellationToken cancellationToken)
	{
		if (writer == null)
		{
			throw Error.ArgumentNull("writer");
		}
		if (response == null)
		{
			throw Error.ArgumentNull("response");
		}
		HttpRequestMessage request = response.RequestMessage;
		string contentId = ((request != null) ? request.GetODataContentId() : string.Empty);
		ODataBatchOperationResponseMessage batchResponse = writer.CreateOperationResponseMessage(contentId);
		batchResponse.StatusCode = (int)response.StatusCode;
		foreach (KeyValuePair<string, IEnumerable<string>> header in response.Headers)
		{
			batchResponse.SetHeader(header.Key, string.Join(",", header.Value));
		}
		if (response.Content == null)
		{
			return;
		}
		foreach (KeyValuePair<string, IEnumerable<string>> header2 in response.Content.Headers)
		{
			batchResponse.SetHeader(header2.Key, string.Join(",", header2.Value));
		}
		using Stream stream = batchResponse.GetStream();
		cancellationToken.ThrowIfCancellationRequested();
		await response.Content.CopyToAsync(stream);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public abstract Task WriteResponseAsync(ODataBatchWriter writer, CancellationToken cancellationToken);

	internal virtual bool IsResponseSuccessful()
	{
		return false;
	}

	protected abstract void Dispose(bool disposing);
}
