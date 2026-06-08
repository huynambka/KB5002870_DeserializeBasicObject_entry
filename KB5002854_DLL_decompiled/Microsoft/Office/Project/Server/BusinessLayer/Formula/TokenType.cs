namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal enum TokenType
{
	Undefined,
	Identifier,
	Constant,
	DateConstant,
	StringConstant,
	FieldExpression,
	Add,
	Subtract,
	Multiply,
	Divide,
	Power,
	LeftParenthesis,
	RightParenthesis,
	Comma,
	GreaterThan,
	LessThan,
	GreaterEqual,
	LessEqual,
	Equal,
	NotEqual,
	And,
	Or,
	Not,
	Mod,
	IntegerDivide,
	ConstantIdentifier,
	StringConcatenation,
	StringGIConstant
}
