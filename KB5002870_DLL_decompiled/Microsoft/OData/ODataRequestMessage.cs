using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.OData;

internal sealed class ODataRequestMessage : ODataMessage, IODataRequestMessageAsync, IODataRequestMessage
{
	private readonly IODataRequestMessage requestMessage;

	public Uri Url
	{
		get
		{
			return requestMessage.Url;
		}
		set
		{
			throw new ODataException(Strings.ODataMessage_MustNotModifyMessage);
		}
	}

	public string Method
	{
		get
		{
			return requestMessage.Method;
		}
		set
		{
			throw new ODataException(Strings.ODataMessage_MustNotModifyMessage);
		}
	}

	public override IEnumerable<KeyValuePair<string, string>> Headers => requestMessage.Headers;

	internal ODataRequestMessage(IODataRequestMessage requestMessage, bool writing, bool enableMessageStreamDisposal, long maxMessageSize)
		: base(writing, enableMessageStreamDisposal, maxMessageSize)
	{
		this.requestMessage = requestMessage;
	}

	public override string GetHeader(string headerName)
	{
		return requestMessage.GetHeader(headerName);
	}

	public override void SetHeader(string headerName, string headerValue)
	{
		VerifyCanSetHeader();
		requestMessage.SetHeader(headerName, headerValue);
	}

	public override Stream GetStream()
	{
		return GetStream(requestMessage.GetStream, isRequest: true);
	}

	public override Task<Stream> GetStreamAsync()
	{
		if (!(requestMessage is IODataRequestMessageAsync iODataRequestMessageAsync))
		{
			throw new ODataException(Strings.ODataRequestMessage_AsyncNotAvailable);
		}
		return GetStreamAsync(iODataRequestMessageAsync.GetStreamAsync, isRequest: true);
	}

	internal override TInterface QueryInterface<TInterface>()
	{
		return requestMessage as TInterface;
	}
}
