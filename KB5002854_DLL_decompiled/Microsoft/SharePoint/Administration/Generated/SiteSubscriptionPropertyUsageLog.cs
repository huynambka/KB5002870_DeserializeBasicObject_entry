using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SiteSubscriptionPropertyUsageLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long UserId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PropertyName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PropertyOldValue { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PropertyNewValue { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ProcessName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ProcessId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int OperationType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int TargetStore { get; private set; }

	public SiteSubscriptionPropertyUsageLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("UserId", out var value) && value is long)
		{
			UserId = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("PropertyName", out value))
		{
			PropertyName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PropertyOldValue", out value))
		{
			PropertyOldValue = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PropertyNewValue", out value))
		{
			PropertyNewValue = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ProcessName", out value))
		{
			ProcessName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ProcessId", out value) && value is long)
		{
			ProcessId = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("OperationType", out value) && value is int)
		{
			OperationType = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("TargetStore", out value) && value is int)
		{
			TargetStore = (int)value;
		}
	}
}
