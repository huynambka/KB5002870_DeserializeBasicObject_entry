using System.Diagnostics.CodeAnalysis;

namespace Microsoft.OData.UriParser;

[SuppressMessage("Microsoft.Design", "CA1027:MarkEnumsWithFlags", Justification = "QueryNodeKind is not a flag.")]
public enum QueryNodeKind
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
