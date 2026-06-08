using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.OData;

public sealed class ODataAsynchronousResponseMessage : IContainerProvider, IODataResponseMessageAsync, IODataResponseMessage
{
	private readonly bool writing;

	private readonly Stream stream;

	private readonly Action<ODataAsynchronousResponseMessage> writeEnvelope;

	private readonly IServiceProvider container;

	private bool envelopeWritten;

	private int statusCode;

	private IDictionary<string, string> headers;

	public int StatusCode
	{
		get
		{
			return statusCode;
		}
		set
		{
			VerifyCanSetHeaderAndStatusCode();
			statusCode = value;
		}
	}

	public IEnumerable<KeyValuePair<string, string>> Headers => headers;

	public IServiceProvider Container => container;

	private ODataAsynchronousResponseMessage(Stream stream, int statusCode, IDictionary<string, string> headers, Action<ODataAsynchronousResponseMessage> writeEnvelope, bool writing, IServiceProvider container)
	{
		this.stream = stream;
		this.statusCode = statusCode;
		this.headers = headers;
		this.writeEnvelope = writeEnvelope;
		this.writing = writing;
		this.container = container;
	}

	public string GetHeader(string headerName)
	{
		if (headers != null && headers.TryGetValue(headerName, out var value))
		{
			return value;
		}
		return null;
	}

	public void SetHeader(string headerName, string headerValue)
	{
		VerifyCanSetHeaderAndStatusCode();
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
			headers = new Dictionary<string, string>(StringComparer.Ordinal);
		}
		headers[headerName] = headerValue;
	}

	public Stream GetStream()
	{
		if (writing && !envelopeWritten)
		{
			if (writeEnvelope != null)
			{
				writeEnvelope(this);
			}
			envelopeWritten = true;
		}
		return stream;
	}

	public Task<Stream> GetStreamAsync()
	{
		return Task<Stream>.Factory.StartNew(GetStream);
	}

	internal static ODataAsynchronousResponseMessage CreateMessageForWriting(Stream outputStream, Action<ODataAsynchronousResponseMessage> writeEnvelope, IServiceProvider container)
	{
		return new ODataAsynchronousResponseMessage(outputStream, 0, null, writeEnvelope, writing: true, container);
	}

	internal static ODataAsynchronousResponseMessage CreateMessageForReading(Stream stream, int statusCode, IDictionary<string, string> headers, IServiceProvider container)
	{
		return new ODataAsynchronousResponseMessage(stream, statusCode, headers, null, writing: false, container);
	}

	private void VerifyCanSetHeaderAndStatusCode()
	{
		if (!writing)
		{
			throw new ODataException(Strings.ODataAsyncResponseMessage_MustNotModifyMessage);
		}
	}
}
