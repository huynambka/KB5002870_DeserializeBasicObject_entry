using System;
using System.Collections.Immutable;
using Cobalt.Base.Collections;

namespace Cobalt;

public class GlobalLogWriter : LogWriter
{
	public sealed class Interceptor : IDisposable
	{
		private LogWriter _logWriter;

		public Interceptor()
		{
		}

		public Interceptor(LogWriter logWriter)
		{
			Set(logWriter);
		}

		public void Set(LogWriter logWriter)
		{
			if (_logWriter != null)
			{
				throw new InvalidOperationException("Already set");
			}
			_logWriter = logWriter;
			if (logWriter != null)
			{
				Singleton._interceptLogWriters.Add(logWriter);
			}
		}

		public void Dispose()
		{
			if (_logWriter != null)
			{
				Singleton._interceptLogWriters.Remove(_logWriter);
				_logWriter = null;
			}
		}
	}

	public sealed class InterceptorsWriter : LogWriter
	{
		private readonly GlobalLogWriter _globalLogWriter;

		public InterceptorsWriter(GlobalLogWriter globalLogWriter)
		{
			_globalLogWriter = globalLogWriter;
		}

		public override bool IsEnabled(ComponentId tag, Log.Level level)
		{
			return _globalLogWriter._interceptLogWriters.Any((LogWriter logWriter) => logWriter.IsEnabled(tag, level));
		}

		protected override void OnBeginScope(LogParams logParams, string label)
		{
			foreach (LogWriter instance in _globalLogWriter._interceptLogWriters.GetInstances())
			{
				instance.BeginScope(logParams, label);
			}
		}

		protected override void OnEndScope(LogParams logParams, ImmutableDictionary<string, PropertyValue> properties)
		{
			foreach (LogWriter instance in _globalLogWriter._interceptLogWriters.GetInstances())
			{
				instance.EndScope(logParams, properties);
			}
		}

		protected override void OnWriteMessage(LogParams logParams, string message)
		{
			foreach (LogWriter instance in _globalLogWriter._interceptLogWriters.GetInstances())
			{
				instance.WriteMessage(logParams, message);
			}
		}
	}

	private readonly InterceptorsWriter _interceptorsWriter;

	private readonly SynchronizedWeakRefInstanceList<LogWriter> _interceptLogWriters = new SynchronizedWeakRefInstanceList<LogWriter>();

	public static GlobalLogWriter Singleton { get; private set; }

	public LogWriter InterceptLogWriters => _interceptorsWriter;

	static GlobalLogWriter()
	{
		Singleton = new GlobalLogWriter();
	}

	private GlobalLogWriter()
	{
		_interceptorsWriter = new InterceptorsWriter(this);
	}

	public override bool IsEnabled(ComponentId tag, Log.Level level)
	{
		if (HostServices.Current.LogWriter.IsEnabled(tag, level))
		{
			return true;
		}
		return _interceptLogWriters.Any((LogWriter logWriter) => logWriter.IsEnabled(tag, level));
	}

	protected override void OnBeginScope(LogParams logParams, string label)
	{
		bool? enabled = ((_interceptLogWriters.MaxCount == 0) ? new bool?(true) : ((bool?)null));
		HostServices.Current.LogWriter.BeginScope(logParams, label, enabled);
		foreach (LogWriter instance in _interceptLogWriters.GetInstances())
		{
			instance.BeginScope(logParams, label);
		}
	}

	protected override void OnEndScope(LogParams logParams, ImmutableDictionary<string, PropertyValue> properties)
	{
		bool? enabled = ((_interceptLogWriters.MaxCount == 0) ? new bool?(true) : ((bool?)null));
		HostServices.Current.LogWriter.EndScope(logParams, properties, enabled);
		foreach (LogWriter instance in _interceptLogWriters.GetInstances())
		{
			instance.EndScope(logParams, properties);
		}
	}

	protected override void OnWriteMessage(LogParams logParams, string message)
	{
		bool? enabled = ((_interceptLogWriters.MaxCount == 0) ? new bool?(true) : ((bool?)null));
		HostServices.Current.LogWriter.WriteMessage(logParams, message, enabled);
		foreach (LogWriter instance in _interceptLogWriters.GetInstances())
		{
			instance.WriteMessage(logParams, message);
		}
	}
}
