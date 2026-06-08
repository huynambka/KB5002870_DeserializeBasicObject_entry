namespace Microsoft.Ceres.Evaluation.Operators.Expressions.StateFunctions;

public class RunningAverageContext
{
	internal decimal Sum { get; set; }

	internal decimal Count { get; set; }
}
