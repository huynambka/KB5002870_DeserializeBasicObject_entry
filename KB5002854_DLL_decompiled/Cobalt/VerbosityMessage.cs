namespace Cobalt;

public class VerbosityMessage
{
	public Log.Level Verbosity { get; private set; }

	public string Message { get; private set; }

	public Log.LogFlags LogFlags { get; private set; }

	public VerbosityMessage(Log.Level verbosity, string message)
		: this(verbosity, Log.LogFlags.Nil, message)
	{
	}

	public VerbosityMessage(Log.Level verbosity, Log.LogFlags logFlags, string message)
	{
		Verbosity = verbosity;
		Message = message;
		LogFlags = logFlags;
	}

	public VerbosityMessage(Log.Level verbosity, string format, params object[] args)
		: this(verbosity, Log.LogFlags.Nil, format, args)
	{
	}

	public VerbosityMessage(Log.Level verbosity, Log.LogFlags logFlags, string format, params object[] args)
		: this(verbosity, logFlags, string.Format(format, args))
	{
	}
}
