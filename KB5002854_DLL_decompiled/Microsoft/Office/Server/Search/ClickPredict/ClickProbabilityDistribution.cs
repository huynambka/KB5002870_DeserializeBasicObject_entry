namespace Microsoft.Office.Server.Search.ClickPredict;

public struct ClickProbabilityDistribution
{
	public double Mean { get; private set; }

	public double Median { get; private set; }

	public double LowerQuantile { get; private set; }

	public double UpperQuantile { get; private set; }

	public double SignificanceLevel { get; private set; }

	public double TotalMu { get; private set; }

	public double TotalSigmaSquared { get; private set; }

	public double InterQuantileRange => UpperQuantile - LowerQuantile;

	public ClickProbabilityDistribution(double mean, double median, double lowerQuantile, double upperQuantile, double significanceLevel, double totalMu, double totalSigmaSquared)
	{
		this = default(ClickProbabilityDistribution);
		Mean = mean;
		Median = median;
		LowerQuantile = lowerQuantile;
		UpperQuantile = upperQuantile;
		SignificanceLevel = significanceLevel;
		TotalMu = totalMu;
		TotalSigmaSquared = totalSigmaSquared;
	}

	public override bool Equals(object obj)
	{
		return this == (ClickProbabilityDistribution)obj;
	}

	public static bool operator ==(ClickProbabilityDistribution value1, ClickProbabilityDistribution value2)
	{
		if (value1.Mean == value2.Mean && value1.Median == value2.Median && value1.LowerQuantile == value2.LowerQuantile && value1.UpperQuantile == value2.UpperQuantile && value1.SignificanceLevel == value2.SignificanceLevel && value1.TotalMu == value2.TotalMu)
		{
			return value1.TotalSigmaSquared == value2.TotalSigmaSquared;
		}
		return false;
	}

	public static bool operator !=(ClickProbabilityDistribution value1, ClickProbabilityDistribution value2)
	{
		return !(value1 == value2);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
