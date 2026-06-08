using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class PulseWeb : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string EventType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Message { get; private set; }

	public PulseWeb(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("EventType", out var value))
		{
			EventType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Message", out value))
		{
			Message = value as string;
		}
	}
}
