using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.OData;

public sealed class ODataBatchOperationResponseMessage : IODataResponseMessageAsync, IODataResponseMessage, IODataPayloadUriConverter, IContainerProvider
{
	public readonly string ContentId;

	private readonly ODataBatchOperationMessage message;

	private int statusCode;

	public int StatusCode
	{
		get
		{
			return statusCode;
		}
		set
		{
			message.VerifyNotCompleted();
			statusCode = value;
		}
	}

	public IEnumerable<KeyValuePair<string, string>> Headers => message.Headers;

	public IServiceProvider Container { get; private set; }

	internal ODataBatchOperationMessage OperationMessage => message;

	private ODataBatchOperationResponseMessage(Func<Stream> contentStreamCreatorFunc, ODataBatchOperationHeaders headers, IODataBatchOperationListener operationListener, string contentId, IODataPayloadUriConverter payloadUriConverter, bool writing, IServiceProvider container)
	{
		message = new ODataBatchOperationMessage(contentStreamCreatorFunc, headers, operationListener, payloadUriConverter, writing);
		ContentId = contentId;
		Container = container;
	}

	public string GetHeader(string headerName)
	{
		return message.GetHeader(headerName);
	}

	public void SetHeader(string headerName, string headerValue)
	{
		message.SetHeader(headerName, headerValue);
	}

	public Stream GetStream()
	{
		return message.GetStream();
	}

	public Task<Stream> GetStreamAsync()
	{
		return message.GetStreamAsync();
	}

	Uri IODataPayloadUriConverter.ConvertPayloadUri(Uri baseUri, Uri payloadUri)
	{
		return message.ResolveUrl(baseUri, payloadUri);
	}

	internal static ODataBatchOperationResponseMessage CreateWriteMessage(Stream outputStream, IODataBatchOperationListener operationListener, IODataPayloadUriConverter payloadUriConverter, IServiceProvider container)
	{
		Func<Stream> contentStreamCreatorFunc = () => ODataBatchUtils.CreateBatchOperationWriteStream(outputStream, operationListener);
		return new ODataBatchOperationResponseMessage(contentStreamCreatorFunc, null, operationListener, null, payloadUriConverter, writing: true, container);
	}

	internal static ODataBatchOperationResponseMessage CreateReadMessage(ODataBatchReaderStream batchReaderStream, int statusCode, ODataBatchOperationHeaders headers, string contentId, IODataBatchOperationListener operationListener, IODataPayloadUriConverter payloadUriConverter, IServiceProvider container)
	{
		Func<Stream> contentStreamCreatorFunc = () => ODataBatchUtils.CreateBatchOperationReadStream(batchReaderStream, headers, operationListener);
		ODataBatchOperationResponseMessage oDataBatchOperationResponseMessage = new ODataBatchOperationResponseMessage(contentStreamCreatorFunc, headers, operationListener, contentId, payloadUriConverter, writing: false, container);
		oDataBatchOperationResponseMessage.statusCode = statusCode;
		return oDataBatchOperationResponseMessage;
	}
}
