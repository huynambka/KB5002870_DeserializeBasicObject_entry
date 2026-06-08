using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ProjectDataAnalytics : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DbName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DbServerName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteSubscriptionId2 { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string EntityType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Category { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string CategoryName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Name { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Value { get; private set; }

	public ProjectDataAnalytics(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("DbName", out var value))
		{
			DbName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DbServerName", out value))
		{
			DbServerName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SiteId", out value) && value is Guid)
		{
			SiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteUrl", out value))
		{
			SiteUrl = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SiteSubscriptionId2", out value) && value is Guid)
		{
			SiteSubscriptionId2 = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("EntityType", out value))
		{
			EntityType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Category", out value))
		{
			Category = value as string;
		}
		if (entry.CustomProperties.TryGetValue("CategoryName", out value))
		{
			CategoryName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Name", out value))
		{
			Name = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Value", out value) && value is int)
		{
			Value = (int)value;
		}
	}
}
