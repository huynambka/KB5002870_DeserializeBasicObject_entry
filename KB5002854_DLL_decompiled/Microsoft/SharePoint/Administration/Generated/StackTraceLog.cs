using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class StackTraceLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string StackTraceHash { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Location { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Operation { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Info1 { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Info2 { get; private set; }

	public StackTraceLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("StackTraceHash", out var value))
		{
			StackTraceHash = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Location", out value))
		{
			Location = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Operation", out value))
		{
			Operation = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Info1", out value))
		{
			Info1 = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Info2", out value))
		{
			Info2 = value as string;
		}
	}
}
