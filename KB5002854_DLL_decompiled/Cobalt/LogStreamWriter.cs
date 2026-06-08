using System;
using System.Collections.Immutable;
using System.IO;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class LogStreamWriter : LogWriter
{
	private readonly LogConfig _logConfig;

	private Stream _stream;

	private CobaltBinaryWriter _writer;

	private AtomBuilder _atomBuilder;

	public LogStreamWriter(LogConfig config)
	{
		_logConfig = config;
		_atomBuilder = new AtomBuilder();
		Set(_atomBuilder);
	}

	public LogStreamWriter(LogConfig config, Stream stream)
	{
		_logConfig = config;
		Set(stream);
	}

	public Atom FinishAndGetAtom()
	{
		if (_atomBuilder == null)
		{
			throw new InvalidOperationException("FinishAndGetAtom has already been called or LogStreamWriter was not configured with default c'tor");
		}
		_writer.Flush();
		_writer.Dispose();
		Atom result = _atomBuilder.FinishBuild();
		_atomBuilder = null;
		_stream = null;
		_writer = null;
		return result;
	}

	protected LogStreamWriter(LogConfig config, bool derivedWillCallSet)
	{
		_logConfig = config;
		if (!derivedWillCallSet)
		{
			throw new InvalidOperationException();
		}
	}

	protected void Set(Stream stream)
	{
		if (_stream != null)
		{
			throw new InvalidOperationException();
		}
		_stream = stream;
		_writer = new CobaltBinaryWriter(stream);
	}

	public override bool IsEnabled(ComponentId tag, Log.Level level)
	{
		return _logConfig.IsEnabled(tag, level);
	}

	protected override void OnBeginScope(LogParams logParams, string label)
	{
		if (_stream != null)
		{
			LogScopeBeginRecord logScopeBeginRecord = new LogScopeBeginRecord();
			logScopeBeginRecord.LogParams = logParams;
			logScopeBeginRecord.Label = label;
			Atom atom = CobaltSerializable.Serialize(logScopeBeginRecord);
			_writer.Write(checked((ulong)atom.Length));
			_writer.WriteAtom(atom);
		}
	}

	protected override void OnEndScope(LogParams logParams, ImmutableDictionary<string, PropertyValue> properties)
	{
		if (_stream != null)
		{
			LogScopeEndRecord logScopeEndRecord = new LogScopeEndRecord();
			logScopeEndRecord.LogParams = logParams;
			logScopeEndRecord.Properties = properties;
			Atom atom = CobaltSerializable.Serialize(logScopeEndRecord);
			_writer.Write(checked((ulong)atom.Length));
			_writer.WriteAtom(atom);
		}
	}

	protected override void OnWriteMessage(LogParams logParams, string message)
	{
		if (_stream != null)
		{
			LogMessageRecord logMessageRecord = new LogMessageRecord();
			logMessageRecord.LogParams = logParams;
			logMessageRecord.Message = message;
			Atom atom = CobaltSerializable.Serialize(logMessageRecord);
			_writer.Write(checked((ulong)atom.Length));
			_writer.WriteAtom(atom);
		}
	}
}
