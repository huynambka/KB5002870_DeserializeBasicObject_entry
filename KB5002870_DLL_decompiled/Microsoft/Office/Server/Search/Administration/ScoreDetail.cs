using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration;

internal class ScoreDetail
{
	public Guid ModelId;

	public float Score;

	public float OriginalScore;

	public string ModelType;

	public List<RankingFeature> RankingFeatures;

	public ScoreDetail()
	{
		ModelId = Guid.Empty;
		ModelType = string.Empty;
		RankingFeatures = new List<RankingFeature>();
	}
}
