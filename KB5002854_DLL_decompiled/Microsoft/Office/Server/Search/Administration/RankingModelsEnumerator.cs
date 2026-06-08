using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class RankingModelsEnumerator : IEnumerator
{
	private RankingModelCollection rankingModels;

	private List<RankingModel>.Enumerator enumerator;

	object IEnumerator.Current => enumerator.Current;

	public RankingModel Current => enumerator.Current;

	public RankingModelsEnumerator(RankingModelCollection rankingModels)
	{
		this.rankingModels = rankingModels;
		enumerator = this.rankingModels.GetEnumeratorInternal();
	}

	public bool MoveNext()
	{
		return enumerator.MoveNext();
	}

	public void Reset()
	{
		enumerator = rankingModels.GetEnumeratorInternal();
	}
}
