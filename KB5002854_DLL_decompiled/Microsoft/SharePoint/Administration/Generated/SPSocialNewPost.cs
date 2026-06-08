using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SPSocialNewPost : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string MBEntityType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string WebId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PostType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Length { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Mentions { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Tags { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Links { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Attachments { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string RootPostId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string YammerSwitchOn { get; private set; }

	public SPSocialNewPost(SPLogEventUsageEntry entry)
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
		if (entry.CustomProperties.TryGetValue("PostType", out value))
		{
			PostType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Length", out value) && value is int)
		{
			Length = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Mentions", out value) && value is int)
		{
			Mentions = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Tags", out value) && value is int)
		{
			Tags = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Links", out value) && value is int)
		{
			Links = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Attachments", out value) && value is int)
		{
			Attachments = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("RootPostId", out value))
		{
			RootPostId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("YammerSwitchOn", out value))
		{
			YammerSwitchOn = value as string;
		}
	}
}
