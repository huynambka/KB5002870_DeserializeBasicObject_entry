namespace Microsoft.Office.Access.Server.Calculation;

internal enum ErrorType
{
	None = 0,
	ParseError = 1,
	FunctionNotFoundError = 2,
	PropertyNotFoundError = 3,
	FunctionReturnTypeError = 4,
	TreeCreateError = 5,
	EvaluationError = 6,
	Unexpected = 256
}
