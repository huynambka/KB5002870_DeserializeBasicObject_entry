namespace Microsoft.OData.Edm;

public enum EdmExpressionKind
{
	None,
	BinaryConstant,
	BooleanConstant,
	DateTimeOffsetConstant,
	DecimalConstant,
	FloatingConstant,
	GuidConstant,
	IntegerConstant,
	StringConstant,
	DurationConstant,
	Null,
	Record,
	Collection,
	Path,
	If,
	Cast,
	IsType,
	FunctionApplication,
	LabeledExpressionReference,
	Labeled,
	PropertyPath,
	NavigationPropertyPath,
	DateConstant,
	TimeOfDayConstant,
	EnumMember
}
