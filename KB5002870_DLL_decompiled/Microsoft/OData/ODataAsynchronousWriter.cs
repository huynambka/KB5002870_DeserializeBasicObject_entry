using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

namespace Microsoft.OData;

public sealed class ODataAsynchronousWriter : IODataOutputInStreamErrorListener
{
	private readonly ODataRawOutputContext rawOutputContext;

	private readonly IServiceProvider container;

	private bool responseMessageCreated;

	internal ODataAsynchronousWriter(ODataRawOutputContext rawOutputContext)
	{
		this.rawOutputContext = rawOutputContext;
		container = rawOutputContext.Container;
		this.rawOutputContext.InitializeRawValueWriter();
	}

	public ODataAsynchronousResponseMessage CreateResponseMessage()
	{
		VerifyCanCreateResponseMessage(synchronousCall: true);
		return CreateResponseMessageImplementation();
	}

	public Task<ODataAsynchronousResponseMessage> CreateResponseMessageAsync()
	{
		VerifyCanCreateResponseMessage(synchronousCall: false);
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateResponseMessageImplementation());
	}

	public void Flush()
	{
		VerifyCanFlush(synchronousCall: true);
		rawOutputContext.Flush();
	}

	public Task FlushAsync()
	{
		VerifyCanFlush(synchronousCall: false);
		return rawOutputContext.FlushAsync();
	}

	void IODataOutputInStreamErrorListener.OnInStreamError()
	{
		rawOutputContext.VerifyNotDisposed();
		rawOutputContext.TextWriter.Flush();
		throw new ODataException(Strings.ODataAsyncWriter_CannotWriteInStreamErrorForAsync);
	}

	private void ValidateWriterNotDisposed()
	{
		rawOutputContext.VerifyNotDisposed();
	}

	private void VerifyCallAllowed(bool synchronousCall)
	{
		if (synchronousCall)
		{
			if (!rawOutputContext.Synchronous)
			{
				throw new ODataException(Strings.ODataAsyncWriter_SyncCallOnAsyncWriter);
			}
		}
		else if (rawOutputContext.Synchronous)
		{
			throw new ODataException(Strings.ODataAsyncWriter_AsyncCallOnSyncWriter);
		}
	}

	private void VerifyCanFlush(bool synchronousCall)
	{
		rawOutputContext.VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
	}

	private void VerifyCanCreateResponseMessage(bool synchronousCall)
	{
		ValidateWriterNotDisposed();
		VerifyCallAllowed(synchronousCall);
		if (!rawOutputContext.WritingResponse)
		{
			throw new ODataException(Strings.ODataAsyncWriter_CannotCreateResponseWhenNotWritingResponse);
		}
		if (responseMessageCreated)
		{
			throw new ODataException(Strings.ODataAsyncWriter_CannotCreateResponseMoreThanOnce);
		}
	}

	private ODataAsynchronousResponseMessage CreateResponseMessageImplementation()
	{
		ODataAsynchronousResponseMessage result = ODataAsynchronousResponseMessage.CreateMessageForWriting(rawOutputContext.OutputStream, WriteInnerEnvelope, container);
		responseMessageCreated = true;
		return result;
	}

	private void WriteInnerEnvelope(ODataAsynchronousResponseMessage responseMessage)
	{
		string statusMessage = HttpUtils.GetStatusMessage(responseMessage.StatusCode);
		rawOutputContext.TextWriter.WriteLine("{0} {1} {2}", new object[3] { "HTTP/1.1", responseMessage.StatusCode, statusMessage });
		if (responseMessage.Headers != null)
		{
			foreach (KeyValuePair<string, string> header in responseMessage.Headers)
			{
				string key = header.Key;
				string value = header.Value;
				rawOutputContext.TextWriter.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[2] { key, value }));
			}
		}
		rawOutputContext.TextWriter.WriteLine();
		rawOutputContext.TextWriter.Flush();
	}
}
