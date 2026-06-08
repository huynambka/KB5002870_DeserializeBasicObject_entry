using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class PublicExternalContentSummary : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int TotalLinkCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int AddedLinkCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int IgnoredLinkCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double MaxLinkWeight { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AverageLinkWeight { get; private set; }

	public PublicExternalContentSummary(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("TotalLinkCount", out var value) && value is int)
		{
			TotalLinkCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("AddedLinkCount", out value) && value is int)
		{
			AddedLinkCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("IgnoredLinkCount", out value) && value is int)
		{
			IgnoredLinkCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("MaxLinkWeight", out value) && value is double)
		{
			MaxLinkWeight = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("AverageLinkWeight", out value) && value is double)
		{
			AverageLinkWeight = (double)value;
		}
	}
}
