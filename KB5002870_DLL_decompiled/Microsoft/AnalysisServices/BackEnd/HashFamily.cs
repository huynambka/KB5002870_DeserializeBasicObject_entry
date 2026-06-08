using System;

namespace Microsoft.AnalysisServices.BackEnd;

internal class HashFamily
{
	public static Hasher[] GenerateHashFunctions(int numFunctions)
	{
		Random random = new Random();
		Hasher[] array = new Hasher[numFunctions];
		for (int i = 0; i < numFunctions; i++)
		{
			int seed = random.Next(1, int.MaxValue);
			array[i] = new Hasher(seed);
		}
		return array;
	}
}
