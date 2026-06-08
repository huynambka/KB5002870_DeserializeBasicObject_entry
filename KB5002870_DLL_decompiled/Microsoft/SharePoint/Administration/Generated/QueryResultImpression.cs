using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class QueryResultImpression : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ClientType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DidYouMean { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsAdvancedSearch { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ProductVersion { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Query { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string QueryHash { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string QueryId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int QueryLocale { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool QuerySuggested { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string RankingModelId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Refiners { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SessionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SourceId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int TriggeredRulesCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UIVersion { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid WebId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string WebTemplate { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int WordsCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PageImpressionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string BasePageImpressionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime SearchTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ClientFunction { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ClientFunctionDetails { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid TenantId { get; private set; }

	public QueryResultImpression(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("ClientType", out var value))
		{
			ClientType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DidYouMean", out value))
		{
			DidYouMean = value as string;
		}
		if (entry.CustomProperties.TryGetValue("IsAdvancedSearch", out value) && value is bool)
		{
			IsAdvancedSearch = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("ProductVersion", out value))
		{
			ProductVersion = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Query", out value))
		{
			Query = value as string;
		}
		if (entry.CustomProperties.TryGetValue("QueryHash", out value))
		{
			QueryHash = value as string;
		}
		if (entry.CustomProperties.TryGetValue("QueryId", out value))
		{
			QueryId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("QueryLocale", out value) && value is int)
		{
			QueryLocale = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("QuerySuggested", out value) && value is bool)
		{
			QuerySuggested = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("RankingModelId", out value))
		{
			RankingModelId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Refiners", out value))
		{
			Refiners = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SessionId", out value) && value is Guid)
		{
			SessionId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteId", out value) && value is Guid)
		{
			SiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SourceId", out value) && value is Guid)
		{
			SourceId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("TriggeredRulesCount", out value) && value is int)
		{
			TriggeredRulesCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("UIVersion", out value))
		{
			UIVersion = value as string;
		}
		if (entry.CustomProperties.TryGetValue("WebId", out value) && value is Guid)
		{
			WebId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("WebTemplate", out value))
		{
			WebTemplate = value as string;
		}
		if (entry.CustomProperties.TryGetValue("WordsCount", out value) && value is int)
		{
			WordsCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("PageImpressionId", out value))
		{
			PageImpressionId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("BasePageImpressionId", out value))
		{
			BasePageImpressionId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SearchTime", out value) && value is DateTime)
		{
			SearchTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("ClientFunction", out value))
		{
			ClientFunction = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ClientFunctionDetails", out value))
		{
			ClientFunctionDetails = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TenantId", out value) && value is Guid)
		{
			TenantId = (Guid)value;
		}
	}
}
