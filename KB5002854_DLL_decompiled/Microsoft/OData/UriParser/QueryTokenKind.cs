namespace Microsoft.OData.UriParser;

internal enum QueryTokenKind
{
	BinaryOperator = 3,
	UnaryOperator = 4,
	Literal = 5,
	FunctionCall = 6,
	EndPath = 7,
	OrderBy = 8,
	CustomQueryOption = 9,
	Select = 10,
	Star = 11,
	Expand = 13,
	TypeSegment = 14,
	Any = 15,
	InnerPath = 16,
	DottedIdentifier = 17,
	RangeVariable = 18,
	All = 19,
	ExpandTerm = 20,
	FunctionParameter = 21,
	FunctionParameterAlias = 22,
	StringLiteral = 23,
	Aggregate = 24,
	AggregateExpression = 25,
	AggregateGroupBy = 26
}
