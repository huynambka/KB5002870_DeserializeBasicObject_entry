using System;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

[Serializable]
public class ScorecardAjaxCommentRequest
{
	public string ScorecardLocation { get; set; }

	public string PageFilters { get; set; }

	public string CellPath { get; set; }

	public string ConfiguredViewId { get; set; }

	public string Method { get; set; }

	public ScorecardCommentRecord Comment { get; set; }
}
