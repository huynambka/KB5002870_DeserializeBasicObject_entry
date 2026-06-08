using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class LevelPropsEnumerator : IEnumerator
{
	private int currentIndex;

	private LevelPropertyCollectionInternal levelProperties;

	public LevelProperty Current
	{
		get
		{
			try
			{
				return levelProperties[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => Current;

	internal LevelPropsEnumerator(LevelPropertyCollectionInternal levelProperties)
	{
		this.levelProperties = levelProperties;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= levelProperties.Count)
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
