using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class CubesEnumerator : IEnumerator
{
	private int currentIndex;

	private CubeCollectionInternal cubes;

	public CubeDef Current
	{
		get
		{
			try
			{
				return cubes[currentIndex];
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	object IEnumerator.Current => Current;

	internal CubesEnumerator(CubeCollectionInternal cubes)
	{
		this.cubes = cubes;
		currentIndex = -1;
	}

	public bool MoveNext()
	{
		if (++currentIndex >= cubes.Count)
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
