using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class FieldsTrackLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ActionType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TypeName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string HostAgent { get; private set; }

	public FieldsTrackLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("ActionType", out var value))
		{
			ActionType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TypeName", out value))
		{
			TypeName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("HostAgent", out value))
		{
			HostAgent = value as string;
		}
	}
}
