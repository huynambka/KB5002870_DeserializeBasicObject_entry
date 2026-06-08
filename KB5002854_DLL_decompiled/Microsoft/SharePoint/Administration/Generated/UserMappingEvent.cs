using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class UserMappingEvent : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Name { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool success { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string detailedInfo { get; private set; }

	public UserMappingEvent(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("Name", out var value))
		{
			Name = value as string;
		}
		if (entry.CustomProperties.TryGetValue("success", out value) && value is bool)
		{
			success = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("detailedInfo", out value))
		{
			detailedInfo = value as string;
		}
	}
}
