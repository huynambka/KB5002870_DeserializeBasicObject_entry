using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SearchSettingsPortabilityUsage : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsExport { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ProductVersion { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid WebId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string WebTemplate { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool DefaultSourceIsChanged { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool QueryRulesIsChanged { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool SearchSourcesIsChanged { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool RankingModelIsChanged { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool ResultTypesIsChanged { get; private set; }

	public SearchSettingsPortabilityUsage(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("IsExport", out var value) && value is bool)
		{
			IsExport = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("ProductVersion", out value))
		{
			ProductVersion = value as string;
		}
		if (entry.CustomProperties.TryGetValue("WebId", out value) && value is Guid)
		{
			WebId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("WebTemplate", out value))
		{
			WebTemplate = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SiteId", out value) && value is Guid)
		{
			SiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("DefaultSourceIsChanged", out value) && value is bool)
		{
			DefaultSourceIsChanged = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("QueryRulesIsChanged", out value) && value is bool)
		{
			QueryRulesIsChanged = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("SearchSourcesIsChanged", out value) && value is bool)
		{
			SearchSourcesIsChanged = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("RankingModelIsChanged", out value) && value is bool)
		{
			RankingModelIsChanged = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("ResultTypesIsChanged", out value) && value is bool)
		{
			ResultTypesIsChanged = (bool)value;
		}
	}
}
