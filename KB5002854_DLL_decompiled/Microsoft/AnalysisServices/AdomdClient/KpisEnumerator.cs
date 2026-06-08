using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class KpisEnumerator : IEnumerator
{
	private int currentIndex;

	private KpiCollectionInternal kpis;

	public Kpi Current
	{
		get
		{
			try
			{
				return kpis[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => Current;

	internal KpisEnumerator(KpiCollectionInternal kpis)
	{
		this.kpis = kpis;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= kpis.Count)
		{
			return false;
		}
		return true;
	}

	public void Reset()
	{
		currentIndex = -1;
	}
}
