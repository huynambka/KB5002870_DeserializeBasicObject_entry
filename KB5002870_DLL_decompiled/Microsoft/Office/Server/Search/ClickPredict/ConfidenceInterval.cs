using System;

namespace Microsoft.Office.Server.Search.ClickPredict;

public class ConfidenceInterval
{
	public double Lower { get; private set; }

	public double Upper { get; private set; }

	public double ConfidenceLevel { get; private set; }

	public ConfidenceInterval(double lower, double upper, double confidenceLevel)
	{
		if (confidenceLevel > 1.0 || confidenceLevel < 0.0)
		{
			throw new ArgumentOutOfRangeException("confidenceLevel", "Confidence level must be between 0.0 and 1.0.");
		}
		if (lower > upper)
		{
			throw new ArgumentOutOfRangeException("lower", "Lower quantile must not be larger than upper quantile.");
		}
		if (lower < 0.0)
		{
			throw new ArgumentOutOfRangeException("lower", "Lower quantile must non-negative.");
		}
		if (upper > 1.0)
		{
			throw new ArgumentOutOfRangeException("upper", "Upper quantile must less than or equal to 1.0.");
		}
		Lower = lower;
		Upper = upper;
		ConfidenceLevel = confidenceLevel;
	}
}
