using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Cobalt;

public class HostServices
{
	private class LogWriterImpl : DefaultLogWriter
	{
		public LogWriterImpl()
			: base(new LogConfigBasic(Log.Level.Max)
			{
				Enabled = false
			})
		{
		}

		protected override void OnDerivedBeginScope(LogParams logParams, string originalLabel, string formattedLabel)
		{
			Write(logParams, formattedLabel);
		}

		protected override void OnDerivedEndScope(LogParams logParams, string endScopeDetails)
		{
			Write(logParams, endScopeDetails);
		}

		protected override void OnDerivedWriteMessage(LogParams logParams, string message)
		{
			Write(logParams, message);
		}

		private void Write(LogParams logParams, string message)
		{
			switch (logParams.Level)
			{
			}
		}
	}

	private class Listener : TraceListener
	{
		public override void Write(string message)
		{
			WriteLineInternal(message, Log.Level.Verbose);
		}

		public override void WriteLine(string message)
		{
			WriteLineInternal(message, Log.Level.Verbose);
		}

		public override void Fail(string message)
		{
			WriteLineInternal(message, Log.Level.Error);
		}

		public override void Fail(string message, string detailMessage)
		{
			WriteLineInternal(message + " (" + detailMessage + ")", Log.Level.Error);
		}

		private void WriteLineInternal(string message, Log.Level level)
		{
			string value = new StackTrace(5, fNeedFileInfo: true).ToString();
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(message))
			{
				stringBuilder.AppendLine(message);
			}
			stringBuilder.Append("StackTrace:\n");
			stringBuilder.Append(value);
			Current.LogWriter.WriteMessage(new LogParams(ComponentId.DebugTrace, level), stringBuilder.ToString());
		}
	}

	internal static readonly HostServices Default = new HostServices();

	private readonly Lazy<LogWriter> _logWriter = new Lazy<LogWriter>(() => new LogWriterImpl());

	private readonly Lazy<BufferManager> _bufferManager = new Lazy<BufferManager>(() => checked(BufferManager.CreateBufferManager(Current.MaxBuffersInPool * Current.LargestMemoryBuffer, (int)Current.LargestMemoryBuffer)));

	public static HostServices Current => Context.Current.HostServices;

	public virtual LogWriter LogWriter => _logWriter.Value;

	public virtual BlackBoxVerbosity? BlackBoxVerbosityOverride => null;

	public virtual FilePath FolderForTemporaryBufferAllocations => FilePath.TempDirectory;

	public virtual long MemoryBudgetInBytesForTemporaryBufferAllocations => long.MaxValue;

	public virtual long AlwaysInMemoryThresholdForTemporaryBufferAllocations => 1048576L;

	public virtual long SizeThresholdForTrackingTemporaryBufferAllocations => 12288L;

	public virtual long LargestMemoryBuffer => 84999L;

	public virtual int CopyBufferSize
	{
		get
		{
			if (LargestMemoryBuffer <= 0)
			{
				return 4096;
			}
			return checked((int)LargestMemoryBuffer);
		}
	}

	public virtual int MaxBuffersInPool => 20;

	public virtual IEnumerable<UserAgentPolicy> UserAgentPolicies => Enumerable.Empty<UserAgentPolicy>();

	public virtual bool BlobAggregatorMultiSessionRootAllocatedForUserBlobs => false;

	public virtual long UploadBufferBlockSize => 16777216L;

	public virtual void WriteLoggingFailure(string message)
	{
		_ = Debugger.IsAttached;
	}

	public virtual void OnBeginCallContext(CallContext callContext)
	{
	}

	public virtual void OnEndCallContext(CallContext callContext)
	{
	}

	public virtual Task RunTask(Action action, CancellationToken cancellationToken = default(CancellationToken))
	{
		return Task.Run(action, cancellationToken);
	}

	public virtual ThreadResourceCounter CreateThreadResourceCounter()
	{
		return null;
	}

	public virtual bool IsInternalHostException(Exception e)
	{
		return false;
	}

	public virtual Error MapExceptionToCobaltError(Exception exception)
	{
		return Error.FromException(exception);
	}

	public virtual FileStream CreateFileStreamForTemporaryBufferAllocation(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, FileOptions options)
	{
		return new FileStream(path, mode, access, share, bufferSize, options);
	}

	public virtual BuildNumber GetBuildNumber()
	{
		return BuildNumber.GetAssemblyBuildNumber(Assembly.GetExecutingAssembly());
	}

	public virtual bool IsDebugFlagSet(int flag)
	{
		return false;
	}

	public virtual bool IsKillSwitchActivated(Guid id, string lastModifiedDate, string label)
	{
		return false;
	}

	public virtual bool IsFlightActive(int id, bool useContext = true)
	{
		return false;
	}

	public virtual byte[] GetCopyBuffer()
	{
		return _bufferManager.Value.TakeBuffer(CopyBufferSize);
	}

	public virtual byte[] GetByteBuffer(int minSize, out bool needsReturn)
	{
		if (minSize <= CopyBufferSize)
		{
			needsReturn = true;
			return _bufferManager.Value.TakeBuffer(CopyBufferSize);
		}
		needsReturn = false;
		return new byte[minSize];
	}

	public void ReturnCopyBuffer(byte[] buffer)
	{
		_bufferManager.Value.ReturnBuffer(buffer);
	}

	public virtual bool HackWriteNonAggregatableBlobProperty()
	{
		return true;
	}

	public virtual bool IsHostTooBusyForNoninteractiveWork()
	{
		return false;
	}

	protected void InstallTraceListenerToLog()
	{
		Listener listener = new Listener();
		Trace.Listeners.Add(listener);
	}
}
