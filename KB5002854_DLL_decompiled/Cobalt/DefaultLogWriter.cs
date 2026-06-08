using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;

namespace Cobalt;

public abstract class DefaultLogWriter : LogWriter
{
	private readonly LogConfig _logConfig;

	private int _scopeDepth;

	private readonly LogWriter _chainedLogWriter;

	protected DefaultLogWriter(LogConfig config, LogWriter chainedLogWriter = null)
	{
		_logConfig = config;
		_chainedLogWriter = chainedLogWriter;
	}

	public override bool IsEnabled(ComponentId tag, Log.Level level)
	{
		return _logConfig.IsEnabled(tag, level);
	}

	protected sealed override void OnBeginScope(LogParams logParams, string label)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(LineWriter.Tabs.GetTabString(_scopeDepth));
		stringBuilder.Append(">[");
		stringBuilder.Append(logParams.Tag);
		stringBuilder.Append("] ");
		stringBuilder.Append(label);
		OnDerivedBeginScope(logParams, label, stringBuilder.ToString());
		checked
		{
			_scopeDepth++;
			if (_chainedLogWriter != null)
			{
				_chainedLogWriter.BeginScope(logParams, label, true);
			}
		}
	}

	protected sealed override void OnEndScope(LogParams logParams, ImmutableDictionary<string, PropertyValue> properties)
	{
		checked
		{
			_scopeDepth--;
			if (properties.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(LineWriter.Tabs.GetTabString(_scopeDepth));
				stringBuilder.Append("<");
				stringBuilder.Append(string.Join(", ", ((IEnumerable<KeyValuePair<string, PropertyValue>>)properties).Select((KeyValuePair<string, PropertyValue> kv) => $"[{kv.Key}={kv.Value}]")));
				OnDerivedEndScope(logParams, stringBuilder.ToString());
			}
			if (_chainedLogWriter != null)
			{
				_chainedLogWriter.EndScope(logParams, properties, true);
			}
		}
	}

	protected sealed override void OnWriteMessage(LogParams logParams, string message)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(LineWriter.Tabs.GetTabString(_scopeDepth));
		stringBuilder.Append("[");
		stringBuilder.Append(logParams.Tag);
		stringBuilder.Append("] ");
		stringBuilder.Append(message);
		OnDerivedWriteMessage(logParams, stringBuilder.ToString());
		if (_chainedLogWriter != null)
		{
			_chainedLogWriter.WriteMessage(logParams, message, true);
		}
	}

	protected abstract void OnDerivedBeginScope(LogParams logParams, string originalLabel, string formattedLabel);

	protected abstract void OnDerivedEndScope(LogParams logParams, string endScopeDetails);

	protected abstract void OnDerivedWriteMessage(LogParams logParams, string message);
}
