using System;

namespace Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;

internal class QueryStatsRecord
{
	public Guid SourceId { get; set; }

	public Guid SiteId { get; set; }

	public Guid WebId { get; set; }

	public int QueryCount { get; set; }

	public int ClickCount { get; set; }
}
