using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class DimensionsEnumerator : IEnumerator
{
	private int currentIndex;

	private DimensionCollectionInternal dimensions;

	public Dimension Current
	{
		get
		{
			try
			{
				return dimensions[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => dimensions[currentIndex];

	internal DimensionsEnumerator(DimensionCollectionInternal dimensions)
	{
		this.dimensions = dimensions;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= dimensions.Count)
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
