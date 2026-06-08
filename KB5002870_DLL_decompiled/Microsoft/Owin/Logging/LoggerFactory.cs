namespace Microsoft.Owin.Logging;

public static class LoggerFactory
{
	public static ILoggerFactory Default { get; set; }

	static LoggerFactory()
	{
		Default = new DiagnosticsLoggerFactory();
	}
}
