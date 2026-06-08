using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.OData;

internal sealed class ODataResponseMessage : ODataMessage, IODataResponseMessageAsync, IODataResponseMessage
{
	private readonly IODataResponseMessage responseMessage;

	public int StatusCode
	{
		get
		{
			return responseMessage.StatusCode;
		}
		set
		{
			throw new ODataException(Strings.ODataMessage_MustNotModifyMessage);
		}
	}

	public override IEnumerable<KeyValuePair<string, string>> Headers => responseMessage.Headers;

	internal ODataResponseMessage(IODataResponseMessage responseMessage, bool writing, bool enableMessageStreamDisposal, long maxMessageSize)
		: base(writing, enableMessageStreamDisposal, maxMessageSize)
	{
		this.responseMessage = responseMessage;
	}

	public override string GetHeader(string headerName)
	{
		return responseMessage.GetHeader(headerName);
	}

	public override void SetHeader(string headerName, string headerValue)
	{
		VerifyCanSetHeader();
		responseMessage.SetHeader(headerName, headerValue);
	}

	public override Stream GetStream()
	{
		return GetStream(responseMessage.GetStream, isRequest: false);
	}

	public override Task<Stream> GetStreamAsync()
	{
		if (!(responseMessage is IODataResponseMessageAsync iODataResponseMessageAsync))
		{
			throw new ODataException(Strings.ODataResponseMessage_AsyncNotAvailable);
		}
		return GetStreamAsync(iODataResponseMessageAsync.GetStreamAsync, isRequest: false);
	}

	internal override TInterface QueryInterface<TInterface>()
	{
		return responseMessage as TInterface;
	}
}
