using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class UserEngagement : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string EngagementName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserAgent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Properties { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserKey { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid EngagementId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string LogType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long Duration { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Source { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ClientLanguage { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ServerLanguage { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string WebId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ListId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string GroupId { get; private set; }

	public UserEngagement(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("EngagementName", out var value))
		{
			EngagementName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UserAgent", out value))
		{
			UserAgent = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Properties", out value))
		{
			Properties = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UserKey", out value))
		{
			UserKey = value as string;
		}
		if (entry.CustomProperties.TryGetValue("EngagementId", out value) && value is Guid)
		{
			EngagementId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("LogType", out value))
		{
			LogType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Duration", out value) && value is long)
		{
			Duration = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("Source", out value))
		{
			Source = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ClientLanguage", out value))
		{
			ClientLanguage = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ServerLanguage", out value))
		{
			ServerLanguage = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SiteId", out value))
		{
			SiteId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("WebId", out value))
		{
			WebId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ListId", out value))
		{
			ListId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("GroupId", out value))
		{
			GroupId = value as string;
		}
	}
}
