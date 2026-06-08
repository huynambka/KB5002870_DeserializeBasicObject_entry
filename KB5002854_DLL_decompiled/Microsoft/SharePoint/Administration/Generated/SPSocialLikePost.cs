using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SPSocialLikePost : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string MBEntityType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string WebId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string LikeOp { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TargetedPost { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Likers { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string YammerSwitchOn { get; private set; }

	public SPSocialLikePost(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("MBEntityType", out var value))
		{
			MBEntityType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SiteId", out value))
		{
			SiteId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("WebId", out value))
		{
			WebId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("LikeOp", out value))
		{
			LikeOp = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TargetedPost", out value))
		{
			TargetedPost = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Likers", out value) && value is int)
		{
			Likers = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("YammerSwitchOn", out value))
		{
			YammerSwitchOn = value as string;
		}
	}
}
