using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SPSocialActionLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Name { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string MBEntityType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string YammerSwitchOn { get; private set; }

	public SPSocialActionLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("Name", out var value))
		{
			Name = value as string;
		}
		if (entry.CustomProperties.TryGetValue("MBEntityType", out value))
		{
			MBEntityType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("YammerSwitchOn", out value))
		{
			YammerSwitchOn = value as string;
		}
	}
}
