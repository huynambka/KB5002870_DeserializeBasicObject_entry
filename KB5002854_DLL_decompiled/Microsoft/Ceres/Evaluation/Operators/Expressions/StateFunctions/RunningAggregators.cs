using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.StateFunctions;

public static class RunningAggregators
{
	[FunctionInfo("Computes a running sum of an integer field.")]
	public static int RunningSum(int? arg, [StateVariable] RunningSumContext runningSumContext)
	{
		if (arg.HasValue)
		{
			runningSumContext.Sum += arg.Value;
		}
		return runningSumContext.Sum;
	}

	[FunctionInfo("Computes a running average of an integer field.")]
	public static double RunningAverage(int? arg, [StateVariable] RunningAverageContext runningAverageContext)
	{
		if (arg.HasValue)
		{
			runningAverageContext.Sum += (decimal)arg.Value;
			++runningAverageContext.Count;
		}
		return (double)(runningAverageContext.Sum / runningAverageContext.Count);
	}
}
