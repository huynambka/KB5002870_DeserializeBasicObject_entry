namespace Microsoft.OData.UriParser;

internal enum InternalQueryNodeKind
{
	None,
	Constant,
	Convert,
	NonResourceRangeVariableReference,
	BinaryOperator,
	UnaryOperator,
	SingleValuePropertyAccess,
	CollectionPropertyAccess,
	SingleValueFunctionCall,
	Any,
	CollectionNavigationNode,
	SingleNavigationNode,
	SingleValueOpenPropertyAccess,
	SingleResourceCast,
	All,
	CollectionResourceCast,
	ResourceRangeVariableReference,
	SingleResourceFunctionCall,
	CollectionFunctionCall,
	CollectionResourceFunctionCall,
	NamedFunctionParameter,
	ParameterAlias,
	EntitySet,
	KeyLookup,
	SearchTerm,
	CollectionOpenPropertyAccess,
	CollectionComplexNode,
	SingleComplexNode,
	Count
}
