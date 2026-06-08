using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal sealed class ODataRawOutputContext : ODataOutputContext
{
	private Encoding encoding;

	private Stream messageOutputStream;

	private AsyncBufferedStream asynchronousOutputStream;

	private Stream outputStream;

	private IODataOutputInStreamErrorListener outputInStreamErrorListener;

	private RawValueWriter rawValueWriter;

	internal Stream OutputStream => outputStream;

	internal TextWriter TextWriter => rawValueWriter.TextWriter;

	internal ODataRawOutputContext(ODataFormat format, ODataMessageInfo messageInfo, ODataMessageWriterSettings messageWriterSettings)
		: base(format, messageInfo, messageWriterSettings)
	{
		try
		{
			messageOutputStream = messageInfo.MessageStream;
			encoding = messageInfo.Encoding;
			if (base.Synchronous)
			{
				outputStream = messageOutputStream;
				return;
			}
			asynchronousOutputStream = new AsyncBufferedStream(messageOutputStream);
			outputStream = asynchronousOutputStream;
		}
		catch
		{
			messageOutputStream.Dispose();
			throw;
		}
	}

	internal void Flush()
	{
		if (rawValueWriter != null)
		{
			rawValueWriter.Flush();
		}
	}

	internal Task FlushAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
		{
			if (rawValueWriter != null)
			{
				rawValueWriter.Flush();
			}
			return asynchronousOutputStream.FlushAsync();
		}).FollowOnSuccessWithTask((Task asyncBufferedStreamFlushTask) => messageOutputStream.FlushAsync());
	}

	internal override void WriteInStreamError(ODataError error, bool includeDebugInformation)
	{
		if (outputInStreamErrorListener != null)
		{
			outputInStreamErrorListener.OnInStreamError();
		}
		throw new ODataException(Strings.ODataMessageWriter_CannotWriteInStreamErrorForRawValues);
	}

	internal override Task WriteInStreamErrorAsync(ODataError error, bool includeDebugInformation)
	{
		if (outputInStreamErrorListener != null)
		{
			outputInStreamErrorListener.OnInStreamError();
		}
		throw new ODataException(Strings.ODataMessageWriter_CannotWriteInStreamErrorForRawValues);
	}

	internal override ODataBatchWriter CreateODataBatchWriter(string batchBoundary)
	{
		return CreateODataBatchWriterImplementation(batchBoundary);
	}

	internal override Task<ODataBatchWriter> CreateODataBatchWriterAsync(string batchBoundary)
	{
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateODataBatchWriterImplementation(batchBoundary));
	}

	internal override ODataAsynchronousWriter CreateODataAsynchronousWriter()
	{
		return CreateODataAsynchronousWriterImplementation();
	}

	internal override Task<ODataAsynchronousWriter> CreateODataAsynchronousWriterAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateODataAsynchronousWriterImplementation());
	}

	internal override void WriteValue(object value)
	{
		WriteValueImplementation(value);
		Flush();
	}

	internal override Task WriteValueAsync(object value)
	{
		return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
		{
			WriteValueImplementation(value);
			return FlushAsync();
		});
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "We create a NonDisposingStream which doesn't need to be disposed, even though it's IDisposable.")]
	internal void InitializeRawValueWriter()
	{
		rawValueWriter = new RawValueWriter(base.MessageWriterSettings, outputStream, encoding);
	}

	internal void CloseWriter()
	{
		rawValueWriter.Dispose();
		rawValueWriter = null;
	}

	internal void VerifyNotDisposed()
	{
		if (messageOutputStream == null)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
	}

	internal void FlushBuffers()
	{
		if (asynchronousOutputStream != null)
		{
			asynchronousOutputStream.FlushSync();
		}
	}

	internal Task FlushBuffersAsync()
	{
		if (asynchronousOutputStream != null)
		{
			return asynchronousOutputStream.FlushAsync();
		}
		return TaskUtils.CompletedTask;
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed", MessageId = "rawValueWriter", Justification = "We intentionally don't dispose rawValueWriter, we instead dispose the underlying stream manually.")]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (messageOutputStream != null)
			{
				if (rawValueWriter != null)
				{
					rawValueWriter.Flush();
				}
				if (asynchronousOutputStream != null)
				{
					asynchronousOutputStream.FlushSync();
					asynchronousOutputStream.Dispose();
				}
				messageOutputStream.Dispose();
			}
		}
		finally
		{
			messageOutputStream = null;
			asynchronousOutputStream = null;
			outputStream = null;
			rawValueWriter = null;
		}
		base.Dispose(disposing);
	}

	private void WriteValueImplementation(object value)
	{
		if (value is byte[] array)
		{
			OutputStream.Write(array, 0, array.Length);
			return;
		}
		value = base.Model.ConvertToUnderlyingTypeIfUIntValue(value);
		InitializeRawValueWriter();
		rawValueWriter.Start();
		rawValueWriter.WriteRawValue(value);
		rawValueWriter.End();
	}

	private ODataBatchWriter CreateODataBatchWriterImplementation(string batchBoundary)
	{
		encoding = encoding ?? MediaTypeUtils.EncodingUtf8NoPreamble;
		return (ODataBatchWriter)(outputInStreamErrorListener = new ODataBatchWriter(this, batchBoundary));
	}

	private ODataAsynchronousWriter CreateODataAsynchronousWriterImplementation()
	{
		encoding = encoding ?? MediaTypeUtils.EncodingUtf8NoPreamble;
		return (ODataAsynchronousWriter)(outputInStreamErrorListener = new ODataAsynchronousWriter(this));
	}
}
