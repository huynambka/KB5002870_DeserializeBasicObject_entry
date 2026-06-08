using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Microsoft.PerformancePoint.Scorecards;

public class VarianceFactory
{
	private static Dictionary<KpiPattern, AbstractVarianceAlgorithm> dictionary;

	private static VarianceFactory instance;

	private VarianceFactory()
	{
		dictionary = new Dictionary<KpiPattern, AbstractVarianceAlgorithm>();
		dictionary.Add(KpiPattern.CloserToTargetIsBetter, new VarianceCloserToTargetIsBetter());
		dictionary.Add(KpiPattern.DecreasingIsBetter, new VarianceDecreasingIsBetter());
		dictionary.Add(KpiPattern.IncreasingIsBetter, new VarianceIncreasingIsBetter());
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static VarianceFactory GetInstance()
	{
		if (instance == null)
		{
			instance = new VarianceFactory();
		}
		return instance;
	}

	public AbstractVarianceAlgorithm GetVarianceAlgorithm(KpiPattern kpiPattern)
	{
		return dictionary[kpiPattern];
	}
}
