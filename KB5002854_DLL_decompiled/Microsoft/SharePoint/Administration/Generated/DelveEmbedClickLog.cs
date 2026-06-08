using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class DelveEmbedClickLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid DelveEmbedId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TargetUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string LinkType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool Redirected { get; private set; }

	public DelveEmbedClickLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("DelveEmbedId", out var value) && value is Guid)
		{
			DelveEmbedId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("TargetUrl", out value))
		{
			TargetUrl = value as string;
		}
		if (entry.CustomProperties.TryGetValue("LinkType", out value))
		{
			LinkType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Redirected", out value) && value is bool)
		{
			Redirected = (bool)value;
		}
	}
}
