using System;
using System.Collections;

namespace Microsoft.AnalysisServices;

public sealed class MeasureEnumerator : IEnumerator, IEnumerable
{
	private IEnumerator measureGroupEnumerator;

	private IEnumerator measureEnumerator;

	object IEnumerator.Current
	{
		get
		{
			if (measureEnumerator == null)
			{
				throw new InvalidOperationException();
			}
			return measureEnumerator.Current;
		}
	}

	public Measure Current => (Measure)((IEnumerator)this).Current;

	IEnumerator IEnumerable.GetEnumerator()
	{
		return this;
	}

	internal MeasureEnumerator(Cube cube)
	{
		measureGroupEnumerator = ((ModelComponentCollection)cube.MeasureGroups).GetEnumerator();
	}

	public bool MoveNext()
	{
		if (measureEnumerator == null)
		{
			if (!measureGroupEnumerator.MoveNext())
			{
				return false;
			}
			measureEnumerator = ((ModelComponentCollection)((MeasureGroup)measureGroupEnumerator.Current).Measures).GetEnumerator();
		}
		if (!measureEnumerator.MoveNext())
		{
			while (measureGroupEnumerator.MoveNext())
			{
				measureEnumerator = ((ModelComponentCollection)((MeasureGroup)measureGroupEnumerator.Current).Measures).GetEnumerator();
				if (measureEnumerator.MoveNext())
				{
					return true;
				}
			}
			measureEnumerator = null;
			return false;
		}
		return true;
	}

	public void Reset()
	{
		if (measureEnumerator != null)
		{
			measureEnumerator.Reset();
			measureEnumerator = null;
		}
		measureGroupEnumerator.Reset();
	}
}
