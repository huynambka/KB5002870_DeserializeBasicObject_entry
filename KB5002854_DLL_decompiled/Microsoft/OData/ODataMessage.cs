using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.OData;

[SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable", Justification = "This class does not own the BufferingReadStream instance.")]
internal abstract class ODataMessage
{
	private readonly bool writing;

	private readonly bool enableMessageStreamDisposal;

	private readonly long maxMessageSize;

	private bool? useBufferingReadStream;

	private BufferingReadStream bufferingReadStream;

	public abstract IEnumerable<KeyValuePair<string, string>> Headers { get; }

	protected internal BufferingReadStream BufferingReadStream => bufferingReadStream;

	protected internal bool? UseBufferingReadStream
	{
		get
		{
			return useBufferingReadStream;
		}
		set
		{
			useBufferingReadStream = value;
		}
	}

	protected ODataMessage(bool writing, bool enableMessageStreamDisposal, long maxMessageSize)
	{
		this.writing = writing;
		this.enableMessageStreamDisposal = enableMessageStreamDisposal;
		this.maxMessageSize = maxMessageSize;
	}

	public abstract string GetHeader(string headerName);

	public abstract void SetHeader(string headerName, string headerValue);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "Intentionally a method.")]
	public abstract Stream GetStream();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "Intentionally a method.")]
	public abstract Task<Stream> GetStreamAsync();

	internal abstract TInterface QueryInterface<TInterface>() where TInterface : class;

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "We don't own the underlying stream, so we should not dispose the wrapper.")]
	protected internal Stream GetStream(Func<Stream> messageStreamFunc, bool isRequest)
	{
		if (!writing)
		{
			BufferingReadStream bufferingReadStream = TryGetBufferingReadStream();
			if (bufferingReadStream != null)
			{
				return bufferingReadStream;
			}
		}
		Stream stream = messageStreamFunc();
		ValidateMessageStream(stream, isRequest);
		bool flag = !writing && maxMessageSize > 0;
		if (!enableMessageStreamDisposal && flag)
		{
			stream = MessageStreamWrapper.CreateNonDisposingStreamWithMaxSize(stream, maxMessageSize);
		}
		else if (!enableMessageStreamDisposal)
		{
			stream = MessageStreamWrapper.CreateNonDisposingStream(stream);
		}
		else if (flag)
		{
			stream = MessageStreamWrapper.CreateStreamWithMaxSize(stream, maxMessageSize);
		}
		if (!writing && useBufferingReadStream == true)
		{
			this.bufferingReadStream = new BufferingReadStream(stream);
			stream = this.bufferingReadStream;
		}
		return stream;
	}

	protected internal Task<Stream> GetStreamAsync(Func<Task<Stream>> streamFuncAsync, bool isRequest)
	{
		if (!writing)
		{
			Stream stream = TryGetBufferingReadStream();
			if (stream != null)
			{
				return TaskUtils.GetCompletedTask(stream);
			}
		}
		Task<Stream> task = streamFuncAsync();
		ValidateMessageStreamTask(task, isRequest);
		task = task.FollowOnSuccessWith(delegate(Task<Stream> streamTask)
		{
			Stream stream2 = streamTask.Result;
			ValidateMessageStream(stream2, isRequest);
			bool flag = !writing && maxMessageSize > 0;
			if (!enableMessageStreamDisposal && flag)
			{
				stream2 = MessageStreamWrapper.CreateNonDisposingStreamWithMaxSize(stream2, maxMessageSize);
			}
			else if (!enableMessageStreamDisposal)
			{
				stream2 = MessageStreamWrapper.CreateNonDisposingStream(stream2);
			}
			else if (flag)
			{
				stream2 = MessageStreamWrapper.CreateStreamWithMaxSize(stream2, maxMessageSize);
			}
			return stream2;
		});
		if (!writing)
		{
			task = task.FollowOnSuccessWithTask((Task<Stream> streamTask) => BufferedReadStream.BufferStreamAsync(streamTask.Result)).FollowOnSuccessWith((Func<Task<BufferedReadStream>, Stream>)((Task<BufferedReadStream> streamTask) => streamTask.Result));
			if (useBufferingReadStream == true)
			{
				task = task.FollowOnSuccessWith((Func<Task<Stream>, Stream>)delegate(Task<Stream> streamTask)
				{
					Stream result = streamTask.Result;
					bufferingReadStream = new BufferingReadStream(result);
					return bufferingReadStream;
				});
			}
		}
		return task;
	}

	protected void VerifyCanSetHeader()
	{
		if (!writing)
		{
			throw new ODataException(Strings.ODataMessage_MustNotModifyMessage);
		}
	}

	private static void ValidateMessageStream(Stream stream, bool isRequest)
	{
		if (stream == null)
		{
			string message = (isRequest ? Strings.ODataRequestMessage_MessageStreamIsNull : Strings.ODataResponseMessage_MessageStreamIsNull);
			throw new ODataException(message);
		}
	}

	private static void ValidateMessageStreamTask(Task<Stream> streamTask, bool isRequest)
	{
		if (streamTask == null)
		{
			string message = (isRequest ? Strings.ODataRequestMessage_StreamTaskIsNull : Strings.ODataResponseMessage_StreamTaskIsNull);
			throw new ODataException(message);
		}
	}

	private BufferingReadStream TryGetBufferingReadStream()
	{
		if (bufferingReadStream == null)
		{
			return null;
		}
		BufferingReadStream result = bufferingReadStream;
		if (bufferingReadStream.IsBuffering)
		{
			bufferingReadStream.ResetStream();
		}
		else
		{
			bufferingReadStream = null;
		}
		return result;
	}
}
