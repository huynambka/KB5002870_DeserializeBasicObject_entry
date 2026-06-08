namespace Cobalt;

public class SimpleDefaultLogWriter : DefaultLogWriter
{
	public delegate void OutputToLog(LogParams logParams, string message);

	private readonly OutputToLog _outputToLog;

	public SimpleDefaultLogWriter(LogConfig config, OutputToLog outputToLog)
		: base(config)
	{
		_outputToLog = outputToLog;
	}

	protected override void OnDerivedBeginScope(LogParams logParams, string originalLabel, string formattedLabel)
	{
		_outputToLog(logParams, formattedLabel);
	}

	protected override void OnDerivedEndScope(LogParams logParams, string endScopeDetails)
	{
		_outputToLog(logParams, endScopeDetails);
	}

	protected override void OnDerivedWriteMessage(LogParams logParams, string message)
	{
		_outputToLog(logParams, message);
	}
}
