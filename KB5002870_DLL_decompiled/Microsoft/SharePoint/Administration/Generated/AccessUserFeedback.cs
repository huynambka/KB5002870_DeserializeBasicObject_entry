using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class AccessUserFeedback : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Tag { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Feedback { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserAgent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime ClientTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int FeedbackType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SessionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Misc { get; private set; }

	public AccessUserFeedback(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("Tag", out var value))
		{
			Tag = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Feedback", out value))
		{
			Feedback = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UserAgent", out value))
		{
			UserAgent = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ClientTime", out value) && value is DateTime)
		{
			ClientTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("FeedbackType", out value) && value is int)
		{
			FeedbackType = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SessionId", out value))
		{
			SessionId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Misc", out value))
		{
			Misc = value as string;
		}
	}
}
