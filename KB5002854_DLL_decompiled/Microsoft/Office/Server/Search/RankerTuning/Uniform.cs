using System;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class Uniform
{
	protected double mMin;

	protected double mDiff;

	protected Random mRand;

	internal Uniform(double min, double max, int seed)
	{
		mMin = min;
		mDiff = max - min;
		mRand = new Random(seed);
	}

	internal double Sample()
	{
		return mDiff * mRand.NextDouble() + mMin;
	}

	internal double Sample(double rslt)
	{
		return Sample();
	}
}
