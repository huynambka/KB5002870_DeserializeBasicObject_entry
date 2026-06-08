using System;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using Cobalt.Base.Collections;

namespace Cobalt;

public sealed class LogScope : PushToCallContext<LogScope>
{
	private LogWriter _logWriter;

	private readonly LogParams _logParams;

	private readonly string _label;

	private readonly Stopwatch _stopWatch;

	public long ElapsedMsecTimeInScope
	{
		get
		{
			if (_stopWatch == null)
			{
				return 0L;
			}
			return _stopWatch.ElapsedMilliseconds;
		}
	}

	public static LogScope Current => PushToCallContext<LogScope>.CurrentInstance;

	public Builder<string, PropertyValue> PropertiesBuilder { get; private set; }

	public LogScope(ComponentId tag, Log.Level level, string label, params object[] args)
		: this(null, new LogParams(tag, level), label, args)
	{
	}

	public LogScope(ComponentId tag, Log.Level level, string label)
		: this(null, new LogParams(tag, level), label)
	{
	}

	public LogScope(uint tagid, ComponentId tag, Log.Level level, string label, params object[] args)
		: this(null, new LogParams(tag, level, tagid), label, args)
	{
	}

	public LogScope(uint tagid, ComponentId tag, Log.Level level, string label)
		: this(null, new LogParams(tag, level, tagid), label)
	{
	}

	public LogScope(LogWriter logWriter, ComponentId tag, Log.Level level, string label, params object[] args)
		: this(logWriter, new LogParams(tag, level), label, args)
	{
	}

	public LogScope(LogWriter logWriter, ComponentId tag, Log.Level level, string label)
		: this(logWriter, new LogParams(tag, level), label)
	{
	}

	public LogScope(uint tagid, LogWriter logWriter, ComponentId tag, Log.Level level, string label, params object[] args)
		: this(logWriter, new LogParams(tag, level, tagid), label, args)
	{
	}

	public LogScope(uint tagid, LogWriter logWriter, ComponentId tag, Log.Level level, string label)
		: this(logWriter, new LogParams(tag, level, tagid), label)
	{
	}

	public LogScope(ComponentId tag, Log.Level level, Log.LogFlags flags, string label, params object[] args)
		: this(null, new LogParams(tag, level, 0u, flags), label, args)
	{
	}

	public LogScope(ComponentId tag, Log.Level level, Log.LogFlags flags, string label)
		: this(null, new LogParams(tag, level, 0u, flags), label)
	{
	}

	public LogScope(uint tagid, ComponentId tag, Log.Level level, Log.LogFlags flags, string label, params object[] args)
		: this(null, new LogParams(tag, level, tagid, flags), label, args)
	{
	}

	public LogScope(uint tagid, ComponentId tag, Log.Level level, Log.LogFlags flags, string label)
		: this(null, new LogParams(tag, level, tagid, flags), label)
	{
	}

	public LogScope(LogWriter logWriter, ComponentId tag, Log.Level level, Log.LogFlags flags, string label, params object[] args)
		: this(logWriter, new LogParams(tag, level, 0u, flags), label, args)
	{
	}

	public LogScope(LogWriter logWriter, ComponentId tag, Log.Level level, Log.LogFlags flags, string label)
		: this(logWriter, new LogParams(tag, level, 0u, flags), label)
	{
	}

	public LogScope(uint tagid, LogWriter logWriter, ComponentId tag, Log.Level level, Log.LogFlags flags, string label, params object[] args)
		: this(logWriter, new LogParams(tag, level, tagid, flags), label, args)
	{
	}

	public LogScope(uint tagid, LogWriter logWriter, ComponentId tag, Log.Level level, Log.LogFlags flags, string label)
		: this(logWriter, new LogParams(tag, level, tagid, flags), label)
	{
	}

	public LogScope(LogWriter logWriter, LogParams logParams, string label, params object[] args)
	{
		PropertiesBuilder = ImmutableDictionary.CreateBuilder<string, PropertyValue>();
		_logParams = logParams;
		if (_logParams.Flags.HasFlag(Log.LogFlags.LogElapsedTime))
		{
			_stopWatch = new Stopwatch();
			_stopWatch.Start();
		}
		logWriter = logWriter ?? GlobalLogWriter.Singleton;
		if (logWriter.IsEnabled(_logParams.Tag, _logParams.Level))
		{
			try
			{
				_label = ((args == null) ? label : string.Format(CultureInfo.InvariantCulture, label, args));
			}
			catch (FormatException)
			{
				_label = "*** INVALID LABEL - FormatException encountered ***";
			}
			_logWriter = logWriter;
			_logWriter.BeginScope(_logParams, _label, true);
		}
	}

	public LogScope(LogWriter logWriter, LogParams logParams, string label)
	{
		PropertiesBuilder = ImmutableDictionary.CreateBuilder<string, PropertyValue>();
		_logParams = logParams;
		if (_logParams.Flags.HasFlag(Log.LogFlags.LogElapsedTime))
		{
			_stopWatch = new Stopwatch();
			_stopWatch.Start();
		}
		logWriter = logWriter ?? GlobalLogWriter.Singleton;
		if (logWriter.IsEnabled(_logParams.Tag, _logParams.Level))
		{
			_label = label;
			_logWriter = logWriter;
			_logWriter.BeginScope(_logParams, _label, true);
		}
	}

	public override StackItem<LogScope> Clone(ItemManagedStack<LogScope> stack)
	{
		throw new NotSupportedException();
	}

	public override string ToString()
	{
		return _label;
	}

	protected override void OnBeforePop()
	{
		if (_stopWatch != null)
		{
			_stopWatch.Stop();
			PropertiesBuilder.Add("msec", (PropertyValue)new UInt64PropertyValue(checked((ulong)_stopWatch.ElapsedMilliseconds)));
		}
		if (_logWriter != null)
		{
			_logWriter.EndScope(_logParams, PropertiesBuilder.ToImmutable(), true);
			_logWriter = null;
		}
		PropertiesBuilder = null;
	}
}
