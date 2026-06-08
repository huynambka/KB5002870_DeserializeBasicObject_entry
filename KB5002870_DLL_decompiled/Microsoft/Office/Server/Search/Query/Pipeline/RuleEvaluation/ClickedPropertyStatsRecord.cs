using System;

namespace Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;

internal class ClickedPropertyStatsRecord
{
	public Guid ResultItemTypeId { get; set; }

	public float SmoothedClickCount { get; set; }
}
