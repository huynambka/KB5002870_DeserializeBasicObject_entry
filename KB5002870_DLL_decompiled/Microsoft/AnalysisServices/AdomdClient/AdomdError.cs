using System;

namespace Microsoft.AnalysisServices.AdomdClient;

[Serializable]
public sealed class AdomdError
{
	private int errorCode;

	private string source;

	private string message;

	private string helpLink;

	private AdomdErrorLocation errorLocation;

	private string callStack;

	public int ErrorCode => errorCode;

	public string Source => source;

	public string Message => message;

	public string HelpLink => helpLink;

	public AdomdErrorLocation Location => errorLocation;

	public string CallStack => callStack;

	internal AdomdError(int errorCode, string source, string message, string helpLink)
	{
		this.errorCode = errorCode;
		this.source = source;
		this.message = message;
		this.helpLink = helpLink;
		errorLocation = null;
	}

	internal AdomdError(int errorCode, string source, string message, string helpLink, XmlaMessageLocation location, string callStack)
		: this(errorCode, source, message, helpLink, location)
	{
		this.callStack = callStack;
	}

	internal AdomdError(int errorCode, string source, string message, string helpLink, XmlaMessageLocation location)
		: this(errorCode, source, message, helpLink)
	{
		if (location != null)
		{
			errorLocation = new AdomdErrorLocation(location);
		}
	}

	internal AdomdError(XmlaError error)
		: this(error.ErrorCode, error.Source, error.Description, error.HelpFile, error.Location, error.CallStack)
	{
	}

	public override string ToString()
	{
		return message;
	}
}
