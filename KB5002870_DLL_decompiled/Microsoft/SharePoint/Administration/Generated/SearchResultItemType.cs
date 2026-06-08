using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SearchResultItemType : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ResultItemTypeId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Action { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ResultItemTypeName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid WebId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Rules { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int RulePriority { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DisplayProperties { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DisplayTemplateUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SourceId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool OptimizeForFrequentUse { get; private set; }

	public SearchResultItemType(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("ResultItemTypeId", out var value) && value is Guid)
		{
			ResultItemTypeId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("Action", out value))
		{
			Action = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ResultItemTypeName", out value))
		{
			ResultItemTypeName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("WebId", out value) && value is Guid)
		{
			WebId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteId", out value) && value is Guid)
		{
			SiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("Rules", out value))
		{
			Rules = value as string;
		}
		if (entry.CustomProperties.TryGetValue("RulePriority", out value) && value is int)
		{
			RulePriority = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("DisplayProperties", out value))
		{
			DisplayProperties = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DisplayTemplateUrl", out value))
		{
			DisplayTemplateUrl = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SourceId", out value) && value is Guid)
		{
			SourceId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("OptimizeForFrequentUse", out value) && value is bool)
		{
			OptimizeForFrequentUse = (bool)value;
		}
	}
}
