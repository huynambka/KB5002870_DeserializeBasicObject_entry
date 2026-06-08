using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class MeasuresEnumerator : IEnumerator
{
	private int currentIndex;

	private MeasureCollectionInternal measures;

	public Measure Current
	{
		get
		{
			try
			{
				return measures[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => measures[currentIndex];

	internal MeasuresEnumerator(MeasureCollectionInternal measures)
	{
		this.measures = measures;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= measures.Count)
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
