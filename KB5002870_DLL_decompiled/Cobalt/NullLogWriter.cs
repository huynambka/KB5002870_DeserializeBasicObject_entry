using System.Collections.Immutable;

namespace Cobalt;

public class NullLogWriter : LogWriter
{
	public override bool IsEnabled(ComponentId tag, Log.Level level)
	{
		return false;
	}

	protected override void OnBeginScope(LogParams logParams, string label)
	{
	}

	protected override void OnEndScope(LogParams logParams, ImmutableDictionary<string, PropertyValue> properties)
	{
	}

	protected override void OnWriteMessage(LogParams logParams, string message)
	{
	}
}
