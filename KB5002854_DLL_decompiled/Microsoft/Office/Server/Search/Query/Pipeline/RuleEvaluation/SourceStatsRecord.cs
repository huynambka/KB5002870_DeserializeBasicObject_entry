using System;

namespace Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;

internal class SourceStatsRecord
{
	public Guid SourceId { get; set; }

	public int QueryVolume { get; set; }
}
