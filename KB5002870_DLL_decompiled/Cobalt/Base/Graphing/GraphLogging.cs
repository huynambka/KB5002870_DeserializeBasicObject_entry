namespace Cobalt.Base.Graphing;

public static class GraphLogging
{
	private static bool? _isLoggingVerboseEx;

	public static bool IsLoggingVerboseEx
	{
		get
		{
			if (!_isLoggingVerboseEx.HasValue)
			{
				_isLoggingVerboseEx = Log.IsEnabled(ComponentId.Graph, Log.Level.VerboseEx);
			}
			return _isLoggingVerboseEx.Value;
		}
	}
}
