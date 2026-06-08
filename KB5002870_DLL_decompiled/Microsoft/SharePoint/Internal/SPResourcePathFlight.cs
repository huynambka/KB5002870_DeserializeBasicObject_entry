using System;

namespace Microsoft.SharePoint.Internal;

public class SPResourcePathFlight
{
	public enum FlightId
	{
		SupportPoundHash,
		SupportPoundHash2
	}

	public static bool UsePathAPIWithInactiveKillSwitch(Guid killSwitchId, string killSwitchCreationDate, string killSwitchName)
	{
		return UsePathAPIWithInactiveKillSwitch(killSwitchId, killSwitchCreationDate, killSwitchName, FlightId.SupportPoundHash);
	}

	public static bool UsePathAPIWithInactiveKillSwitch(Guid killSwitchId, string killSwitchCreationDate, string killSwitchName, FlightId flight)
	{
		return !SPKillSwitch.IsActivated(killSwitchId, killSwitchCreationDate, killSwitchName);
	}
}
