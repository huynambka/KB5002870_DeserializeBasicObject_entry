using System;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[Serializable]
public sealed class ExceptionRecord
{
	public string Type { get; set; }

	public string Message { get; set; }

	public string Tag { get; set; }

	public ExceptionRecord()
	{
	}

	public ExceptionRecord(Exception exception)
	{
		Type = exception.GetType().ToString();
		Message = exception.Message;
		Tag = exception.GetHashCode().ToString();
	}
}
