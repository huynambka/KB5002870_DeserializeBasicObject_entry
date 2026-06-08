namespace Microsoft.PerformancePoint.Scorecards.Common.Calculation;

public static class ExpressionConstants
{
	public const string IfThenElseFunction = "CalculationIfThenElse";

	public const string SummationFunction = "CalculationSummation";

	public const string AverageFunction = "CalculationAverage";

	public const string MinimumFunction = "CalculationMinimum";

	public const string MaximumFunction = "CalculationMaximum";

	public const string RoundFunction = "CalculationRound";

	public const string AbsoluteFunction = "CalculationAbsolute";

	public const string NullString = "CalculationNull";

	public const string DefaultFunctionRegexPattern = "^(?!{0}$)[\\p{{Ll}}\\p{{Lu}}\\p{{Lt}}\\p{{Lo}}_][\\p{{Ll}}\\p{{Lu}}\\p{{Lt}}\\p{{Lo}}\\d_\\.]{{0,31}}$";

	public const string DefaultNumberRegexPattern = "^(([\\d]+(\\.[\\d]*)?)|(\\.[\\d]+)|({0}$))$";

	public const string DefaultCultureAwareNumberRegexPattern = "^((\\d+[\\d{1}]*({0}\\d*)?)|({0}\\d+)|({2}$))$";
}
