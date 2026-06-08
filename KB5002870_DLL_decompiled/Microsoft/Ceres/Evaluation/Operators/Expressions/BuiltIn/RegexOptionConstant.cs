using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;

[EnumInfo]
public enum RegexOptionConstant
{
	[ConstantInfo("No options specified.")]
	None,
	[ConstantInfo("Specifies case-insensitive matching.")]
	IgnoreCase,
	[ConstantInfo("Multiline mode.")]
	Multiline,
	[ConstantInfo("Only valid captures are explicitly named")]
	ExplicitCapture,
	[ConstantInfo("Compiled.")]
	Compiled,
	[ConstantInfo("Specifies single line mode.")]
	Singleline,
	[ConstantInfo("Eliminates unescaped white space.")]
	IgnorePatternWhitespace,
	[ConstantInfo("Right to left.")]
	RightToLeft,
	[ConstantInfo("ECMAScript-compliant behavior")]
	ECMAScript,
	[ConstantInfo("Cultural differences in language is ignored.")]
	CultureInvariant
}
