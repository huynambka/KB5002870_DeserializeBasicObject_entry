using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SPUserProfilePage : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Action { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ProfileOwner { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string YammerSwitchOn { get; private set; }

	public SPUserProfilePage(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("Action", out var value))
		{
			Action = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ProfileOwner", out value))
		{
			ProfileOwner = value as string;
		}
		if (entry.CustomProperties.TryGetValue("YammerSwitchOn", out value))
		{
			YammerSwitchOn = value as string;
		}
	}
}
