using System;
using System.Diagnostics;
using System.Threading;

namespace AbsBlobStore;

internal class ForceDispose<T> : IDisposable
{
	private bool _disposed;

	private string _stacktrace;

	private readonly int _iObject;

	private static int _cActive;

	private static int _cLeaked;

	private static int _cCreated;

	public ForceDispose()
	{
		_disposed = false;
		if (Log.IsEnabled(Log.Tag.Memory, Log.Level.Verbose))
		{
			_stacktrace = new StackTrace(1).ToString();
		}
		else
		{
			_stacktrace = "No stack available below verbose logging level.";
		}
		_iObject = Interlocked.Increment(ref _cCreated);
		Interlocked.Increment(ref _cActive);
	}

	public virtual void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			GC.SuppressFinalize(this);
			Interlocked.Decrement(ref _cActive);
		}
	}

	~ForceDispose()
	{
		try
		{
			if (_disposed)
			{
				return;
			}
			if (_stacktrace == null)
			{
				_stacktrace = "(No Stack)";
			}
			if (Environment.HasShutdownStarted)
			{
				Log.WriteTag(9193479u, Log.Tag.Memory, Log.Level.Error, "{0} #{1} finalized without dispose due to shutdown at {2}", typeof(T).Name, _iObject, _stacktrace);
				return;
			}
			Interlocked.Increment(ref _cLeaked);
			Interlocked.Decrement(ref _cActive);
			if (!_disposed)
			{
				Log.WriteTag(9193480u, Log.Tag.Memory, Log.Level.Error, "{0} #{1} not disposed at {2}", typeof(T).Name, _iObject, _stacktrace);
			}
		}
		catch
		{
		}
	}
}
