using System;

namespace Microsoft.AnalysisServices.Xmla;

[Serializable]
public sealed class XmlaError : XmlaMessage
{
	internal const int INVALID_SESSION_ERROR = -1056178166;

	private int m_errorCode;

	private string m_callStack;

	public int ErrorCode => m_errorCode;

	internal bool IsInvalidSession => m_errorCode == -1056178166;

	public string CallStack => m_callStack;

	internal XmlaError(int errorCode, string description, string source, string helpFile, XmlaMessageLocation location, string callStack)
		: base(description, source, helpFile, location)
	{
		m_errorCode = errorCode;
		m_callStack = callStack;
	}

	internal XmlaError(int errorCode, string description, string source, string helpFile, XmlaMessageLocation location)
		: this(errorCode, description, source, helpFile, location, null)
	{
		m_errorCode = errorCode;
	}
}
