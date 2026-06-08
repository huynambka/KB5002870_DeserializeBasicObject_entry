using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class LevelsEnumerator : IEnumerator
{
	private int currentIndex;

	private LevelCollectionInternal levels;

	public Level Current
	{
		get
		{
			try
			{
				return levels[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => Current;

	internal LevelsEnumerator(LevelCollectionInternal levels)
	{
		this.levels = levels;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= levels.Count)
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
