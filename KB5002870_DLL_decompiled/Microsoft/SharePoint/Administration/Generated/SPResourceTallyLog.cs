using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SPResourceTallyLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ResourceTallyType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Identity { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ResourceKind { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int LogLimitMilliseconds { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ThresholdMilliseconds { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int LocalTallyValue { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NonLocalTallyValue { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int FarmTallyValue { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TallyEvent { get; private set; }

	public SPResourceTallyLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("ResourceTallyType", out var value))
		{
			ResourceTallyType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Identity", out value))
		{
			Identity = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ResourceKind", out value))
		{
			ResourceKind = value as string;
		}
		if (entry.CustomProperties.TryGetValue("LogLimitMilliseconds", out value) && value is int)
		{
			LogLimitMilliseconds = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ThresholdMilliseconds", out value) && value is int)
		{
			ThresholdMilliseconds = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("LocalTallyValue", out value) && value is int)
		{
			LocalTallyValue = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("NonLocalTallyValue", out value) && value is int)
		{
			NonLocalTallyValue = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("FarmTallyValue", out value) && value is int)
		{
			FarmTallyValue = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("TallyEvent", out value))
		{
			TallyEvent = value as string;
		}
	}
}
