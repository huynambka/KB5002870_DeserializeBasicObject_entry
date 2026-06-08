using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class StackTraceHash : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string StackTrace { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string HashValue { get; private set; }

	public StackTraceHash(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("StackTrace", out var value))
		{
			StackTrace = value as string;
		}
		if (entry.CustomProperties.TryGetValue("HashValue", out value))
		{
			HashValue = value as string;
		}
	}
}
