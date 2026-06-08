using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;

namespace System.Web.OData.Batch;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class ODataBatchReaderExtensions
{
	public static Task<IList<HttpRequestMessage>> ReadChangeSetRequestAsync(this ODataBatchReader reader, Guid batchId)
	{
		return reader.ReadChangeSetRequestAsync(batchId, CancellationToken.None);
	}

	public static async Task<IList<HttpRequestMessage>> ReadChangeSetRequestAsync(this ODataBatchReader reader, Guid batchId, CancellationToken cancellationToken)
	{
		if (reader == null)
		{
			throw Error.ArgumentNull("reader");
		}
		if ((int)reader.State != 2)
		{
			throw Error.InvalidOperation(SRResources.InvalidBatchReaderState, ((object)reader.State).ToString(), ((object)(ODataBatchReaderState)2).ToString());
		}
		Guid changeSetId = Guid.NewGuid();
		List<HttpRequestMessage> requests = new List<HttpRequestMessage>();
		while (reader.Read() && (int)reader.State != 3)
		{
			if ((int)reader.State == 1)
			{
				requests.Add(await ReadOperationInternalAsync(reader, batchId, changeSetId, cancellationToken));
			}
		}
		return requests;
	}

	public static Task<HttpRequestMessage> ReadOperationRequestAsync(this ODataBatchReader reader, Guid batchId, bool bufferContentStream)
	{
		return reader.ReadOperationRequestAsync(batchId, bufferContentStream, CancellationToken.None);
	}

	public static Task<HttpRequestMessage> ReadOperationRequestAsync(this ODataBatchReader reader, Guid batchId, bool bufferContentStream, CancellationToken cancellationToken)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (reader == null)
		{
			throw Error.ArgumentNull("reader");
		}
		if ((int)reader.State != 1)
		{
			throw Error.InvalidOperation(SRResources.InvalidBatchReaderState, ((object)reader.State).ToString(), ((object)(ODataBatchReaderState)1).ToString());
		}
		return ReadOperationInternalAsync(reader, batchId, null, cancellationToken, bufferContentStream);
	}

	public static Task<HttpRequestMessage> ReadChangeSetOperationRequestAsync(this ODataBatchReader reader, Guid batchId, Guid changeSetId, bool bufferContentStream)
	{
		return reader.ReadChangeSetOperationRequestAsync(batchId, changeSetId, bufferContentStream, CancellationToken.None);
	}

	public static Task<HttpRequestMessage> ReadChangeSetOperationRequestAsync(this ODataBatchReader reader, Guid batchId, Guid changeSetId, bool bufferContentStream, CancellationToken cancellationToken)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (reader == null)
		{
			throw Error.ArgumentNull("reader");
		}
		if ((int)reader.State != 1)
		{
			throw Error.InvalidOperation(SRResources.InvalidBatchReaderState, ((object)reader.State).ToString(), ((object)(ODataBatchReaderState)1).ToString());
		}
		return ReadOperationInternalAsync(reader, batchId, changeSetId, cancellationToken, bufferContentStream);
	}

	private static async Task<HttpRequestMessage> ReadOperationInternalAsync(ODataBatchReader reader, Guid batchId, Guid? changeSetId, CancellationToken cancellationToken, bool bufferContentStream = true)
	{
		ODataBatchOperationRequestMessage batchRequest = reader.CreateOperationRequestMessage();
		HttpRequestMessage request = new HttpRequestMessage
		{
			Method = new HttpMethod(batchRequest.Method),
			RequestUri = batchRequest.Url
		};
		if (bufferContentStream)
		{
			using Stream stream = batchRequest.GetStream();
			MemoryStream bufferedStream = new MemoryStream();
			await stream.CopyToAsync(bufferedStream, 81920, cancellationToken);
			bufferedStream.Position = 0L;
			request.Content = new StreamContent(bufferedStream);
		}
		else
		{
			request.Content = new LazyStreamContent(() => batchRequest.GetStream());
		}
		foreach (KeyValuePair<string, string> header in batchRequest.Headers)
		{
			string key = header.Key;
			string value = header.Value;
			if (!request.Headers.TryAddWithoutValidation(key, value))
			{
				request.Content.Headers.TryAddWithoutValidation(key, value);
			}
		}
		request.SetODataBatchId(batchId);
		request.SetODataContentId(batchRequest.ContentId);
		if (changeSetId.HasValue && changeSetId.HasValue)
		{
			request.SetODataChangeSetId(changeSetId.Value);
		}
		return request;
	}
}
