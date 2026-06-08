using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Microsoft.OData;

internal sealed class ODataBatchOperationMessage : ODataMessage
{
	private readonly IODataBatchOperationListener operationListener;

	private readonly IODataPayloadUriConverter payloadUriConverter;

	private Func<Stream> contentStreamCreatorFunc;

	private ODataBatchOperationHeaders headers;

	public override IEnumerable<KeyValuePair<string, string>> Headers => headers ?? Enumerable.Empty<KeyValuePair<string, string>>();

	internal ODataBatchOperationMessage(Func<Stream> contentStreamCreatorFunc, ODataBatchOperationHeaders headers, IODataBatchOperationListener operationListener, IODataPayloadUriConverter payloadUriConverter, bool writing)
		: base(writing, enableMessageStreamDisposal: false, -1L)
	{
		this.contentStreamCreatorFunc = contentStreamCreatorFunc;
		this.operationListener = operationListener;
		this.headers = headers;
		this.payloadUriConverter = payloadUriConverter;
	}

	public override string GetHeader(string headerName)
	{
		if (headers != null && headers.TryGetValue(headerName, out var value))
		{
			return value;
		}
		return null;
	}

	public override void SetHeader(string headerName, string headerValue)
	{
		VerifyNotCompleted();
		VerifyCanSetHeader();
		if (headerValue == null)
		{
			if (headers != null)
			{
				headers.Remove(headerName);
			}
			return;
		}
		if (headers == null)
		{
			headers = new ODataBatchOperationHeaders();
		}
		headers[headerName] = headerValue;
	}

	public override Stream GetStream()
	{
		VerifyNotCompleted();
		operationListener.BatchOperationContentStreamRequested();
		Stream result = contentStreamCreatorFunc();
		PartHeaderProcessingCompleted();
		return result;
	}

	public override Task<Stream> GetStreamAsync()
	{
		VerifyNotCompleted();
		Task antecedentTask = operationListener.BatchOperationContentStreamRequestedAsync();
		Stream contentStream = contentStreamCreatorFunc();
		PartHeaderProcessingCompleted();
		return antecedentTask.FollowOnSuccessWith((Task task) => contentStream);
	}

	internal override TInterface QueryInterface<TInterface>()
	{
		return null;
	}

	internal Uri ResolveUrl(Uri baseUri, Uri payloadUri)
	{
		ExceptionUtils.CheckArgumentNotNull(payloadUri, "payloadUri");
		if (payloadUriConverter != null)
		{
			return payloadUriConverter.ConvertPayloadUri(baseUri, payloadUri);
		}
		return null;
	}

	internal void PartHeaderProcessingCompleted()
	{
		contentStreamCreatorFunc = null;
	}

	internal void VerifyNotCompleted()
	{
		if (contentStreamCreatorFunc == null)
		{
			throw new ODataException(Strings.ODataBatchOperationMessage_VerifyNotCompleted);
		}
	}
}
