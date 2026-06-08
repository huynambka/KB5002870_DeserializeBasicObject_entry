using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;

[EnumInfo]
public enum DatePartConstant
{
	[ConstantInfo("The day of the month.")]
	Day,
	[ConstantInfo("The month.")]
	Month,
	[ConstantInfo("The year.")]
	Year,
	[ConstantInfo("The hour.")]
	Hour,
	[ConstantInfo("The minute.")]
	Minute,
	[ConstantInfo("The second.")]
	Second,
	[ConstantInfo("The millisecond.")]
	Millisecond
}
