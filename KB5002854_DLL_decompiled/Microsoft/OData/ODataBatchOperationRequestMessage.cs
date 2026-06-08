using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.OData;

public sealed class ODataBatchOperationRequestMessage : IODataRequestMessageAsync, IODataRequestMessage, IODataPayloadUriConverter, IContainerProvider
{
	public readonly string ContentId;

	private readonly ODataBatchOperationMessage message;

	public IEnumerable<KeyValuePair<string, string>> Headers => message.Headers;

	public Uri Url { get; set; }

	public string Method { get; set; }

	public IServiceProvider Container { get; private set; }

	internal ODataBatchOperationMessage OperationMessage => message;

	private ODataBatchOperationRequestMessage(Func<Stream> contentStreamCreatorFunc, string method, Uri requestUrl, ODataBatchOperationHeaders headers, IODataBatchOperationListener operationListener, string contentId, IODataPayloadUriConverter payloadUriConverter, bool writing, IServiceProvider container)
	{
		Method = method;
		Url = requestUrl;
		ContentId = contentId;
		message = new ODataBatchOperationMessage(contentStreamCreatorFunc, headers, operationListener, payloadUriConverter, writing);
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

	internal static ODataBatchOperationRequestMessage CreateWriteMessage(Stream outputStream, string method, Uri requestUrl, IODataBatchOperationListener operationListener, IODataPayloadUriConverter payloadUriConverter, IServiceProvider container)
	{
		Func<Stream> contentStreamCreatorFunc = () => ODataBatchUtils.CreateBatchOperationWriteStream(outputStream, operationListener);
		return new ODataBatchOperationRequestMessage(contentStreamCreatorFunc, method, requestUrl, null, operationListener, null, payloadUriConverter, writing: true, container);
	}

	internal static ODataBatchOperationRequestMessage CreateReadMessage(ODataBatchReaderStream batchReaderStream, string method, Uri requestUrl, ODataBatchOperationHeaders headers, IODataBatchOperationListener operationListener, string contentId, IODataPayloadUriConverter payloadUriConverter, IServiceProvider container)
	{
		Func<Stream> contentStreamCreatorFunc = () => ODataBatchUtils.CreateBatchOperationReadStream(batchReaderStream, headers, operationListener);
		return new ODataBatchOperationRequestMessage(contentStreamCreatorFunc, method, requestUrl, headers, operationListener, contentId, payloadUriConverter, writing: false, container);
	}
}
