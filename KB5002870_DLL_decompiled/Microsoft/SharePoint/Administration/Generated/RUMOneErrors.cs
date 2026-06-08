using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class RUMOneErrors : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Reason { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Message { get; private set; }

	public RUMOneErrors(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("Reason", out var value))
		{
			Reason = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Message", out value))
		{
			Message = value as string;
		}
	}
}
