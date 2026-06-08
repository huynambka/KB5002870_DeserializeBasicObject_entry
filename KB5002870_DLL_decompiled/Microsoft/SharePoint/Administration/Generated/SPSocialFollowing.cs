using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SPSocialFollowing : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FollowingType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TargetObjectType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TargetObjectId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ResultType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string YammerSwitchOn { get; private set; }

	public SPSocialFollowing(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("FollowingType", out var value))
		{
			FollowingType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TargetObjectType", out value))
		{
			TargetObjectType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TargetObjectId", out value))
		{
			TargetObjectId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ResultType", out value))
		{
			ResultType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("YammerSwitchOn", out value))
		{
			YammerSwitchOn = value as string;
		}
	}
}
