using System;

namespace Microsoft.Ceres.Evaluation.Operators;

[Serializable]
public class StatusMessage
{
	public string Message { get; private set; }

	public Severity Severity { get; private set; }

	protected StatusMessage(string message, Severity severity)
	{
		Message = message;
		Severity = severity;
	}
}
