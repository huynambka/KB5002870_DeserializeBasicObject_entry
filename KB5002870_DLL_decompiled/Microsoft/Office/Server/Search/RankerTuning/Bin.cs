namespace Microsoft.Office.Server.Search.RankerTuning;

internal class Bin
{
	private const int PSEUDO_COUNT = 1;

	internal double minThresh;

	internal double maxThresh;

	internal int count;

	internal double meanValue;

	internal Bin(double min, double max)
	{
		minThresh = min;
		maxThresh = max;
		if (!double.IsInfinity(min) && !double.IsInfinity(max))
		{
			count = 1;
			meanValue = (min + max) / 2.0;
		}
		else
		{
			count = 0;
			meanValue = 0.0;
		}
	}

	internal Bin(Bin other)
	{
		minThresh = other.minThresh;
		maxThresh = other.maxThresh;
		count = other.count;
		meanValue = other.meanValue;
	}

	internal bool FallsInBin(double val)
	{
		if (val >= minThresh && val < maxThresh)
		{
			return true;
		}
		return false;
	}
}
